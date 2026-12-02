using System;
using System.Collections.Generic;
using System.Linq;

namespace Vigil.Core
{
    /// <summary>
    /// Mod code that Vigil's timers never hook, because the mod unloads itself when it finds a
    /// Harmony patch there. Adventure Backpacks 2.4.9 scans the shared Vapok.Common code inside it
    /// (splash, start-up and telemetry classes) and, on any patch, unloads every Vapok mod
    /// (Adventure Backpacks, Shield Me Bruh); backpacks then drop from inventories on the next
    /// save. The whole Vapok.Common namespace is left alone, so a later version that guards more
    /// of it still loads.
    /// </summary>
    public static class HandsOff
    {
        private static readonly (string Namespace, string Why)[] Guarded =
        {
            ("Vapok.Common", "Vapok's mods (Adventure Backpacks, Shield Me Bruh) unload themselves when this code is patched"),
        };

        private const string OwnOwner = "isimp.Vigil";

        /// <summary>Why a type must not be hooked, or null when Vigil may time it.</summary>
        public static string Reason(string typeFullName)
        {
            if (string.IsNullOrEmpty(typeFullName)) return null;
            foreach (var (ns, why) in Guarded)
                if (typeFullName.StartsWith(ns + ".", StringComparison.Ordinal)) return why;
            return null;
        }

        /// <summary>One patched method as Harmony reports it.</summary>
        public sealed class Patched
        {
            public readonly string Type;
            public readonly string Method;
            public readonly string[] Owners;

            public Patched(string type, string method, IEnumerable<string> owners)
            {
                Type = type ?? "";
                Method = method ?? "";
                Owners = owners?.ToArray() ?? new string[0];
            }
        }

        public sealed class Verdict
        {
            public bool Ok;
            public bool NothingToCheck;
            public string Text = "";
        }

        /// <summary>
        /// The self-test's verdict over every patched method in the game: it fails when a Vigil
        /// hook (any Harmony ID of Vigil's) sits on guarded code. Another mod's hook there is named
        /// but not counted against Vigil.
        /// </summary>
        public static Verdict Judge(IEnumerable<Patched> patched, int guardedTypesLoaded)
        {
            var ours = new List<string>();
            var others = new List<string>();
            foreach (var p in patched ?? Enumerable.Empty<Patched>())
            {
                if (Reason(p.Type) == null) continue;
                string at = ShortType(p.Type) + "." + p.Method;
                foreach (var owner in p.Owners)
                {
                    bool own = owner == OwnOwner || owner.StartsWith(OwnOwner + ".", StringComparison.Ordinal);
                    (own ? ours : others).Add(at + " (" + owner + ")");
                }
            }
            if (ours.Count > 0)
                return new Verdict { Ok = false, Text = "Vigil hooks code its mod guards: " + string.Join(", ", ours) };
            if (guardedTypesLoaded == 0 && others.Count == 0)
                return new Verdict { Ok = true, NothingToCheck = true, Text = "no Vapok mod loaded" };
            string text = guardedTypesLoaded + " Vapok classes left untouched by Vigil";
            if (others.Count > 0) text += "; other mods hook them: " + string.Join(", ", others);
            return new Verdict { Ok = true, Text = text };
        }

        private static string ShortType(string full)
        {
            int plus = full.IndexOf('+');
            string outer = plus >= 0 ? full.Substring(0, plus) : full;
            int dot = outer.LastIndexOf('.');
            return (dot >= 0 ? outer.Substring(dot + 1) : outer) + (plus >= 0 ? full.Substring(plus) : "");
        }
    }
}
