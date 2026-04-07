using System;
using System.Collections;
using System.Collections.Generic;
using HighlightingSystem;
using SDG.Unturned;
using Steamworks;
using UnityEngine;

#pragma warning disable 618

namespace SystemMetrics
{
    [Component]
    public class Visual : MonoBehaviour
    {
        public static Queue<ESPBox2> DrawBuffer2 = new Queue<ESPBox2>();
        private static Texture2D _stripedTexture;
        public static SteamPlayer[] ConnectedPlayers;
        public static Dictionary<CSteamID, List<Vector3>> PlayerHistory = new Dictionary<CSteamID, List<Vector3>>();
        public static readonly GUIStyle textumonoyle = new GUIStyle { normal = new GUIStyleState { background = Texture2D.whiteTexture } };
        public static List<ESPObj> EObjects = new List<ESPObj>();
        public static List<DamageIndicatorInfo> activeDamageIndicators = new List<DamageIndicatorInfo>();
        public static List<KillMessageInfo> activeKillMessages = new List<KillMessageInfo>();
        private static string[] killMessages = new string[]
        {
            "Fuck You",
            "U FUCKED HIM",
            "LOSERRR",
            "GET GOOD KawauchiWare",
            "SIT DOWN",
            "Killed Dog",
            "Sit nn",
            "EASY CLAP",
            "DOMINATED",
            "TRASH"
        };
        public static float lastHitmarkTime;
        public static Vector3 lastHitmarkPos;
        public static List<RagdollForceInfo> pendingRagdollForces = new List<RagdollForceInfo>();
        public static List<DamageLogEntry> activeDamageLogs = new List<DamageLogEntry>();
        public static float killEffectTime = -10f;
        public static float lookDirectionLength = 3f;

        public enum BoxType
        {
            None,
            Corners,
            Box2D,
            Box3D,
            FilledBox
        }

        public class ESPBox2
        {
            public Color Color;
            public Vector2[] Vertices;
        }

        public class ESPObj
        {
            public ESPObject Target;
            public object Object;
            public GameObject GObject;
            public VisualOptions Options;
            public ESPObj(ESPObject t, object o, GameObject go, VisualOptions opt)
            {
                Target = t;
                Object = o;
                GObject = go;
                Options = opt;
            }
        }

        public enum ESPObject
        {
            Player,
            Zombie,
            Item,
            Sentry,
            Bed,
            Flag,
            Vehicle,
            Storage,
            Airdrop,
            NPC,
            Farm,
            Resources
        }

        public enum Priority
        {
            None = 1,
            Friendly
        }

        public enum ShaderType
        {
            Lightening,
            WireFrame,
            Xray,
            Flat,
            None
        }

        public struct DamageIndicatorInfo
        {
            public float damage;
            public Vector3 worldPos;
            public float timeCreated;
            public bool isCritical;
            public Vector3 randomOffset;
        }

        public struct KillMessageInfo
        {
            public string message;
            public Vector3 worldPos;
            public float timeCreated;
        }

        public struct RagdollForceInfo
        {
            public Vector3 pos;
            public float applyTime;
        }

        public struct DamageLogEntry
        {
            public string text;
            public Color color;
            public float timeCreated;
            public bool isKill;
        }

