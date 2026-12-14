// iCloud key-value storage for Letter POP progress (NSUbiquitousKeyValueStore).
// Data belongs to the Apple ID signed in on the device; Apple syncs it in the background.
#import <Foundation/Foundation.h>

static BOOL lpChanged = NO;
static id lpObserver = nil;

extern "C" {

void LP_ICloudStart()
{
    NSUbiquitousKeyValueStore *store = [NSUbiquitousKeyValueStore defaultStore];
    if (lpObserver == nil)
    {
        lpObserver = [[NSNotificationCenter defaultCenter]
            addObserverForName:NSUbiquitousKeyValueStoreDidChangeExternallyNotification
                        object:store
                         queue:[NSOperationQueue mainQueue]
                    usingBlock:^(NSNotification *note) { lpChanged = YES; }];
    }
    [store synchronize];
}

bool LP_ICloudAvailable()
{
    return [[NSFileManager defaultManager] ubiquityIdentityToken] != nil;
}

bool LP_ICloudConsumeChanged()
{
    BOOL changed = lpChanged;
    lpChanged = NO;
    return changed;
}

// Returned string is malloc'd; Unity's marshaller frees it.
char *LP_ICloudGet(const char *key)
{
    NSString *value = [[NSUbiquitousKeyValueStore defaultStore] stringForKey:[NSString stringWithUTF8String:key]];
    if (value == nil) return NULL;
    const char *utf8 = [value UTF8String];
    char *copy = (char *)malloc(strlen(utf8) + 1);
    strcpy(copy, utf8);
    return copy;
}

void LP_ICloudSet(const char *key, const char *value)
{
    NSUbiquitousKeyValueStore *store = [NSUbiquitousKeyValueStore defaultStore];
    [store setString:[NSString stringWithUTF8String:value] forKey:[NSString stringWithUTF8String:key]];
    [store synchronize];
}

}
