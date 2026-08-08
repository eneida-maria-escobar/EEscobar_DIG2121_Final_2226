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
        }

        private void Start()
        {
            if (ambienceSource != null && ambienceSource.clip != null && !ambienceSource.isPlaying)
            {
                ambienceSource.Play();
            }
        }

        private void ApplySettings()
        {
            ambienceSource = GetComponent<AudioSource>();
            ambienceSource.clip = birdsong;
            ambienceSource.loop = true;
            ambienceSource.playOnAwake = true;
            ambienceSource.spatialBlend = 0f;
            ambienceSource.volume = volume;
            ambienceSource.ignoreListenerPause = true;
        }
    }
}
