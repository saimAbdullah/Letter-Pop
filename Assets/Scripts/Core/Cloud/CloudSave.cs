using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
#if UNITY_ANDROID
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
#endif
#if UNITY_IOS
using System.Runtime.InteropServices;
#endif

namespace LetterPop
{
    /// <summary>
    /// Keeps the player's progress (level stars + points) in the cloud of their own account:
    /// Google Play Games Saved Games on Android, iCloud key-value storage on iPhone.
    /// The phone always saves locally first (PlayerPrefs); the cloud copy is merged in at app start
    /// (taking the best stars of each level) and updated after every completed level.
    /// </summary>
    public static class CloudSave
    {
        const string SaveName = "letterpop_progress";
        const float IosFirstSyncWait = 3f;

        /// <summary>True once the start-up fetch has finished (with data, without data, or without a cloud).</summary>
        public static bool FetchDone { get; private set; }
        public static string Status { get; private set; } = "not started";

        static bool started;
        static bool cloudReady;
        static bool uploadAfterFetch;

        /// <summary>Starts the one-time fetch at app start. Safe to call more than once.</summary>
        public static void StartFetch()
        {
            if (started) return;
            started = true;
            if (Application.isEditor) { Finish("editor: local save only"); return; }
#if UNITY_ANDROID
            AndroidFetch();
#elif UNITY_IOS
            IosFetch();
#else
            Finish("no cloud on this platform: local save only");
#endif
        }

        /// <summary>Call every frame while waiting for <see cref="FetchDone"/>.</summary>
        public static void Tick()
        {
#if UNITY_IOS
            IosTick();
#endif
        }

        /// <summary>Sends the current progress to the cloud (after the start-up fetch, never before).</summary>
        public static void Upload()
        {
            if (!FetchDone || !cloudReady) return;
            string json = JsonUtility.ToJson(Collect());
#if UNITY_ANDROID
            AndroidUpload(json);
#elif UNITY_IOS
            LP_ICloudSet(SaveName, json);
#endif
        }

        static void Finish(string status)
        {
            Status = status;
            FetchDone = true;
            Debug.Log("[CloudSave] " + status);
            if (uploadAfterFetch) { uploadAfterFetch = false; Upload(); }
        }

        // ---- data ----

        static IEnumerable<string> ProgressKeys()
        {
            foreach (GameMode mode in Enum.GetValues(typeof(GameMode)))
            {
                int count = LevelDatabase.LevelCount(mode);
                for (int level = 1; level <= count; level++) yield return LevelDatabase.StarsKey(mode, level);
            }
            yield return LevelDatabase.PointsKey;
        }

        static SaveData Collect()
        {
            var keys = new List<string>();
            var values = new List<int>();
            foreach (string key in ProgressKeys())
            {
                int v = PlayerPrefs.GetInt(key, 0);
                if (v <= 0) continue;
                keys.Add(key);
                values.Add(v);
            }
            return new SaveData { savedAtUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds(), keys = keys.ToArray(), values = values.ToArray() };
        }

        static int Score(SaveData data)
        {
            int total = 0;
            if (data?.values != null) foreach (int v in data.values) total += v;
            return total;
        }

        /// <summary>Merges the cloud copy into the phone: every level keeps its best stars, points keep the larger number.</summary>
        static void ApplyCloud(string json)
        {
            SaveData cloud = null;
            try { cloud = JsonUtility.FromJson<SaveData>(json); } catch (Exception e) { Debug.LogWarning("[CloudSave] bad cloud data: " + e.Message); }
            var cloudValues = new Dictionary<string, int>();
            if (cloud?.keys != null && cloud.values != null)
                for (int i = 0; i < Mathf.Min(cloud.keys.Length, cloud.values.Length); i++) cloudValues[cloud.keys[i]] = cloud.values[i];

            bool localHasMore = false;
            foreach (string key in ProgressKeys())
            {
                int local = PlayerPrefs.GetInt(key, 0);
                cloudValues.TryGetValue(key, out int remote);
                if (remote > local) PlayerPrefs.SetInt(key, remote);
                else if (local > remote) localHasMore = true;
            }
            PlayerPrefs.Save();
            // This phone has progress the cloud is missing (e.g. played offline): send the merged result back.
            if (localHasMore) uploadAfterFetch = true;
        }

#if UNITY_ANDROID
        // ---- Google Play Games (Android) ----

