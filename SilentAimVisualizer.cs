using System;
using SDG.Unturned;
using UnityEngine;

namespace Unturned_IMW
{
	// Token: 0x02000009 RID: 9
	public class SilentAimVisualizer : global::UnityEngine.MonoBehaviour
	{
		// Token: 0x06000044 RID: 68 RVA: 0x00004CC0 File Offset: 0x00002EC0
		private void Start()
		{
			if (global::Unturned_IMW.SilentAimVisualizer.lineMaterial == null)
			{
				global::UnityEngine.Shader shader = global::UnityEngine.Shader.Find("Hidden/Internal-Colored");
				if (shader != null)
				{
					global::Unturned_IMW.SilentAimVisualizer.lineMaterial = new global::UnityEngine.Material(shader);
					global::Unturned_IMW.SilentAimVisualizer.lineMaterial.hideFlags = 0x3D;
					global::Unturned_IMW.SilentAimVisualizer.lineMaterial.SetInt("_SrcBlend", 5);
					global::Unturned_IMW.SilentAimVisualizer.lineMaterial.SetInt("_DstBlend", 0xA);
					global::Unturned_IMW.SilentAimVisualizer.lineMaterial.SetInt("_Cull", 0);
					global::Unturned_IMW.SilentAimVisualizer.lineMaterial.SetInt("_ZWrite", 0);
				}
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00004D48 File Offset: 0x00002F48
		private void Update()
		{
			if (global::Unturned_IMW.AntiSpy.IsSpying || global::Unturned_IMW.Menu.Config.misc.antiSpyPanicMode)
			{
				return;
			}
			if (!global::Unturned_IMW.Menu.Config.silentAim.enabled || global::SDG.Unturned.Player.LocalPlayer == null)
			{
				global::Unturned_IMW.SilentAimVisualizer.currentTargetPlayer = null;
				global::Unturned_IMW.SilentAimVisualizer.currentTargetZombie = null;
				return;
			}
			this.FindSilentAimTarget();
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00004DA0 File Offset: 0x00002FA0
		private void OnGUI()
		{
			if (global::Unturned_IMW.AntiSpy.IsSpying || global::Unturned_IMW.Menu.Config.misc.antiSpyPanicMode)
			{
				return;
			}
			if (!global::Unturned_IMW.Menu.Config.silentAim.enabled || global::SDG.Unturned.Player.LocalPlayer == null)
			{
				return;
			}
			if (global::Unturned_IMW.Menu.Config.silentAim.showFOV)
			{
				this.DrawFOVCircle();
			}
			if ((global::Unturned_IMW.SilentAimVisualizer.currentTargetPlayer != null || global::Unturned_IMW.SilentAimVisualizer.currentTargetZombie != null) && global::Unturned_IMW.Menu.Config.silentAim.showLine)
			{
				this.DrawTargetLine();
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00004E30 File Offset: 0x00003030
		private void FindSilentAimTarget()
		{
			global::Unturned_IMW.SilentAimVisualizer.currentTargetPlayer = null;
			global::Unturned_IMW.SilentAimVisualizer.currentTargetZombie = null;
			if (global::SDG.Unturned.Player.LocalPlayer == null || global::SDG.Unturned.Player.LocalPlayer.look == null)
			{
				return;
			}
			global::UnityEngine.Camera main = global::UnityEngine.Camera.main;
			global::UnityEngine.Vector3 position;
			global::UnityEngine.Vector3 forward;
			if (global::SDG.Unturned.Player.LocalPlayer.look.perspective == null && global::SDG.Unturned.Player.LocalPlayer.look.aim != null)
			{
				position = global::SDG.Unturned.Player.LocalPlayer.look.aim.position;
				forward = global::SDG.Unturned.Player.LocalPlayer.look.aim.forward;
			}
			else
			{
				if (!(main != null))
				{
					return;
				}
				position = main.transform.position;
				forward = main.transform.forward;
			}
			global::SDG.Unturned.PlayerEquipment equipment = global::SDG.Unturned.Player.LocalPlayer.equipment;
			global::SDG.Unturned.ItemGunAsset itemGunAsset = ((equipment != null) ? equipment.asset : null) as global::SDG.Unturned.ItemGunAsset;
			float num = (itemGunAsset != null) ? itemGunAsset.range : 15.5f;
			float num2 = float.MaxValue;
			if (global::Unturned_IMW.Menu.Config.silentAim.targetPlayers && global::SDG.Unturned.Provider.clients != null)
			{
				foreach (global::SDG.Unturned.SteamPlayer steamPlayer in global::SDG.Unturned.Provider.clients)
				{
					if (steamPlayer != null && !(steamPlayer.player == null))
					{
						global::SDG.Unturned.Player player = steamPlayer.player;
						if (!(player == global::SDG.Unturned.Player.LocalPlayer) && !(player.life == null) && !player.life.isDead && !(player.transform == null))
						{
							float num3 = global::UnityEngine.Vector3.Distance(position, player.transform.position);
							if (num3 <= 1000f && num3 <= num)
							{
								global::UnityEngine.Vector3 vector = this.GetLimbPosition(player.transform, global::Unturned_IMW.Menu.Config.silentAim.targetLimb);
								if (vector == global::UnityEngine.Vector3.zero)
								{
									vector = player.transform.position + global::UnityEngine.Vector3.up * 1.6f;
								}
								float angleDelta = this.GetAngleDelta(position, forward, vector);
								if (angleDelta <= global::Unturned_IMW.Menu.Config.silentAim.fov)
								{
									bool flag = false;
									if (angleDelta < num2)
									{
										flag = true;
										num2 = angleDelta;
									}
									if (flag)
									{
										global::Unturned_IMW.SilentAimVisualizer.currentTargetPlayer = player;
										global::Unturned_IMW.SilentAimVisualizer.currentTargetZombie = null;
									}
								}
							}
						}
					}
				}
			}
			if (global::Unturned_IMW.Menu.Config.silentAim.targetZombies)
			{
				try
				{
					global::SDG.Unturned.Zombie[] array = global::UnityEngine.Object.FindObjectsOfType<global::SDG.Unturned.Zombie>();
					if (array != null)
					{
						foreach (global::SDG.Unturned.Zombie zombie in array)
						{
							if (!(zombie == null) && !zombie.isDead && !(zombie.transform == null))
							{
								float num4 = global::UnityEngine.Vector3.Distance(position, zombie.transform.position);
								if (num4 <= 500f && num4 <= num)
								{
									global::UnityEngine.Vector3 vector2 = this.GetLimbPosition(zombie.transform, global::Unturned_IMW.Menu.Config.silentAim.targetLimb);
									if (vector2 == global::UnityEngine.Vector3.zero)
									{
										vector2 = zombie.transform.position + global::UnityEngine.Vector3.up * 1.6f;
									}
									float angleDelta2 = this.GetAngleDelta(position, forward, vector2);
									if (angleDelta2 <= global::Unturned_IMW.Menu.Config.silentAim.fov)
									{
										bool flag2 = false;
										if (angleDelta2 < num2)
										{
											flag2 = true;
											num2 = angleDelta2;
										}
										if (flag2)
										{
											global::Unturned_IMW.SilentAimVisualizer.currentTargetZombie = zombie;
											global::Unturned_IMW.SilentAimVisualizer.currentTargetPlayer = null;
										}
									}
								}
							}
						}
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000051EC File Offset: 0x000033EC
		private global::UnityEngine.Vector3 GetLimbPosition(global::UnityEngine.Transform parent, global::SDG.Unturned.ELimb limb)
		{
			if (parent == null)
			{
				return global::UnityEngine.Vector3.zero;
			}
			string text;
			if (limb != null)
			{
				if (limb != 0xC)
				{
					if (limb == 0xD)
					{
						text = "Skull";
					}
					else
					{
						text = "Skull";
					}
				}
				else
				{
					text = "Spine";
				}
			}
			else
			{
				text = "Left_Foot";
			}
			global::UnityEngine.Transform transform = this.FindChildRecursive(parent, "Skeleton");
			if (transform == null)
			{
				transform = parent.Find("Character/Skeleton");
			}
			if (transform == null)
			{
				return global::UnityEngine.Vector3.zero;
			}
			global::UnityEngine.Transform transform2 = this.FindChildRecursive(transform, text);
			if (transform2 == null)
			{
				global::UnityEngine.Transform transform3 = this.FindChildRecursive(transform, "Spine");
				if (transform3 != null && text == "Skull")
				{
					transform2 = this.FindChildRecursive(transform3, "Skull");
				}
			}
			if (transform2 != null)
			{
				return transform2.position + new global::UnityEngine.Vector3(0f, 0.4f, 0f);
			}
			return global::UnityEngine.Vector3.zero;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000052DC File Offset: 0x000034DC
		private global::UnityEngine.Transform FindChildRecursive(global::UnityEngine.Transform parent, string name)
		{
			if (parent == null)
			{
				return null;
			}
			foreach (object obj in parent)
			{
				global::UnityEngine.Transform transform = (global::UnityEngine.Transform)obj;
				if (transform.name.Trim() == name)
				{
					return transform;
				}
				global::UnityEngine.Transform transform2 = this.FindChildRecursive(transform, name);
				if (transform2 != null)
				{
					return transform2;
				}
			}
			return null;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00005368 File Offset: 0x00003568
		private float GetAngleDelta(global::UnityEngine.Vector3 mainPos, global::UnityEngine.Vector3 forward, global::UnityEngine.Vector3 target)
		{
			global::UnityEngine.Vector3 normalized = (target - mainPos).normalized;
			return global::UnityEngine.Mathf.Acos(global::UnityEngine.Mathf.Clamp(global::UnityEngine.Vector3.Dot(forward, normalized), -1f, 1f)) * 57.29578f;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000053A8 File Offset: 0x000035A8
		private float GetFOVRadius(float fov)
		{
			if (global::Unturned_IMW.SilentAimVisualizer.mainCamera == null)
			{
				global::Unturned_IMW.SilentAimVisualizer.mainCamera = global::UnityEngine.Camera.main;
			}
			if (global::Unturned_IMW.SilentAimVisualizer.mainCamera == null)
			{
				return 0f;
			}
			float num = fov * 0.017453292f / 2f;
			float num2 = 0.7853982f;
			return global::UnityEngine.Mathf.Tan(num) / global::UnityEngine.Mathf.Tan(num2) * (float)global::UnityEngine.Screen.height;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00005408 File Offset: 0x00003608
		private void DrawFOVCircle()
		{
			if (global::Unturned_IMW.SilentAimVisualizer.mainCamera == null)
			{
				global::Unturned_IMW.SilentAimVisualizer.mainCamera = global::UnityEngine.Camera.main;
			}
			if (global::Unturned_IMW.SilentAimVisualizer.mainCamera == null || global::Unturned_IMW.SilentAimVisualizer.lineMaterial == null)
			{
				return;
			}
			try
			{
				float fovradius = this.GetFOVRadius(global::Unturned_IMW.Menu.Config.silentAim.fov);
				if (fovradius > 0f)
				{
					global::UnityEngine.Vector2 center = new global::UnityEngine.Vector2((float)global::UnityEngine.Screen.width / 2f, (float)global::UnityEngine.Screen.height / 2f);
					global::UnityEngine.Color fovColor = global::Unturned_IMW.Menu.Config.silentAim.fovColor;
					if (fovColor.a == 0f)
					{
						fovColor.a = 0.8f;
					}
					global::Unturned_IMW.Drawing.DrawCircleOutline(center, fovradius, fovColor, global::Unturned_IMW.SilentAimVisualizer.lineMaterial, 0x40);
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000054D4 File Offset: 0x000036D4
		private void DrawTargetLine()
		{
			if (global::Unturned_IMW.SilentAimVisualizer.mainCamera == null)
			{
				global::Unturned_IMW.SilentAimVisualizer.mainCamera = global::UnityEngine.Camera.main;
			}
			if (global::Unturned_IMW.SilentAimVisualizer.mainCamera == null)
			{
				return;
			}
			global::UnityEngine.Transform transform = null;
			if (global::Unturned_IMW.SilentAimVisualizer.currentTargetPlayer != null)
			{
				if (global::SDG.Unturned.Player.LocalPlayer != null && global::SDG.Unturned.Player.LocalPlayer.quests != null && global::Unturned_IMW.SilentAimVisualizer.currentTargetPlayer.quests != null && global::Unturned_IMW.SilentAimVisualizer.currentTargetPlayer.quests.isMemberOfSameGroupAs(global::SDG.Unturned.Player.LocalPlayer))
				{
					return;
				}
				transform = global::Unturned_IMW.SilentAimVisualizer.currentTargetPlayer.transform;
			}
			else if (global::Unturned_IMW.SilentAimVisualizer.currentTargetZombie != null)
			{
				transform = global::Unturned_IMW.SilentAimVisualizer.currentTargetZombie.transform;
			}
			if (transform == null)
			{
				return;
			}
			global::UnityEngine.Vector3 vector = this.GetLimbPosition(transform, global::Unturned_IMW.Menu.Config.silentAim.targetLimb);
			if (vector == global::UnityEngine.Vector3.zero)
			{
				vector = transform.position + global::UnityEngine.Vector3.up * 1.6f;
			}
			global::UnityEngine.Vector3 vector2 = global::Unturned_IMW.SilentAimVisualizer.mainCamera.WorldToScreenPoint(vector);
			if (vector2.z <= 0f)
			{
				return;
			}
			global::UnityEngine.Vector2 vector3;
			vector3..ctor(vector2.x, (float)global::UnityEngine.Screen.height - vector2.y);
			global::UnityEngine.Vector2 pointA;
			pointA..ctor((float)global::UnityEngine.Screen.width / 2f, (float)global::UnityEngine.Screen.height / 2f);
			global::UnityEngine.Color lineColor = global::Unturned_IMW.Menu.Config.silentAim.lineColor;
			if (lineColor.a == 0f)
			{
				lineColor.a = 1f;
			}
			try
			{
				global::Unturned_IMW.ESP.DrawSimpleLine(pointA, vector3, lineColor, 2f);
			}
			catch
			{
			}
			try
			{
				global::Unturned_IMW.Drawing.DrawCircle(new global::UnityEngine.Rect(vector3.x - 4f, vector3.y - 4f, 8f, 8f), lineColor);
			}
			catch
			{
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000056B0 File Offset: 0x000038B0
		public SilentAimVisualizer()
		{
		}

		// Token: 0x04000052 RID: 82
		private static global::SDG.Unturned.Player currentTargetPlayer;

		// Token: 0x04000053 RID: 83
		private static global::SDG.Unturned.Zombie currentTargetZombie;

		// Token: 0x04000054 RID: 84
		private static global::UnityEngine.Camera mainCamera;

		// Token: 0x04000055 RID: 85
		private static global::UnityEngine.Material lineMaterial;
	}
}
