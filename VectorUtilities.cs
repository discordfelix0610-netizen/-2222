using System;
using SDG.Unturned;
using UnityEngine;

namespace SystemMetrics
{
	// Token: 0x02000090 RID: 144
	public static class VectorUtilities
	{
		// Token: 0x0600030E RID: 782 RVA: 0x000242B8 File Offset: 0x000224B8
		public static bool ShouldRun()
		{
			return Provider.isConnected && !Provider.isLoading && !LoadingUI.isBlocked && Player.player != null && Camera.main != null;
		}

		// Token: 0x0600030F RID: 783 RVA: 0x000242F8 File Offset: 0x000224F8
		public static float? GetGunDistance()
		{
			Player player = Player.player;
			object obj;
			if (player == null)
			{
				obj = null;
			}
			else
			{
				PlayerEquipment equipment = player.equipment;
				obj = ((equipment != null) ? equipment.asset : null);
			}
			ItemGunAsset itemGunAsset = obj as ItemGunAsset;
			return new float?((itemGunAsset != null) ? itemGunAsset.range : 15.5f);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00024340 File Offset: 0x00022540
		public static double GetDistance(Vector3 point)
		{
			return VectorUtilities.GetDistance(Camera.main.transform.position, point);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00024368 File Offset: 0x00022568
		public static float GetDistance2(Vector3 endpos)
		{
			return (float)Math.Round((double)Vector3.Distance(Player.player.look.aim.position, endpos));
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0002439C File Offset: 0x0002259C
		public static double GetDistance(Vector3 start, Vector3 point)
		{
			Vector3 vector;
			vector.x = start.x - point.x;
			vector.y = start.y - point.y;
			vector.z = start.z - point.z;
			return Math.Sqrt((double)(vector.x * vector.x + vector.y * vector.y + vector.z * vector.z));
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00024420 File Offset: 0x00022620
		public static double GetMagnitude(Vector3 vector)
		{
			return Math.Sqrt((double)(vector.x * vector.x + vector.y * vector.y + vector.z * vector.z));
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00024460 File Offset: 0x00022660
		public static Vector3 Normalize(Vector3 vector)
		{
			return vector / (float)VectorUtilities.GetMagnitude(vector);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00024480 File Offset: 0x00022680
		public static double GetAngleDelta(Vector3 mainPos, Vector3 forward, Vector3 target)
		{
			Vector3 vector = VectorUtilities.Normalize(target - mainPos);
			return Math.Atan2(VectorUtilities.GetMagnitude(Vector3.Cross(vector, forward)), (double)Vector3.Dot(vector, forward)) * 57.29577951308232;
		}
	}
}
