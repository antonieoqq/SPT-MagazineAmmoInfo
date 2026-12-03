using System;
using System.Collections.Generic;
using System.Text;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

namespace MagazineAmmoInfo
{
    internal sealed class AmmoGroup
    {
        internal string TemplateId;
        internal string Name;
        internal int Count;
        internal int Damage;
        internal int Penetration;
    }

    internal static class AmmoLoadout
    {
        /// <summary>
        /// Reads the magazine contents in firing order.
        /// StackSlot stores rounds bottom-to-top: Add() appends, PopTo() removes the
        /// last item, and loading merges new rounds into the last stack. Therefore the
        /// last stack is the one on top of the magazine, i.e. the next round fired.
        /// </summary>
        internal static List<AmmoGroup> Read(Magazine magazine, out int total)
        {
            total = 0;
            var groups = new List<AmmoGroup>();
            if (magazine == null)
            {
                return groups;
            }

            StackSlot slot = magazine.Cartridges;
            if (slot == null)
            {
                return groups;
            }

            var items = new List<Item>(slot.Items);
            for (int i = items.Count - 1; i >= 0; i--)
            {
                Ammo ammo = items[i] as Ammo;
                if (ammo == null)
                {
                    continue;
                }

                int count = ammo.StackObjectsCount;
                if (count <= 0)
                {
                    continue;
                }

                total += count;
                string templateId = ammo.StringTemplateId;

                AmmoGroup last = groups.Count > 0 ? groups[groups.Count - 1] : null;
                if (last != null && string.Equals(last.TemplateId, templateId, StringComparison.Ordinal))
                {
                    last.Count += count;
                    continue;
                }

                groups.Add(new AmmoGroup
                {
                    TemplateId = templateId,
                    Name = GetName(ammo),
                    Count = count,
                    Damage = ammo.Damage,
                    Penetration = ammo.PenetrationPower
                });
            }

            return groups;
        }

        private static string GetName(Ammo ammo)
        {
            string name = null;
            try
            {
                name = ammo.ShortName.Localized();
            }
            catch
            {
                // ignored - fall back to the full name below
            }

            if (string.IsNullOrEmpty(name))
            {
                try
                {
                    name = ammo.Name.Localized();
                }
                catch
                {
                    name = ammo.Name;
                }
            }

            return name;
        }

        internal static string BuildBlock(List<AmmoGroup> groups, int total)
        {
            var sb = new StringBuilder();

            if (groups.Count == 0)
            {
                sb.Append("<color=#8C8C8C>");
                sb.Append(Loc.T("空弹匣", "Empty magazine"));
                sb.Append("</color>");
            }
            else
            {
                int maxRows = Math.Max(1, Plugin.MaxRows.Value);
                int shown = Math.Min(groups.Count, maxRows);
                bool showDamageAndPenetration = Plugin.ShowDamageAndPenetration.Value;

                for (int i = 0; i < shown; i++)
                {
                    AmmoGroup group = groups[i];
                    string line = showDamageAndPenetration
                        ? Loc.T(
                            $"{group.Name} ×{group.Count}   威力 {group.Damage} · 穿透 {group.Penetration}",
                            $"{group.Name} x{group.Count}   DMG {group.Damage} · PEN {group.Penetration}")
                        : Loc.T(
                            $"{group.Name} ×{group.Count}",
                            $"{group.Name} x{group.Count}");
                    //string line = Loc.T(
                    //    $"{group.Name} ×{group.Count}    [{group.Damage}/{group.Penetration}]",
                    //    $"{group.Name} x{group.Count}    [{group.Damage}/{group.Penetration}]");

                    sb.Append("<color=");
                    sb.Append(TierColor(group.Penetration));
                    sb.Append('>');
                    sb.Append(line);
                    sb.Append("</color>");

                    if (i < shown - 1)
                    {
                        sb.Append('\n');
                    }
                }

                int hidden = groups.Count - shown;
                if (hidden > 0)
                {
                    sb.Append('\n');
                    sb.Append("<color=#8C8C8C>");
                    sb.Append(Loc.T($"… 另有 {hidden} 种弹种", $"... {hidden} more ammo type(s)"));
                    sb.Append("</color>");
                }

                if (Plugin.ShowTotal.Value)
                {
                    sb.Append('\n');
                    sb.Append("<color=#9A9A9A>");
                    sb.Append(Loc.T($"合计 {total} 发", $"Total {total} rounds"));
                    sb.Append("</color>");
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// Colour for a penetration tier, read from the user-editable settings
        /// (0-9, 10-19, 20-29, 30-39, 40-49, 50-59, 60+).
        /// </summary>
        internal static string TierColor(int penetration)
        {
            Color color = Plugin.GetTierColor(penetration);
            return color.a >= 0.999f
                ? "#" + ColorUtility.ToHtmlStringRGB(color)
                : "#" + ColorUtility.ToHtmlStringRGBA(color);
        }
    }
}
