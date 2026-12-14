using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RomanArena
{
    /// <summary>
    /// Escalating Colosseum wave director spawning Velites, Murmillo, and Brute gladiators
    /// from the four arena gates with spawn telegraphs and inter-wave recovery.
    /// </summary>
    public class WaveManager : MonoBehaviour
    {
        private readonly List<EnemyController> activeEnemies = new List<EnemyController>();
        private Coroutine waveRoutine;
        private int currentWave;
        private int remainingToSpawn;

        public void StartWaves()
        {
            StopWaves();
            currentWave = 0;
            waveRoutine = StartCoroutine(WaveLoop());
        }

        public void StopWaves()
        {
            if (waveRoutine != null)
            {
                StopCoroutine(waveRoutine);
                waveRoutine = null;
            }

            activeEnemies.Clear();
            remainingToSpawn = 0;
        }

        private IEnumerator WaveLoop()
        {
            while (GameManager.Instance != null && GameManager.Instance.State == GameState.Playing)
            {
                currentWave++;
                Queue<EnemyType> spawnQueue = BuildWaveQueue(currentWave);
                remainingToSpawn = spawnQueue.Count;

                GameManager.Instance.NotifyWaveStatus(currentWave, remainingToSpawn);
                GameManager.Instance.ShowAnnouncement($"DALGA {currentWave} BAŞLIYOR!", new Color(1f, 0.82f, 0.3f));
                AudioManager.Instance?.PlayWaveHorn();

                yield return new WaitForSeconds(1.2f);

                float spawnInterval = Mathf.Max(0.48f, 1.35f - (currentWave - 1) * 0.09f);
                Vector3[] gates = ArenaBuilder.GetGateSpawnPositions();

                while (spawnQueue.Count > 0)
                {
                    if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
                        yield break;

                    EnemyType nextType = spawnQueue.Dequeue();
                    Vector3 spawnPos = PickSafeGatePosition(gates);

                    // Brief visual telegraph before enemy enters the arena
                    CombatEffects.SpawnRingTelegraph(spawnPos, new Color(0.95f, 0.28f, 0.18f, 0.9f), 0.55f, 1.6f);
                    yield return new WaitForSeconds(0.45f);

                    if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
                        yield break;

                    EnemyController enemy = EnemyController.Spawn(nextType, spawnPos, currentWave);
                    enemy.OnDefeated += HandleEnemyDefeated;
                    activeEnemies.Add(enemy);
                    remainingToSpawn = spawnQueue.Count;

                    UpdateRemainingUI();
                    yield return new WaitForSeconds(spawnInterval);
                }

                // Wait until all enemies in the current wave are defeated
                while (activeEnemies.Count > 0)
                {
                    if (GameManager.Instance == null || GameManager.Instance.State != GameState.Playing)
                        yield break;

                    activeEnemies.RemoveAll(e => e == null);
                    UpdateRemainingUI();
                    yield return new WaitForSeconds(0.15f);
                }

                // Wave cleared celebration + small arena recovery
                AudioManager.Instance?.PlayWaveClear();
                GameManager.Instance.Player?.Heal(15);
                GameManager.Instance.ShowAnnouncement($"DALGA {currentWave} TEMİZLENDİ!  +15 CAN", new Color(0.45f, 1f, 0.55f));

                yield return new WaitForSeconds(2.5f);
            }
        }

        private void HandleEnemyDefeated(EnemyController enemy)
        {
            activeEnemies.Remove(enemy);
            UpdateRemainingUI();
        }

        private void UpdateRemainingUI()
        {
            int totalRemaining = activeEnemies.Count + remainingToSpawn;
            GameManager.Instance?.NotifyWaveStatus(currentWave, totalRemaining);
        }

        private Vector3 PickSafeGatePosition(Vector3[] gates)
        {
            if (gates == null || gates.Length == 0) return new Vector3(10f, 0f, 0f);

            Transform playerTr = GameManager.Instance != null && GameManager.Instance.Player != null
                ? GameManager.Instance.Player.transform
                : null;

            // Prefer gates that aren't right next to the player
            List<Vector3> candidates = new List<Vector3>();
            foreach (var g in gates)
            {
                if (playerTr == null || Vector2.Distance(playerTr.position, g) > 5.5f)
                {
                    candidates.Add(g);
                }
            }

            Vector3 chosen = candidates.Count > 0
                ? candidates[Random.Range(0, candidates.Count)]
                : gates[Random.Range(0, gates.Length)];

            Vector2 jitter = Random.insideUnitCircle * 0.55f;
            return chosen + new Vector3(jitter.x, jitter.y, 0f);
        }

        private Queue<EnemyType> BuildWaveQueue(int wave)
        {
            List<EnemyType> list = new List<EnemyType>();

            if (wave == 1)
            {
                for (int i = 0; i < 6; i++) list.Add(EnemyType.Velites);
            }
            else if (wave == 2)
            {
                for (int i = 0; i < 6; i++) list.Add(EnemyType.Velites);
                for (int i = 0; i < 2; i++) list.Add(EnemyType.Murmillo);
            }
            else if (wave == 3)
            {
                for (int i = 0; i < 6; i++) list.Add(EnemyType.Velites);
                for (int i = 0; i < 3; i++) list.Add(EnemyType.Murmillo);
                list.Add(EnemyType.Brute);
            }
            else
            {
                int velitesCount = 5 + wave;
                int murmilloCount = 2 + wave / 2;
                int bruteCount = Mathf.Max(1, (wave - 1) / 2);

                for (int i = 0; i < velitesCount; i++) list.Add(EnemyType.Velites);
                for (int i = 0; i < murmilloCount; i++) list.Add(EnemyType.Murmillo);
                for (int i = 0; i < bruteCount; i++) list.Add(EnemyType.Brute);
            }

            // Shuffle for exciting mixed encounters
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }

            return new Queue<EnemyType>(list);
        }
    }
}
