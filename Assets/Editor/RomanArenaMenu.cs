#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace RomanArena.Editor
{
    /// <summary>
    /// Unity Editor utilities for quickly testing or inspecting RomanArena.
    /// </summary>
    public static class RomanArenaMenu
    {
        [MenuItem("RomanArena/Skor Kayıtlarını Sıfırla (Reset High Score)")]
        public static void ResetSavedScores()
        {
            PlayerPrefs.DeleteKey("RomanArena_HighScore");
            PlayerPrefs.DeleteKey("RomanArena_BestWave");
            PlayerPrefs.Save();
            Debug.Log("[RomanArena] Yüksek skor ve en iyi dalga kayıtları sıfırlandı.");
        }

        [MenuItem("RomanArena/Oyunu Başlat (Play SampleScene)")]
        public static void PlayGame()
        {
            if (EditorApplication.isPlaying) return;
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
            EditorApplication.isPlaying = true;
        }
    }
}
#endif