        static void AndroidFetch()
        {
            // Without the Play Console app id the Play Games SDK must not be started (it would stop the app).
            var settings = PlayGamesSettings.LoadInstance();
            if (settings == null || string.IsNullOrEmpty(settings.AppId)) { Finish("Play Games is not set up yet: local save only"); return; }
            PlayGamesPlatform.Activate();
            PlayGamesPlatform.Instance.Authenticate(status =>
            {
                if (status != SignInStatus.Success) { Finish("not signed in to Play Games (" + status + "): local save only"); return; }
                cloudReady = true;
                AndroidOpen(meta =>
                {
                    if (meta == null) { Finish("could not open the Play Games save: local save only"); return; }
                    PlayGamesPlatform.Instance.SavedGame.ReadBinaryData(meta, (readStatus, bytes) =>
                    {
                        if (readStatus == SavedGameRequestStatus.Success && bytes != null && bytes.Length > 0)
                        {
                            ApplyCloud(Encoding.UTF8.GetString(bytes));
                            Finish("progress fetched from Google Play");
                        }
                        else
                        {
                            uploadAfterFetch = true; // first time on this account: create the cloud copy
                            Finish("no Google Play save yet");
                        }
                    });
                });
            });
        }

        static void AndroidOpen(Action<ISavedGameMetadata> done)
        {
            PlayGamesPlatform.Instance.SavedGame.OpenWithAutomaticConflictResolution(SaveName,
                DataSource.ReadCacheOrNetwork, ConflictResolutionStrategy.UseLongestPlaytime,
                (status, meta) => done(status == SavedGameRequestStatus.Success ? meta : null));
        }

        static void AndroidUpload(string json)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(json);
            // "Played time" = progress, so if two phones conflict Google keeps the one with more stars.
            var progress = TimeSpan.FromMinutes(Score(JsonUtility.FromJson<SaveData>(json)));
            AndroidOpen(meta =>
            {
                if (meta == null) return;
                var update = new SavedGameMetadataUpdate.Builder()
                    .WithUpdatedDescription("Letter POP progress")
                    .WithUpdatedPlayedTime(progress)
                    .Build();
                PlayGamesPlatform.Instance.SavedGame.CommitUpdate(meta, update, bytes,
                    (status, _) => Debug.Log("[CloudSave] upload to Google Play: " + status));
            });
        }
#endif

#if UNITY_IOS
        // ---- iCloud (iPhone) ----

        [DllImport("__Internal")] static extern void LP_ICloudStart();
        [DllImport("__Internal")] static extern bool LP_ICloudAvailable();
        [DllImport("__Internal")] static extern bool LP_ICloudConsumeChanged();
        [DllImport("__Internal")] static extern string LP_ICloudGet(string key);
        [DllImport("__Internal")] static extern void LP_ICloudSet(string key, string value);

        static float iosWaitUntil;

        static void IosFetch()
        {
            LP_ICloudStart();
            if (!LP_ICloudAvailable()) { Finish("no iCloud account on this iPhone: local save only"); return; }
            cloudReady = true;
            iosWaitUntil = Time.realtimeSinceStartup + IosFirstSyncWait;
            IosTryRead();
        }

        static void IosTryRead()
        {
            string json = LP_ICloudGet(SaveName);
            if (string.IsNullOrEmpty(json)) return;
            ApplyCloud(json);
            Finish("progress fetched from iCloud");
        }

        static void IosTick()
        {
            if (FetchDone || !cloudReady) return;
            // Right after install iCloud may still be downloading; give it a moment.
            if (LP_ICloudConsumeChanged()) IosTryRead();
            if (!FetchDone && Time.realtimeSinceStartup > iosWaitUntil)
            {
                uploadAfterFetch = true;
                Finish("no iCloud save yet");
            }
        }
#endif
    }
}
