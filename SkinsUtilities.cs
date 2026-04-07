using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using SDG.Provider;
using SDG.Unturned;
using UnityEngine;

#pragma warning disable 618 // Player.player устарел, но пока оставим

namespace SystemMetrics
{
    public class SkinsUtilities
    {
        public static HumanClothes CharacterClothes => Player.player.clothing.characterClothes;
        public static HumanClothes FirstClothes => Player.player.clothing.firstClothes;
        public static HumanClothes ThirdClothes => Player.player.clothing.thirdClothes;

        public static void Apply(Skin skin, SkinsTab.SkinType skinType)
        {
            if (skinType == SkinsTab.SkinType.Weapons)
            {
                var itemSkins = Player.player.channel.owner.itemSkins;
                if (itemSkins != null)
                {
                    ushort id = Player.player.equipment.asset.id;
                    if (!itemSkins.ContainsKey(id))
                        itemSkins.Add(id, skin.ID);
                    else
                        itemSkins[id] = skin.ID;

                    bool found = false;
                    foreach (var ws in G.Settings.SkinOptions.SkinConfig.WeaponSkins)
                    {
                        if (ws.WeaponID == id)
                        {
                            ws.SkinID = skin.ID;
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                        G.Settings.SkinOptions.SkinConfig.WeaponSkins.Add(new WeaponSave(id, skin.ID));

                    Player.player.equipment.applySkinVisual();
                    Player.player.equipment.applyMythicVisual();
                    byte page = Player.player.equipment.equippedPage;
                    byte x = Player.player.equipment.equipped_x;
                    byte y = Player.player.equipment.equipped_y;
                    Player.player.equipment.dequip();
                    Player.player.StartCoroutine(ReEquipWait(page, x, y));
                }
            }
            else
            {
                ApplyClothing(skin, skinType);
            }
        }

        private static IEnumerator ReEquipWait(byte page, byte x, byte y)
        {
            yield return new WaitForSeconds(0.1f);
            Player.player.equipment.equip(page, x, y); // только три аргумента
        }

        public static void ApplyClothing(Skin skin, SkinsTab.SkinType type)
        {
            if (SpyUtilities.BeingSpied) return;

            switch (type)
            {
                case SkinsTab.SkinType.Shirts:
                    CharacterClothes.visualShirt = skin.ID;
                    FirstClothes.visualShirt = skin.ID;
                    ThirdClothes.visualShirt = skin.ID;
                    G.Settings.SkinOptions.SkinConfig.ShirtID = skin.ID;
                    break;
                case SkinsTab.SkinType.Pants:
                    CharacterClothes.visualPants = skin.ID;
                    FirstClothes.visualPants = skin.ID;
                    ThirdClothes.visualPants = skin.ID;
                    G.Settings.SkinOptions.SkinConfig.PantsID = skin.ID;
                    break;
                case SkinsTab.SkinType.Bags:
                    CharacterClothes.visualBackpack = skin.ID;
                    FirstClothes.visualBackpack = skin.ID;
                    ThirdClothes.visualBackpack = skin.ID;
                    G.Settings.SkinOptions.SkinConfig.BackpackID = skin.ID;
                    break;
                case SkinsTab.SkinType.Vests:
                    CharacterClothes.visualVest = skin.ID;
                    FirstClothes.visualVest = skin.ID;
                    ThirdClothes.visualVest = skin.ID;
                    G.Settings.SkinOptions.SkinConfig.VestID = skin.ID;
                    break;
                case SkinsTab.SkinType.Hats:
                    CharacterClothes.visualHat = skin.ID;
                    FirstClothes.visualHat = skin.ID;
                    ThirdClothes.visualHat = skin.ID;
                    G.Settings.SkinOptions.SkinConfig.HatID = skin.ID;
                    break;
                case SkinsTab.SkinType.Masks:
                    CharacterClothes.visualMask = skin.ID;
                    FirstClothes.visualMask = skin.ID;
                    ThirdClothes.visualMask = skin.ID;
                    G.Settings.SkinOptions.SkinConfig.MaskID = skin.ID;
                    break;
                case SkinsTab.SkinType.Glasses:
                    CharacterClothes.visualGlasses = skin.ID;
                    FirstClothes.visualGlasses = skin.ID;
                    ThirdClothes.visualGlasses = skin.ID;
                    G.Settings.SkinOptions.SkinConfig.GlassesID = skin.ID;
                    break;
            }
            CharacterClothes.apply();
            FirstClothes.apply();
            ThirdClothes.apply();
        }

        public static void ApplyFromConfig()
        {
            var itemSkins = new Dictionary<ushort, int>();
            foreach (var ws in G.Settings.SkinOptions.SkinConfig.WeaponSkins)
                itemSkins[ws.WeaponID] = ws.SkinID;

            if (Player.player == null) return;

            SaveOriginalSkins();
            Player.player.channel.owner.itemSkins = itemSkins;

            if (G.Settings.SkinOptions.SkinConfig.ShirtID != 0)
            {
                CharacterClothes.visualShirt = G.Settings.SkinOptions.SkinConfig.ShirtID;
                FirstClothes.visualShirt = G.Settings.SkinOptions.SkinConfig.ShirtID;
                ThirdClothes.visualShirt = G.Settings.SkinOptions.SkinConfig.ShirtID;
            }
            if (G.Settings.SkinOptions.SkinConfig.PantsID != 0)
            {
                CharacterClothes.visualPants = G.Settings.SkinOptions.SkinConfig.PantsID;
                FirstClothes.visualPants = G.Settings.SkinOptions.SkinConfig.PantsID;
                ThirdClothes.visualPants = G.Settings.SkinOptions.SkinConfig.PantsID;
            }
            if (G.Settings.SkinOptions.SkinConfig.BackpackID != 0)
            {
                CharacterClothes.visualBackpack = G.Settings.SkinOptions.SkinConfig.BackpackID;
                FirstClothes.visualBackpack = G.Settings.SkinOptions.SkinConfig.BackpackID;
                ThirdClothes.visualBackpack = G.Settings.SkinOptions.SkinConfig.BackpackID;
            }
            if (G.Settings.SkinOptions.SkinConfig.VestID != 0)
            {
                CharacterClothes.visualVest = G.Settings.SkinOptions.SkinConfig.VestID;
                FirstClothes.visualVest = G.Settings.SkinOptions.SkinConfig.VestID;
                ThirdClothes.visualVest = G.Settings.SkinOptions.SkinConfig.VestID;
            }
            if (G.Settings.SkinOptions.SkinConfig.HatID != 0)
            {
                CharacterClothes.visualHat = G.Settings.SkinOptions.SkinConfig.HatID;
                FirstClothes.visualHat = G.Settings.SkinOptions.SkinConfig.HatID;
                ThirdClothes.visualHat = G.Settings.SkinOptions.SkinConfig.HatID;
            }
            if (G.Settings.SkinOptions.SkinConfig.MaskID != 0)
            {
                CharacterClothes.visualMask = G.Settings.SkinOptions.SkinConfig.MaskID;
                FirstClothes.visualMask = G.Settings.SkinOptions.SkinConfig.MaskID;
                ThirdClothes.visualMask = G.Settings.SkinOptions.SkinConfig.MaskID;
            }
            if (G.Settings.SkinOptions.SkinConfig.GlassesID != 0)
            {
                CharacterClothes.visualGlasses = G.Settings.SkinOptions.SkinConfig.GlassesID;
                FirstClothes.visualGlasses = G.Settings.SkinOptions.SkinConfig.GlassesID;
                ThirdClothes.visualGlasses = G.Settings.SkinOptions.SkinConfig.GlassesID;
            }

            CharacterClothes.apply();
            FirstClothes.apply();
            ThirdClothes.apply();
            Player.player.equipment.applySkinVisual();
            Player.player.equipment.applyMythicVisual();
        }

        private static bool _saved = false;
        private static int _shirt, _pants, _backpack, _vest, _hat, _mask, _glasses;
        private static Dictionary<ushort, int> _originalSkins = new Dictionary<ushort, int>();

        public static void SaveOriginalSkins()
        {
            if (_saved || Player.player == null) return;

            _shirt = CharacterClothes.visualShirt;
            _pants = CharacterClothes.visualPants;
            _backpack = CharacterClothes.visualBackpack;
            _vest = CharacterClothes.visualVest;
            _hat = CharacterClothes.visualHat;
            _mask = CharacterClothes.visualMask;
            _glasses = CharacterClothes.visualGlasses;

            _originalSkins.Clear();
            if (Player.player.channel.owner.itemSkins != null)
            {
                foreach (var kv in Player.player.channel.owner.itemSkins)
                    _originalSkins[kv.Key] = kv.Value;
            }
            _saved = true;
        }

        public static void RevertSkins()
        {
            if (!_saved || Player.player == null) return;

            Player.player.channel.owner.itemSkins = new Dictionary<ushort, int>(_originalSkins);

            CharacterClothes.visualShirt = _shirt;
            FirstClothes.visualShirt = _shirt;
            ThirdClothes.visualShirt = _shirt;

            CharacterClothes.visualPants = _pants;
            FirstClothes.visualPants = _pants;
            ThirdClothes.visualPants = _pants;

            CharacterClothes.visualBackpack = _backpack;
            FirstClothes.visualBackpack = _backpack;
            ThirdClothes.visualBackpack = _backpack;

            CharacterClothes.visualVest = _vest;
            FirstClothes.visualVest = _vest;
            ThirdClothes.visualVest = _vest;

            CharacterClothes.visualHat = _hat;
            FirstClothes.visualHat = _hat;
            ThirdClothes.visualHat = _hat;

            CharacterClothes.visualMask = _mask;
            FirstClothes.visualMask = _mask;
            ThirdClothes.visualMask = _mask;

            CharacterClothes.visualGlasses = _glasses;
            FirstClothes.visualGlasses = _glasses;
            ThirdClothes.visualGlasses = _glasses;

            CharacterClothes.apply();
            FirstClothes.apply();
            ThirdClothes.apply();

            Player.player.equipment.applySkinVisual();
            Player.player.equipment.applyMythicVisual();

            _saved = false;
        }

        public static void CheckSpyAndApply()
        {
            if (SpyUtilities.BeingSpied)
                RevertSkins();
            else if (!_saved && Player.player != null)
                ApplyFromConfig();
        }

        public static void DrawSkins(SkinOptionList OptionList)
        {
            SearchString = GUILayout.TextField(SearchString, Array.Empty<GUILayoutOption>());
            ScrollPos = GUILayout.BeginScrollView(ScrollPos, Array.Empty<GUILayoutOption>());
            foreach (var skin in OptionList.Skins)
            {
                if (skin.Name.ToLower().Contains(SearchString.ToLower()))
                {
                    if (GUILayout.Button(skin.Name, "NavBox", Array.Empty<GUILayoutOption>()))
                        Apply(skin, OptionList.Type);
                    GUILayout.Space(5f);
                }
            }
            GUILayout.EndScrollView();
        }

        public static void DrawSkins2(SkinOptionList OptionList)
        {
            SearchString = GUILayout.TextField(SearchString, Array.Empty<GUILayoutOption>());
            ScrollPos = GUILayout.BeginScrollView(ScrollPos, Array.Empty<GUILayoutOption>());
            foreach (var skin in OptionList.Skins)
            {
                if (skin.Name.ToLower().Contains(Player.player.equipment.asset.itemName.ToLower()))
                {
                    if (GUILayout.Button(skin.Name, "NavBox", Array.Empty<GUILayoutOption>()))
                        Apply(skin, OptionList.Type);
                    GUILayout.Space(5f);
                }
            }
            GUILayout.EndScrollView();
        }

        public static Dictionary<int, UnturnedEconInfo> econInfo { get; private set; }

        public static void RefreshSkinIcons()
        {
            // Временно отключаем чтение файла, так как PathEx и SHA1Stream отсутствуют
            // Если они нужны – добавьте ссылки на нужные сборки или реализуйте альтернативу.
            /*
            string path;
            if (UnityPaths.ProjectDirectory == null)
                path = PathEx.Join(UnturnedPaths.RootDirectory, "EconInfo.bin");
            else
                path = PathEx.Join(UnityPaths.ProjectDirectory, "Builds", "Shared_Release", "EconInfo.bin");

            econInfo = new Dictionary<int, UnturnedEconInfo>();
            try
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (new SHA1Stream(fs))
                using (var reader = new BinaryReader(fs))
                {
                    int version = reader.ReadInt32();
                    if (version <= 3)
                    {
                        int count = reader.ReadInt32();
                        for (int i = 0; i < count; i++)
                        {
                            var info = new UnturnedEconInfo
                            {
                                name = reader.ReadString(),
                                display_type = reader.ReadString(),
                                description = reader.ReadString(),
                                name_color = reader.ReadString(),
                                itemdefid = reader.ReadInt32(),
                                marketable = reader.ReadBoolean(),
                                scraps = reader.ReadInt32(),
                                target_game_asset_guid = new Guid(reader.ReadBytes(16)),
                                item_skin = reader.ReadInt32(),
                                item_effect = reader.ReadInt32(),
                                quality = (EQuality)reader.ReadInt32(),
                                econ_type = reader.ReadInt32()
                            };
                            if (version >= 2)
                                info.creationTimeUtc = DateTime.FromBinary(reader.ReadInt64());
                            if (version >= 3)
                                info.isEligibleForPromotion = reader.ReadBoolean();
                            else
                                info.isEligibleForPromotion = true;

                            econInfo[info.itemdefid] = info;
                        }
                    }
                }
            }
            catch { }

            if (G.Settings.SkinOptions.SkinWeapons.Skins.Count <= 5)
            {
                foreach (var kv in econInfo)
                {
                    var info = kv.Value;
                    if (info.display_type.Contains("Skin") && info.item_skin != 0)
                        G.Settings.SkinOptions.SkinWeapons.Skins.Add(new Skin(info.name, info.itemdefid));
                    else if (info.display_type.Contains("Shirt"))
                        G.Settings.SkinOptions.SkinClothesShirts.Skins.Add(new Skin(info.name, info.itemdefid));
                    else if (info.display_type.Contains("Pants"))
                        G.Settings.SkinOptions.SkinClothesPants.Skins.Add(new Skin(info.name, info.itemdefid));
                    else if (info.display_type.Contains("Backpack"))
                        G.Settings.SkinOptions.SkinClothesBackpack.Skins.Add(new Skin(info.name, info.itemdefid));
                    else if (info.display_type.Contains("Vest"))
                        G.Settings.SkinOptions.SkinClothesVest.Skins.Add(new Skin(info.name, info.itemdefid));
                    else if (info.display_type.Contains("Hat"))
                        G.Settings.SkinOptions.SkinClothesHats.Skins.Add(new Skin(info.name, info.itemdefid));
                    else if (info.display_type.Contains("Mask"))
                        G.Settings.SkinOptions.SkinClothesMask.Skins.Add(new Skin(info.name, info.itemdefid));
                    else if (info.display_type.Contains("Glass"))
                        G.Settings.SkinOptions.SkinClothesGlasses.Skins.Add(new Skin(info.name, info.itemdefid));
                }
            }
            */
        }

        public static Vector2 ScrollPos;
        public static string SearchString = "";
        private static Vector2 _scrollPos = Vector2.zero;
    }
}