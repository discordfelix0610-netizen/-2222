using System;
using System.Reflection;
using SDG.NetPak;
using SDG.Unturned;
using UnityEngine;

#pragma warning disable 618

namespace SystemMetrics
{
    public class Spinbot2 : PlayerInputPacket
    {
        public static bool walkSpin;
        public static float spinbotYaw;
        public static float spinbotPitch;
        public static FieldInfo fieldInfo_0 = typeof(PlayerMovement).GetField("input_x", BindingFlags.Instance | BindingFlags.NonPublic);
        public static FieldInfo fieldInfo_1 = typeof(PlayerMovement).GetField("input_y", BindingFlags.Instance | BindingFlags.NonPublic);

        public static int GetInputX(PlayerMovement movement) => (int)fieldInfo_0.GetValue(movement);
        public static int GetInputY(PlayerMovement movement) => (int)fieldInfo_1.GetValue(movement);

        public float NextSpinbotPitch(float increment)
        {
            spinbotPitch += increment;
            if (spinbotPitch > 180f) spinbotPitch -= 180f;
            return spinbotPitch;
        }

        public static float NextSpinbotYaw(float increment)
        {
            spinbotYaw += increment;
            if (spinbotYaw >= 360f) spinbotYaw -= 360f;
            return spinbotYaw;
        }

        public static float ReverseAngle180(float angle)
        {
            angle += 180f;
            if (angle >= 360f) angle -= 360f;
            return angle;
        }

