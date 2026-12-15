using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.TowerSets;

namespace DeathbringerMod;

/// <summary>
/// The Deathbringer: a big walking machine tower.
/// Based on the Heli Pilot so it already has free-roaming movement; we dress it up as a walker.
/// Only the TOP path is used (5 tiers, one upgrade each).
/// </summary>
public class Deathbringer : ModTower
{
    public override TowerSet TowerSet => TowerSet.Military;
    public override string BaseTower => TowerType.HeliPilot;
    public override int Cost => 4600;

    public override int TopPathUpgrades => 5;
    public override int MiddlePathUpgrades => 0;
    public override int BottomPathUpgrades => 0;

    public override string DisplayName => "Deathbringer";

    public override string Description =>
        "A giant spider-like war machine. Walks the map, shreds bloons with a machine gun, and " +
        "stomps them flat. Run it too fast and it overheats, so watch the temperature meter.";

    public override void ModifyBaseTowerModel(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();
        var gun = attack.weapons[0];

        // Machine gun: 8 damage, one shot every 0.7 (seconds; see README note).
        gun.Rate = 0.7f;
        gun.projectile.GetDamageModel().damage = 8f;

        // Stomp: 30 damage + stun shockwave when it walks over bloons. Added as a second weapon.
        Stomp.Add(towerModel);
    }
}
