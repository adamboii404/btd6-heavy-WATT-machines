using BTD_Mod_Helper.Api;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts;
using Il2CppAssets.Scripts.Simulation.Towers;
using Il2CppAssets.Scripts.Unity.UI_New.InGame;

namespace DeathbringerMod;

public enum MoveMode
{
    Slow,
    Fast,
    Flank
}

/// <summary>Per-tower state for the temperature meter and speed control.</summary>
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

    // Movement speed multiplier and heating/cooling rate (degrees per second) for each mode.
    // Tweak these in-game; the faster the mode, the hotter it runs.
    public float SpeedMultiplier => Mode switch
    {
        MoveMode.Slow => 0.5f,
        MoveMode.Fast => 1.5f,
        MoveMode.Flank => 2.5f,
        _ => 1f
    };

    private float HeatRate => Mode switch
    {
        MoveMode.Slow => -2f, // cools slowly while walking slow
        MoveMode.Fast => 6f,
        MoveMode.Flank => 14f,
        _ => 0f
    };

    private const float StallCoolRate = 8f; // cooling while sitting down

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

        Temperature = System.Math.Max(MinTemp, Temperature);
        return beep;
    }
}

public static class HeatSystem
{
    private static readonly Dictionary<ObjectId, DeathbringerState> States = new();

    public static DeathbringerState GetState(Tower tower)
    {
        if (!States.TryGetValue(tower.Id, out var state))
        {
            state = new DeathbringerState();
            States[tower.Id] = state;
        }

        return state;
    }

    public static void Remove(Tower tower) => States.Remove(tower.Id);

    public static void Tick(float dt)
    {
        if (InGame.instance == null || InGame.instance.bridge == null) return;

        foreach (var tower in InGame.instance.GetTowers())
        {
            if (tower?.towerModel == null || !tower.towerModel.baseId.Equals(ModContent.TowerID<Deathbringer>()))
                continue;

            var state = GetState(tower);
            var wasStalled = state.Stalled;
            var beep = state.Tick(dt);

            if (state.Stalled != wasStalled)
                Adapter.SetStalled(tower, state.Stalled);
            if (beep)
                Adapter.PlayBeep(tower);
        }
    }

    /// <summary>
    /// Everything that touches the live game lives here so the logic above stays testable.
    /// These are the parts that need to be finished and tuned against a real BTD6 install.
    /// </summary>
    private static class Adapter
    {
        public static void SetStalled(Tower tower, bool stalled)
        {
            // TODO: sit down = stop movement + stop attacking, stand back up on recovery.
            // Likely approach: add/remove a mutator that zeroes the heli movement speed and
            // disables attacks, and swap the display to a "sitting" pose.
            MelonLoader.MelonLogger.Msg($"Deathbringer {(stalled ? "STALLED" : "recovered")}");
        }

        public static void PlayBeep(Tower tower)
        {
            // TODO: play a beep sound (load a .wav from Resources and play via Mod Helper's audio API).
        }
    }
}
