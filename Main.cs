using BTD_Mod_Helper;
using DeathbringerMod;
using MelonLoader;

[assembly: MelonInfo(typeof(DeathbringerMain), DeathbringerMod.ModHelperData.Name, DeathbringerMod.ModHelperData.Version, DeathbringerMod.ModHelperData.RepoOwner)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]

namespace DeathbringerMod;

public class DeathbringerMain : BloonsTD6Mod
{
    public override void OnApplicationStart()
    {
        ModHelper.Msg<DeathbringerMain>("Deathbringer loaded.");
    }

    // Runs every frame. Drives the heat / stall simulation for every placed Deathbringer.
    public override void OnUpdate()
    {
        HeatSystem.Tick(UnityEngine.Time.deltaTime);
    }
}
