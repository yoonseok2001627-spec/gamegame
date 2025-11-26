using UnityEngine;

namespace Antigravity.Audio
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance;

        [Header("Audio Sources")]
        public AudioSource bgmSource;
        public AudioSource sfxSource;

        [Header("Clips")]
        public AudioClip bgmClip;
        public AudioClip feverClip;
        public AudioClip jumpSfx;
        public AudioClip crashSfx;
        public AudioClip spillSfx;

        private void Awake()
        {
            Instance = this;
        }

        public void PlayBGM(bool fever)
        {
            if (fever)
            {
                bgmSource.clip = feverClip;
                bgmSource.pitch = 1.2f;
            }
            else
            {
                bgmSource.clip = bgmClip;
                bgmSource.pitch = 1.0f;
            }
            if (!bgmSource.isPlaying) bgmSource.Play();
        }

        public void PlaySFX(string sfxName)
        {
            // In a real implementation, use a Dictionary or Enum
            // For prototype, we just log if clips are missing
            switch (sfxName)
            {
                case "Jump":
                    if(jumpSfx) sfxSource.PlayOneShot(jumpSfx);
                    break;
                case "Crash":
                    if(crashSfx) sfxSource.PlayOneShot(crashSfx);
                    break;
                case "Spill":
                    if(spillSfx) sfxSource.PlayOneShot(spillSfx);
                    break;
            }
        }
    }
}