        public void OnGUI()
        {
            if (VectorUtilities.ShouldRun())
            {
                if (!SpyUtilities.BeingSpied)
                {
                    DrawHitmarkers();
                    DrawKillMessages();
                    DrawDamageLogs();
                    DrawCrosshair();
                    DrawKillEffect();
                    DrawCustomCrosshair();
                    DrawScopeOverlay();
                    DrawTargetLock();
                }

                for (int i = 0; i < EObjects.Count; i++)
                {
                    ESPObj esp = EObjects[i];
                    if (!SpyUtilities.BeingSpied && esp.GObject != null && InScreenView(Camera.main.WorldToViewportPoint(esp.GObject.transform.position)) && esp.Options.Enabled && GetDistance(esp.GObject.transform.position) <= esp.Options.MaxDistance)
                    {
                        bool skip = false;
                        if (esp.Target == ESPObject.Player && ((SteamPlayer)esp.Object).player.life.isDead) skip = true;
                        if (esp.Target == ESPObject.Zombie && ((Zombie)esp.Object).isDead) skip = true;
                        if (esp.Target == ESPObject.Vehicle && ((InteractableVehicle)esp.Object).isDead) skip = true;
                        if (esp.Target == ESPObject.Vehicle && G.Settings.GlobalOptions.OnlyUnlocked && ((InteractableVehicle)esp.Object).isLocked) skip = true;
                        if (esp.Target == ESPObject.Farm && G.Settings.GlobalOptions.FullGrown && !((InteractableFarm)esp.Object).IsFullyGrown) skip = true;
                        if (esp.Target == ESPObject.Bed && G.Settings.GlobalOptions.OnlyUnclaimed && ((InteractableBed)esp.Object).isClaimed) skip = true;
                        if (esp.Target == ESPObject.Item && !IsItemWhitelisted((InteractableItem)esp.Object, G.Settings.GlobalOptions)) skip = true;

                        if (skip) continue;

                        string text = string.Format("<size={0}>", esp.Options.FontSize);
                        string outlinetext = string.Format("<size={0}>", esp.Options.FontSize);
                        Color32 boxColor = C.GetColor("Box_Color");
                        Color32 espColor = C.GetColor(Enum.GetName(typeof(ESPObject), esp.Target) + "_ESP");

                        if (esp.Options.Distance)
                        {
                            float dist = GetDistance(esp.GObject.transform.position);
                            if (dist >= 0f && dist < 50f)
                            {
                                float t = Mathf.InverseLerp(0f, 50f, dist);
                                string hex = ColorUtility.ToHtmlStringRGB(Color.Lerp(Color.red, Color.red, t));
                                text += string.Format("<color=white>[</color><color=#{0}>{1}</color><color=white>]</color>", hex, dist);
                                outlinetext += string.Format("[{0}]", dist);
                            }
                            else if (dist >= 50f && dist < 300f)
                            {
                                float t = Mathf.InverseLerp(50f, 300f, dist);
                                string hex = ColorUtility.ToHtmlStringRGB(Color.Lerp(Color.red, Color.yellow, t));
                                text += string.Format("<color=white>[</color><color=#{0}>{1}</color><color=white>]</color>", hex, dist);
                                outlinetext += string.Format("[{0}]", dist);
                            }
                            else if (dist >= 300f)
                            {
                                float t = Mathf.InverseLerp(300f, 1000f, dist);
                                string hex = ColorUtility.ToHtmlStringRGB(Color.Lerp(Color.yellow, Color.green, t));
                                text += string.Format("<color=white>[</color><color=#{0}>{1}</color><color=white>]</color>", hex, dist);
                                outlinetext += string.Format("[{0}]", dist);
                            }
                        }

                        Vector3 screenPos = Camera.main.WorldToScreenPoint(esp.GObject.transform.position);
                        if (screenPos.z >= 0f)
                        {
                            screenPos.y = Screen.height - screenPos.y;

                            switch (esp.Target)
                            {
                                case ESPObject.Player:
                                    {
                                        Player p = ((SteamPlayer)esp.Object).player;
                                        if (GetPriority(((SteamPlayer)esp.Object).playerID.steamID.m_SteamID) == Priority.Friendly || PlayersTab.IsFriendly(p))
                                            espColor = C.GetColor("Friendly_Player_ESP");

                                        if (esp.Options.Name)
                                        {
                                            text += ((SteamPlayer)esp.Object).playerID.characterName;
                                            outlinetext += ((SteamPlayer)esp.Object).playerID.characterName;
                                        }
                                        if (G.Settings.GlobalOptions.Weapon)
                                        {
                                            string weapon = p.equipment.asset != null ? p.equipment.asset.itemName : "None";
                                            text += "<color=white>\n" + weapon + "</color>";
                                            outlinetext += "\n" + weapon;
                                        }
                                        if (G.Settings.GlobalOptions.Skeleton || G.Settings.GlobalOptions.bool_0)
                                            DrawSkeleton(esp.GObject.transform, C.GetColor("Skeleton_Color"), G.Settings.GlobalOptions.bool_0);
                                        if (G.Settings.GlobalOptions.ShowLookDirection && esp.Options.Enabled && !SpyUtilities.BeingSpied)
                                            DrawLookDirection(p, espColor);
                                        if (G.Settings.GlobalOptions.PlayerTracers)
                                        {
                                            CSteamID sid = ((SteamPlayer)esp.Object).playerID.steamID;
                                            if (!PlayerHistory.ContainsKey(sid)) PlayerHistory[sid] = new List<Vector3>();
                                            List<Vector3> trail = PlayerHistory[sid];
                                            Vector3 pos = esp.GObject.transform.position;
                                            if (trail.Count == 0 || Vector3.Distance(trail[trail.Count - 1], pos) > 0.5f)
                                            {
                                                trail.Add(pos);
                                                if (trail.Count > 50) trail.RemoveAt(0);
                                            }
                                            GL.PushMatrix();
                                            GL.Begin(GL.LINES);
                                            Managed.DrawMaterial.SetPass(0);
                                            GL.Color(espColor);
                                            for (int j = 0; j < trail.Count - 1; j++)
                                            {
                                                Vector3 a = Camera.main.WorldToScreenPoint(trail[j]);
                                                Vector3 b = Camera.main.WorldToScreenPoint(trail[j + 1]);
                                                if (a.z > 0f && b.z > 0f)
                                                {
                                                    a.y = Screen.height - a.y;
                                                    b.y = Screen.height - b.y;
                                                    GL.Vertex3(a.x, a.y, 0f);
                                                    GL.Vertex3(b.x, b.y, 0f);
                                                }
                                            }
                                            GL.End();
                                            GL.PopMatrix();
                                        }
                                        break;
                                    }
                                case ESPObject.Zombie:
                                    if (esp.Options.Name)
                                    {
                                        text += "Zombie";
                                        outlinetext += "Zombie";
                                        if (((Zombie)esp.Object).isBoss)
                                        {
                                            text += "Mega Zombie";
                                            outlinetext += "Mega Zombie";
                                        }
                                    }
                                    break;
                                case ESPObject.Item:
                                    if (esp.Options.Name)
                                    {
                                        text += ((InteractableItem)esp.Object).asset.itemName;
                                        outlinetext += ((InteractableItem)esp.Object).asset.itemName;
                                    }
                                    break;
                                case ESPObject.Bed:
                                    if (esp.Options.Name)
                                    {
                                        text += Enum.GetName(typeof(ESPObject), esp.Target);
                                        outlinetext += Enum.GetName(typeof(ESPObject), esp.Target);
                                    }
                                    if (G.Settings.GlobalOptions.Claimed)
                                    {
                                        if (((InteractableBed)esp.Object).isClaimed)
                                        {
                                            text += "<color=white>\nClaimed</color>";
                                            outlinetext += "\nClaimed";
                                        }
                                        else
                                        {
                                            text += "<color=white>\n</color><color=ff5a00>Unclaimed</color>";
                                            outlinetext += "\nUnclaimed";
                                        }
                                    }
                                    if (G.Settings.GlobalOptions.BedOwner)
                                    {
                                        foreach (SteamPlayer sp in Provider.clients)
                                        {
                                            if (((InteractableBed)esp.Object).owner == sp.playerID.steamID)
                                            {
                                                text += "<color=white>\n" + sp.playerID.characterName + "</color>";
                                                outlinetext += "\n" + sp.playerID.characterName;
                                                break;
                                            }
                                        }
                                    }
                                    break;
                                case ESPObject.Vehicle:
                                    if (esp.Options.Name)
                                    {
                                        text += ((InteractableVehicle)esp.Object).asset.vehicleName;
                                        outlinetext += ((InteractableVehicle)esp.Object).asset.vehicleName;
                                    }
                                    if (G.Settings.GlobalOptions.VehicleLocked)
                                    {
                                        if (((InteractableVehicle)esp.Object).isLocked)
                                        {
                                            text += "<color=white>\nLocked</color>";
                                            outlinetext += "\nLocked";
                                        }
                                        else
                                        {
                                            text += "<color=white>\n</color><color=ff5a00>Unlocked</color>";
                                            outlinetext += "\nUnlocked";
                                        }
                                    }
                                    break;
                                case ESPObject.Storage:
                                    {
                                        BarricadeData bdata = null;
                                        if (esp.Options.Name || G.Settings.GlobalOptions.ShowLocked || G.Settings.GlobalOptions.StorageOwner)
                                        {
                                            try
                                            {
                                                byte x, y;
                                                ushort plant, index;
                                                BarricadeRegion region;
                                                if (BarricadeManager.tryGetInfo(((InteractableStorage)esp.Object).transform, out x, out y, out plant, out index, out region))
                                                {
                                                    bdata = region.barricades[index];
                                                }
                                            }
                                            catch { }
                                        }
                                        if (esp.Options.Name)
                                        {
                                            string name = "Storage";
                                            if (bdata != null) name = bdata.barricade.asset.name.Replace("_", " ");
                                            text += name;
                                            outlinetext += name;
                                        }
                                        if (G.Settings.GlobalOptions.ShowLocked)
                                        {
                                            if (bdata != null)
                                            {
                                                if (!bdata.barricade.asset.isLocked)
                                                {
                                                    text += "<color=white>\n</color><color=ff5a00>Unlocked</color>";
                                                    outlinetext += "\nUnlocked";
                                                }
                                                else
                                                {
                                                    text += "<color=white>\nLocked</color>";
                                                    outlinetext += "\nLocked";
                                                }
                                            }
                                            else
                                            {
                                                text += "<color=white>\nUnknown</color>";
                                                outlinetext += "\nUnknown";
                                            }
                                        }
                                        if (G.Settings.GlobalOptions.StorageOwner && bdata != null)
                                        {
                                            foreach (SteamPlayer sp in Provider.clients)
                                            {
                                                if (bdata.owner == sp.playerID.steamID.m_SteamID)
                                                {
                                                    text += "<color=white>\n" + sp.playerID.characterName + "</color>";
                                                    outlinetext += "\n" + sp.playerID.characterName;
                                                    break;
                                                }
                                            }
                                        }
                                        break;
                                    }
                                default:
                                    if (esp.Options.Name)
                                    {
                                        text += Enum.GetName(typeof(ESPObject), esp.Target);
                                        outlinetext += Enum.GetName(typeof(ESPObject), esp.Target);
                                    }
                                    break;
                            }
                            text += "</size>";
                            outlinetext += "</size>";
                            if (!string.IsNullOrEmpty(text))
                            {
                                DrawLabel(null, LabelLocation.Center, new Vector2(screenPos.x, screenPos.y), text, espColor, Color.black, 3, outlinetext, esp.Options.FontSize);
                            }
                            switch (esp.Options.BoxType)
                            {
                                case BoxType.None: break;
                                case BoxType.Corners:
                                    {
                                        Bounds bnd;
                                        if (esp.Target != ESPObject.Player)
                                            bnd = esp.GObject.GetComponent<Collider>().bounds;
                                        else
                                            bnd = new Bounds(esp.GObject.transform.position + new Vector3(0f, 1.1f, 0f), esp.GObject.transform.localScale + new Vector3(0f, 0.95f, 0f));
                                        PrepareRectangleCorners(GetRectangleLines(Camera.main, bnd), boxColor, GetDistance(esp.GObject.transform.position));
                                        break;
                                    }
                                case BoxType.Box2D:
                                    {
                                        Bounds bnd;
                                        if (esp.Target != ESPObject.Player)
                                            bnd = esp.GObject.GetComponent<Collider>().bounds;
                                        else
                                            bnd = new Bounds(esp.GObject.transform.position + new Vector3(0f, 1.1f, 0f), esp.GObject.transform.localScale + new Vector3(0f, 0.95f, 0f));
                                        PrepareRectangleLines(GetRectangleLines(Camera.main, bnd), boxColor);
                                        break;
                                    }
                                case BoxType.Box3D:
                                    {
                                        Bounds bnd;
                                        if (esp.Target != ESPObject.Player)
                                            bnd = esp.GObject.GetComponent<Collider>().bounds;
                                        else
                                            bnd = new Bounds(esp.GObject.transform.position + new Vector3(0f, 1.1f, 0f), esp.GObject.transform.localScale + new Vector3(0f, 0.95f, 0f));
                                        Draw3DBox(bnd, boxColor);
                                        break;
                                    }
                                case BoxType.FilledBox:
                                    {
                                        Bounds bnd;
                                        if (esp.Target != ESPObject.Player)
                                            bnd = esp.GObject.GetComponent<Collider>().bounds;
                                        else
                                            bnd = new Bounds(esp.GObject.transform.position + new Vector3(0f, 1.1f, 0f), esp.GObject.transform.localScale + new Vector3(0f, 0.95f, 0f));
                                        Vector2[] rects = GetRectangleLines(Camera.main, bnd);
                                        PrepareRectangleLines(rects, boxColor);
                                        DrawStripedRectangle(rects, C.GetColor("FilledBox_Color"));
                                        break;
                                    }
                            }
                        }
                    }
                    else
                    {
                        Highlighter hl = esp.GObject.GetComponent<Highlighter>();
                        if (hl != null) hl.ConstantOffImmediate();
                        RemoveShaders(esp.GObject);
                    }
                }

                GL.PushMatrix();
                GL.Begin(GL.LINES);
                while (DrawBuffer2.Count > 0)
                {
                    ESPBox2 eb = DrawBuffer2.Dequeue();
                    GL.Color(eb.Color);
                    Vector2[] verts = eb.Vertices;
                    bool valid = true;
                    for (int j = 0; j < verts.Length - 1; j++)
                    {
                        if (Vector2.Distance(verts[j + 1], verts[j]) > Screen.width / 2f)
                        {
                            valid = false;
                            break;
                        }
                    }
                    if (valid)
                    {
                        for (int j = 0; j < verts.Length; j++)
                            GL.Vertex3(verts[j].x, verts[j].y, 0f);
                    }
                }
                GL.End();
                GL.PopMatrix();

                Highlighter hlSelf = Player.player?.gameObject?.GetComponent<Highlighter>();
                if (hlSelf != null) hlSelf.ConstantOffImmediate();
            }
        }