        [Override(typeof(PlayerInputPacket), "write", BindingFlags.Instance | BindingFlags.Public, 0)]
        public void OV_write(NetPakWriter writer)
        {
            SystemNetPakWriterEx.WriteUInt32(writer, clientSimulationFrameNumber);
            SystemNetPakWriterEx.WriteInt32(writer, recov);
            SystemNetPakWriterEx.WriteUInt16(writer, keys);
            writer.WriteBits((uint)primaryAttack, 2);
            writer.WriteBits((uint)secondaryAttack, 2);

            if (G.Settings.MiscOptions.Spinbot)
            {
                int x = GetInputX(Player.player.movement);
                int y = GetInputY(Player.player.movement);
                if (x == 0 && y == 0)
                {
                    SystemNetPakWriterEx.WriteFloat(writer, NextSpinbotYaw(180f));
                }
                else if (walkSpin)
                {
                    SystemNetPakWriterEx.WriteFloat(writer, yaw);
                    walkSpin = false;
                }
                else
                {
                    y = -y;
                    x = -x;
                    SystemNetPakWriterEx.WriteFloat(writer, ReverseAngle180(Player.player.look.yaw));
                    walkSpin = true;
                }
            }
            else
            {
                SystemNetPakWriterEx.WriteFloat(writer, yaw);
            }

            SystemNetPakWriterEx.WriteFloat(writer, pitch);

            if (clientsideInputs == null)
            {
                SystemNetPakWriterEx.WriteUInt8(writer, 0);
            }
            else
            {
                int count = clientsideInputs.Count;
                if (count > 16)
                {
                    UnturnedLog.warn("Discarding excessive hit inputs {0}/{1}", count, 16);
                    count = 16;
                }
                SystemNetPakWriterEx.WriteUInt8(writer, (byte)count);

                for (int i = 0; i < count; i++)
                {
                    RaycastInfo info = clientsideInputs[i].info;
                    ERaycastInfoUsage usage = clientsideInputs[i].usage;

                    if (info.player != null)
                    {
                        ERaycastInfoType_NetEnum.WriteEnum(writer, (ERaycastInfoType)3);
                        ERaycastInfoUsage_NetEnum.WriteEnum(writer, usage);
                        UnityNetPakWriterEx.WriteClampedVector3(writer, info.point, 13, 7);
                        UnityNetPakWriterEx.WriteNormalVector3(writer, info.direction, 9);
                        UnityNetPakWriterEx.WriteNormalVector3(writer, info.normal, 9);
                        ELimb_NetEnum.WriteEnum(writer, info.limb);
                        SteamworksNetPakWriterEx.WriteSteamID(writer, info.player.channel.owner.playerID.steamID);
                    }
                    else if (info.zombie != null)
                    {
                        ERaycastInfoType_NetEnum.WriteEnum(writer, (ERaycastInfoType)4);
                        ERaycastInfoUsage_NetEnum.WriteEnum(writer, usage);
                        UnityNetPakWriterEx.WriteClampedVector3(writer, info.point, 13, 7);
                        UnityNetPakWriterEx.WriteNormalVector3(writer, info.direction, 9);
                        UnityNetPakWriterEx.WriteNormalVector3(writer, info.normal, 9);
                        ELimb_NetEnum.WriteEnum(writer, info.limb);
                        SystemNetPakWriterEx.WriteUInt16(writer, info.zombie.id);
                    }
                    else if (info.animal != null)
                    {
                        ERaycastInfoType_NetEnum.WriteEnum(writer, (ERaycastInfoType)5);
                        ERaycastInfoUsage_NetEnum.WriteEnum(writer, usage);
                        UnityNetPakWriterEx.WriteClampedVector3(writer, info.point, 13, 7);
                        UnityNetPakWriterEx.WriteNormalVector3(writer, info.direction, 9);
                        UnityNetPakWriterEx.WriteNormalVector3(writer, info.normal, 9);
                        ELimb_NetEnum.WriteEnum(writer, info.limb);
                        SystemNetPakWriterEx.WriteUInt16(writer, info.animal.index);
                    }
                    else if (info.vehicle != null)
                    {
                        ERaycastInfoType_NetEnum.WriteEnum(writer, (ERaycastInfoType)6);
                        ERaycastInfoUsage_NetEnum.WriteEnum(writer, usage);
                        UnityNetPakWriterEx.WriteClampedVector3(writer, info.point, 13, 7);
                        UnityNetPakWriterEx.WriteNormalVector3(writer, info.normal, 9);
                        PhysicsMaterialNetIdPakEx.WritePhysicsMaterialName(writer, info.materialName);
                        SystemNetPakWriterEx.WriteUInt32(writer, info.vehicle.instanceID);
                        NetIdPakEx.WriteTransform(writer, info.collider?.transform);
                    }
                    else if (info.transform != null)
                    {
                        if (info.transform.CompareTag("Barricade"))
                        {
                            ERaycastInfoType_NetEnum.WriteEnum(writer, (ERaycastInfoType)7);
                            ERaycastInfoUsage_NetEnum.WriteEnum(writer, usage);
                            Transform root = DamageTool.getBarricadeRootTransform(info.transform);
                            BarricadeDrop drop = BarricadeManager.FindBarricadeByRootTransform(root);
                            if (drop != null)
                            {
                                UnityNetPakWriterEx.WriteClampedVector3(writer, info.point, 13, 7);
                                UnityNetPakWriterEx.WriteNormalVector3(writer, info.normal, 9);
                                PhysicsMaterialNetIdPakEx.WritePhysicsMaterialName(writer, info.materialName);
                                NetIdPakEx.WriteNetId(writer, drop.GetNetId());
                            }
                            else
                            {
                                UnityNetPakWriterEx.WriteClampedVector3(writer, Vector3.zero, 13, 7);
                                UnityNetPakWriterEx.WriteNormalVector3(writer, Vector3.up, 9);
                                PhysicsMaterialNetIdPakEx.WritePhysicsMaterialName(writer, null);
                                NetIdPakEx.WriteNetId(writer, NetId.INVALID);
                            }
                            NetIdPakEx.WriteTransform(writer, info.collider?.transform);
                        }
                        else if (info.transform.CompareTag("Structure"))
                        {
                            ERaycastInfoType_NetEnum.WriteEnum(writer, (ERaycastInfoType)8);
                            ERaycastInfoUsage_NetEnum.WriteEnum(writer, usage);
                            Transform root = DamageTool.getStructureRootTransform(info.transform);
                            StructureDrop drop = StructureManager.FindStructureByRootTransform(root);
                            if (drop != null)
                            {
                                UnityNetPakWriterEx.WriteClampedVector3(writer, info.point, 13, 7);
                                UnityNetPakWriterEx.WriteNormalVector3(writer, info.direction, 9);
                                UnityNetPakWriterEx.WriteNormalVector3(writer, info.normal, 9);
                                PhysicsMaterialNetIdPakEx.WritePhysicsMaterialName(writer, info.materialName);
                                NetIdPakEx.WriteNetId(writer, drop.GetNetId());
                            }
                            else
                            {
                                UnityNetPakWriterEx.WriteClampedVector3(writer, Vector3.zero, 13, 7);
                                UnityNetPakWriterEx.WriteNormalVector3(writer, Vector3.up, 9);
                                UnityNetPakWriterEx.WriteNormalVector3(writer, Vector3.up, 9);
                                PhysicsMaterialNetIdPakEx.WritePhysicsMaterialName(writer, null);
                                NetIdPakEx.WriteNetId(writer, NetId.INVALID);
                            }
                            NetIdPakEx.WriteTransform(writer, info.collider?.transform);
                        }
                        else if (info.transform.CompareTag("Resource"))
                        {
                            ERaycastInfoType_NetEnum.WriteEnum(writer, (ERaycastInfoType)9);
                            ERaycastInfoUsage_NetEnum.WriteEnum(writer, usage);
                            Transform root = DamageTool.getResourceRootTransform(info.transform);
                            if (ResourceManager.tryGetRegion(root, out byte rx, out byte ry, out ushort ridx))
                            {
                                UnityNetPakWriterEx.WriteClampedVector3(writer, info.point, 13, 7);
                                UnityNetPakWriterEx.WriteNormalVector3(writer, info.direction, 9);
                                UnityNetPakWriterEx.WriteNormalVector3(writer, info.normal, 9);
                                PhysicsMaterialNetIdPakEx.WritePhysicsMaterialName(writer, info.materialName);
                                SystemNetPakWriterEx.WriteUInt8(writer, rx);
                                SystemNetPakWriterEx.WriteUInt8(writer, ry);
                                SystemNetPakWriterEx.WriteUInt16(writer, ridx);
                            }
                            else
                            {
                                UnityNetPakWriterEx.WriteClampedVector3(writer, Vector3.zero, 13, 7);
                                UnityNetPakWriterEx.WriteNormalVector3(writer, Vector3.up, 9);
                                UnityNetPakWriterEx.WriteNormalVector3(writer, Vector3.up, 9);
                                PhysicsMaterialNetIdPakEx.WritePhysicsMaterialName(writer, null);
                                SystemNetPakWriterEx.WriteUInt8(writer, 0);
                                SystemNetPakWriterEx.WriteUInt8(writer, 0);
                                SystemNetPakWriterEx.WriteUInt16(writer, ushort.MaxValue);
                            }
                            NetIdPakEx.WriteTransform(writer, info.collider?.transform);
                        }
                        else if (info.transform.CompareTag("Small") || info.transform.CompareTag("Medium") || info.transform.CompareTag("Large"))
                        {
                            ERaycastInfoType_NetEnum.WriteEnum(writer, (ERaycastInfoType)2);
                            ERaycastInfoUsage_NetEnum.WriteEnum(writer, usage);
                            InteractableObjectRubble rubble = info.transform.GetComponentInParent<InteractableObjectRubble>();
                            if (rubble != null)
                            {
                                info.transform = rubble.transform;
                                info.section = rubble.getSection(info.collider.transform);
                            }
                            if (ObjectManager.tryGetRegion(info.transform, out byte ox, out byte oy, out ushort oidx))
                            {
                                UnityNetPakWriterEx.WriteClampedVector3(writer, info.point, 13, 7);
                                UnityNetPakWriterEx.WriteNormalVector3(writer, info.direction, 9);
                                UnityNetPakWriterEx.WriteNormalVector3(writer, info.normal, 9);
                                PhysicsMaterialNetIdPakEx.WritePhysicsMaterialName(writer, info.materialName);
                                SystemNetPakWriterEx.WriteUInt8(writer, (byte)info.section);
                                SystemNetPakWriterEx.WriteUInt8(writer, ox);
                                SystemNetPakWriterEx.WriteUInt8(writer, oy);
                                SystemNetPakWriterEx.WriteUInt16(writer, oidx);
                            }
                            else
                            {
                                UnityNetPakWriterEx.WriteClampedVector3(writer, Vector3.zero, 13, 7);
                                UnityNetPakWriterEx.WriteNormalVector3(writer, Vector3.up, 9);
                                UnityNetPakWriterEx.WriteNormalVector3(writer, Vector3.up, 9);
                                PhysicsMaterialNetIdPakEx.WritePhysicsMaterialName(writer, null);
                                SystemNetPakWriterEx.WriteUInt8(writer, (byte)info.section);
                                SystemNetPakWriterEx.WriteUInt8(writer, 0);
                                SystemNetPakWriterEx.WriteUInt8(writer, 0);
                                SystemNetPakWriterEx.WriteUInt16(writer, ushort.MaxValue);
                            }
                            NetIdPakEx.WriteTransform(writer, info.collider?.transform);
                        }
                        else if (!info.transform.CompareTag("Ground") && !info.transform.CompareTag("Environment"))
                        {
                            ERaycastInfoType_NetEnum.WriteEnum(writer, (ERaycastInfoType)1);
                        }
                        else
                        {
                            ERaycastInfoType_NetEnum.WriteEnum(writer, (ERaycastInfoType)0);
                            ERaycastInfoUsage_NetEnum.WriteEnum(writer, usage);
                            UnityNetPakWriterEx.WriteClampedVector3(writer, info.point, 13, 7);
                            UnityNetPakWriterEx.WriteNormalVector3(writer, info.normal, 9);
                            PhysicsMaterialNetIdPakEx.WritePhysicsMaterialName(writer, info.materialName);
                        }
                    }
                    else
                    {
                        ERaycastInfoType_NetEnum.WriteEnum(writer, (ERaycastInfoType)1);
                    }
                }
            }
        }
    }
}