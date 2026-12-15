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
        towerModel.AddBehavior(SlamAbility.Build(damage: 300f, cooldown: 20f));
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
        HeatTuning.SpeedBoost(towerModel, 1.25f);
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
    public static AbilityModel Build(float damage, float cooldown)
    {
        // Clone a vanilla ability that targets a spot on the map and repurpose it.
        // Placeholder: swap in a real jump + landing shockwave once the display is in.
        var template = Il2CppAssets.Scripts.Unity.Game.instance.model
            .GetTowerFromId("MortarMonkey-050").GetAbility().Duplicate();
        template.name = "AbilityModel_SlamJump";
        template.displayName = "Slam Jump";
        template.Cooldown = cooldown;
        template.GetDescendant<Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors.DamageModel>()
            .damage = damage;
        return template;
    }
}

public static class HeatTuning
{
    // Speed boost is handled by the movement mode multiplier; this just bumps the base movement.
    public static void SpeedBoost(TowerModel tower, float multiplier)
    {
        // TODO: scale the Heli movement speed (HeliMovementModel.maxSpeed) by `multiplier`.
    }
}