        public static bool IsItemWhitelisted(InteractableItem item, OtherOptions opt)
        {
            return !opt.filterItems ||
                   (opt.allowGun && item.asset is ItemGunAsset) ||
                   (opt.allowBackpack && item.asset is ItemBackpackAsset) ||
                   (opt.allowAmmo && (item.asset is ItemMagazineAsset || item.asset is ItemCaliberAsset)) ||
                   (opt.allowAttachments && (item.asset is ItemBarrelAsset || item.asset is ItemOpticAsset)) ||
                   (opt.allowClothing && item.asset is ItemClothingAsset) ||
                   (opt.allowFuel && item.asset is ItemFuelAsset) ||
                   (opt.allowMedical && item.asset is ItemMedicalAsset) ||
                   (opt.allowMelee && item.asset is ItemMeleeAsset) ||
                   (opt.allowThrowable && item.asset is ItemThrowableAsset) ||
                   (opt.allowFoodWater && (item.asset is ItemFoodAsset || item.asset is ItemWaterAsset)) ||
                   (opt.allowExtra && (!(item.asset is ItemGunAsset) && !(item.asset is ItemBackpackAsset) && !(item.asset is ItemMagazineAsset) && !(item.asset is ItemCaliberAsset) && !(item.asset is ItemBarrelAsset) && !(item.asset is ItemOpticAsset) && !(item.asset is ItemClothingAsset) && !(item.asset is ItemFuelAsset) && !(item.asset is ItemMedicalAsset) && !(item.asset is ItemMeleeAsset) && !(item.asset is ItemThrowableAsset) && !(item.asset is ItemFoodAsset) && !(item.asset is ItemWaterAsset)));
        }

        public static Vector2[] GetRectangleLines(Camera cam, Bounds b)
        {
            Vector3[] corners = new Vector3[]
            {
                cam.WorldToScreenPoint(new Vector3(b.center.x + b.extents.x, b.center.y + b.extents.y, b.center.z + b.extents.z)),
                cam.WorldToScreenPoint(new Vector3(b.center.x + b.extents.x, b.center.y + b.extents.y, b.center.z - b.extents.z)),
                cam.WorldToScreenPoint(new Vector3(b.center.x + b.extents.x, b.center.y - b.extents.y, b.center.z + b.extents.z)),
                cam.WorldToScreenPoint(new Vector3(b.center.x + b.extents.x, b.center.y - b.extents.y, b.center.z - b.extents.z)),
                cam.WorldToScreenPoint(new Vector3(b.center.x - b.extents.x, b.center.y + b.extents.y, b.center.z + b.extents.z)),
                cam.WorldToScreenPoint(new Vector3(b.center.x - b.extents.x, b.center.y + b.extents.y, b.center.z - b.extents.z)),
                cam.WorldToScreenPoint(new Vector3(b.center.x - b.extents.x, b.center.y - b.extents.y, b.center.z + b.extents.z)),
                cam.WorldToScreenPoint(new Vector3(b.center.x - b.extents.x, b.center.y - b.extents.y, b.center.z - b.extents.z))
            };
            for (int i = 0; i < corners.Length; i++)
                corners[i].y = Screen.height - corners[i].y;
            Vector3 min = corners[0];
            Vector3 max = corners[0];
            foreach (Vector3 v in corners)
            {
                min.x = Mathf.Min(min.x, v.x);
                min.y = Mathf.Min(min.y, v.y);
                max.x = Mathf.Max(max.x, v.x);
                max.y = Mathf.Max(max.y, v.y);
            }
            return new Vector2[]
            {
                new Vector2(min.x, min.y),
                new Vector2(max.x, min.y),
                new Vector2(min.x, max.y),
                new Vector2(max.x, max.y)
            };
        }

        public static Vector2[] GetRectangleLines(Camera cam, Rect r)
        {
            return new Vector2[]
            {
                new Vector2(r.x, r.y),
                new Vector2(r.x + r.width, r.y),
                new Vector2(r.x, r.y + r.height),
                new Vector2(r.x + r.width, r.y + r.height)
            };
        }

        public static void PrepareRectangleLines(Vector2[] nvectors, Color c)
        {
            DrawBuffer2.Enqueue(new ESPBox2
            {
                Color = c,
                Vertices = new Vector2[]
                {
                    nvectors[0], nvectors[1],
                    nvectors[1], nvectors[3],
                    nvectors[3], nvectors[2],
                    nvectors[2], nvectors[0]
                }
            });
        }

        public static void PrepareRectangleCorners(Vector2[] nvectors, Color c, float distance)
        {
            float len = 15f;
            float sz = len / (distance * 0.1f);
            DrawBuffer2.Enqueue(new ESPBox2
            {
                Color = c,
                Vertices = new Vector2[]
                {
                    nvectors[0], new Vector2(nvectors[0].x + sz, nvectors[0].y),
                    nvectors[0], new Vector2(nvectors[0].x, nvectors[0].y + sz),
                    nvectors[1], new Vector2(nvectors[1].x - sz, nvectors[1].y),
                    nvectors[1], new Vector2(nvectors[1].x, nvectors[1].y + sz),
                    nvectors[3], new Vector2(nvectors[3].x - sz, nvectors[3].y),
                    nvectors[3], new Vector2(nvectors[3].x, nvectors[3].y - sz),
                    nvectors[2], new Vector2(nvectors[2].x + sz, nvectors[2].y),
                    nvectors[2], new Vector2(nvectors[2].x, nvectors[2].y - sz)
                }
            });
        }

        public static void DrawColorCorners(Rect rect, Color c, int thickness = 1)
        {
            GUI.skin = Asset.Skin;
            Color origBg = GUI.backgroundColor;
            float corner = rect.width / 4f;
            if (corner > 25f) corner = 25f;
            if (corner < 5f) corner = 5f;
            int th = thickness + 2;
            GUI.backgroundColor = Color.black;
            GUI.Button(new Rect(rect.x - 1, rect.y - 1, corner + 2, th), " ", textumonoyle);
            GUI.Button(new Rect(rect.x - 1, rect.y - 1, th, corner + 2), " ", textumonoyle);
            GUI.Button(new Rect(rect.xMax - corner - 1, rect.y - 1, corner + 2, th), " ", textumonoyle);
            GUI.Button(new Rect(rect.xMax - 1, rect.y - 1, th, corner + 2), " ", textumonoyle);
            GUI.Button(new Rect(rect.xMax - corner - 1, rect.yMax - 1, corner + 2, th), " ", textumonoyle);
            GUI.Button(new Rect(rect.xMax - 1, rect.yMax - corner - 1, th, corner + 2), " ", textumonoyle);
            GUI.Button(new Rect(rect.x - 1, rect.yMax - 1, corner + 2, th), " ", textumonoyle);
            GUI.Button(new Rect(rect.x - 1, rect.yMax - corner - 1, th, corner + 2), " ", textumonoyle);
            GUI.backgroundColor = c;
            GUI.Button(new Rect(rect.x, rect.y, corner, thickness), " ", textumonoyle);
            GUI.Button(new Rect(rect.x, rect.y, thickness, corner), " ", textumonoyle);
            GUI.Button(new Rect(rect.xMax - corner, rect.y, corner, thickness), " ", textumonoyle);
            GUI.Button(new Rect(rect.xMax, rect.y, thickness, corner), " ", textumonoyle);
            GUI.Button(new Rect(rect.xMax - corner, rect.yMax, corner, thickness), " ", textumonoyle);
            GUI.Button(new Rect(rect.xMax, rect.yMax - corner, thickness, corner), " ", textumonoyle);
            GUI.Button(new Rect(rect.x, rect.yMax, corner, thickness), " ", textumonoyle);
            GUI.Button(new Rect(rect.x, rect.yMax - corner, thickness, corner), " ", textumonoyle);
            GUI.backgroundColor = origBg;
        }

        public static void DrawColorBox(Color color, Rect Pos, int thinkness = 1)
        {
            GUI.skin = Asset.Skin;
            Color orig = GUI.backgroundColor;
            GUI.backgroundColor = color;
            GUI.Button(new Rect(Pos.x, Pos.y, Pos.width, thinkness), " ", textumonoyle);
            GUI.Button(new Rect(Pos.x + Pos.width, Pos.y, thinkness, Pos.height), " ", textumonoyle);
            GUI.Button(new Rect(Pos.x, Pos.y, thinkness, Pos.height), " ", textumonoyle);
            GUI.Button(new Rect(Pos.x, Pos.y + Pos.height, Pos.width, thinkness), " ", textumonoyle);
            GUI.backgroundColor = orig;
        }

