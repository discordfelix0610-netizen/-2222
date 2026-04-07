using System;
using System.Linq;
using System.Reflection;
using SDG.Unturned;
using UnityEngine;

namespace SystemMetrics
{
    public class VisualsTab
    {
        public static Visual.ESPObject SelectedObject = Visual.ESPObject.Player;
        private static Vector2 _scrollPos0;
        private static Vector2 _scrollPos1;
        private static Vector2 _scrollPos2;
        public static VisualOptions SelectedOptions = G.Settings.PlayerOptions;

        public static void Tab()
        {
            GUILayout.Space(0f);
            GUILayout.BeginArea(new Rect(315f, 1f, 880f, 60f));
            int idx = (int)((SelectedObject < Visual.ESPObject.Vehicle) ? SelectedObject : ((Visual.ESPObject)(-1)));
            int newIdx = GUI.Toolbar(new Rect(25f, 5f, 650f, 25f), idx, Main.VisualButtons.Take(6).ToArray(), "NavBox");
            int idx2 = (SelectedObject >= Visual.ESPObject.Vehicle) ? (SelectedObject - Visual.ESPObject.Vehicle) : -1;
            int newIdx2 = GUI.Toolbar(new Rect(25f, 35f, 650f, 30f), idx2, Main.VisualButtons.Skip(6).ToArray(), "NavBox");
            if (newIdx == idx || newIdx == -1)
            {
                if (newIdx2 != idx2 && newIdx2 != -1)
                    SelectedObject = newIdx2 + Visual.ESPObject.Vehicle;
            }
            else
            {
                SelectedObject = (Visual.ESPObject)newIdx;
            }
            GUILayout.EndArea();

            GUILayout.BeginArea(new Rect(340f, 330f, 350f, 300f), "Options", "box");
            _scrollPos0 = GUILayout.BeginScrollView(_scrollPos0);

            switch (SelectedObject)
            {
                case Visual.ESPObject.Player:
                    SelectedOptions = G.Settings.PlayerOptions;
                    G.Settings.GlobalOptions.Weapon = GUILayout.Toggle(G.Settings.GlobalOptions.Weapon, "Show Weapon");
                    G.Settings.GlobalOptions.Skeleton = GUILayout.Toggle(G.Settings.GlobalOptions.Skeleton, "Skeleton");
                    G.Settings.GlobalOptions.bool_0 = GUILayout.Toggle(G.Settings.GlobalOptions.bool_0, "3D Hitboxes");
                    G.Settings.GlobalOptions.PlayerTracers = GUILayout.Toggle(G.Settings.GlobalOptions.PlayerTracers, "Player Tracers");
                    G.Settings.GlobalOptions.HideGameCrosshair = GUILayout.Toggle(G.Settings.GlobalOptions.HideGameCrosshair, "Hide Game Crosshair");
                    if (G.Settings.GlobalOptions.ShowLookDirection)
                    {
                        GUILayout.Label($"Arrow Length: {Visual.lookDirectionLength:F1}");
                        Visual.lookDirectionLength = GUILayout.HorizontalSlider(Visual.lookDirectionLength, 1f, 10f);
                    }
                    DrawCommonOptions(G.Settings.PlayerOptions);
                    break;
                case Visual.ESPObject.Zombie:
                    SelectedOptions = G.Settings.ZombieOptions;
                    DrawCommonOptions(G.Settings.ZombieOptions);
                    break;
                case Visual.ESPObject.Item:
                    SelectedOptions = G.Settings.ItemOptions;
                    OtherOptions global = G.Settings.GlobalOptions;
                    global.filterItems = GUILayout.Toggle(global.filterItems, "Filter Item Whitelist");
                    if (global.filterItems)
                    {
                        global.allowGun = GUILayout.Toggle(global.allowGun, " Guns");
                        global.allowMelee = GUILayout.Toggle(global.allowMelee, " Melees");
                        global.allowBackpack = GUILayout.Toggle(global.allowBackpack, " Backpacks");
                        global.allowClothing = GUILayout.Toggle(global.allowClothing, " Clothing");
                        global.allowFuel = GUILayout.Toggle(global.allowFuel, " Fuel");
                        global.allowFoodWater = GUILayout.Toggle(global.allowFoodWater, " Food/Water");
                        global.allowAmmo = GUILayout.Toggle(global.allowAmmo, " Ammo");
                        global.allowMedical = GUILayout.Toggle(global.allowMedical, " Medical");
                        global.allowThrowable = GUILayout.Toggle(global.allowThrowable, " Throwables");
                        global.allowAttachments = GUILayout.Toggle(global.allowAttachments, " Attachments");
                        global.allowExtra = GUILayout.Toggle(global.allowExtra, " Extra");
                    }
                    DrawCommonOptions(G.Settings.ItemOptions);
                    break;
                case Visual.ESPObject.Sentry:
                    SelectedOptions = G.Settings.SentryOptions;
                    DrawCommonOptions(G.Settings.SentryOptions);
                    break;
                case Visual.ESPObject.Bed:
                    SelectedOptions = G.Settings.BedOptions;
                    G.Settings.GlobalOptions.BedOwner = GUILayout.Toggle(G.Settings.GlobalOptions.BedOwner, "Show Bed Owner");
                    G.Settings.GlobalOptions.Claimed = GUILayout.Toggle(G.Settings.GlobalOptions.Claimed, "Show Claimed State");
                    G.Settings.GlobalOptions.OnlyUnclaimed = GUILayout.Toggle(G.Settings.GlobalOptions.OnlyUnclaimed, "Only Display Unclaimed Beds");
                    DrawCommonOptions(G.Settings.BedOptions);
                    break;
                case Visual.ESPObject.Flag:
                    SelectedOptions = G.Settings.FlagOptions;
                    DrawCommonOptions(G.Settings.FlagOptions);
                    break;
                case Visual.ESPObject.Vehicle:
                    SelectedOptions = G.Settings.VehicleOptions;
                    G.Settings.GlobalOptions.VehicleLocked = GUILayout.Toggle(G.Settings.GlobalOptions.VehicleLocked, "Show Lock State");
                    G.Settings.GlobalOptions.OnlyUnlocked = GUILayout.Toggle(G.Settings.GlobalOptions.OnlyUnlocked, "Only Display Unlocked Vehicles");
                    DrawCommonOptions(G.Settings.VehicleOptions);
                    break;
                case Visual.ESPObject.Storage:
                    SelectedOptions = G.Settings.StorageOptions;
                    G.Settings.GlobalOptions.StorageOwner = GUILayout.Toggle(G.Settings.GlobalOptions.StorageOwner, "Show Storage Owner");
                    G.Settings.GlobalOptions.ShowLocked = GUILayout.Toggle(G.Settings.GlobalOptions.ShowLocked, "Show Lock State");
                    DrawCommonOptions(G.Settings.StorageOptions);
                    break;
                case Visual.ESPObject.Airdrop:
                    SelectedOptions = G.Settings.AirdropOptions;
                    DrawCommonOptions(G.Settings.AirdropOptions);
                    break;
                case Visual.ESPObject.NPC:
                    SelectedOptions = G.Settings.visualOptions_0;
                    DrawCommonOptions(G.Settings.visualOptions_0);
                    break;
                case Visual.ESPObject.Farm:
                    SelectedOptions = G.Settings.FarmOptions;
                    G.Settings.GlobalOptions.FullGrown = GUILayout.Toggle(G.Settings.GlobalOptions.FullGrown, "Just Full Grown");
                    DrawCommonOptions(G.Settings.FarmOptions);
                    break;
                case Visual.ESPObject.Resources:
                    SelectedOptions = G.Settings.ResourcesOptions;
                    DrawCommonOptions(G.Settings.ResourcesOptions);
                    break;
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();

            GUILayout.BeginArea(new Rect(700f, 430f, 290f, 200f), "Other", "box");
            GUILayout.Space(5f);
            _scrollPos1 = GUILayout.BeginScrollView(_scrollPos1);

            if (GUILayout.Button("Set Graphic Settings(LOW)", "NavBox"))
            {
                GraphicsSettings.NormalizedFarClipDistance = 200f;
                GraphicsSettings.normalizedDrawDistance = 100f;
                GraphicsSettings.landmarkQuality = 0;
                GraphicsSettings.ragdolls = false;
                GraphicsSettings.debris = false;
                GraphicsSettings.isAmbientOcclusionEnabled = false;
                GraphicsSettings.bloom = false;
                GraphicsSettings.filmGrain = false;
                GraphicsSettings.blend = false;
                GraphicsSettings.grassDisplacement = false;
                GraphicsSettings.IsWindEnabled = false;
                GraphicsSettings.foliageFocus = false;
                GraphicsSettings.blast = false;
                GraphicsSettings.puddle = false;
                GraphicsSettings.glitter = false;
                GraphicsSettings.triplanar = false;
                GraphicsSettings.skyboxReflection = false;
                GraphicsSettings.IsItemIconAntiAliasingEnabled = false;
                GraphicsSettings.chromaticAberration = false;
                GraphicsSettings.antiAliasingType = (EAntiAliasingType)0;
                GraphicsSettings.effectQuality = (EGraphicQuality)1;
                GraphicsSettings.foliageQuality = (EGraphicQuality)1;
                GraphicsSettings.sunShaftsQuality = 0;
                GraphicsSettings.lightingQuality = (EGraphicQuality)0;
                GraphicsSettings.waterQuality = (EGraphicQuality)1;
                GraphicsSettings.scopeQuality = 0;
                GraphicsSettings.outlineQuality = (EGraphicQuality)1;
                GraphicsSettings.terrainQuality = (EGraphicQuality)1;
                MethodInfo method = typeof(MenuConfigurationGraphicsUI).GetMethod("updateAll", BindingFlags.Static | BindingFlags.NonPublic);
                method?.Invoke(null, null);
            }
            if (GUILayout.Button("Set Options Settings", "NavBox"))
            {
                OptionsSettings.debug = true;
                OptionsSettings.chatVoiceIn = true;
                OptionsSettings.chatVoiceOut = true;
                OptionsSettings.VoiceAlwaysRecording = true;
                OptionsSettings.useStaticCrosshair = true;
                OptionsSettings.staticCrosshairSize = 0f;
                OptionsSettings.vehicleThirdPersonCameraMode = (EVehicleThirdPersonCameraMode)1;
                MethodInfo method = typeof(MenuConfigurationOptionsUI).GetMethod("updateAll", BindingFlags.Static | BindingFlags.NonPublic);
                method?.Invoke(null, null);
            }
            G.Settings.GlobalOptions.GPS = GUILayout.Toggle(G.Settings.GlobalOptions.GPS, "Force GPS");
            G.Settings.GlobalOptions.ShowPlayerOnMap = GUILayout.Toggle(G.Settings.GlobalOptions.ShowPlayerOnMap, "Show Player On Map");

            GUILayout.EndScrollView();
            GUILayout.EndArea();

            Rect rect = new Rect(340f, 65f, 350f, 250f);
            GUILayout.BeginArea(rect, Enum.GetName(typeof(Visual.ESPObject), SelectedObject), "box");
            GUILayout.Space(5f);
            _scrollPos2 = GUILayout.BeginScrollView(_scrollPos2);

            switch (SelectedObject)
            {
                case Visual.ESPObject.Player:
                    SelectedOptions = G.Settings.PlayerOptions;
                    DrawVisibilityOptions(G.Settings.PlayerOptions, "Players");
                    break;
                case Visual.ESPObject.Zombie:
                    SelectedOptions = G.Settings.ZombieOptions;
                    DrawVisibilityOptions(G.Settings.ZombieOptions, "Zombies");
                    break;
                case Visual.ESPObject.Item:
                    DrawVisibilityOptions(G.Settings.ItemOptions, "Items");
                    break;
                case Visual.ESPObject.Sentry:
                    SelectedOptions = G.Settings.SentryOptions;
                    DrawVisibilityOptions(G.Settings.SentryOptions, "Sentry");
                    break;
                case Visual.ESPObject.Bed:
                    SelectedOptions = G.Settings.BedOptions;
                    DrawVisibilityOptions(G.Settings.BedOptions, "Beds");
                    break;
                case Visual.ESPObject.Flag:
                    SelectedOptions = G.Settings.FlagOptions;
                    DrawVisibilityOptions(G.Settings.FlagOptions, "Claim Flags");
                    break;
                case Visual.ESPObject.Vehicle:
                    SelectedOptions = G.Settings.VehicleOptions;
                    DrawVisibilityOptions(G.Settings.VehicleOptions, "Vehicles");
                    break;
                case Visual.ESPObject.Storage:
                    SelectedOptions = G.Settings.StorageOptions;
                    DrawVisibilityOptions(G.Settings.StorageOptions, "Storages");
                    break;
                case Visual.ESPObject.Airdrop:
                    SelectedOptions = G.Settings.AirdropOptions;
                    DrawVisibilityOptions(G.Settings.AirdropOptions, "Airdrop");
                    break;
                case Visual.ESPObject.NPC:
                    SelectedOptions = G.Settings.visualOptions_0;
                    DrawVisibilityOptions(G.Settings.visualOptions_0, "NPC");
                    break;
                case Visual.ESPObject.Farm:
                    SelectedOptions = G.Settings.FarmOptions;
                    DrawVisibilityOptions(G.Settings.FarmOptions, "Farm");
                    break;
                case Visual.ESPObject.Resources:
                    SelectedOptions = G.Settings.ResourcesOptions;
                    DrawVisibilityOptions(G.Settings.ResourcesOptions, "Resources");
                    break;
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();

            GUILayout.BeginArea(new Rect(700f, 65f, 290f, 350f), "box");
            switch (SelectedObject)
            {
                case Visual.ESPObject.Player:
                    DrawPreviewPlayer(G.Settings.PlayerOptions);
                    break;
                case Visual.ESPObject.Zombie:
                    DrawPreviewZombie(G.Settings.ZombieOptions);
                    break;
                case Visual.ESPObject.Item:
                    DrawPreviewItem(G.Settings.ItemOptions);
                    break;
                case Visual.ESPObject.Sentry:
                    DrawPreviewSentry(G.Settings.SentryOptions);
                    break;
                case Visual.ESPObject.Bed:
                    DrawPreviewBed(G.Settings.BedOptions);
                    break;
                case Visual.ESPObject.Flag:
                    DrawPreviewFlag(G.Settings.FlagOptions);
                    break;
                case Visual.ESPObject.Vehicle:
                    DrawPreviewVehicle(G.Settings.VehicleOptions);
                    break;
                case Visual.ESPObject.Storage:
                    DrawPreviewStorage(G.Settings.StorageOptions);
                    break;
                case Visual.ESPObject.Airdrop:
                    DrawPreviewAirdrop(G.Settings.AirdropOptions);
                    break;
                case Visual.ESPObject.NPC:
                    DrawPreviewNPC(G.Settings.visualOptions_0);
                    break;
                case Visual.ESPObject.Farm:
                    DrawPreviewFarm(G.Settings.FarmOptions);
                    break;
                case Visual.ESPObject.Resources:
                    DrawPreviewResources(G.Settings.ResourcesOptions);
                    break;
            }
            GUILayout.EndArea();
        }

        private static void DrawCommonOptions(VisualOptions opts)
        {
            if (SelectedObject == Visual.ESPObject.Player && GUILayout.Button($"Cham Type: {Enum.GetName(typeof(Visual.ShaderType), opts.ChamType)}", "NavBox"))
                opts.ChamType = opts.ChamType.Next();
            if (GUILayout.Button($"Box Type: {Enum.GetName(typeof(Visual.BoxType), opts.BoxType)}", "NavBox"))
                opts.BoxType = opts.BoxType.Next();
            GUILayout.Space(2f);
            GUILayout.Label($"Max Render Distance: {opts.MaxDistance}");
            opts.MaxDistance = (int)GUILayout.HorizontalSlider(opts.MaxDistance, 0f, 3000f);
            GUILayout.Space(2f);
            GUILayout.Label($"Font Size: {opts.FontSize}");
            opts.FontSize = (int)GUILayout.HorizontalSlider(opts.FontSize, 0f, 24f);
        }

        private static void DrawVisibilityOptions(VisualOptions opts, string label)
        {
            GUILayout.Space(2f);
            opts.Enabled = GUILayout.Toggle(opts.Enabled, label + " - Enabled");
            opts.Name = GUILayout.Toggle(opts.Name, "Name");
            opts.Distance = GUILayout.Toggle(opts.Distance, "Distance");
        }

        private static void DrawPreviewPlayer(VisualOptions opts)
        {
            switch (opts.ChamType)
            {
                case Visual.ShaderType.Lightening: GUI.Label(new Rect(25f, 20f, 250f, 400f), Asset.Lightening); break;
                case Visual.ShaderType.WireFrame: GUI.Label(new Rect(25f, 20f, 250f, 400f), Asset.WireFrame); break;
                case Visual.ShaderType.Xray: GUI.Label(new Rect(25f, 20f, 250f, 400f), Asset.XrayPlayer); break;
                case Visual.ShaderType.Flat: GUI.Label(new Rect(25f, 20f, 250f, 400f), Asset.ChamsPlayer); break;
                default: GUI.Label(new Rect(25f, 20f, 250f, 400f), Asset.Player); break;
            }
            switch (opts.BoxType)
            {
                case Visual.BoxType.Corners: Visual.DrawColorCorners(new Rect(15f, 10f, 260f, 280f), Color.cyan, 1); break;
                case Visual.BoxType.FilledBox: Visual.DrawFilledRectangle(Visual.GetRectangleLines(Camera.main, new Rect(15f, 10f, 260f, 280f)), C.GetColor("FilledBox_Color"), Color.cyan); break;
            }
            if (opts.Distance || opts.Name || G.Settings.GlobalOptions.Weapon)
            {
                string txt = $"<size={opts.FontSize}>";
                txt += opts.Distance ? "[50]" : "";
                txt += opts.Name ? " 31" : "";
                if (G.Settings.GlobalOptions.Weapon)
                    txt += (opts.Distance || opts.Name ? " - Maplestrike" : "Maplestrike");
                txt += "</size>";
                GUI.Label(new Rect(110f, 300f, 335f, 22f), txt);
            }
        }

        private static void DrawPreviewZombie(VisualOptions opts)
        {
            GUI.Label(new Rect(25f, 20f, 250f, 400f), Asset.Zombie);
            switch (opts.BoxType)
            {
                case Visual.BoxType.Corners: Visual.DrawColorCorners(new Rect(15f, 10f, 260f, 280f), Color.cyan, 1); break;
                case Visual.BoxType.FilledBox: Visual.DrawFilledRectangle(Visual.GetRectangleLines(Camera.main, new Rect(15f, 10f, 260f, 280f)), C.GetColor("FilledBox_Color"), Color.cyan); break;
            }
            if (opts.Distance || opts.Name)
            {
                string txt = $"<size={opts.FontSize}>";
                txt += opts.Distance ? "[50]" : "";
                txt += opts.Name ? " Zombie" : "";
                txt += "</size>";
                GUI.Label(new Rect(110f, 300f, 335f, 22f), txt);
            }
        }

        private static void DrawPreviewSentry(VisualOptions opts)
        {
            GUI.Label(new Rect(25f, 20f, 250f, 400f), Asset.Sentry);
            switch (opts.BoxType)
            {
                case Visual.BoxType.Corners: Visual.DrawColorCorners(new Rect(15f, 10f, 260f, 280f), Color.cyan, 1); break;
                case Visual.BoxType.FilledBox: Visual.DrawFilledRectangle(Visual.GetRectangleLines(Camera.main, new Rect(15f, 10f, 260f, 280f)), C.GetColor("FilledBox_Color"), Color.cyan); break;
            }
            if (opts.Distance || opts.Name)
            {
                string txt = $"<size={opts.FontSize}>";
                txt += opts.Distance ? "[50]" : "";
                txt += opts.Name ? " Sentry" : "";
                txt += "</size>";
                GUI.Label(new Rect(110f, 300f, 335f, 22f), txt);
            }
        }

        private static void DrawPreviewItem(VisualOptions opts)
        {
            GUI.Label(new Rect(25f, 20f, 250f, 400f), Asset.Item);
            switch (opts.BoxType)
            {
                case Visual.BoxType.Corners: Visual.DrawColorCorners(new Rect(15f, 10f, 260f, 280f), Color.cyan, 1); break;
                case Visual.BoxType.FilledBox: Visual.DrawFilledRectangle(Visual.GetRectangleLines(Camera.main, new Rect(15f, 10f, 260f, 280f)), C.GetColor("FilledBox_Color"), Color.cyan); break;
            }
            if (opts.Distance || opts.Name)
            {
                string txt = $"<size={opts.FontSize}>";
                txt += opts.Distance ? "[50]" : "";
                txt += opts.Name ? " Item" : "";
                txt += "</size>";
                GUI.Label(new Rect(110f, 300f, 335f, 22f), txt);
            }
        }

        private static void DrawPreviewBed(VisualOptions opts)
        {
            GUI.Label(new Rect(25f, 20f, 250f, 400f), Asset.Yatak);
            switch (opts.BoxType)
            {
                case Visual.BoxType.Corners: Visual.DrawColorCorners(new Rect(15f, 10f, 260f, 280f), Color.cyan, 1); break;
                case Visual.BoxType.FilledBox: Visual.DrawFilledRectangle(Visual.GetRectangleLines(Camera.main, new Rect(15f, 10f, 260f, 280f)), C.GetColor("FilledBox_Color"), Color.cyan); break;
            }
            if (opts.Distance || opts.Name)
            {
                string txt = $"<size={opts.FontSize}>";
                txt += opts.Distance ? "[50]" : "";
                txt += opts.Name ? " Bed" : "";
                txt += "</size>";
                GUI.Label(new Rect(110f, 300f, 335f, 22f), txt);
            }
        }

        private static void DrawPreviewFlag(VisualOptions opts)
        {
            GUI.Label(new Rect(25f, 20f, 250f, 400f), Asset.ClaimFlag);
            switch (opts.BoxType)
            {
                case Visual.BoxType.Corners: Visual.DrawColorCorners(new Rect(15f, 10f, 260f, 280f), Color.cyan, 1); break;
                case Visual.BoxType.FilledBox: Visual.DrawFilledRectangle(Visual.GetRectangleLines(Camera.main, new Rect(15f, 10f, 260f, 280f)), C.GetColor("FilledBox_Color"), Color.cyan); break;
            }
            if (opts.Distance || opts.Name)
            {
                string txt = $"<size={opts.FontSize}>";
                txt += opts.Distance ? "[50]" : "";
                txt += opts.Name ? " Claim Flag" : "";
                txt += "</size>";
                GUI.Label(new Rect(110f, 300f, 335f, 22f), txt);
            }
        }

        private static void DrawPreviewVehicle(VisualOptions opts)
        {
            GUI.Label(new Rect(25f, 20f, 250f, 400f), Asset.Vehicle);
            switch (opts.BoxType)
            {
                case Visual.BoxType.Corners: Visual.DrawColorCorners(new Rect(15f, 10f, 260f, 280f), Color.cyan, 1); break;
                case Visual.BoxType.FilledBox: Visual.DrawFilledRectangle(Visual.GetRectangleLines(Camera.main, new Rect(15f, 10f, 260f, 280f)), C.GetColor("FilledBox_Color"), Color.cyan); break;
            }
            if (opts.Distance || opts.Name)
            {
                string txt = $"<size={opts.FontSize}>";
                txt += opts.Distance ? "[50]" : "";
                txt += opts.Name ? " Vehicle" : "";
                txt += "</size>";
                GUI.Label(new Rect(110f, 300f, 335f, 22f), txt);
            }
        }

        private static void DrawPreviewStorage(VisualOptions opts)
        {
            GUI.Label(new Rect(25f, 20f, 250f, 400f), Asset.Locker);
            switch (opts.BoxType)
            {
                case Visual.BoxType.Corners: Visual.DrawColorCorners(new Rect(15f, 10f, 260f, 280f), Color.cyan, 1); break;
                case Visual.BoxType.FilledBox: Visual.DrawFilledRectangle(Visual.GetRectangleLines(Camera.main, new Rect(15f, 10f, 260f, 280f)), C.GetColor("FilledBox_Color"), Color.cyan); break;
            }
            if (opts.Distance || opts.Name)
            {
                string txt = $"<size={opts.FontSize}>";
                txt += opts.Distance ? "[50]" : "";
                txt += opts.Name ? " Locker" : "";
                txt += "</size>";
                GUI.Label(new Rect(110f, 300f, 335f, 22f), txt);
            }
        }

        private static void DrawPreviewAirdrop(VisualOptions opts)
        {
            GUI.Label(new Rect(25f, 20f, 250f, 400f), Asset.Airdrop);
            switch (opts.BoxType)
            {
                case Visual.BoxType.Corners: Visual.DrawColorCorners(new Rect(15f, 10f, 260f, 280f), Color.cyan, 1); break;
                case Visual.BoxType.FilledBox: Visual.DrawFilledRectangle(Visual.GetRectangleLines(Camera.main, new Rect(15f, 10f, 260f, 280f)), C.GetColor("FilledBox_Color"), Color.cyan); break;
            }
            if (opts.Distance || opts.Name)
            {
                string txt = $"<size={opts.FontSize}>";
                txt += opts.Distance ? "[50]" : "";
                txt += opts.Name ? " AIRDROP" : "";
                txt += "</size>";
                GUI.Label(new Rect(110f, 300f, 335f, 22f), txt);
            }
        }

        private static void DrawPreviewNPC(VisualOptions opts)
        {
            GUI.Label(new Rect(25f, 20f, 250f, 400f), Asset.NPC);
            switch (opts.BoxType)
            {
                case Visual.BoxType.Corners: Visual.DrawColorCorners(new Rect(15f, 10f, 260f, 280f), Color.cyan, 1); break;
                case Visual.BoxType.FilledBox: Visual.DrawFilledRectangle(Visual.GetRectangleLines(Camera.main, new Rect(15f, 10f, 260f, 280f)), C.GetColor("FilledBox_Color"), Color.cyan); break;
            }
            if (opts.Distance || opts.Name)
            {
                string txt = $"<size={opts.FontSize}>";
                txt += opts.Distance ? "[50]" : "";
                txt += opts.Name ? " NPC" : "";
                txt += "</size>";
                GUI.Label(new Rect(110f, 300f, 335f, 22f), txt);
            }
        }

        private static void DrawPreviewFarm(VisualOptions opts)
        {
            GUI.Label(new Rect(25f, 20f, 250f, 400f), Asset.Farm);
            switch (opts.BoxType)
            {
                case Visual.BoxType.Corners: Visual.DrawColorCorners(new Rect(15f, 10f, 260f, 280f), Color.cyan, 1); break;
                case Visual.BoxType.FilledBox: Visual.DrawFilledRectangle(Visual.GetRectangleLines(Camera.main, new Rect(15f, 10f, 260f, 280f)), C.GetColor("FilledBox_Color"), Color.cyan); break;
            }
            if (opts.Distance || opts.Name)
            {
                string txt = $"<size={opts.FontSize}>";
                txt += opts.Distance ? "[50]" : "";
                txt += opts.Name ? " Farm" : "";
                txt += "</size>";
                GUI.Label(new Rect(110f, 300f, 335f, 22f), txt);
            }
        }

        private static void DrawPreviewResources(VisualOptions opts)
        {
            GUI.Label(new Rect(25f, 20f, 250f, 400f), Asset.Resources);
            switch (opts.BoxType)
            {
                case Visual.BoxType.Corners: Visual.DrawColorCorners(new Rect(15f, 10f, 260f, 280f), Color.cyan, 1); break;
                case Visual.BoxType.FilledBox: Visual.DrawFilledRectangle(Visual.GetRectangleLines(Camera.main, new Rect(15f, 10f, 260f, 280f)), C.GetColor("FilledBox_Color"), Color.cyan); break;
            }
            if (opts.Distance || opts.Name)
            {
                string txt = $"<size={opts.FontSize}>";
                txt += opts.Distance ? "[50]" : "";
                txt += opts.Name ? " Resources" : "";
                txt += "</size>";
                GUI.Label(new Rect(110f, 300f, 335f, 22f), txt);
            }
        }
    }
}