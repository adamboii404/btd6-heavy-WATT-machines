using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Attack;
using Il2CppAssets.Scripts.Models.Towers.Projectiles;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Attack.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Models.Bloons.Behaviors;
using Il2CppAssets.Scripts.Unity;

namespace DeathbringerMod;

/// <summary>
/// Helpers that build the Deathbringer's extra weapons by cloning vanilla attacks.
/// Every one of these needs a look in-game: ranges, visuals and projectile behaviors are guesses.
/// </summary>
public static class Stomp
{
    public static void Add(TowerModel tower)
    {
        // Clone a vanilla melee-ish AOE attack as the stomp base (Bomb Shooter blast).
        var bomb = Game.instance.model.GetTowerFromId("BombShooter").GetAttackModel().Duplicate();
        bomb.name = "AttackModel_Stomp";
        var weapon = bomb.weapons[0];
        weapon.Rate = 1.5f;
        weapon.projectile.GetDamageModel().damage = 30f;
        weapon.projectile.GetBehavior<CreateProjectileOnContactModel>()?.projectile
            .GetDamageModel().damage = 30f;
        bomb.range = 22f; // very short, it's a stomp

        // Stun shockwave: borrow the stun from Bloon Impact (Bomb Shooter 4-0-0).
        var stun = Game.instance.model.GetTowerFromId("BombShooter-400")?.GetDescendants<SlowModel>().ToList();
        if (stun != null && stun.Count > 0)
            weapon.projectile.AddBehavior(stun[0].Duplicate());

        tower.AddBehavior(bomb);
    }
}

public static class Rockets
{
    public static AttackModel Build()
    {
        // Missile launcher: 50 damage with splash, 2 second cooldown.
        var attack = Game.instance.model.GetTowerFromId("BombShooter").GetAttackModel().Duplicate();
        attack.name = "AttackModel_Rockets";
        var weapon = attack.weapons[0];
        weapon.Rate = 2f;
        weapon.projectile.GetDamageModel().damage = 50f;
        weapon.projectile.GetBehavior<CreateProjectileOnContactModel>()?.projectile
            .GetDamageModel().damage = 50f;
        return attack;
    }
}

public static class Flamethrower
{
    public static AttackModel Build()
    {
        // Close-range burning attack: 2 damage per tick, plus burn.
        var attack = Game.instance.model.GetTowerFromId("DartMonkey").GetAttackModel().Duplicate();
        attack.name = "AttackModel_Flamethrower";
        attack.range = 28f; // close range, unlike the other weapons
        var weapon = attack.weapons[0];
        weapon.Rate = 0.1f;
        weapon.projectile.GetDamageModel().damage = 2f;
        weapon.projectile.pierce = 6f;
        return attack;
    }
}

public static class DoomGun
{
    public static AttackModel Build()
    {
        // 500 damage, 6 second cooldown.
        var attack = Game.instance.model.GetTowerFromId("SniperMonkey").GetAttackModel().Duplicate();
        attack.name = "AttackModel_DoomGun";
        var weapon = attack.weapons[0];
        weapon.Rate = 6f;
        weapon.projectile.GetDamageModel().damage = 500f;
        return attack;
    }
}
