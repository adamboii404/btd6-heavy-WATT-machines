using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Abilities;

namespace DeathbringerMod.Upgrades;

// All five upgrades live on the single TOP path of the Deathbringer.

public class ExplosionsGalore : ModUpgrade<Deathbringer>
{
    public override int Path => TOP;
    public override int Tier => 1;
    public override int Cost => 1200;
    public override string DisplayName => "Explosions Galore";
    public override string Description => "Ever wanted some boom? Well now you got it on this bad boy!";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        // Rocket launcher: 50 damage splash, 2 second cooldown.
        towerModel.AddBehavior(Rockets.Build());
    }
}

public class OverclockedSystems : ModUpgrade<Deathbringer>
{
    public override int Path => TOP;
    public override int Tier => 2;
    public override int Cost => 2350;
    public override string DisplayName => "Overclocked Systems";
    public override string Description => "Now this bad boy's going haywire. Time to go fast!";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        // Machine gun: 12 damage and faster fire rate.
        var gun = towerModel.GetAttackModel().weapons[0];
        gun.projectile.GetDamageModel().damage = 12f;
        gun.Rate *= 0.7f;
    }
}

public class SlamJump : ModUpgrade<Deathbringer>
{
    public override int Path => TOP;
    public override int Tier => 3;
    public override int Cost => 4500;
    public override string DisplayName => "Slam Jump";

    public override string Description =>
        "New ability: Slam Jump. Now the death machine can jump through the air and squash a " +
        "bloon to nothingness. What could possibly go wrong?";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var slam = SlamAbility.Build(damage: 300f, cooldown: 20f);
        if (slam != null) towerModel.AddBehavior(slam);
    }
}

public class FlamingSpeed : ModUpgrade<Deathbringer>
{
    public override int Path => TOP;
    public override int Tier => 4;
    public override int Cost => 7900;
    public override string DisplayName => "Flaming Speed";
    public override string Description => "Now watch those bloons burn from up close. Amazing.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        // Faster, more pierce, plus the flamethrower.
        // The speed bonus itself is applied at runtime by HeatSystem (tier 4+ = +25%).
        var gun = towerModel.GetAttackModel().weapons[0];
        gun.projectile.pierce += 2f;
        towerModel.AddBehavior(Flamethrower.Build());
    }
}

public class TheDoomMachine : ModUpgrade<Deathbringer>
{
    public override int Path => TOP;
    public override int Tier => 5;
    public override int Cost => 47000;
    public override string DisplayName => "The Doom Machine";
    public override string Description => "I have no words for this war menace.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        // Doom gun, plus a buff to every other weapon.
        foreach (var attack in towerModel.GetAttackModels())
        {
            foreach (var weapon in attack.weapons)
            {
                weapon.projectile.GetDamageModel().damage *= 1.5f;
                weapon.Rate *= 0.8f;
            }
        }

        towerModel.AddBehavior(DoomGun.Build());

        // Slam ability: 1200 damage, 10 second cooldown.
        foreach (var ability in towerModel.GetAbilities())
        {
            if (ability.name.Contains("SlamJump"))
            {
                ability.Cooldown = 10f;
                ability.GetDescendant<Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors.DamageModel>()
                    .damage = 1200f;
            }
        }
    }
}

public static class SlamAbility
{
    /// <summary>
    /// Slam Jump: aim at a spot on the map, land there and deal AOE damage.
    /// Built by finding a vanilla ability that already targets a map point (so the aiming UI and
    /// the activation plumbing exist) and swapping in our damage and cooldown.
    /// UNVERIFIED in-game: the real jump arc and landing shockwave visuals are still to do.
    /// </summary>
    public static AbilityModel Build(float damage, float cooldown)
    {
        var game = Il2CppAssets.Scripts.Unity.Game.instance.model;

        AbilityModel template = null;
        foreach (var tower in game.towers)
        {
            var ability = tower.GetAbility();
            if (ability == null) continue;
            if (ability.GetDescendants<Il2CppAssets.Scripts.Models.Towers.Behaviors.Attack.Behaviors.TargetSelectedPointModel>()
                    .Count > 0)
            {
                template = ability;
                break;
            }
        }

        if (template == null)
        {
            MelonLoader.MelonLogger.Warning("Slam Jump: no vanilla map-targeted ability found to copy.");
            return null;
        }

        var slam = template.Duplicate();
        slam.name = "AbilityModel_SlamJump";
        slam.displayName = "Slam Jump";
        slam.Cooldown = cooldown;
        foreach (var dmg in slam.GetDescendants<Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors.DamageModel>().ToList())
            dmg.damage = damage;
        return slam;
    }
}
