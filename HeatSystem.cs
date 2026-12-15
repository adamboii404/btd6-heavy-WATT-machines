using BTD_Mod_Helper.Api;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors;
using Il2CppAssets.Scripts.Simulation.Towers;
using Il2CppAssets.Scripts.Unity.UI_New.InGame;
using UnityEngine;

namespace DeathbringerMod;

public enum MoveMode
{
    Slow,
    Fast,
    Flank
}

/// <summary>Per-tower state for the temperature meter and speed control. Pure logic, no game calls.</summary>
public class DeathbringerState
{
    public const float MinTemp = 20f;
    public const float StallTemp = 110f;
    public const float RecoverTemp = 50f;
    public const float BeepInterval = 1.0f;

    public MoveMode Mode = MoveMode.Slow;
    public float Temperature = MinTemp;
    public bool Stalled;
    public float BeepTimer;

    // Runtime bookkeeping used by the game adapter.
    public float BaseSpeed = -1f;     // the heli movement speed with no mode multiplier applied
    public MoveMode AppliedMode = (MoveMode) (-1);
    public bool AppliedStalled;

    public float SpeedMultiplier => Mode switch
    {
        MoveMode.Slow => 0.5f,
        MoveMode.Fast => 1.5f,
        MoveMode.Flank => 2.5f,
        _ => 1f
    };

    // Degrees per second. Faster mode = hotter.
    private float HeatRate => Mode switch
    {
        MoveMode.Slow => -2f,
        MoveMode.Fast => 6f,
        MoveMode.Flank => 14f,
        _ => 0f
    };

    private const float StallCoolRate = 8f;

    /// <summary>Advances the state machine. Returns true on frames where a stall beep should play.</summary>
    public bool Tick(float dt)
    {
        var beep = false;

        if (Stalled)
        {
            Temperature -= StallCoolRate * dt;
            BeepTimer -= dt;
            if (BeepTimer <= 0f)
            {
                BeepTimer = BeepInterval;
                beep = true;
            }

            if (Temperature <= RecoverTemp)
            {
                Temperature = RecoverTemp;
                Stalled = false;
            }
        }
        else
        {
            Temperature += HeatRate * dt;
            if (Temperature >= StallTemp)
            {
                Temperature = StallTemp;
                Stalled = true;
                BeepTimer = 0f;
            }
        }

        Temperature = Mathf.Max(MinTemp, Temperature);
        return beep;
    }
}

public static class HeatSystem
{
    private static readonly Dictionary<uint, DeathbringerState> States = new();

    public static bool IsDeathbringer(Tower tower) =>
        tower?.towerModel != null && tower.towerModel.baseId == ModContent.TowerID<Deathbringer>();

    public static DeathbringerState GetState(Tower tower)
    {
        var key = tower.Id.Id;
        if (!States.TryGetValue(key, out var state))
        {
            state = new DeathbringerState();
            States[key] = state;
        }

        return state;
    }

    public static void Clear() => States.Clear();

    public static void Tick(float dt)
    {
        if (InGame.instance == null || InGame.instance.bridge == null) return;

        foreach (var tower in InGame.instance.GetTowers())
        {
            if (!IsDeathbringer(tower)) continue;

            var state = GetState(tower);
            var beep = state.Tick(dt);

            if (state.Mode != state.AppliedMode || state.Stalled != state.AppliedStalled)
                Adapter.Apply(tower, state);

            if (beep)
                Adapter.PlayBeep();
        }
    }

    /// <summary>
    /// Everything that touches the live game. UNVERIFIED against a real BTD6 install:
    /// it follows the common "clone the tower model, edit it, UpdateRootModel" pattern.
    /// </summary>
    private static class Adapter
    {
        private const float StallRateFactor = 1000f; // makes weapons practically never fire while sat down

        public static void Apply(Tower tower, DeathbringerState state)
        {
            var model = tower.towerModel.Duplicate();
            var heli = model.GetBehavior<HeliMovementModel>();

            // The vanilla heli speed, remembered the first time we see this tower.
            if (heli != null && state.BaseSpeed < 0f)
                state.BaseSpeed = heli.maxSpeed;

            var wasStalled = state.AppliedStalled;

            if (heli != null)
            {
                // Flaming Speed (tier 4+) makes the machine 25% faster on top of the mode multiplier.
                var upgradeSpeed = tower.towerModel.tiers[0] >= 4 ? 1.25f : 1f;
                heli.maxSpeed = state.Stalled ? 0.01f : state.BaseSpeed * upgradeSpeed * state.SpeedMultiplier;
            }

            // Stall = sit down: weapons basically stop firing. Recovery undoes it.
            if (state.Stalled && !wasStalled)
            {
                foreach (var attack in model.GetAttackModels())
                foreach (var weapon in attack.weapons)
                    weapon.Rate *= StallRateFactor;
            }
            else if (!state.Stalled && wasStalled)
            {
                foreach (var attack in model.GetAttackModels())
                foreach (var weapon in attack.weapons)
                    weapon.Rate /= StallRateFactor;
            }

            tower.UpdateRootModel(model);

            state.AppliedMode = state.Mode;
            state.AppliedStalled = state.Stalled;

            if (state.Stalled != wasStalled)
                MelonLoader.MelonLogger.Msg($"Deathbringer {(state.Stalled ? "overheated, sitting down" : "cooled down, back up")}");
        }

        private static AudioClip _beep;

        /// <summary>A synthesized beep, so no audio asset is needed.</summary>
        public static void PlayBeep()
        {
            if (_beep == null)
            {
                const int rate = 44100;
                var samples = new float[rate / 5]; // 0.2 s
                for (var i = 0; i < samples.Length; i++)
                {
                    var fade = 1f - i / (float) samples.Length;
                    samples[i] = Mathf.Sin(2f * Mathf.PI * 880f * i / rate) * 0.3f * fade;
                }

                _beep = AudioClip.Create("DeathbringerBeep", samples.Length, 1, rate, false);
                _beep.SetData(samples, 0);
            }

            AudioSource.PlayClipAtPoint(_beep, Vector3.zero);
        }
    }
}