        public static void DrawFilledRectangle(Vector2[] nvectors, Color c, Color outlineColor)
        {
            Vector2 topleft = nvectors[0];
            Vector2 bottomright = nvectors[3];
            float w = bottomright.x - topleft.x;
            float h = bottomright.y - topleft.y;
            if (w > 0f && h > 0f)
            {
                Rect r = new Rect(topleft.x, topleft.y, w, h);
                GUI.color = c;
                GUI.DrawTexture(r, StripedTexture);
                GUI.color = Color.white;
                DrawColorCorners(r, outlineColor, 2);
            }
        }

        public static void DrawFilledRectangle(Vector2 topleft, Vector2 bottomright, Color c, Color outlineColor)
        {
            float w = bottomright.x - topleft.x;
            float h = bottomright.y - topleft.y;
            if (w > 0f && h > 0f)
            {
                Rect r = new Rect(topleft.x, topleft.y, w, h);
                GUI.color = c;
                GUI.DrawTexture(r, StripedTexture);
                GUI.color = Color.white;
                DrawColorCorners(r, outlineColor, 2);
            }
        }

        public static Texture2D StripedTexture
        {
            get
            {
                if (_stripedTexture == null)
                {
                    int sz = 4;
                    _stripedTexture = new Texture2D(sz, sz);
                    _stripedTexture.wrapMode = TextureWrapMode.Repeat;
                    Color clear = new Color(0f, 0f, 0f, 0f);
                    Color stripe = new Color(1f, 1f, 1f, 0.5f);
                    for (int i = 0; i < sz; i++)
                        for (int j = 0; j < sz; j++)
                            _stripedTexture.SetPixel(i, j, (i == j || i == j + 1) ? stripe : clear);
                    _stripedTexture.Apply();
                }
                return _stripedTexture;
            }
        }

        public static void DrawStripedRectangle(Vector2[] nvectors, Color c)
        {
            Vector2 topleft = nvectors[0];
            Vector2 bottomright = nvectors[3];
            float w = bottomright.x - topleft.x;
            float h = bottomright.y - topleft.y;
            if (w > 0f && h > 0f)
            {
                Rect r = new Rect(topleft.x, topleft.y, w, h);
                GUI.color = c;
                GUI.DrawTextureWithTexCoords(r, StripedTexture, new Rect(0f, 0f, w / StripedTexture.width, h / StripedTexture.height));
                GUI.color = Color.white;
            }
        }

        public static bool InScreenView(Vector3 scrnpt)
        {
            return scrnpt.z > 0f && scrnpt.x > 0f && scrnpt.x < 1f && scrnpt.y > 0f && scrnpt.y < 1f;
        }

        public static float GetDistance(Vector3 endpos)
        {
            return Vector3.Distance(Player.player.look.aim.position, endpos);
        }

        public static void DrawESPLabel2(Vector3 worldpos, Color textcolor, Color outlinecolor, string text, Texture texture, string outlinetext = null)
        {
            GUIContent cont = new GUIContent(text);
            if (outlinetext == null) outlinetext = text;
            GUIContent cont2 = new GUIContent(outlinetext);
            GUIStyle style = GUI.skin.label;
            style.alignment = TextAnchor.MiddleCenter;
            Vector2 sz = style.CalcSize(cont);
            Vector3 scr = Camera.main.WorldToScreenPoint(worldpos);
            scr.y = Screen.height - scr.y;
            if (scr.z >= 0f)
            {
                GUI.color = outlinecolor;
                GUI.Label(new Rect(scr.x - sz.x / 2f + 1, scr.y + 1, sz.x, sz.y), cont2, style);
                GUI.color = textcolor;
                GUI.Label(new Rect(scr.x - sz.x / 2f, scr.y, sz.x, sz.y), cont, style);
                GUI.color = Color.white;
                GUI.DrawTexture(new Rect(scr.x - sz.x / 2f - 20f - 5f, scr.y - 2.5f, 20f, 20f), texture);
                GUI.color = Main.GUIColor;
            }
        }

        public static void DrawESPLabel(Vector3 worldpos, Color textcolor, Color outlinecolor, string text, string outlinetext = null)
        {
            GUIContent cont = new GUIContent(text);
            if (outlinetext == null) outlinetext = text;
            GUIContent cont2 = new GUIContent(outlinetext);
            GUIStyle style = GUI.skin.label;
            style.alignment = TextAnchor.MiddleCenter;
            Vector2 sz = style.CalcSize(cont);
            Vector3 scr = Camera.main.WorldToScreenPoint(worldpos);
            scr.y = Screen.height - scr.y;
            if (scr.z >= 0f)
            {
                GUI.color = outlinecolor;
                GUI.Label(new Rect(scr.x - sz.x / 2f + 1, scr.y + 1, sz.x, sz.y), cont2, style);
                GUI.color = textcolor;
                GUI.Label(new Rect(scr.x - sz.x / 2f, scr.y, sz.x, sz.y), cont, style);
                GUI.color = Color.white;
                GUI.color = Main.GUIColor;
            }
        }

        public static void DrawSkeleton(Transform transform, Color color, bool is3D = false)
        {
            Transform[] children = transform.GetComponentsInChildren<Transform>();
            Vector3 skull = Vector3.zero, spine = Vector3.zero, rightShoulder = Vector3.zero, leftShoulder = Vector3.zero,
                    rightArm = Vector3.zero, leftArm = Vector3.zero, rightHand = Vector3.zero, leftHand = Vector3.zero,
                    leftHip = Vector3.zero, rightHip = Vector3.zero, leftFoot = Vector3.zero, rightFoot = Vector3.zero,
                    leftLeg = Vector3.zero, rightLeg = Vector3.zero;
            foreach (Transform t in children)
            {
                string name = t.name.Trim();
                if (name == "Skull") skull = t.position;
                else if (name == "Spine") spine = t.position;
                else if (name == "Right_Shoulder") rightShoulder = t.position;
                else if (name == "Left_Shoulder") leftShoulder = t.position;
                else if (name == "Right_Arm") rightArm = t.position;
                else if (name == "Left_Arm") leftArm = t.position;
                else if (name == "Right_Hand") rightHand = t.position;
                else if (name == "Left_Hand") leftHand = t.position;
                else if (name == "Left_Hip") leftHip = t.position;
                else if (name == "Right_Hip") rightHip = t.position;
                else if (name == "Left_Foot") leftFoot = t.position;
                else if (name == "Right_Foot") rightFoot = t.position;
                else if (name == "Left_Leg") leftLeg = t.position;
                else if (name == "Right_Leg") rightLeg = t.position;
            }

            if (is3D)
            {
                DrawBoneCylinder(skull, spine, 0.15f, color);
                DrawBoneCylinder(spine, leftShoulder, 0.12f, color);
                DrawBoneCylinder(spine, rightShoulder, 0.12f, color);
                DrawBoneCylinder(spine, leftHip, 0.12f, color);
                DrawBoneCylinder(spine, rightHip, 0.12f, color);
                DrawBoneCylinder(leftShoulder, leftArm, 0.1f, color);
                DrawBoneCylinder(leftArm, leftHand, 0.08f, color);
                DrawBoneCylinder(rightShoulder, rightArm, 0.1f, color);
                DrawBoneCylinder(rightArm, rightHand, 0.08f, color);
                DrawBoneCylinder(leftHip, leftLeg, 0.12f, color);
                DrawBoneCylinder(leftLeg, leftFoot, 0.1f, color);
                DrawBoneCylinder(rightHip, rightLeg, 0.12f, color);
                DrawBoneCylinder(rightLeg, rightFoot, 0.1f, color);
            }
            else if (G.Settings.GlobalOptions.Skeleton)
            {
                skull = Camera.main.WorldToScreenPoint(skull); skull.y = Screen.height - skull.y;
                spine = Camera.main.WorldToScreenPoint(spine); spine.y = Screen.height - spine.y;
                rightShoulder = Camera.main.WorldToScreenPoint(rightShoulder); rightShoulder.y = Screen.height - rightShoulder.y;
                leftShoulder = Camera.main.WorldToScreenPoint(leftShoulder); leftShoulder.y = Screen.height - leftShoulder.y;
                rightArm = Camera.main.WorldToScreenPoint(rightArm); rightArm.y = Screen.height - rightArm.y;
                leftArm = Camera.main.WorldToScreenPoint(leftArm); leftArm.y = Screen.height - leftArm.y;
                rightHand = Camera.main.WorldToScreenPoint(rightHand); rightHand.y = Screen.height - rightHand.y;
                leftHand = Camera.main.WorldToScreenPoint(leftHand); leftHand.y = Screen.height - leftHand.y;
                leftHip = Camera.main.WorldToScreenPoint(leftHip); leftHip.y = Screen.height - leftHip.y;
                rightHip = Camera.main.WorldToScreenPoint(rightHip); rightHip.y = Screen.height - rightHip.y;
                leftFoot = Camera.main.WorldToScreenPoint(leftFoot); leftFoot.y = Screen.height - leftFoot.y;
                rightFoot = Camera.main.WorldToScreenPoint(rightFoot); rightFoot.y = Screen.height - rightFoot.y;
                leftLeg = Camera.main.WorldToScreenPoint(leftLeg); leftLeg.y = Screen.height - leftLeg.y;
                rightLeg = Camera.main.WorldToScreenPoint(rightLeg); rightLeg.y = Screen.height - rightLeg.y;

                GL.PushMatrix();
                GL.Begin(GL.LINES);
                Managed.DrawMaterial.SetPass(0);
                GL.Color(color);
                GL.Vertex3(skull.x, skull.y, 0f); GL.Vertex3(spine.x, spine.y, 0f);
                GL.Vertex3(rightShoulder.x, rightShoulder.y, 0f); GL.Vertex3(leftShoulder.x, leftShoulder.y, 0f);
                GL.Vertex3(spine.x, spine.y, 0f); GL.Vertex3(leftShoulder.x, leftShoulder.y, 0f);
                GL.Vertex3(spine.x, spine.y, 0f); GL.Vertex3(rightShoulder.x, rightShoulder.y, 0f);
                GL.Vertex3(rightShoulder.x, rightShoulder.y, 0f); GL.Vertex3(rightArm.x, rightArm.y, 0f);
                GL.Vertex3(rightArm.x, rightArm.y, 0f); GL.Vertex3(rightHand.x, rightHand.y, 0f);
                GL.Vertex3(leftShoulder.x, leftShoulder.y, 0f); GL.Vertex3(leftArm.x, leftArm.y, 0f);
                GL.Vertex3(leftArm.x, leftArm.y, 0f); GL.Vertex3(leftHand.x, leftHand.y, 0f);
                GL.Vertex3(spine.x, spine.y, 0f); GL.Vertex3(rightHip.x, rightHip.y, 0f);
                GL.Vertex3(spine.x, spine.y, 0f); GL.Vertex3(leftHip.x, leftHip.y, 0f);
                GL.Vertex3(rightHip.x, rightHip.y, 0f); GL.Vertex3(leftHip.x, leftHip.y, 0f);
                GL.Vertex3(rightHip.x, rightHip.y, 0f); GL.Vertex3(rightLeg.x, rightLeg.y, 0f);
                GL.Vertex3(rightLeg.x, rightLeg.y, 0f); GL.Vertex3(rightFoot.x, rightFoot.y, 0f);
                GL.Vertex3(leftHip.x, leftHip.y, 0f); GL.Vertex3(leftLeg.x, leftLeg.y, 0f);
                GL.Vertex3(leftLeg.x, leftLeg.y, 0f); GL.Vertex3(leftFoot.x, leftFoot.y, 0f);
                GL.End();
                GL.PopMatrix();
            }
        }

