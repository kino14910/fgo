using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Screens.Settings;

namespace Fgo.Scripts.Utils;

internal static class FgoNobleDeckHotkey
{
    public const string ActionName = "fgo_open_noble_deck";
    public const string LocTitle = "fgoOpenNobleDeck";

    private static readonly StringName Action = new(ActionName);

    private static InputEventKey? _fallbackKey;

    public static void Initialize()
    {
        if (_fallbackKey != null) return;

        if (!InputMap.HasAction(Action))
            InputMap.AddAction(Action);

        _fallbackKey = new InputEventKey
        {
            Keycode = Key.N,
            PhysicalKeycode = Key.N
        };
        InputMap.ActionAddEvent(Action, _fallbackKey);
    }

    public static void EnableRebinding()
    {
        AddRemappable(NInputManager.remappableMKbInputs);
        AddRemappable(NInputManager.remappableKbOnlyInputs);
        NInputSettingsEntry.commandToLocTitle.TryAdd(Action, LocTitle);

        var manager = NInputManager.Instance;
        if (manager == null) return;

        var mKb = GetMap(manager, "_mKbInputMap");
        var fKb = GetMap(manager, "_fKbInputMap");
        if (mKb == null && fKb == null) return;

        if (mKb != null && !mKb.ContainsKey(Action)) mKb[Action] = Key.N;
        if (fKb != null && !fKb.ContainsKey(Action)) fKb[Action] = Key.N;

        RemoveFallbackKey();
    }

    public static void RestoreDefaults(NInputManager manager)
    {
        var changed = false;

        var mKb = GetMap(manager, "_mKbInputMap");
        if (mKb != null && !mKb.ContainsKey(Action))
        {
            mKb[Action] = Key.N;
            changed = true;
        }

        var fKb = GetMap(manager, "_fKbInputMap");
        if (fKb != null && !fKb.ContainsKey(Action))
        {
            fKb[Action] = Key.N;
            changed = true;
        }

        if (!changed) return;

        AccessTools.Method(typeof(NInputManager), "SaveMKbInputMapping")?.Invoke(manager, null);
        AccessTools.Method(typeof(NInputManager), "SaveFKbInputMapping")?.Invoke(manager, null);
        manager.EmitSignal(NInputManager.SignalName.InputRebound);
    }

    private static void AddRemappable(IReadOnlyList<StringName> inputs)
    {
        if (inputs is List<StringName> list && !list.Contains(Action))
            list.Add(Action);
    }

    private static Dictionary<StringName, Key>? GetMap(NInputManager manager, string fieldName)
    {
        return Traverse.Create(manager).Field(fieldName).GetValue<Dictionary<StringName, Key>>();
    }

    // _mKbInputMap/_fKbInputMap 接管后必须移除 InputMap 里的固定 N 事件，否则改键后 N 仍会打开牌堆。
    private static void RemoveFallbackKey()
    {
        if (_fallbackKey == null || !InputMap.HasAction(Action)) return;

        foreach (var inputEvent in InputMap.ActionGetEvents(Action))
        {
            var isFallback = ReferenceEquals(inputEvent, _fallbackKey);
            if (!isFallback && inputEvent is InputEventKey keyEvent)
                isFallback = keyEvent.Keycode == Key.N || keyEvent.PhysicalKeycode == Key.N;
            if (!isFallback) continue;

            InputMap.ActionEraseEvent(Action, inputEvent);
            break;
        }

        _fallbackKey = null;
    }
}
