using System;
using System.Collections.Generic;
using SDG.Unturned;
using UnityEngine;
using Random = UnityEngine.Random;

#pragma warning disable 618 // Игнорируем предупреждения об устаревшем Player.player

namespace SystemMetrics
{
    public static class SilentUtilities
    {
        public static SafezoneNode isSafeInfo;
        public static GameObject CurrentTarget = null;
        public static HashSet<GameObject> Objects = new HashSet<GameObject>();

        public static RaycastInfo GenerateOriginalRaycast(Ray ray, float range, int mask, Player ignorePlayer = null)
        {
            Physics.Raycast(ray, out RaycastHit raycastHit, range, mask);
            RaycastInfo raycastInfo = new RaycastInfo(raycastHit);
            raycastInfo.direction = ray.direction;
            raycastInfo.limb = ELimb.SPINE; // 12

            if (raycastInfo.transform != null)
            {
                if (raycastInfo.transform.CompareTag("Barricade"))
                {
                    raycastInfo.transform = DamageTool.getBarricadeRootTransform(raycastInfo.transform);
                }
                else if (raycastInfo.transform.CompareTag("Structure"))
                {
                    raycastInfo.transform = DamageTool.getStructureRootTransform(raycastInfo.transform);
                }
                else if (raycastInfo.transform.CompareTag("Resource"))
                {
                    raycastInfo.transform = DamageTool.getResourceRootTransform(raycastInfo.transform);
                }
                else if (raycastInfo.transform.CompareTag("Enemy"))
                {
                    raycastInfo.player = DamageTool.getPlayer(raycastInfo.transform);
                    if (raycastInfo.player == ignorePlayer)
                        raycastInfo.player = null;
                    raycastInfo.limb = DamageTool.getLimb(raycastInfo.transform);
                }
                else if (raycastInfo.transform.CompareTag("Zombie"))
                {
                    raycastInfo.zombie = DamageTool.getZombie(raycastInfo.transform);
                    raycastInfo.limb = DamageTool.getLimb(raycastInfo.transform);
                }
                else if (raycastInfo.transform.CompareTag("Animal"))
                {
                    raycastInfo.animal = DamageTool.getAnimal(raycastInfo.transform);
                    raycastInfo.limb = DamageTool.getLimb(raycastInfo.transform);
                }
                else if (raycastInfo.transform.CompareTag("Vehicle"))
                {
                    raycastInfo.vehicle = DamageTool.getVehicle(raycastInfo.transform);
                }

                raycastInfo.materialName = PhysicsTool.GetMaterialName(raycastHit);
            }

            return raycastInfo;
        }

        public static bool GenerateRaycast(out RaycastInfo info)
        {
            ItemGunAsset gunAsset = Player.player.equipment.asset as ItemGunAsset;
            float range;
            if (!G.Settings.SilentOptions.ExtraRange)
                range = (gunAsset == null) ? 15.5f : (gunAsset.range + 10f);
            else
                range = (gunAsset != null) ? (gunAsset.range + G.Settings.SilentOptions.ExtraRangeM) : 15.5f;

            info = GenerateOriginalRaycast(new Ray(Player.player.look.aim.position, Player.player.look.aim.forward),
                                           range, RayMasks.DAMAGE_CLIENT, null);

            if (GetTargetObject(Objects, out GameObject target, out Vector3 point, range))
            {
                info = GenerateRaycast(target, point, info.collider);
                CurrentTarget = target;
                return true;
            }
            else
            {
                CurrentTarget = null;
                return false;
            }
        }