        public static void DrawBoneCylinder(Vector3 start, Vector3 end, float radius, Color color)
        {
            Vector3 dir = (end - start).normalized;
            if (dir == Vector3.zero) return;
            Vector3 up = Vector3.Cross(dir, Vector3.up).normalized;
            if (up == Vector3.zero) up = Vector3.Cross(dir, Vector3.forward).normalized;
            Vector3 right = Vector3.Cross(up, dir).normalized;
            up *= radius;
            right *= radius;
            int sides = 8;
            Vector3[] startPoints = new Vector3[sides];
            Vector3[] endPoints = new Vector3[sides];
            for (int i = 0; i < sides; i++)
            {
                float ang = i * Mathf.PI * 2f / sides;
                Vector3 off = up * Mathf.Cos(ang) + right * Mathf.Sin(ang);
                startPoints[i] = start + off;
                endPoints[i] = end + off;
            }
            Vector3[] startScr = new Vector3[sides];
            Vector3[] endScr = new Vector3[sides];
            for (int i = 0; i < sides; i++)
            {
                startScr[i] = Camera.main.WorldToScreenPoint(startPoints[i]);
                startScr[i].y = Screen.height - startScr[i].y;
                endScr[i] = Camera.main.WorldToScreenPoint(endPoints[i]);
                endScr[i].y = Screen.height - endScr[i].y;
                if (startScr[i].z < 0f || endScr[i].z < 0f) return;
            }
            GL.PushMatrix();
            GL.Begin(GL.LINES);
            Managed.DrawMaterial.SetPass(0);
            GL.Color(color);
            for (int i = 0; i < sides; i++)
            {
                int next = (i + 1) % sides;
                GL.Vertex3(startScr[i].x, startScr[i].y, 0f);
                GL.Vertex3(startScr[next].x, startScr[next].y, 0f);
                GL.Vertex3(endScr[i].x, endScr[i].y, 0f);
                GL.Vertex3(endScr[next].x, endScr[next].y, 0f);
                GL.Vertex3(startScr[i].x, startScr[i].y, 0f);
                GL.Vertex3(endScr[i].x, endScr[i].y, 0f);
            }
            GL.End();
            GL.PopMatrix();
        }

        public static void Draw3DBox(Bounds b, Color color)
        {
            Vector3[] corners = new Vector3[]
            {
                Camera.main.WorldToScreenPoint(new Vector3(b.center.x + b.extents.x, b.center.y + b.extents.y, b.center.z + b.extents.z)),
                Camera.main.WorldToScreenPoint(new Vector3(b.center.x + b.extents.x, b.center.y + b.extents.y, b.center.z - b.extents.z)),
                Camera.main.WorldToScreenPoint(new Vector3(b.center.x + b.extents.x, b.center.y - b.extents.y, b.center.z + b.extents.z)),
                Camera.main.WorldToScreenPoint(new Vector3(b.center.x + b.extents.x, b.center.y - b.extents.y, b.center.z - b.extents.z)),
                Camera.main.WorldToScreenPoint(new Vector3(b.center.x - b.extents.x, b.center.y + b.extents.y, b.center.z + b.extents.z)),
                Camera.main.WorldToScreenPoint(new Vector3(b.center.x - b.extents.x, b.center.y + b.extents.y, b.center.z - b.extents.z)),
                Camera.main.WorldToScreenPoint(new Vector3(b.center.x - b.extents.x, b.center.y - b.extents.y, b.center.z + b.extents.z)),
                Camera.main.WorldToScreenPoint(new Vector3(b.center.x - b.extents.x, b.center.y - b.extents.y, b.center.z - b.extents.z))
            };
            for (int i = 0; i < corners.Length; i++) corners[i].y = Screen.height - corners[i].y;
            GL.PushMatrix();
            GL.Begin(GL.LINES);
            Managed.DrawMaterial.SetPass(0);
            GL.Color(color);
            GL.Vertex3(corners[0].x, corners[0].y, 0f); GL.Vertex3(corners[1].x, corners[1].y, 0f);
            GL.Vertex3(corners[1].x, corners[1].y, 0f); GL.Vertex3(corners[5].x, corners[5].y, 0f);
            GL.Vertex3(corners[5].x, corners[5].y, 0f); GL.Vertex3(corners[4].x, corners[4].y, 0f);
            GL.Vertex3(corners[4].x, corners[4].y, 0f); GL.Vertex3(corners[0].x, corners[0].y, 0f);
            GL.Vertex3(corners[2].x, corners[2].y, 0f); GL.Vertex3(corners[3].x, corners[3].y, 0f);
            GL.Vertex3(corners[3].x, corners[3].y, 0f); GL.Vertex3(corners[7].x, corners[7].y, 0f);
            GL.Vertex3(corners[7].x, corners[7].y, 0f); GL.Vertex3(corners[6].x, corners[6].y, 0f);
            GL.Vertex3(corners[6].x, corners[6].y, 0f); GL.Vertex3(corners[2].x, corners[2].y, 0f);
            GL.Vertex3(corners[0].x, corners[0].y, 0f); GL.Vertex3(corners[3].x, corners[3].y, 0f);
            GL.Vertex3(corners[1].x, corners[1].y, 0f); GL.Vertex3(corners[7].x, corners[7].y, 0f);
            GL.Vertex3(corners[5].x, corners[5].y, 0f); GL.Vertex3(corners[6].x, corners[6].y, 0f);
            GL.Vertex3(corners[4].x, corners[4].y, 0f); GL.Vertex3(corners[2].x, corners[2].y, 0f);
            GL.End();
            GL.PopMatrix();
        }

        public static Priority GetPriority(ulong id)
        {
            return G.Settings.Priority.TryGetValue(id, out Priority p) ? p : Priority.None;
        }

