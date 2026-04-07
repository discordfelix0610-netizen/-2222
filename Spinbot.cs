using System;
using System.Reflection;
using SDG.NetPak;
using SDG.Unturned;
using UnityEngine;

namespace SystemMetrics
{
	// Token: 0x02000056 RID: 86
	public class Spinbot : PlayerInputPacket
	{
		// Token: 0x06000203 RID: 515 RVA: 0x00002F1D File Offset: 0x0000111D
		public static int GetInputX(PlayerMovement movement)
		{
			return (int)Spinbot.fieldInfo_0.GetValue(movement);
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00002F2F File Offset: 0x0000112F
		public static int GetInputY(PlayerMovement movement)
		{
			return (int)Spinbot.fieldInfo_1.GetValue(movement);
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00014E58 File Offset: 0x00013058
		public static float NextSpinbotYaw(float increment)
		{
			Spinbot.spinbotYaw += increment;
			if (Spinbot.spinbotYaw >= 360f)
			{
				Spinbot.spinbotYaw -= 360f;
			}
			return Spinbot.spinbotYaw;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00014E9C File Offset: 0x0001309C
		[Initializer]
		public static void a()
		{
			Spinbot.analogF = typeof(WalkingPlayerInputPacket).GetField("analog", BindingFlags.Instance | BindingFlags.Public);
			Spinbot.clientPositionF = typeof(WalkingPlayerInputPacket).GetField("clientPosition", BindingFlags.Instance | BindingFlags.Public);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00014EE4 File Offset: 0x000130E4
		[Override(typeof(WalkingPlayerInputPacket), "write", BindingFlags.Instance | BindingFlags.Public, 0)]
		public void OV_write(NetPakWriter writer)
		{
			base.write(writer);
			if (!G.Settings.MiscOptions.Spinbot)
			{
				SystemNetPakWriterEx.WriteUInt8(writer, (byte)Spinbot.analogF.GetValue(this));
				UnityNetPakWriterEx.WriteClampedVector3(writer, (Vector3)Spinbot.clientPositionF.GetValue(this), 13, 7);
			}
			else
			{
				int num = Spinbot.GetInputX(Player.player.movement);
				int num2 = Spinbot.GetInputY(Player.player.movement);
				if (num == 0 && num2 == 0)
				{
					SystemNetPakWriterEx.WriteUInt8(writer, (byte)Spinbot.analogF.GetValue(this));
					UnityNetPakWriterEx.WriteClampedVector3(writer, (Vector3)Spinbot.clientPositionF.GetValue(this), 13, 7);
				}
				else if (Spinbot.walkSpin)
				{
					SystemNetPakWriterEx.WriteUInt8(writer, (byte)Spinbot.analogF.GetValue(this));
					UnityNetPakWriterEx.WriteClampedVector3(writer, (Vector3)Spinbot.clientPositionF.GetValue(this), 13, 7);
					Spinbot.walkSpin = false;
				}
				else
				{
					num2 *= -1;
					num *= -1;
					SystemNetPakWriterEx.WriteUInt8(writer, (byte)((int)((byte)(num + 1)) << 4 | (int)((byte)(num2 + 1))));
					UnityNetPakWriterEx.WriteClampedVector3(writer, (Vector3)Spinbot.clientPositionF.GetValue(this), 13, 7);
					Spinbot.walkSpin = true;
				}
			}
		}

		// Token: 0x0400025E RID: 606
		public static FieldInfo analogF;

		// Token: 0x0400025F RID: 607
		public static FieldInfo clientPositionF;

		// Token: 0x04000260 RID: 608
		public static bool walkSpin;

		// Token: 0x04000261 RID: 609
		public static float spinbotYaw;

		// Token: 0x04000262 RID: 610
		public static float spinbotPitch;

		// Token: 0x04000263 RID: 611
		public static FieldInfo fieldInfo_0 = typeof(PlayerMovement).GetField("input_x", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x04000264 RID: 612
		public static FieldInfo fieldInfo_1 = typeof(PlayerMovement).GetField("input_y", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x04000265 RID: 613
		public static byte step;
	}
}
