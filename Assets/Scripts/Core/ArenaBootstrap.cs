using UnityEngine;
using UnityEngine.EventSystems;

namespace RomanArena
{
    /// <summary>
    /// Initializes arena, player, camera, and UI systems on scene load.
    /// </summary>
    public static class ArenaBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InitializeGame()
        {
            if (Object.FindAnyObjectByType<GameManager>() != null)
                return;

            // 1. Core Systems Container
            var systems = new GameObject("RomanArenaSystems");
            var gameManager = systems.AddComponent<GameManager>();
            systems.AddComponent<AudioManager>();
            var arenaBuilder = systems.AddComponent<ArenaBuilder>();
            var waveManager = systems.AddComponent<WaveManager>();
            var uiManager = systems.AddComponent<UIManager>();

            // 2. Ensure UI EventSystem exists for button clicks
            EnsureEventSystem();

            // 3. Build the Roman Colosseum arena floor, walls, gates, pillars, and torches
            arenaBuilder.BuildArena();

            // 4. Find or create the Player and upgrade with PlayerController + BowController
            PlayerController player = SetupPlayer();

            // 5. Upgrade Main Camera with smooth follow & screen shake
            CameraController camController = SetupCamera(player.transform);

            // 6. Wire everything together & launch UI in Main Menu
            gameManager.RegisterReferences(player, waveManager, camController);
            player.ResetPlayer();
            uiManager.Initialize();
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() != null)
                return;

            var esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
            esObj.AddComponent<StandaloneInputModule>();
        }

        private static PlayerController SetupPlayer()
        {
            BowController existingBow = Object.FindAnyObjectByType<BowController>();
            GameObject playerObj;

            if (existingBow != null)
            {
                playerObj = existingBow.gameObject;
            }
            else
            {
                playerObj = new GameObject("Player");
                playerObj.AddComponent<SpriteRenderer>();
                existingBow = playerObj.AddComponent<BowController>();
            }

            PlayerController player = playerObj.GetComponent<PlayerController>();
            if (player == null)
            {
                player = playerObj.AddComponent<PlayerController>();
            }

            player.ApplyVisuals(ProceduralSprites.PlayerSprite);

            // Ensure balanced bow speed and charge defaults
            if (existingBow.maxChargeTime > 1.5f) existingBow.maxChargeTime = 1.15f;
            if (existingBow.minSpeed < 10f) existingBow.minSpeed = 13f;
            if (existingBow.maxSpeed < 26f) existingBow.maxSpeed = 28f;
            existingBow.EnsureBowRig();

            return player;
        }

        private static CameraController SetupCamera(Transform playerTransform)
        {
            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                var camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                mainCam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
            }

            CameraController controller = mainCam.GetComponent<CameraController>();
            if (controller == null)
            {
                controller = mainCam.gameObject.AddComponent<CameraController>();
            }

            controller.target = playerTransform;
            return controller;
        }
    }
}