        public static void ApplyChams(ESPObj gameObject, Color vis, Color invis)
        {
            switch (gameObject.Options.ChamType)
            {
                case ShaderType.Lightening: Lightening(gameObject.GObject); break;
                case ShaderType.WireFrame: WireFrame(gameObject.GObject); break;
                case ShaderType.Xray: XRay(gameObject.GObject, gameObject.Target); break;
                case ShaderType.Flat: Chams(gameObject.GObject, vis, invis); break;
                default: RemoveShaders(gameObject.GObject); break;
            }
        }

        public static void Chams(GameObject pgo, Color32 VisibleColor, Color32 OccludedColor)
        {
            Shader sh = Asset.Shaders["Chams"];
            if (sh == null) return;
            Renderer[] rends = pgo.GetComponentsInChildren<Renderer>();
            foreach (Renderer r in rends)
            {
                if (r is ParticleSystemRenderer) continue;
                foreach (Material m in r.materials)
                {
                    m.shader = sh;
                    m.SetColor("_ColorVisible", VisibleColor);
                    m.SetColor("_ColorBehind", OccludedColor);
                }
            }
        }

        public static void WireFrame(GameObject pgo)
        {
            Shader sh = Asset.Shaders["WireFrame"];
            if (sh == null) return;
            Renderer[] rends = pgo.GetComponentsInChildren<Renderer>();
            foreach (Renderer r in rends)
            {
                if (r is ParticleSystemRenderer) continue;
                foreach (Material m in r.materials)
                {
                    m.shader = sh;
                    m.SetFloat("_WireThickness", 100f);
                    m.SetVector("_WireColor", new Vector4(0f, 1f, 0f, 1f));
                    m.SetVector("_BaseColor", new Vector4(0f, 0f, 0f, 0f));
                }
            }
        }

        public static void Lightening(GameObject pgo)
        {
            Shader sh = Asset.Shaders["Lightening"];
            if (sh == null) return;
            Renderer[] rends = pgo.GetComponentsInChildren<Renderer>();
            foreach (Renderer r in rends)
            {
                if (r is ParticleSystemRenderer) continue;
                foreach (Material m in r.materials)
                {
                    m.shader = sh;
                    m.SetTexture("_LightningTex", Asset.Lightening2);
                    Asset.Lightening2.wrapMode = TextureWrapMode.Repeat;
                }
            }
        }

        public static void XRay(GameObject go, ESPObject espobj)
        {
            if (espobj != ESPObject.Player)
            {
                Shader sh = Asset.Shaders["XRay"];
                if (sh == null) return;
                Renderer[] rends = go.GetComponentsInChildren<Renderer>();
                foreach (Renderer r in rends)
                {
                    if (r is ParticleSystemRenderer) continue;
                    foreach (Material m in r.materials) m.shader = sh;
                }
            }
            else
            {
                HighlighterTool.unhighlight(go.transform);
                Renderer[] rends = go.GetComponentsInChildren<Renderer>();
                foreach (Renderer r in rends)
                {
                    if (r.material.name == "KawauchiWare") continue;
                    Shader sh = Asset.Shaders["XRay"];
                    if (sh != null) r.material.shader = sh;
                }
            }
        }

        public static void RemoveShaders(GameObject pgo)
        {
            Shader standard = Shader.Find("Standard");
            Shader clothes = Shader.Find("Standard/Clothes");
            if (standard == null || clothes == null) return;
            Renderer[] rends = pgo.GetComponentsInChildren<Renderer>();
            foreach (Renderer r in rends)
            {
                foreach (Material m in r.materials)
                {
                    if (m.shader != standard && m.shader != clothes)
                    {
                        string n = m.name;
                        if (n.Contains("Clothes") || n.Contains("Hair") || n.Contains("Skin") || n.Contains("Beard") || n.Contains("Hat") || n.Contains("Backpack") || n.Contains("Vest") || n.Contains("Shirt") || n.Contains("Pants") || n.Contains("Glasses") || n.Contains("Mask"))
                            m.shader = clothes;
                        else
                            m.shader = standard;
                    }
                }
            }
        }

        public static IEnumerator ESPUp()
        {
            while (true)
            {
                yield return new WaitForSeconds(0.1f);
            }
        }

        private static void DrawHitmarkers()
        {
            if (!G.Settings.GlobalOptions.Hitmarkers) return;
            float lifetime = 1.5f;
            float lift = 15f;
            float now = Time.time;
            for (int i = activeDamageIndicators.Count - 1; i >= 0; i--)
            {
                var info = activeDamageIndicators[i];
                float age = now - info.timeCreated;
                if (age > lifetime) activeDamageIndicators.RemoveAt(i);
                else
                {
                    Vector3 scr = Camera.main.WorldToScreenPoint(info.worldPos + info.randomOffset);
                    if (scr.z > 0f)
                    {
                        scr.y = Screen.height - scr.y;
                        scr.y -= age * lift;
                        scr.x += Mathf.Sin(age * 5f) * 10f;
                        float alpha = 1f - age / lifetime;
                        Color textColor = info.isCritical ? Color.red : Color.yellow;
                        textColor.a = alpha;
                        string text = string.Format("-{0}", Mathf.RoundToInt(info.damage));
                        GUIStyle style = new GUIStyle(GUI.skin.label);
                        style.fontSize = info.isCritical ? 24 : 18;
                        style.fontStyle = FontStyle.Bold;
                        style.alignment = TextAnchor.MiddleCenter;
                        style.normal.textColor = Color.black;
                        GUI.Label(new Rect(scr.x - 50f + 1, scr.y - 15f + 1, 100f, 30f), text, style);
                        GUI.Label(new Rect(scr.x - 50f - 1, scr.y - 15f - 1, 100f, 30f), text, style);
                        GUI.Label(new Rect(scr.x - 50f + 1, scr.y - 15f - 1, 100f, 30f), text, style);
                        GUI.Label(new Rect(scr.x - 50f - 1, scr.y - 15f + 1, 100f, 30f), text, style);
                        style.normal.textColor = textColor;
                        GUI.Label(new Rect(scr.x - 50f, scr.y - 15f, 100f, 30f), text, style);
                    }
                }
            }
        }

        private static void DrawKillMessages()
        {
            if (!G.Settings.GlobalOptions.KillMessages) return;
            float lifetime = 3f;
            float lift = 30f;
            float now = Time.time;
            for (int i = activeKillMessages.Count - 1; i >= 0; i--)
            {
                var msg = activeKillMessages[i];
                float age = now - msg.timeCreated;
                if (age > lifetime) activeKillMessages.RemoveAt(i);
                else
                {
                    Vector3 scr = Camera.main.WorldToScreenPoint(msg.worldPos);
                    if (scr.z > 0f)
                    {
                        scr.y = Screen.height - scr.y;
                        scr.y -= age * lift;
                        float alpha = 1f - age / lifetime;
                        Color textColor = G.Settings.SilentOptions.RGBFov ?
                            new Color(Misc.rgbFovColor.r / 255f, Misc.rgbFovColor.g / 255f, Misc.rgbFovColor.b / 255f, alpha) :
                            new Color(1f, 0f, 0f, alpha);
                        GUIStyle style = new GUIStyle(GUI.skin.label);
                        style.fontSize = 18;
                        style.fontStyle = FontStyle.Bold;
                        style.alignment = TextAnchor.MiddleCenter;
                        style.normal.textColor = Color.black;
                        Rect r = new Rect(scr.x - 100f, scr.y - 20f, 200f, 40f);
                        GUI.Label(new Rect(r.x + 1, r.y + 1, r.width, r.height), msg.message, style);
                        GUI.Label(new Rect(r.x - 1, r.y - 1, r.width, r.height), msg.message, style);
                        style.normal.textColor = textColor;
                        GUI.Label(r, msg.message, style);
                    }
                }
            }
        }

        private static void DrawDamageLogs()
        {
            if (!G.Settings.GlobalOptions.DamageLog) return;
            float lifetime = 6f;
            float y = 35f;
            float now = Time.time;
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 13;
            style.fontStyle = FontStyle.Bold;
            GUIStyle styleOutline = new GUIStyle(style);
            for (int i = activeDamageLogs.Count - 1; i >= 0; i--)
            {
                var entry = activeDamageLogs[i];
                float age = now - entry.timeCreated;
                if (age > lifetime) activeDamageLogs.RemoveAt(i);
                else
                {
                    float alpha = 1f - age / lifetime;
                    if (age < 0.15f) alpha = Mathf.Lerp(0f, 1f, age / 0.15f);
                    styleOutline.normal.textColor = new Color(0f, 0f, 0f, alpha * 0.8f);
                    GUI.Label(new Rect(11f, y + 1, 500f, 20f), entry.text, styleOutline);
                    GUI.Label(new Rect(9f, y - 1, 500f, 20f), entry.text, styleOutline);
                    style.fontSize = entry.isKill ? 15 : 13;
                    style.normal.textColor = new Color(entry.color.r, entry.color.g, entry.color.b, alpha);
                    GUI.Label(new Rect(10f, y, 500f, 20f), entry.text, style);
                    y += entry.isKill ? 22f : 18f;
                }
            }
        }