        public static RaycastInfo GenerateRaycast(GameObject obj, Vector3 point, Collider col)
        {
            ELimb limb = ELimb.SKULL; // 13
            if (G.Settings.SilentOptions.UseRandomLimb)
            {
                ELimb[] limbs = (ELimb[])Enum.GetValues(typeof(ELimb));
                limb = limbs[Random.Range(0, limbs.Length)];
            }

            return new RaycastInfo(obj.transform)
            {
                point = point,
                direction = Player.player.look.aim.forward,
                limb = limb,
                collider = col,
                transform = obj.transform,
                player = obj.GetComponent<Player>(),
                zombie = obj.GetComponentInParent<Zombie>(),
                vehicle = obj.GetComponent<InteractableVehicle>(),
                animal = obj.GetComponentInParent<Animal>(),
                materialName = PhysicsTool.GetMaterialName(point, obj.transform, col)
            };
        }

        public static bool GetTargetObject(HashSet<GameObject> objects, out GameObject target, out Vector3 point, float range)
        {
            double bestDist = range + 1.0;
            double bestScreenDist = double.MaxValue;
            target = null;
            point = Vector3.zero;
            Vector3 camPos = Player.player.look.aim.position;
            Vector3 camForward = Player.player.look.aim.forward;

            foreach (GameObject go in objects)
            {
                if (go == null) continue;

                // Убедимся, что компонент SilentComponent есть
                SilentComponent sc = go.GetComponent<SilentComponent>();
                if (sc == null)
                    go.AddComponent<SilentComponent>();

                Vector3 worldPos = go.transform.position;
                Player player = go.GetComponent<Player>();
                Zombie zombie = go.GetComponent<Zombie>();

                // Проверка на дружественных игроков
                if (player != null && PlayersTab.IsFriendly(player))
                    continue;

                // Проверка на мёртвых
                if (player != null && player.life.isDead) continue;
                if (zombie != null && zombie.isDead) continue;

                // Проверка на безопасную зону
                if (G.Settings.SilentOptions.SafeZone && player != null)
                {
                    if (LevelNodes.isPointInsideSafezone(player.transform.position, out isSafeInfo))
                        continue;
                }

                // Проверка на админов
                if (G.Settings.SilentOptions.Admin && player != null && player.channel.owner.isAdmin)
                    continue;

                double distance = VectorUtilities.GetDistance(camPos, worldPos);
                if (distance > range) continue;

                // FOV check
                if (G.Settings.SilentOptions.SilentAimUseFOV)
                {
                    Vector3 aimPos = worldPos;
                    if (player != null) aimPos += Vector3.up * 1f;
                    else if (zombie != null) aimPos += Vector3.up * 0.8f;

                    Vector3 screenPos = Camera.main.WorldToScreenPoint(aimPos);
                    if (screenPos.z <= 0f) continue;

                    float screenCenterX = Screen.width / 2f;
                    float screenCenterY = Screen.height / 2f;
                    float screenY = Screen.height - screenPos.y;
                    float deltaX = screenPos.x - screenCenterX;
                    float deltaY = screenY - screenCenterY;
                    float screenDist = Mathf.Sqrt(deltaX * deltaX + deltaY * deltaY);
                    float fovRadius = Misc.smethod_0(G.Settings.SilentOptions.SilentAimFOV);
                    if (screenDist > fovRadius || screenDist > bestScreenDist)
                        continue;
                    bestScreenDist = screenDist;
                }
                else
                {
                    if (distance > bestDist) continue;
                }

                if (SilentSphere.GetRaycast(go, camPos, out Vector3 hitPoint))
                {
                    target = go;
                    bestDist = distance;
                    point = hitPoint;
                }
            }

            return target != null;
        }

        public static T Next<T>(this T src) where T : struct
        {
            if (!typeof(T).IsEnum)
                throw new ArgumentException($"Argument {typeof(T).FullName} is not an Enum");
            T[] values = (T[])Enum.GetValues(src.GetType());
            int idx = Array.IndexOf(values, src) + 1;
            return (values.Length == idx) ? values[0] : values[idx];
        }

        public static void AddRange<T>(this HashSet<T> source, IEnumerable<T> target)
        {
            foreach (T item in target)
                source.Add(item);
        }
    }
}