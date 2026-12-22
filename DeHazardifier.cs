using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using HazardPatches;
using SPTushonka.Reflection.Patching;

namespace Tetris.DeHazardifier
{
    [BepInPlugin("com.Tetris.DeHazardifier", "Tetris.DeHazardifier", "2.0.0")]
    [BepInDependency("com.sptushonka.core")]
    public class DeHazardifier : BasePlugin
    {
        private ConfigEntry<bool> _deHazardifierMasterConfig;
        private ConfigEntry<bool> _minefieldsConfig;
        private ConfigEntry<bool> _directionalMinesConfig;
        private ConfigEntry<bool> _barbedWireConfig;
        private ConfigEntry<bool> _sniperBorderZoneConfig;
        private ConfigEntry<bool> _fireDamageConfig;
        private ConfigEntry<bool> _labyrinthTrapsConfig;

        private readonly ModulePatch[] _minefieldPatches =
        {
            new MinefieldTriggerPatch(),
            new MinefieldCoroutinePatch(),
            new MinefieldDamagePatch(),
            new MinefieldViewTriggerPatch()
        };

        private readonly ModulePatch[] _directionalMinesPatches =
        {
            new MineDirectionalTriggerPatch(),
            new MineDirectionalCollidersEnterPatch()
        };

        private readonly ModulePatch[] _barbedWirePatches =
        {
            new BarbedWireDamagePatch(),
            new BarbedWireSpeedPenaltyPatch(),
            new BarbedWireSpeedPenalty2Patch()
        };

        private readonly ModulePatch[] _sniperBorderZonePatches =
        {
            new SniperImitatorAwakePatch(),
            new SniperImitatorDamagePatch(),
            new SniperImitatorShootPatch(),
            new SniperFiringZoneShootPatch(),
            new SniperFiringZoneCoroutinePatch(),
            new SniperFiringZoneTargetPatch(),
            new SniperFiringZonePlayerImmunityPatch()
        };

        private readonly ModulePatch[] _fireDamagePatches =
        {
            new FlameDamageTriggerPatch()
        };

        private readonly ModulePatch[] _labyrinthTrapsPatches =
        {
            new LabyrinthTrapsPatch()
        };

        private (ConfigEntry<bool> config, ModulePatch[] patches)[] _groups;

        public override void Load()
        {
            _deHazardifierMasterConfig = Config.Bind("A - De-Hazardifier Enabler", "A - De-Hazardifier Enabled", true,
                "Enables the De-Hazardifier.");
            _minefieldsConfig = Config.Bind("A - De-Hazardifier Settings", "A - Minefield Disabler", true,
                "Disables minefields.");
            _directionalMinesConfig = Config.Bind("A - De-Hazardifier Settings", "B - Claymore Mines Disabler", true,
                "Disables claymore mines.");
            _barbedWireConfig = Config.Bind("A - De-Hazardifier Settings", "D - Barbed Wire Disabler", true,
                "Disables barbed wire.");
            _sniperBorderZoneConfig = Config.Bind("A - De-Hazardifier Settings", "F - Sniper Border Zones Disabler",
                true, "Disables sniper border zones.");
            _fireDamageConfig = Config.Bind("A - De-Hazardifier Settings", "G - Fire Damage Disabler", true,
                "Disables damage taken from standing in fire.");
            _labyrinthTrapsConfig = Config.Bind("A - De-Hazardifier Settings", "H - Labyrinth Traps Disabler", true,
                "Disables labyrinth traps from being active.");

            _groups = new[]
            {
                (_minefieldsConfig, _minefieldPatches),
                (_directionalMinesConfig, _directionalMinesPatches),
                (_barbedWireConfig, _barbedWirePatches),
                (_sniperBorderZoneConfig, _sniperBorderZonePatches),
                (_fireDamageConfig, _fireDamagePatches),
                (_labyrinthTrapsConfig, _labyrinthTrapsPatches)
            };

            foreach (var (cfg, patches) in _groups)
                cfg.SettingChanged += (sender, args) =>
                    ApplyGroup(_deHazardifierMasterConfig.Value && cfg.Value, patches);

            _deHazardifierMasterConfig.SettingChanged += (sender, args) => ApplyMasterConfig();

            ApplyMasterConfig();
        }

        private void ApplyGroup(bool enable, ModulePatch[] patches)
        {
            foreach (var patch in patches)
                patch.SetEnabled(enable);
        }

        private void ApplyMasterConfig()
        {
            foreach (var (cfg, patches) in _groups)
                ApplyGroup(_deHazardifierMasterConfig.Value && cfg.Value, patches);
        }
    }

    static class PatchExtensions
    {
        public static void SetEnabled(this ModulePatch patch, bool enabled)
        {
            if (enabled)
                patch.Enable();
            else
                patch.Disable();
        }
    }
}