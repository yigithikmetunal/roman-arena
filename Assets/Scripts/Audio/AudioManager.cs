using UnityEngine;

namespace RomanArena
{
    /// <summary>
    /// Procedural PCM sound effect synthesizer and playback manager.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        public bool IsMuted { get; private set; }

        private AudioSource sfxSource;
        private AudioClip bowDrawClip;
        private AudioClip chargeReadyClip;
        private AudioClip bowReleaseClip;
        private AudioClip enemyHitClip;
        private AudioClip critHitClip;
        private AudioClip shieldClangClip;
        private AudioClip wallHitClip;
        private AudioClip enemyDeathClip;
        private AudioClip playerHurtClip;
        private AudioClip dashClip;
        private AudioClip pickupClip;
        private AudioClip bruteChargeClip;
        private AudioClip waveHornClip;
        private AudioClip waveClearClip;
        private AudioClip gameOverClip;
        private AudioClip uiClickClip;

        private const int SampleRate = 22050;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;
            sfxSource.volume = 0.65f;

            SynthesizeAllClips();
        }

        public void ToggleMute()
        {
            IsMuted = !IsMuted;
            if (sfxSource != null)
            {
                sfxSource.mute = IsMuted;
            }
        }

        private void PlayClip(AudioClip clip, float volume = 0.7f, float pitchMin = 0.96f, float pitchMax = 1.04f)
        {
            if (IsMuted || clip == null || sfxSource == null) return;
            sfxSource.pitch = Random.Range(pitchMin, pitchMax);
            sfxSource.PlayOneShot(clip, volume);
        }

        public void PlayBowDraw() => PlayClip(bowDrawClip, 0.35f, 0.95f, 1.05f);
        public void PlayFullChargeReady() => PlayClip(chargeReadyClip, 0.45f, 1.0f, 1.02f);
        public void PlayBowRelease(float chargePct) => PlayClip(bowReleaseClip, Mathf.Lerp(0.45f, 0.85f, chargePct), Mathf.Lerp(0.9f, 1.25f, chargePct), Mathf.Lerp(0.95f, 1.3f, chargePct));
        public void PlayEnemyHit(bool crit) => PlayClip(crit ? critHitClip : enemyHitClip, crit ? 0.8f : 0.6f, 0.92f, 1.08f);
        public void PlayShieldClang() => PlayClip(shieldClangClip, 0.75f, 0.92f, 1.12f);
        public void PlayWallHit() => PlayClip(wallHitClip, 0.4f, 0.88f, 1.1f);
        public void PlayEnemyDeath() => PlayClip(enemyDeathClip, 0.65f, 0.88f, 1.08f);
        public void PlayPlayerHurt() => PlayClip(playerHurtClip, 0.85f, 0.92f, 1.02f);
        public void PlayDash() => PlayClip(dashClip, 0.45f, 0.95f, 1.12f);
        public void PlayPickup() => PlayClip(pickupClip, 0.7f, 1.0f, 1.04f);
        public void PlayBruteCharge() => PlayClip(bruteChargeClip, 0.75f, 0.9f, 1.0f);
        public void PlayWaveHorn() => PlayClip(waveHornClip, 0.75f, 0.99f, 1.01f);
        public void PlayWaveClear() => PlayClip(waveClearClip, 0.75f, 1.0f, 1.0f);
        public void PlayGameOver() => PlayClip(gameOverClip, 0.8f, 1.0f, 1.0f);
        public void PlayUIClick() => PlayClip(uiClickClip, 0.5f, 1.0f, 1.04f);

        private void SynthesizeAllClips()
        {
            bowDrawClip = BuildTone("BowDraw", 0.10f, (t, n) => Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(140f, 220f, n) * t) * 0.25f * (1f - n));
            chargeReadyClip = BuildTone("ChargeReady", 0.14f, (t, n) => Mathf.Sin(2f * Mathf.PI * 880f * t) * Mathf.Exp(-n * 6f) * 0.55f);
            bowReleaseClip = BuildTone("BowRelease", 0.16f, (t, n) =>
            {
                float twang = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(320f, 110f, n) * t) * Mathf.Exp(-n * 7f);
                float whoosh = (Random.value * 2f - 1f) * Mathf.Exp(-n * 9f) * 0.45f;
                return (twang * 0.6f + whoosh) * 0.8f;
            });
            enemyHitClip = BuildTone("EnemyHit", 0.11f, (t, n) =>
            {
                float thud = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(190f, 70f, n) * t) * Mathf.Exp(-n * 10f);
                float snap = (Random.value * 2f - 1f) * Mathf.Exp(-n * 18f) * 0.35f;
                return (thud * 0.75f + snap) * 0.85f;
            });
            critHitClip = BuildTone("CritHit", 0.18f, (t, n) =>
            {
                float punch = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(280f, 80f, n) * t) * Mathf.Exp(-n * 7f);
                float ring = Mathf.Sin(2f * Mathf.PI * 760f * t) * Mathf.Exp(-n * 10f) * 0.35f;
                return (punch * 0.7f + ring) * 0.9f;
            });
            shieldClangClip = BuildTone("ShieldClang", 0.26f, (t, n) =>
            {
                float m1 = Mathf.Sin(2f * Mathf.PI * 640f * t);
                float m2 = Mathf.Sin(2f * Mathf.PI * 1020f * t) * 0.6f;
                float m3 = Mathf.Sin(2f * Mathf.PI * 1580f * t) * 0.35f;
                return (m1 + m2 + m3) * 0.35f * Mathf.Exp(-n * 7.5f);
            });
            wallHitClip = BuildTone("WallHit", 0.08f, (t, n) => ((Random.value * 2f - 1f) * 0.5f + Mathf.Sin(2f * Mathf.PI * 150f * t) * 0.5f) * Mathf.Exp(-n * 16f));
            enemyDeathClip = BuildTone("EnemyDeath", 0.24f, (t, n) =>
            {
                float freq = Mathf.Lerp(210f, 65f, n);
                return (Mathf.Sin(2f * Mathf.PI * freq * t) * 0.65f + (Random.value * 2f - 1f) * 0.2f) * Mathf.Exp(-n * 5.5f);
            });
            playerHurtClip = BuildTone("PlayerHurt", 0.22f, (t, n) =>
            {
                float freq = Mathf.Lerp(150f, 58f, n);
                return Mathf.Sign(Mathf.Sin(2f * Mathf.PI * freq * t)) * 0.42f * Mathf.Exp(-n * 6f);
            });
            dashClip = BuildTone("Dash", 0.16f, (t, n) => (Random.value * 2f - 1f) * Mathf.Sin(n * Mathf.PI) * 0.5f);
            pickupClip = BuildTone("Pickup", 0.28f, (t, n) =>
            {
                float f = n < 0.5f ? 523.25f : 783.99f;
                return Mathf.Sin(2f * Mathf.PI * f * t) * Mathf.Exp(-n * 4f) * 0.55f;
            });
            bruteChargeClip = BuildTone("BruteCharge", 0.30f, (t, n) =>
            {
                float f = Mathf.Lerp(110f, 165f, n);
                return (Mathf.Sin(2f * Mathf.PI * f * t) + 0.4f * Mathf.Sin(4f * Mathf.PI * f * t)) * 0.45f * Mathf.Sin(n * Mathf.PI);
            });
            waveHornClip = BuildTone("WaveHorn", 0.65f, (t, n) =>
            {
                float f = n < 0.35f ? 196f : 261.63f; // G3 -> C4 Roman cornu horn
                float brass = Mathf.Sin(2f * Mathf.PI * f * t) * 0.6f
                            + Mathf.Sin(4f * Mathf.PI * f * t) * 0.3f
                            + Mathf.Sin(6f * Mathf.PI * f * t) * 0.15f;
                float env = Mathf.Min(1f, n * 10f) * Mathf.Clamp01((1f - n) * 3.5f);
                return brass * env * 0.55f;
            });
            waveClearClip = BuildTone("WaveClear", 0.52f, (t, n) =>
            {
                float f = n < 0.33f ? 392f : (n < 0.66f ? 493.88f : 587.33f);
                return Mathf.Sin(2f * Mathf.PI * f * t) * Mathf.Clamp01((1f - n) * 2.5f) * 0.5f;
            });
            gameOverClip = BuildTone("GameOver", 0.85f, (t, n) =>
            {
                float f = n < 0.4f ? 196f : (n < 0.75f ? 174.6f : 130.8f);
                float wave = Mathf.Sin(2f * Mathf.PI * f * t) * 0.65f + Mathf.Sin(4f * Mathf.PI * f * t) * 0.25f;
                return wave * Mathf.Clamp01((1f - n) * 2f) * 0.55f;
            });
            uiClickClip = BuildTone("UIClick", 0.06f, (t, n) => Mathf.Sin(2f * Mathf.PI * 680f * t) * Mathf.Exp(-n * 18f) * 0.45f);
        }

        private AudioClip BuildTone(string clipName, float duration, System.Func<float, float, float> generator)
        {
            int sampleCount = Mathf.Max(1, Mathf.RoundToInt(SampleRate * duration));
            float[] data = new float[sampleCount];
            for (int i = 0; i < sampleCount; i++)
            {
                float n = (float)i / sampleCount;
                float t = (float)i / SampleRate;
                data[i] = Mathf.Clamp(generator(t, n), -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(clipName, sampleCount, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
