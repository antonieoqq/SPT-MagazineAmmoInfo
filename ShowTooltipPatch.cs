using System;
using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using TMPro;

namespace MagazineAmmoInfo
{
    /// <summary>
    /// Hovering an item view shows ItemUiContext.Tooltip (SimpleTooltip) with the item
    /// name. Other mods (for example QuickSell) add their own lines to that tooltip by
    /// patching SimpleTooltip.Show, so we deliberately let the original ShowTooltip run
    /// and append the ammo table to the text that all of them produced.
    ///
    /// GridItemView.OnPointerExit calls HideTooltip(), so nothing has to be cleaned up
    /// on our side.
    /// </summary>
    [HarmonyPatch]
    internal static class ShowTooltipPatch
    {
        private static readonly AccessTools.FieldRef<ItemView, ItemUiContext> ContextRef =
            AccessTools.FieldRefAccess<ItemView, ItemUiContext>("ItemUiContext");

        private static readonly FieldInfo LabelField =
            typeof(SimpleTooltip).GetField("_label", BindingFlags.Instance | BindingFlags.NonPublic);

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GridItemView), nameof(GridItemView.ShowTooltip))]
        private static void ShowTooltipPostfix(GridItemView __instance)
        {
            try
            {
                if (!Plugin.Enabled.Value)
                {
                    return;
                }

                Magazine magazine = __instance.Item as Magazine;
                if (magazine == null)
                {
                    return;
                }

                // Unexamined magazines keep the vanilla "Unknown item" tooltip.
                if (!__instance.Examined)
                {
                    if (Plugin.DebugLog.Value)
                    {
                        Plugin.Log.LogInfo("Magazine tooltip skipped: item is not examined.");
                    }

                    return;
                }

                // If the game is showing an error (incompatible ammo, unpacking in
                // raid, ...), leave that message alone.
                string error = __instance.GetErrorText();
                if (!string.IsNullOrEmpty(error))
                {
                    if (Plugin.DebugLog.Value)
                    {
                        Plugin.Log.LogInfo("Magazine tooltip skipped, game error text: " + error);
                    }

                    return;
                }

                ItemUiContext context = ContextRef(__instance);
                SimpleTooltip tooltip = context != null ? context.Tooltip : null;
                if (tooltip == null)
                {
                    return;
                }

                TextMeshProUGUI label = LabelField != null
                    ? LabelField.GetValue(tooltip) as TextMeshProUGUI
                    : null;
                if (label == null)
                {
                    label = tooltip.GetComponentInChildren<TextMeshProUGUI>();
                }

                string current = label != null ? label.text : null;
                if (string.IsNullOrEmpty(current))
                {
                    return;
                }

                int total;
                var groups = AmmoLoadout.Read(magazine, out total);
                if (groups.Count == 0 && !Plugin.ShowEmptyMagazine.Value)
                {
                    return;
                }

                string block = AmmoLoadout.BuildBlock(groups, total);
                if (current.Contains(block))
                {
                    return;
                }

                tooltip.SetText(current + "\n" + block);

                if (Plugin.DebugLog.Value)
                {
                    Plugin.Log.LogInfo($"Magazine tooltip: {groups.Count} ammo type(s), {total} round(s).");
                }
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError("Magazine Ammo Info (ShowTooltip): " + ex);
            }
        }
    }
}
