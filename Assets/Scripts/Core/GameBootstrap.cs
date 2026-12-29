using UnityEngine;
using UnityEngine.EventSystems;

namespace PixelRandomDefense
{
    public class GameBootstrap : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoInit()
        {
            if (FindAnyObjectByType<GameManager>() != null) return;
            var root = new GameObject("PixelRandomDefenseRoot");
            root.AddComponent<GameBootstrap>();
        }

        private void Awake()
        {
            // Remove Edit-mode visual preview objects when entering Play mode
            var preview = GameObject.Find("ScenePreview");
            if (preview != null) Destroy(preview);

            var cam = Camera.main;
            if (cam == null)
            {
                var camObj = new GameObject("Main Camera");
                cam = camObj.AddComponent<Camera>();
                cam.tag = "MainCamera";
                camObj.AddComponent<AudioListener>();
            }
            cam.orthographic = true;
            cam.orthographicSize = 5.0f;
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cam.backgroundColor = GameData.Hex("#111622");

            if (FindAnyObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }

            if (FindAnyObjectByType<RetroAudio>() == null)
                gameObject.AddComponent<RetroAudio>();
            if (FindAnyObjectByType<BoardManager>() == null)
                gameObject.AddComponent<BoardManager>();
            if (FindAnyObjectByType<BossRoomManager>() == null)
                gameObject.AddComponent<BossRoomManager>();
            if (FindAnyObjectByType<MineManager>() == null)
                gameObject.AddComponent<MineManager>();
            if (FindAnyObjectByType<GameManager>() == null)
                gameObject.AddComponent<GameManager>();
            if (FindAnyObjectByType<HUDController>() == null)
                gameObject.AddComponent<HUDController>();
        }
    }
}
