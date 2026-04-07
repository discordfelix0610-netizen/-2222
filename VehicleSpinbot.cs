using System;
using System.Reflection;
using SDG.NetPak;
using SDG.Unturned;
using UnityEngine;
using Random = UnityEngine.Random;

namespace SystemMetrics
{
    public class VehicleSpinbot : PlayerInputPacket
    {
        public static FieldInfo positionF;
        public static FieldInfo rotationF;
        public static FieldInfo speedF;
        public static FieldInfo forwardVelocityF;
        public static FieldInfo steeringInputF;
        public static FieldInfo velocityInputF;

        [Initializer]
        public static void a()
        {
            positionF = typeof(DrivingPlayerInputPacket).GetField("position", BindingFlags.Instance | BindingFlags.Public);
            rotationF = typeof(DrivingPlayerInputPacket).GetField("rotation", BindingFlags.Instance | BindingFlags.Public);
            speedF = typeof(DrivingPlayerInputPacket).GetField("speed", BindingFlags.Instance | BindingFlags.Public);
            forwardVelocityF = typeof(DrivingPlayerInputPacket).GetField("forwardVelocity", BindingFlags.Instance | BindingFlags.Public);
            steeringInputF = typeof(DrivingPlayerInputPacket).GetField("steeringInput", BindingFlags.Instance | BindingFlags.Public);
            velocityInputF = typeof(DrivingPlayerInputPacket).GetField("velocityInput", BindingFlags.Instance | BindingFlags.Public);
        }

        [Override(typeof(DrivingPlayerInputPacket), "write", BindingFlags.Instance | BindingFlags.Public, 0)]
        public void OV_write(NetPakWriter writer)
        {
            base.write(writer);
            if (!G.Settings.MiscOptions.VehicleSpinbot)
            {
                UnityNetPakWriterEx.WriteClampedVector3(writer, (Vector3)positionF.GetValue(this), 13, 8);
                UnityNetPakWriterEx.WriteQuaternion(writer, (Quaternion)rotationF.GetValue(this), 11);
                SystemNetPakWriterEx.WriteUnsignedClampedFloat(writer, (float)speedF.GetValue(this), 8, 2);
                SystemNetPakWriterEx.WriteClampedFloat(writer, (float)forwardVelocityF.GetValue(this), 9, 2);
                SystemNetPakWriterEx.WriteSignedNormalizedFloat(writer, (float)steeringInputF.GetValue(this), 2);
                SystemNetPakWriterEx.WriteClampedFloat(writer, (float)velocityInputF.GetValue(this), 9, 2);
            }
            else
            {
                UnityNetPakWriterEx.WriteClampedVector3(writer, (Vector3)positionF.GetValue(this), 13, 8);
                UnityNetPakWriterEx.WriteQuaternion(writer, new Quaternion(
                    Random.Range(10f, 280f),
                    Random.Range(10f, 280f),
                    Random.Range(10f, 280f),
                    Random.Range(10f, 280f)), 11);
                SystemNetPakWriterEx.WriteUnsignedClampedFloat(writer, (float)speedF.GetValue(this), 8, 2);
                SystemNetPakWriterEx.WriteClampedFloat(writer, (float)forwardVelocityF.GetValue(this), 9, 2);
                SystemNetPakWriterEx.WriteSignedNormalizedFloat(writer, (float)steeringInputF.GetValue(this), 2);
                SystemNetPakWriterEx.WriteClampedFloat(writer, (float)velocityInputF.GetValue(this), 9, 2);
            }
        }
    }
}