        private static void DrawKillEffect()
        {
            if (!G.Settings.GlobalOptions.KillEffect) return;
            float duration = 0.4f;
            float age = Time.time - killEffectTime;
            if (age <= duration)
            {
                float alpha = (1f - age / duration) * 0.3f;
                Color c = G.Settings.SilentOptions.RGBFov ?
                    new Color(Misc.rgbFovColor.r / 255f, Misc.rgbFovColor.g / 255f, Misc.rgbFovColor.b / 255f, alpha) :
                    new Color(1f, 0f, 0f, alpha);
                GUI.color = c;
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }
        }

        private static void DrawCrosshair()
        {
            if (!G.Settings.GlobalOptions.bool_1 || Player.player == null || Player.player.life.isDead) return;
            Color32 col = G.Settings.GlobalOptions.bool_1 ? Misc.rgbFovColor : new Color32(0, 255, 0, 255);
            Color c = new Color(col.r / 255f, col.g / 255f, col.b / 255f, 1f);
            Vector2 center = new Vector2(Screen.width / 2f, Screen.height / 2f);
            float size = 3f;
            DrawLine(center + new Vector2(size, 0f), center + new Vector2(size + 3f, 0f), c, 2f);
            DrawLine(center + new Vector2(-3f, 0f), center + new Vector2(-(size + 3f), 0f), c, 2f);
            DrawLine(center + new Vector2(0f, size), center + new Vector2(0f, size + 3f), c, 2f);
            DrawLine(center + new Vector2(0f, -3f), center + new Vector2(0f, -(size + 3f)), c, 2f);
        }

        private static void DrawCustomCrosshair()
        {
            if (!G.Settings.GlobalOptions.CustomCrosshair || Player.player == null || Player.player.life.isDead) return;
            Color32 col = G.Settings.GlobalOptions.bool_1 ? Misc.rgbFovColor : new Color32(0, 255, 0, 255);
            Color c = new Color(col.r / 255f, col.g / 255f, col.b / 255f, 1f);
            Vector2 center = new Vector2(Screen.width / 2f, Screen.height / 2f);
            float size = G.Settings.GlobalOptions.CrosshairSize;
            switch (G.Settings.GlobalOptions.CrosshairType)
            {
                case 0:
                    DrawLine(center + new Vector2(3f, 0f), center + new Vector2(3f + size, 0f), c, 2f);
                    DrawLine(center + new Vector2(-3f, 0f), center + new Vector2(-(3f + size), 0f), c, 2f);
                    DrawLine(center + new Vector2(0f, 3f), center + new Vector2(0f, 3f + size), c, 2f);
                    DrawLine(center + new Vector2(0f, -3f), center + new Vector2(0f, -(3f + size)), c, 2f);
                    break;
                case 1:
                    GUI.color = c;
                    GUI.DrawTexture(new Rect(center.x - size / 2f, center.y - size / 2f, size, size), Texture2D.whiteTexture);
                    GUI.color = Color.white;
                    break;
                case 2:
                    int sides = 24;
                    for (int i = 0; i < sides; i++)
                    {
                        float a1 = i * Mathf.PI * 2f / sides;
                        float a2 = (i + 1) * Mathf.PI * 2f / sides;
                        Vector2 p1 = center + new Vector2(Mathf.Cos(a1) * size, Mathf.Sin(a1) * size);
                        Vector2 p2 = center + new Vector2(Mathf.Cos(a2) * size, Mathf.Sin(a2) * size);
                        DrawLine(p1, p2, c, 1.5f);
                    }
                    break;
            }
        }

        private static void DrawScopeOverlay()
        {
            if (!G.Settings.MiscOptions.NoScopeOverlay || Player.player == null || Player.player.life.isDead) return;
            UseableGun gun = Player.player.equipment.useable as UseableGun;
            if (gun != null && gun.isAiming)
            {
                Color c = new Color(1f, 0.2f, 0.2f, 0.9f);
                Vector2 center = new Vector2(Screen.width / 2f, Screen.height / 2f);
                DrawLine(center + new Vector2(0f, -40f), center + new Vector2(0f, -5f), c, 1.5f);
                DrawLine(center + new Vector2(0f, 5f), center + new Vector2(0f, 40f), c, 1.5f);
                DrawLine(center + new Vector2(-40f, 0f), center + new Vector2(-5f, 0f), c, 1.5f);
                DrawLine(center + new Vector2(5f, 0f), center + new Vector2(40f, 0f), c, 1.5f);
                GUI.color = c;
                GUI.DrawTexture(new Rect(center.x - 1.5f, center.y - 1.5f, 3f, 3f), Texture2D.whiteTexture);
                GUI.color = Color.white;
                int sides = 32;
                float rad = 20f;
                Color inner = new Color(1f, 0.2f, 0.2f, 0.5f);
                for (int i = 0; i < sides; i++)
                {
                    float a1 = i * Mathf.PI * 2f / sides;
                    float a2 = (i + 1) * Mathf.PI * 2f / sides;
                    Vector2 p1 = center + new Vector2(Mathf.Cos(a1) * rad, Mathf.Sin(a1) * rad);
                    Vector2 p2 = center + new Vector2(Mathf.Cos(a2) * rad, Mathf.Sin(a2) * rad);
                    DrawLine(p1, p2, inner, 1f);
                }
            }
        }

        private static void DrawTargetLock()
        {
            if (!G.Settings.SilentOptions.Silent || !G.Settings.SilentOptions.DrawTargetLock || SilentUtilities.CurrentTarget == null || Player.player == null || Player.player.life.isDead) return;
            Camera cam = MainCamera.instance;
            if (cam == null) return;
            GameObject target = SilentUtilities.CurrentTarget;
            Player pl = target.GetComponent<Player>();
            Zombie zombie = target.GetComponentInParent<Zombie>();
            Vector3 pos = target.transform.position;
            if (pl != null)
            {
                if (pl.stance.stance == EPlayerStance.PRONE) pos += new Vector3(0f, 0.2f, 0f);
                else if (pl.stance.stance != EPlayerStance.CROUCH) pos += new Vector3(0f, 1f, 0f);
                else pos += new Vector3(0f, 0.6f, 0f);
            }
            else if (zombie != null) pos += new Vector3(0f, 1f, 0f);
            Color baseColor = Color.yellow;
            float time = Time.time;
            float pulse = Mathf.Sin(time * 3f) * 0.2f;
            float size = 1.3f * G.Settings.SilentOptions.TargetLockSize + pulse;
            int segments = 150;
            float phi = (1f + Mathf.Sqrt(5f)) / 2f;
            float inc = Mathf.PI * 2f * (1f - 1f / phi);
            float offset = time * 1.5f;
            Texture2D white = Texture2D.whiteTexture;
            Color orig = GUI.color;
            float thick = G.Settings.SilentOptions.TargetLockThickness;
            for (int i = 0; i < segments; i++)
            {
                float t = 1f - (float)i / (segments - 1) * 2f;
                float r = Mathf.Sqrt(1f - t * t);
                float ang = inc * i + offset;
                float x = Mathf.Cos(ang) * r;
                float z = Mathf.Sin(ang) * r;
                Vector3 point = pos + new Vector3(x, t, z) * size;
                Vector3 scr = cam.WorldToScreenPoint(point);
                if (scr.z > 0f)
                {
                    Vector2 screenPos = new Vector2(scr.x, Screen.height - scr.y);
                    float scale = Mathf.Clamp(150f / scr.z, 1f, 8f);
                    float w = scale * (thick / 2f);
                    w = Mathf.Clamp(w, 2f, 15f);
                    Color col = baseColor;
                    if (G.Settings.SilentOptions.TargetLockRGB)
                        col = Color.HSVToRGB((time * 0.5f + (float)i / segments) % 1f, 1f, 1f);
                    GUI.color = col;
                    GUI.DrawTexture(new Rect(screenPos.x - w / 2f, screenPos.y - w / 2f, w, w), white);
                }
            }
            GUI.color = orig;
        }

        private static void DrawLine(Vector2 a, Vector2 b, Color col, float thickness)
        {
            Vector2 dir = (b - a).normalized;
            float dist = Vector2.Distance(a, b);
            int steps = Mathf.CeilToInt(dist);
            for (int i = 0; i < steps; i += 2)
            {
                Vector2 p = a + dir * i;
                GUI.color = col;
                GUI.DrawTexture(new Rect(p.x - thickness / 2f, p.y - thickness / 2f, thickness, thickness), Texture2D.whiteTexture);
            }
            GUI.color = Color.white;
        }

