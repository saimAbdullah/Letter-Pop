using TMPro;
using UnityEngine;

namespace LetterPop
{
    /// <summary>
    /// Toy-style title: each letter gets its own colour with a lighter top (glossy look), and letters sit
    /// slightly up/down and tilted in turn, like the level select reference art.
    /// </summary>
    [RequireComponent(typeof(TMP_Text))]
    public class RainbowTitle : MonoBehaviour
    {
        [SerializeField] Color[] colors =
        {
            new Color32(0xFF, 0x5F, 0xA2, 255), new Color32(0xFF, 0x8A, 0x3D, 255), new Color32(0xFF, 0xC5, 0x31, 255),
            new Color32(0x57, 0xC8, 0x4D, 255), new Color32(0x3F, 0xA9, 0xF5, 255), new Color32(0x9B, 0x6B, 0xEA, 255),
        };
        [SerializeField, Range(0f, 1f)] float topLighten = 0.45f;
        [SerializeField] float bounce = 7f;
        [SerializeField] float tilt = 4f;

        TMP_Text text;

        void Awake() => text = GetComponent<TMP_Text>();
        void OnEnable() => TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnTextChanged);
        void OnDisable() => TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnTextChanged);

        void Start() => text.ForceMeshUpdate();

        void OnTextChanged(Object changed)
        {
            if (changed == text) Apply();
        }

        void Apply()
        {
            var info = text.textInfo;
            int letter = 0;
            for (int i = 0; i < info.characterCount; i++)
            {
                var ch = info.characterInfo[i];
                if (!ch.isVisible) continue;

                Color32 bottom = colors[letter % colors.Length];
                Color32 top = Color.Lerp(colors[letter % colors.Length], Color.white, topLighten);
                var mesh = info.meshInfo[ch.materialReferenceIndex];
                int v = ch.vertexIndex;
                // TMP quad order: bottom-left, top-left, top-right, bottom-right.
                mesh.colors32[v] = bottom; mesh.colors32[v + 3] = bottom;
                mesh.colors32[v + 1] = top; mesh.colors32[v + 2] = top;

                float side = letter % 2 == 0 ? 1f : -1f;
                Vector3 centre = (mesh.vertices[v] + mesh.vertices[v + 2]) * 0.5f;
                var turn = Quaternion.Euler(0f, 0f, -side * tilt);
                var lift = new Vector3(0f, side * bounce, 0f);
                for (int k = 0; k < 4; k++)
                    mesh.vertices[v + k] = turn * (mesh.vertices[v + k] - centre) + centre + lift;
                letter++;
            }
            text.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32 | TMP_VertexDataUpdateFlags.Vertices);
        }
    }
}
