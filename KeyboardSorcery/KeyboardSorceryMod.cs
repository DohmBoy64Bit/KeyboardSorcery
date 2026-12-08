using ThunderRoad;
using UnityEngine;

namespace KeyboardSorcery
{
    /// <summary>
    /// Proof-of-concept ThunderScript mod: replaces PlayerControl.input with a
    /// keyboard/mouse implementation that drives the game's own non-VR hand and
    /// head pose path.
    /// </summary>
    public class KeyboardSorceryMod : ThunderScript
    {
        private KSInput input;
        private bool attached;

        public override void ScriptLoaded(ModManager.ModData modData)
        {
            base.ScriptLoaded(modData);
            Bindings.Load(modData != null ? modData.fullPath : null);
            EventManager.OnPlayerPrefabSpawned += OnPlayerPrefabSpawned;
            EventManager.onCreatureSpawn += OnCreatureSpawned;
            KSLog.Info("[KeyboardSorcery] ScriptLoaded; bindings file: " + Bindings.ConfigPath);
        }

        private void OnPlayerPrefabSpawned()
        {
            TryAttach();
        }

        private void OnCreatureSpawned(Creature creature)
        {
            if (Player.local != null && creature == Player.local.creature)
            {
                TryAttach();
            }
        }

        private void TryAttach()
        {
            if (attached || Player.local == null)
            {
                return;
            }

            if (Player.local.creature == null)
            {
                KSLog.Info("[KeyboardSorcery] Player prefab spawned; waiting for local creature");
                return;
            }

            if (input == null)
            {
                input = new KSInput();
            }

            PlayerControl.input = input;
            PlayerControl.loader = PlayerControl.Loader.None;
            PlayerControl.controller = PlayerControl.Controller.Keyboard;
            PlayerControl.vrEnabled = false;
            PlayerControl.userPresence = false;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            attached = true;
            KSLog.Info("[KeyboardSorcery] Input installed: loader=" + PlayerControl.loader
                + " controller=" + PlayerControl.controller
                + " vrEnabled=" + PlayerControl.vrEnabled
                + " userPresence=" + PlayerControl.userPresence);
        }

        public override void ScriptUpdate()
        {
            if (!attached)
            {
                return;
            }

            // LoadXR runs as a coroutine; if it finished after us it can overwrite
            // the field. Re-assert once the game reports input as loaded.
            if (PlayerControl.inputLoaded && PlayerControl.input != input)
            {
                PlayerControl.input = input;
                KSLog.Info("[KeyboardSorcery] Re-installed input after game overwrote it");
            }
        }

        public override void ScriptUnload()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            EventManager.OnPlayerPrefabSpawned -= OnPlayerPrefabSpawned;
            EventManager.onCreatureSpawn -= OnCreatureSpawned;
        }
    }
}
