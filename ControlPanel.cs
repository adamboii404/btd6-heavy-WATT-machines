using BTD_Mod_Helper.Api;
using BTD_Mod_Helper.Api.Components;
using BTD_Mod_Helper.Api.Enums;
using BTD_Mod_Helper.Extensions;
using HarmonyLib;
using Il2CppAssets.Scripts.Unity.UI_New.InGame;
using Il2CppAssets.Scripts.Unity.UI_New.InGame.TowerSelectionMenu;
using Il2CppTMPro;
using UnityEngine;

namespace DeathbringerMod;

/// <summary>
/// The Deathbringer control system shown in the tower menu: Slow / Fast / Flank buttons
/// and a temperature meter. UNVERIFIED against a real BTD6 install; layout numbers will need tuning.
/// </summary>
[HarmonyPatch(typeof(TowerSelectionMenu), nameof(TowerSelectionMenu.SelectTower))]
internal static class SelectTowerPatch
{
    [HarmonyPostfix]
    private static void Postfix(TowerSelectionMenu __instance, Il2CppAssets.Scripts.Unity.Towers.TowerToSimulation tower)
    {
        ControlPanel.Rebuild(__instance, tower);
    }
}

[HarmonyPatch(typeof(TowerSelectionMenu), nameof(TowerSelectionMenu.OnUpdate))]
internal static class UpdateMenuPatch
{
    [HarmonyPostfix]
    private static void Postfix(TowerSelectionMenu __instance)
    {
        ControlPanel.Refresh(__instance);
    }
}

public static class ControlPanel
{
    private const string PanelName = "DeathbringerControlPanel";

    private static ModHelperText _temperatureText;
    private static ModHelperPanel _meterFill;
    private static readonly Dictionary<MoveMode, ModHelperButton> Buttons = new();

    public static void Rebuild(TowerSelectionMenu menu, Il2CppAssets.Scripts.Unity.Towers.TowerToSimulation selected)
    {
        // Remove any panel left over from a previous selection.
        var existing = menu.transform.Find(PanelName);
        if (existing != null) Object.Destroy(existing.gameObject);
        Buttons.Clear();

        var tower = selected?.tower;
        if (tower == null || !HeatSystem.IsDeathbringer(tower)) return;

        var state = HeatSystem.GetState(tower);

        var panel = menu.gameObject.AddModHelperPanel(
            new Info(PanelName, 0, -560, 540, 360, new Vector2(0.5f, 1f)),
            VanillaSprites.BlueInsertPanelRound);

        panel.AddText(new Info("Title", 0, 150, 500, 60), "Control System", 48f);

        // Slow / Fast / Flank buttons
        var modes = new[] { MoveMode.Slow, MoveMode.Fast, MoveMode.Flank };
        for (var i = 0; i < modes.Length; i++)
        {
            var mode = modes[i];
            var button = panel.AddButton(
                new Info(mode + "Button", -170 + i * 170, 60, 160, 90),
                VanillaSprites.GreenBtnLong,
                new System.Action(() => state.Mode = mode));
            button.AddText(new Info("Label", 160, 90), mode.ToString().ToUpper(), 38f);
            Buttons[mode] = button;
        }

        // Temperature meter
        panel.AddText(new Info("TempLabel", 0, -30, 500, 50), "TEMPERATURE", 36f);
        var bar = panel.AddPanel(new Info("MeterBack", 0, -90, 480, 40), VanillaSprites.BlackInsertPanelRound);
        _meterFill = bar.AddPanel(new Info("MeterFill", -240, 0, 10, 36, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f)),
            VanillaSprites.RedBtnLong);
        _temperatureText = panel.AddText(new Info("TempValue", 0, -150, 500, 60), "", 44f);
    }

    public static void Refresh(TowerSelectionMenu menu)
    {
        var tower = menu.selectedTower?.tower;
        if (tower == null || !HeatSystem.IsDeathbringer(tower) || _temperatureText == null) return;

        var state = HeatSystem.GetState(tower);

        var t = Mathf.InverseLerp(DeathbringerState.MinTemp, DeathbringerState.StallTemp, state.Temperature);
        if (_meterFill != null)
            _meterFill.RectTransform.sizeDelta = new Vector2(Mathf.Max(10f, 480f * t), 36f);

        _temperatureText.SetText(state.Stalled
            ? $"{state.Temperature:0}°   OVERHEATED"
            : $"{state.Temperature:0}°   ({state.Mode})");

        // Dim the buttons that aren't the selected mode.
        foreach (var pair in Buttons)
            pair.Value.Image.color = pair.Key == state.Mode ? Color.white : new Color(1f, 1f, 1f, 0.5f);
    }
}