        public static void DrawLookDirection(Player player, Color32 _)
        {
            if (player == null || player.look == null) return;
            Vector3 start = player.transform.position + Vector3.up * 1.8f;
            Vector3 dir = player.look.aim.forward;
            Vector3 end = start + dir * lookDirectionLength;
            Vector3 s = Camera.main.WorldToScreenPoint(start);
            Vector3 e = Camera.main.WorldToScreenPoint(end);
            if (s.z >= 0f && e.z >= 0f)
            {
                Color32 col = C.GetColor("LookDirection_Arrow");
                Color c = new Color(col.r / 255f, col.g / 255f, col.b / 255f, 0.8f);
                Vector2 a = new Vector2(s.x, Screen.height - s.y);
                Vector2 b = new Vector2(e.x, Screen.height - e.y);
                DrawLine(a, b, c, 2f);
                Vector2 norm = (b - a).normalized;
                Vector2 tip = b;
                Vector2 left = tip - norm * 8f + new Vector2(-norm.y, norm.x) * 4f;
                Vector2 right = tip - norm * 8f + new Vector2(norm.y, -norm.x) * 4f;
                DrawLine(tip, left, c, 2f);
                DrawLine(tip, right, c, 2f);
            }
        }

        public static void DrawLabel(Font Font, LabelLocation Location, Vector2 W2SVector, string Content, Color BorderColor, Color InnerColor, int BorderWidth, string outerContent = null, int fontSize = 12)
        {
            GUIContent cont = new GUIContent(Content);
            GUIStyle style = new GUIStyle { font = Font, fontSize = fontSize };
            Vector2 sz = style.CalcSize(cont);
            Rect r = new Rect(0, 0, sz.x, sz.y);
            switch (Location)
            {
                case LabelLocation.TopRight: r.x = W2SVector.x; r.y = W2SVector.y - sz.y; style.alignment = TextAnchor.UpperLeft; break;
                case LabelLocation.TopMiddle: r.x = W2SVector.x - sz.x / 2f; r.y = W2SVector.y - sz.y; style.alignment = TextAnchor.UpperCenter; break;
                case LabelLocation.TopLeft: r.x = W2SVector.x - sz.x; r.y = W2SVector.y - sz.y; style.alignment = TextAnchor.UpperRight; break;
                case LabelLocation.MiddleRight: r.x = W2SVector.x; r.y = W2SVector.y - sz.y / 2f; style.alignment = TextAnchor.MiddleLeft; break;
                case LabelLocation.Center: r.x = W2SVector.x - sz.x / 2f; r.y = W2SVector.y - sz.y / 2f; style.alignment = TextAnchor.MiddleCenter; break;
                case LabelLocation.MiddleLeft: r.x = W2SVector.x - sz.x; r.y = W2SVector.y - sz.y / 2f; style.alignment = TextAnchor.MiddleRight; break;
                case LabelLocation.BottomRight: r.x = W2SVector.x; r.y = W2SVector.y; style.alignment = TextAnchor.LowerLeft; break;
                case LabelLocation.BottomMiddle: r.x = W2SVector.x - sz.x / 2f; r.y = W2SVector.y; style.alignment = TextAnchor.LowerCenter; break;
                case LabelLocation.BottomLeft: r.x = W2SVector.x - sz.x; r.y = W2SVector.y; style.alignment = TextAnchor.LowerRight; break;
            }
            if (r.x - 10 >= 0 && r.y - 10 >= 0 && r.x + 10 <= Screen.width && r.y + 10 <= Screen.height)
            {
                string outline = outerContent ?? Content;
                style.normal.textColor = BorderColor;
                Rect outlineRect = r;
                outlineRect.x -= BorderWidth;
                outlineRect.y -= BorderWidth;
                GUI.Label(outlineRect, outline, style);
                for (int dx = -BorderWidth; dx <= BorderWidth; dx++)
                    for (int dy = -BorderWidth; dy <= BorderWidth; dy++)
                        if (dx != 0 || dy != 0)
                            GUI.Label(new Rect(r.x + dx, r.y + dy, r.width, r.height), outline, style);
                style.normal.textColor = InnerColor;
                GUI.Label(r, Content, style);
            }
        }

        public static void AddDamageIndicator(Vector3 pos, float damage, bool cr)
        {
            lastHitmarkTime = Time.time;
            lastHitmarkPos = pos;
            activeDamageIndicators.Add(new DamageIndicatorInfo
            {
                damage = damage,
                worldPos = pos,
                timeCreated = Time.time,
                isCritical = cr,
                randomOffset = new Vector3(UnityEngine.Random.Range(-0.5f, 0.5f), UnityEngine.Random.Range(-0.5f, 0.5f), 0f)
            });
        }

        public static void Update() { }

        public static void OnPlayerDamaged(Player player, byte amount, EDeathCause cause, ELimb limb, CSteamID instigatorSteamID, Vector3 direction, ERaycastInfoUsage usage)
        {
            if (G.Settings.GlobalOptions.Hitmarkers)
                AddDamageIndicator(player.transform.position, amount, limb == ELimb.SKULL);
            if (G.Settings.GlobalOptions.HitSoundType > 0)
                Misc.PlayHitSound();
            if (!G.Settings.GlobalOptions.DamageLog) return;

            string victimName = player != null ? player.channel.owner.playerID.characterName : "Object";
            string limbName = GetLimbName(limb);
            string weaponName = "Fist";
            float damageAmount = 20f;
            if (Player.player != null && Player.player.equipment != null && Player.player.equipment.asset != null)
            {
                weaponName = Player.player.equipment.asset.itemName;
                ItemGunAsset gun = Player.player.equipment.asset as ItemGunAsset;
                ItemMeleeAsset melee = Player.player.equipment.asset as ItemMeleeAsset;
                if (gun != null)
                {
                    damageAmount = gun.playerDamageMultiplier.damage * GetMultiplier(limb, gun.playerDamageMultiplier);
                }
                else if (melee != null)
                {
                    damageAmount = melee.playerDamageMultiplier.damage * GetMultiplier(limb, melee.playerDamageMultiplier);
                }
            }
            else if ((int)usage == 2) // ERaycastInfoUsage.Zombie
            {
                weaponName = Player.player.equipment.asset == null ? "Melee" : Player.player.equipment.asset.itemName;
            }
            string log = string.Format("[{0}] {1}", weaponName, victimName);
            if (!string.IsNullOrEmpty(limbName))
                log += " → " + limbName;
            if (damageAmount > 0)
                log += string.Format(" (-{0:F0} HP)", damageAmount);
            AddDamageLog(log, new Color(1f, 0.85f, 0.2f), false);
        }

        private static string GetLimbName(ELimb limb)
        {
            switch (limb)
            {
                case ELimb.LEFT_FOOT:
                case ELimb.RIGHT_FOOT:
                case ELimb.LEFT_LEG:
                case ELimb.RIGHT_LEG:
                    return "Leg";
                case ELimb.LEFT_HAND:
                case ELimb.RIGHT_HAND:
                case ELimb.LEFT_ARM:
                case ELimb.RIGHT_ARM:
                    return "Arm";
                case ELimb.SPINE:
                    return "Body";
                case ELimb.SKULL:
                    return "Head";
                default:
                    return "Body";
            }
        }

        private static float GetMultiplier(ELimb limb, PlayerDamageMultiplier dmg)
        {
            switch (limb)
            {
                case ELimb.LEFT_FOOT:
                case ELimb.RIGHT_FOOT:
                case ELimb.LEFT_LEG:
                case ELimb.RIGHT_LEG:
                    return dmg.leg;
                case ELimb.LEFT_HAND:
                case ELimb.RIGHT_HAND:
                case ELimb.LEFT_ARM:
                case ELimb.RIGHT_ARM:
                    return dmg.arm;
                case ELimb.SPINE:
                    return dmg.spine;
                case ELimb.SKULL:
                    return dmg.skull;
                default:
                    return dmg.spine;
            }
        }

        public static void AddKillMessage(Vector3 pos)
        {
            if (G.Settings.GlobalOptions.KillMessages)
                activeKillMessages.Add(new KillMessageInfo
                {
                    message = killMessages[UnityEngine.Random.Range(0, killMessages.Length)],
                    worldPos = pos,
                    timeCreated = Time.time
                });
            if (G.Settings.GlobalOptions.KillEffect)
                killEffectTime = Time.time;
            if (G.Settings.MiscOptions.KillRagdollEffect)
                pendingRagdollForces.Add(new RagdollForceInfo { pos = pos, applyTime = Time.time + 0.15f });
        }

        public static void AddDamageLog(string text, Color color, bool isKill = false)
        {
            activeDamageLogs.Add(new DamageLogEntry
            {
                text = text,
                color = color,
                timeCreated = Time.time,
                isKill = isKill
            });
            if (activeDamageLogs.Count > 15) activeDamageLogs.RemoveAt(0);
        }

        internal static void smethod_0(Bounds bounds, Color white)
        {
            throw new NotImplementedException();
        }
    }
}