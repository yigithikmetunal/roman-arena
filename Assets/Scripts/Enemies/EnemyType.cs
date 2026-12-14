using UnityEngine;

namespace RomanArena
{
    /// <summary>
    /// Three distinct Roman gladiator enemy archetypes.
    /// </summary>
    public enum EnemyType
    {
        /// <summary>Fast, agile skirmisher that rushes the archer in packs.</summary>
        Velites,

        /// <summary>Shielded gladiator with a frontal Scutum that deflects quick shots.</summary>
        Murmillo,

        /// <summary>Heavy arena champion with high HP and a telegraphed charge lunge.</summary>
        Brute
    }

    public struct EnemyStats
    {
        public string DisplayName;
        public int MaxHealth;
        public float MoveSpeed;
        public int ContactDamage;
        public int ScoreValue;
        public float ColliderRadius;
        public float VisualScale;
        public float HealthDropChance;
        public bool HasFrontalShield;
        public bool CanChargeLunge;

        public static EnemyStats GetFor(EnemyType type, int waveNumber)
        {
            float hpScale = 1f + Mathf.Max(0, waveNumber - 2) * 0.08f;
            float speedScale = 1f + Mathf.Min(0.32f, Mathf.Max(0, waveNumber - 1) * 0.025f);

            switch (type)
            {
                case EnemyType.Murmillo:
                    return new EnemyStats
                    {
                        DisplayName = "Murmillo",
                        MaxHealth = Mathf.RoundToInt(90 * hpScale),
                        MoveSpeed = 2.85f * speedScale,
                        ContactDamage = 16,
                        ScoreValue = 180,
                        ColliderRadius = 0.50f,
                        VisualScale = 1.24f,
                        HealthDropChance = 0.20f,
                        HasFrontalShield = true,
                        CanChargeLunge = false
                    };

                case EnemyType.Brute:
                    return new EnemyStats
                    {
                        DisplayName = "Secutor",
                        MaxHealth = Mathf.RoundToInt(155 * hpScale),
                        MoveSpeed = 2.35f * speedScale,
                        ContactDamage = 24,
                        ScoreValue = 300,
                        ColliderRadius = 0.60f,
                        VisualScale = 1.48f,
                        HealthDropChance = 0.45f,
                        HasFrontalShield = false,
                        CanChargeLunge = true
                    };

                default: // Velites
                    return new EnemyStats
                    {
                        DisplayName = "Velites",
                        MaxHealth = Mathf.RoundToInt(36 * hpScale),
                        MoveSpeed = 4.35f * speedScale,
                        ContactDamage = 11,
                        ScoreValue = 100,
                        ColliderRadius = 0.40f,
                        VisualScale = 1.05f,
                        HealthDropChance = 0.12f,
                        HasFrontalShield = false,
                        CanChargeLunge = false
                    };
            }
        }
    }
}
