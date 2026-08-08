using UnityEngine;

namespace Petalpals
{
    [RequireComponent(typeof(AudioSource))]
    [DisallowMultipleComponent]
    public sealed class BirdAmbiencePlayer : MonoBehaviour
    {
        [SerializeField] private AudioClip birdsong;
        [SerializeField, Range(0f, 1f)] private float volume = 0.18f;

        private AudioSource ambienceSource;

        public void Configure(AudioClip clip, float playbackVolume = 0.18f)
        {
            birdsong = clip;
            volume = Mathf.Clamp01(playbackVolume);
            ApplySettings();
        }

        private void Awake()
        {
            ApplySettings();
#if UNITY_WEBGL && !UNITY_EDITOR
            // The serialized scene was also built for Windows, where
            // play-on-awake is wanted. Stop any early browser playback that
            // might have been scheduled before this component took control.
            ambienceSource.Stop();
#endif
        }

        private void Start()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            // Browsers do not allow a new audio context to begin until the
            // player clicks, taps, or presses a key. Update waits for that
            // real gesture so the songbirds begin reliably in Chrome.
#else
            StartOrResumePlayback();
#endif
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        private void Update()
        {
            if (HasUserGestureThisFrame())
            {
                StartOrResumePlayback();
            }
        }

        private static bool HasUserGestureThisFrame()
        {
            if (Input.anyKeyDown
                || Input.GetMouseButtonDown(0)
                || Input.GetMouseButtonDown(1)
                || Input.GetMouseButtonDown(2))
            {
                return true;
            }

            for (int i = 0; i < Input.touchCount; i++)
            {
                if (Input.GetTouch(i).phase == TouchPhase.Began)
                {
                    return true;
                }
            }
            return false;
        }
#endif

        private void StartOrResumePlayback()
        {
            if (ambienceSource == null || ambienceSource.clip == null)
            {
                return;
            }

            // UnPause is harmless while already playing, and lets a returning
            // browser tab resume on the player's next click or key press.
            ambienceSource.UnPause();
            if (!ambienceSource.isPlaying)
            {
                ambienceSource.Play();
            }
        }

        private void ApplySettings()
        {
            ambienceSource = GetComponent<AudioSource>();
            ambienceSource.clip = birdsong;
            ambienceSource.loop = true;
#if UNITY_WEBGL && !UNITY_EDITOR
            ambienceSource.playOnAwake = false;
#else
            ambienceSource.playOnAwake = true;
#endif
            ambienceSource.spatialBlend = 0f;
            ambienceSource.volume = volume;
            ambienceSource.ignoreListenerPause = true;
        }
    }
}
