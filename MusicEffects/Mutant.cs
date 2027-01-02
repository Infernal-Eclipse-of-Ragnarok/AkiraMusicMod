using AkiraIEoRMusic;
using FargowiltasSouls.Core;
using Microsoft.Xna.Framework;
using System;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace InfernalEclipseAPI.Core.ModSceneEffects.RagnarokMusic
{
    [JITWhenModsEnabled("FargowiltasSouls")]
    [ExtendsFromMod("FargowiltasSouls")]
    public class Mutant : ModSceneEffect
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh + 1;

        public override int Music
        {
            get
            {
                int music = MusicID.OtherworldlyTowers;
                if (ModLoader.TryGetMod("FargowiltasMusic", out Mod musicMod))
                {
                    bool irondust = MusicConfig.Instance.Mutant;

                    int? type = ModLoader.TryGetMod("FargowiltasSouls", out Mod mod) ? mod.Find<ModNPC>("MutantBoss").Type : null;
                    NPC? nPC = SearchForNPC(type);
                    var AttackChoice = nPC?.ai[0];

                    if (ModeHandler.MasochistMode && musicMod.Version >= Version.Parse("0.1.1.3") && AttackChoice < -1) // Masochist+ Desparation
                    {
                        music = MusicLoader.GetMusicSlot(musicMod, "Assets/Music/StoriaShort");
                    }
                    else if (ModeHandler.EternityMode && (AttackChoice >= 10 || AttackChoice < 0)) // EMode+ Phase 2/Masochist Phase 3 Transition
                    {
                        bool storia = ModeHandler.MasochistMode && musicMod.Version >= Version.Parse("0.1.1");
                        music = storia ? MusicLoader.GetMusicSlot(musicMod, "Assets/Music/Storia") : irondust ? MusicLoader.GetMusicSlot("AkiraIEoRMusic/Music/IrondustRePrologue") : MusicLoader.GetMusicSlot(musicMod, "Assets/Music/rePrologue");
                    }
                    else // Phase 1 and non-EMode Phase 2
                        music = ModeHandler.MasochistMode ? irondust ? MusicLoader.GetMusicSlot("AkiraIEoRMusic/Music/IrondustRePrologue") : MusicLoader.GetMusicSlot(musicMod, "Assets/Music/rePrologue") : MusicLoader.GetMusicSlot(musicMod, "Assets/Music/SteelRed");
                }
                return music;
            }
        }

        public override bool IsSceneEffectActive(Player player)
        {
            int? type = ModLoader.TryGetMod("FargowiltasSouls", out Mod mod) ? mod.Find<ModNPC>("MutantBoss").Type : null;
            NPC? nPC = SearchForNPC(type);
            if (nPC != null)
                return true;

            return false;
        }

        internal static NPC? SearchForNPC(int? type = -1)
        {
            float maxDistance = 99999f;
            NPC? closestNPC = null;
            foreach (NPC npc in Main.npc.Where(n => n != null && n.active && n.type == type))
            {
                if (Nearby(npc) && npc.Distance(Main.LocalPlayer.Center) < maxDistance)
                {
                    maxDistance = npc.Distance(Main.LocalPlayer.Center);
                    closestNPC = npc;
                }
            }
            return closestNPC;
        }

        private static bool Nearby(NPC npc)
        {
            int range = 5500;
            Rectangle value = new((int)(npc.position.X + (float)(npc.width / 2)) - range, (int)(npc.position.Y + (float)(npc.height / 2)) - range, range * 2, range * 2);
            Rectangle rectangle = new((int)Main.screenPosition.X, (int)Main.screenPosition.Y, Main.screenWidth, Main.screenHeight);
            return rectangle.Intersects(value);
        }
    }
}
