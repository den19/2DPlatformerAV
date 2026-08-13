using Platformer.View;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Platformer.Mechanics
{
    /// <summary>
    /// Blonde short-haired companion waiting at each campaign EndPortal.
    /// Spawned at runtime so Level1..Level7 do not need scene edits.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class LevelEndCompanion : MonoBehaviour
    {
        public const int CellWidth = 128;
        public const int CellHeight = 126;
        public const int SheetColumns = 8;
        public const int SheetRows = 2;
        public const int IdleFrameCount = 8;
        public const int WaveFrameCount = 8;
        public const float PixelsPerUnit = 100f;

        const string CompanionResource = "Characters/LevelEndCompanion";
        const string HeartResource = "Characters/MeetingHeart";
        const float FrameRate = 10f;
        const float GreetDistance = 3.4f;
        const int HeartBurst = 7;

        SpriteRenderer _renderer;
        Sprite[] _idle;
        Sprite[] _wave;
        Sprite _heart;
        PlayerController _player;
        bool _greeting;
        bool _met;
        float _frameT;
        int _frame;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoCreate()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryCreateForScene(SceneManager.GetActiveScene());
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryCreateForScene(scene);
        }

        static void TryCreateForScene(Scene scene)
        {
            if (!LevelProgression.IsCampaignLevel(scene.name))
                return;
            if (FindAnyObjectByType<LevelEndCompanion>() != null)
                return;

            var zone = FindAnyObjectByType<VictoryZone>();
            if (zone == null)
                return;

            var go = new GameObject("LevelEndCompanion");
            go.transform.SetParent(zone.transform, false);
            // Center-pivoted 1.26-tall sprite: sit on the portal ground, just left of the gate.
            go.transform.localPosition = new Vector3(-1.45f, 0.63f, -0.15f);
            go.AddComponent<SpriteRenderer>();
            go.AddComponent<LevelEndCompanion>();
        }

        void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _renderer.sortingOrder = 6;
            SliceSheets();
            if (_idle != null && _idle.Length > 0)
                _renderer.sprite = _idle[0];
        }

        void Start()
        {
            if (GameController.Instance != null)
                _player = GameController.Instance.model.player;
        }

        public void PlayMeeting()
        {
            _greeting = true;
            if (_met)
                return;
            _met = true;
            SpawnHearts();
        }

        void Update()
        {
            if (!_greeting && _player != null)
            {
                float dx = _player.transform.position.x - transform.position.x;
                float dy = _player.transform.position.y - transform.position.y;
                if (dx * dx + dy * dy <= GreetDistance * GreetDistance)
                    _greeting = true;
            }

            var frames = _greeting ? _wave : _idle;
            if (frames == null || frames.Length == 0)
                return;

            _frameT += Time.deltaTime * FrameRate;
            if (_frameT >= 1f)
            {
                _frameT -= 1f;
                _frame = (_frame + 1) % frames.Length;
            }

            if (_frame >= frames.Length)
                _frame = 0;
            _renderer.sprite = frames[_frame];
        }

        void SliceSheets()
        {
            var tex = Resources.Load<Texture2D>(CompanionResource);
            if (tex == null)
            {
                Debug.LogWarning("LevelEndCompanion: missing Resources/" + CompanionResource);
                return;
            }

            _idle = SliceRow(tex, 0, IdleFrameCount);
            _wave = SliceRow(tex, 1, WaveFrameCount);
            _heart = Resources.Load<Sprite>(HeartResource);
        }

        static Sprite[] SliceRow(Texture2D tex, int rowFromTop, int count)
        {
            var sprites = new Sprite[count];
            float y = (SheetRows - 1 - rowFromTop) * CellHeight;
            for (int i = 0; i < count; i++)
            {
                var rect = new Rect(i * CellWidth, y, CellWidth, CellHeight);
                sprites[i] = Sprite.Create(tex, rect, new Vector2(0.5f, 0.5f), PixelsPerUnit);
                sprites[i].name = $"LevelEndCompanion_{rowFromTop}_{i}";
            }

            return sprites;
        }

        void OnDestroy()
        {
            DestroySprites(_idle);
            DestroySprites(_wave);
        }

        static void DestroySprites(Sprite[] sprites)
        {
            if (sprites == null)
                return;
            for (int i = 0; i < sprites.Length; i++)
            {
                if (sprites[i] != null)
                    Destroy(sprites[i]);
            }
        }

        void SpawnHearts()
        {
            if (_heart == null)
                return;

            var origin = transform.position + new Vector3(0f, 0.55f, 0f);
            for (int i = 0; i < HeartBurst; i++)
            {
                var go = new GameObject("MeetingHeart");
                var heart = go.AddComponent<MeetingHeart>();
                heart.Launch(_heart, origin, i, HeartBurst);
            }
        }
    }
}
