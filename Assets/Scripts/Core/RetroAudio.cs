using UnityEngine;

namespace PixelRandomDefense
{
    public class RetroAudio : MonoBehaviour
    {
        public static RetroAudio Instance { get; private set; }
        private const string MutePrefKey = "PixelRandomDefense.Muted";
        private bool _muted;
        public bool Muted
        {
            get => _muted;
            set
            {
                if (_muted == value) return;
                _muted = value;
                PlayerPrefs.SetInt(MutePrefKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        private AudioSource _source;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            _muted = PlayerPrefs.GetInt(MutePrefKey, 0) == 1;
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.volume = 0.25f;
        }

        public void PlayTone(float freqStart, float freqEnd, float duration, float vol = 0.25f)
        {
            if (Muted || _source == null) return;
            int sampleRate = 22050;
            int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
            float[] data = new float[samples];
            float phase = 0f;
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float freq = Mathf.Lerp(freqStart, freqEnd, t);
                phase += freq / sampleRate;
                float wave = (phase % 1f) < 0.5f ? 1f : -1f;
                float env = 1f - t;
                data[i] = wave * env * vol;
            }
            var clip = AudioClip.Create("sfx", samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            _source.PlayOneShot(clip);
        }

        public void PlaySummon(UnitTier tier)
        {
            switch (tier)
            {
                case UnitTier.Legend: PlayTone(523f, 1046f, 0.22f, 0.3f); break;
                case UnitTier.Epic: PlayTone(440f, 784f, 0.14f, 0.24f); break;
                case UnitTier.Rare: PlayTone(349f, 523f, 0.10f, 0.2f); break;
                default: PlayTone(260f, 360f, 0.07f, 0.15f); break;
            }
        }

        public void PlayMerge() => PlayTone(440f, 880f, 0.18f, 0.26f);
        public void PlayMythic() => PlayTone(392f, 1174f, 0.42f, 0.35f);
        public void PlayHit() => PlayTone(180f, 95f, 0.045f, 0.1f);
        public void PlayKill() => PlayTone(300f, 540f, 0.06f, 0.14f);
        public void PlayWave() => PlayTone(330f, 660f, 0.2f, 0.22f);
        public void PlaySell() => PlayTone(520f, 760f, 0.08f, 0.18f);
    }
}
