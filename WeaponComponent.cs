using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using SDG.Unturned;
using UnityEngine;

namespace Unturned_IMW
{
	// Token: 0x0200002A RID: 42
	public class WeaponComponent : global::UnityEngine.MonoBehaviour
	{
		// Token: 0x0600014D RID: 333 RVA: 0x000151CC File Offset: 0x000133CC
		static WeaponComponent()
		{
			try
			{
				global::Unturned_IMW.WeaponComponent.updateCrosshairMethod = typeof(global::SDG.Unturned.PlayerUI).GetMethod("updateCrosshair", global::System.Reflection.BindingFlags.Static | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
			}
			catch
			{
			}
			if (global::Unturned_IMW.WeaponComponent.updateCrosshairMethod == null)
			{
				try
				{
					global::Unturned_IMW.WeaponComponent.updateCrosshairMethod = typeof(global::SDG.Unturned.UseableGun).GetMethod("updateCrosshair", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
				}
				catch
				{
				}
			}
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0001535C File Offset: 0x0001355C
		private void Start()
		{
			base.StartCoroutine(global::Unturned_IMW.WeaponComponent.UpdateWeapon());
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0001536A File Offset: 0x0001356A
		private void OnGUI()
		{
			if (global::Unturned_IMW.WeaponComponent.MainCamera == null)
			{
				global::Unturned_IMW.WeaponComponent.MainCamera = global::UnityEngine.Camera.main;
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00015383 File Offset: 0x00013583
		private static global::System.Collections.IEnumerator UpdateWeapon()
		{
			return new global::Unturned_IMW.WeaponComponent.<UpdateWeapon>d__16(0);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0001538C File Offset: 0x0001358C
		private static void Reload()
		{
			if (global::SDG.Unturned.Player.LocalPlayer == null || global::SDG.Unturned.Player.LocalPlayer.equipment == null || global::SDG.Unturned.Player.LocalPlayer.equipment.asset == null)
			{
				return;
			}
			global::SDG.Unturned.ItemGunAsset itemGunAsset = global::SDG.Unturned.Player.LocalPlayer.equipment.asset as global::SDG.Unturned.ItemGunAsset;
			if (itemGunAsset == null)
			{
				return;
			}
			global::SDG.Unturned.UseableGun useableGun = global::SDG.Unturned.Player.LocalPlayer.equipment.useable as global::SDG.Unturned.UseableGun;
			if (useableGun == null)
			{
				return;
			}
			try
			{
				global::System.Reflection.FieldInfo field = typeof(global::SDG.Unturned.UseableGun).GetField("state", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
				if (!(field == null))
				{
					if (field.GetValue(useableGun) != null)
					{
						global::System.Reflection.MethodInfo method = typeof(global::SDG.Unturned.UseableGun).GetMethod("isReady", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
						bool flag = false;
						if (method != null)
						{
							flag = (bool)method.Invoke(useableGun, null);
						}
						global::System.Reflection.FieldInfo field2 = typeof(global::SDG.Unturned.UseableGun).GetField("ammo", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
						byte b = 0;
						if (field2 != null)
						{
							b = (byte)field2.GetValue(useableGun);
						}
						if (flag && b == 0)
						{
							global::System.Collections.Generic.List<global::SDG.Unturned.InventorySearch> list = new global::System.Collections.Generic.List<global::SDG.Unturned.InventorySearch>();
							try
							{
								global::System.Reflection.MethodInfo method2 = typeof(global::SDG.Unturned.PlayerInventory).GetMethod("search", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);
								if (method2 != null)
								{
									object obj = method2.Invoke(global::SDG.Unturned.Player.LocalPlayer.inventory, new object[]
									{
										0xC,
										itemGunAsset.magazineCalibers
									});
									if (obj is global::System.Collections.Generic.IEnumerable<global::SDG.Unturned.InventorySearch>)
									{
										list = (from i in (global::System.Collections.Generic.IEnumerable<global::SDG.Unturned.InventorySearch>)obj
										where i.jar.item.amount > 0
										orderby i.jar.item.amount descending
										select i).ToList<global::SDG.Unturned.InventorySearch>();
									}
								}
							}
							catch
							{
							}
							if (list != null && list.Count > 0)
							{
								global::SDG.Unturned.InventorySearch inventorySearch = list.First<global::SDG.Unturned.InventorySearch>();
								try
								{
									global::System.Reflection.MethodInfo method3 = typeof(global::SDG.Unturned.SteamChannel).GetMethod("send", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public);
									if (method3 != null)
									{
										method3.Invoke(global::SDG.Unturned.Player.LocalPlayer.channel, new object[]
										{
											"askAttachMagazine",
											inventorySearch.page,
											inventorySearch.jar.x,
											inventorySearch.jar.y
										});
									}
								}
								catch
								{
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

		// Token: 0x06000152 RID: 338 RVA: 0x00015654 File Offset: 0x00013854
		public WeaponComponent()
		{
		}

		// Token: 0x0400018C RID: 396
		private static global::System.Collections.Generic.Dictionary<ushort, float[]> AssetBackups = new global::System.Collections.Generic.Dictionary<ushort, float[]>();

		// Token: 0x0400018D RID: 397
		private static global::UnityEngine.Camera MainCamera;

		// Token: 0x0400018E RID: 398
		private static global::System.Reflection.FieldInfo recoilAimField = typeof(global::SDG.Unturned.ItemGunAsset).GetField("recoilAim", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);

		// Token: 0x0400018F RID: 399
		private static global::System.Reflection.FieldInfo recoilMaxXField = typeof(global::SDG.Unturned.ItemGunAsset).GetField("recoilMax_x", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);

		// Token: 0x04000190 RID: 400
		private static global::System.Reflection.FieldInfo recoilMaxYField = typeof(global::SDG.Unturned.ItemGunAsset).GetField("recoilMax_y", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);

		// Token: 0x04000191 RID: 401
		private static global::System.Reflection.FieldInfo recoilMinXField = typeof(global::SDG.Unturned.ItemGunAsset).GetField("recoilMin_x", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);

		// Token: 0x04000192 RID: 402
		private static global::System.Reflection.FieldInfo recoilMinYField = typeof(global::SDG.Unturned.ItemGunAsset).GetField("recoilMin_y", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);

		// Token: 0x04000193 RID: 403
		private static global::System.Reflection.FieldInfo spreadAimField = typeof(global::SDG.Unturned.ItemGunAsset).GetField("spreadAim", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);

		// Token: 0x04000194 RID: 404
		private static global::System.Reflection.FieldInfo spreadHipField = typeof(global::SDG.Unturned.ItemGunAsset).GetField("spreadHip", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);

		// Token: 0x04000195 RID: 405
		private static global::System.Reflection.FieldInfo spreadYmaxField = typeof(global::SDG.Unturned.ItemGunAsset).GetField("spreadYmax", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);

		// Token: 0x04000196 RID: 406
		private static global::System.Reflection.FieldInfo recoilXminField = typeof(global::SDG.Unturned.ItemGunAsset).GetField("recoilXmin", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);

		// Token: 0x04000197 RID: 407
		private static global::System.Reflection.FieldInfo recoilYminField = typeof(global::SDG.Unturned.ItemGunAsset).GetField("recoilYmin", global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public | global::System.Reflection.BindingFlags.NonPublic);

		// Token: 0x04000198 RID: 408
		private static global::System.Reflection.MethodInfo updateCrosshairMethod;

		// Token: 0x02000044 RID: 68
		[global::System.Runtime.CompilerServices.CompilerGenerated]
		[global::System.Serializable]
		private sealed class <>c
		{
			// Token: 0x060001A8 RID: 424 RVA: 0x000173D9 File Offset: 0x000155D9
			// Note: this type is marked as 'beforefieldinit'.
			static <>c()
			{
			}

			// Token: 0x060001A9 RID: 425 RVA: 0x000173E5 File Offset: 0x000155E5
			public <>c()
			{
			}

			// Token: 0x060001AA RID: 426 RVA: 0x000173ED File Offset: 0x000155ED
			internal bool <Reload>b__17_0(global::SDG.Unturned.InventorySearch i)
			{
				return i.jar.item.amount > 0;
			}

			// Token: 0x060001AB RID: 427 RVA: 0x00017402 File Offset: 0x00015602
			internal byte <Reload>b__17_1(global::SDG.Unturned.InventorySearch i)
			{
				return i.jar.item.amount;
			}

			// Token: 0x04000214 RID: 532
			public static readonly global::Unturned_IMW.WeaponComponent.<>c <>9 = new global::Unturned_IMW.WeaponComponent.<>c();

			// Token: 0x04000215 RID: 533
			public static global::System.Func<global::SDG.Unturned.InventorySearch, bool> <>9__17_0;

			// Token: 0x04000216 RID: 534
			public static global::System.Func<global::SDG.Unturned.InventorySearch, byte> <>9__17_1;
		}

		// Token: 0x02000045 RID: 69
		[global::System.Runtime.CompilerServices.CompilerGenerated]
		private sealed class <UpdateWeapon>d__16 : global::System.Collections.Generic.IEnumerator<object>, global::System.IDisposable, global::System.Collections.IEnumerator
		{
			// Token: 0x060001AC RID: 428 RVA: 0x00017414 File Offset: 0x00015614
			[global::System.Diagnostics.DebuggerHidden]
			public <UpdateWeapon>d__16(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			// Token: 0x060001AD RID: 429 RVA: 0x00017423 File Offset: 0x00015623
			[global::System.Diagnostics.DebuggerHidden]
			void global::System.IDisposable.Dispose()
			{
				this.<>1__state = -2;
			}

			// Token: 0x060001AE RID: 430 RVA: 0x00017430 File Offset: 0x00015630
			bool global::System.Collections.IEnumerator.MoveNext()
			{
				int num = this.<>1__state;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					this.<>1__state = -1;
					if (!global::Unturned_IMW.Menu.Config.misc.antiSpyPanicMode && !(global::SDG.Unturned.Player.LocalPlayer == null) && !(global::SDG.Unturned.Player.LocalPlayer.equipment == null) && global::SDG.Unturned.Player.LocalPlayer.equipment.asset != null)
					{
						global::SDG.Unturned.ItemGunAsset itemGunAsset = global::SDG.Unturned.Player.LocalPlayer.equipment.asset as global::SDG.Unturned.ItemGunAsset;
						if (itemGunAsset != null)
						{
							if (!global::Unturned_IMW.WeaponComponent.AssetBackups.ContainsKey(itemGunAsset.id))
							{
								float[] array = new float[0xA];
								if (global::Unturned_IMW.WeaponComponent.recoilAimField != null)
								{
									array[0] = (float)global::Unturned_IMW.WeaponComponent.recoilAimField.GetValue(itemGunAsset);
								}
								if (global::Unturned_IMW.WeaponComponent.recoilMaxXField != null)
								{
									array[1] = (float)global::Unturned_IMW.WeaponComponent.recoilMaxXField.GetValue(itemGunAsset);
								}
								if (global::Unturned_IMW.WeaponComponent.recoilMaxYField != null)
								{
									array[2] = (float)global::Unturned_IMW.WeaponComponent.recoilMaxYField.GetValue(itemGunAsset);
								}
								if (global::Unturned_IMW.WeaponComponent.recoilMinXField != null)
								{
									array[3] = (float)global::Unturned_IMW.WeaponComponent.recoilMinXField.GetValue(itemGunAsset);
								}
								if (global::Unturned_IMW.WeaponComponent.recoilMinYField != null)
								{
									array[4] = (float)global::Unturned_IMW.WeaponComponent.recoilMinYField.GetValue(itemGunAsset);
								}
								if (global::Unturned_IMW.WeaponComponent.spreadAimField != null)
								{
									array[5] = (float)global::Unturned_IMW.WeaponComponent.spreadAimField.GetValue(itemGunAsset);
								}
								if (global::Unturned_IMW.WeaponComponent.spreadHipField != null)
								{
									array[6] = (float)global::Unturned_IMW.WeaponComponent.spreadHipField.GetValue(itemGunAsset);
								}
								if (global::Unturned_IMW.WeaponComponent.spreadYmaxField != null)
								{
									array[7] = (float)global::Unturned_IMW.WeaponComponent.spreadYmaxField.GetValue(itemGunAsset);
								}
								if (global::Unturned_IMW.WeaponComponent.recoilXminField != null)
								{
									array[8] = (float)global::Unturned_IMW.WeaponComponent.recoilXminField.GetValue(itemGunAsset);
								}
								if (global::Unturned_IMW.WeaponComponent.recoilYminField != null)
								{
									array[9] = (float)global::Unturned_IMW.WeaponComponent.recoilYminField.GetValue(itemGunAsset);
								}
								global::Unturned_IMW.WeaponComponent.AssetBackups[itemGunAsset.id] = array;
							}
							if (global::Unturned_IMW.WeaponOptions.NoRecoil)
							{
								if (global::Unturned_IMW.WeaponComponent.recoilAimField != null)
								{
									global::Unturned_IMW.WeaponComponent.recoilAimField.SetValue(itemGunAsset, 0f);
								}
								if (global::Unturned_IMW.WeaponComponent.recoilMaxXField != null)
								{
									global::Unturned_IMW.WeaponComponent.recoilMaxXField.SetValue(itemGunAsset, 0f);
								}
								if (global::Unturned_IMW.WeaponComponent.recoilMaxYField != null)
								{
									global::Unturned_IMW.WeaponComponent.recoilMaxYField.SetValue(itemGunAsset, 0f);
								}
								if (global::Unturned_IMW.WeaponComponent.recoilMinXField != null)
								{
									global::Unturned_IMW.WeaponComponent.recoilMinXField.SetValue(itemGunAsset, 0f);
								}
								if (global::Unturned_IMW.WeaponComponent.recoilMinYField != null)
								{
									global::Unturned_IMW.WeaponComponent.recoilMinYField.SetValue(itemGunAsset, 0f);
								}
							}
							else if (global::Unturned_IMW.WeaponComponent.AssetBackups.ContainsKey(itemGunAsset.id))
							{
								if (global::Unturned_IMW.WeaponComponent.recoilAimField != null)
								{
									global::Unturned_IMW.WeaponComponent.recoilAimField.SetValue(itemGunAsset, global::Unturned_IMW.WeaponComponent.AssetBackups[itemGunAsset.id][0]);
								}
								if (global::Unturned_IMW.WeaponComponent.recoilMaxXField != null)
								{
									global::Unturned_IMW.WeaponComponent.recoilMaxXField.SetValue(itemGunAsset, global::Unturned_IMW.WeaponComponent.AssetBackups[itemGunAsset.id][1]);
								}
								if (global::Unturned_IMW.WeaponComponent.recoilMaxYField != null)
								{
									global::Unturned_IMW.WeaponComponent.recoilMaxYField.SetValue(itemGunAsset, global::Unturned_IMW.WeaponComponent.AssetBackups[itemGunAsset.id][2]);
								}
								if (global::Unturned_IMW.WeaponComponent.recoilMinXField != null)
								{
									global::Unturned_IMW.WeaponComponent.recoilMinXField.SetValue(itemGunAsset, global::Unturned_IMW.WeaponComponent.AssetBackups[itemGunAsset.id][3]);
								}
								if (global::Unturned_IMW.WeaponComponent.recoilMinYField != null)
								{
									global::Unturned_IMW.WeaponComponent.recoilMinYField.SetValue(itemGunAsset, global::Unturned_IMW.WeaponComponent.AssetBackups[itemGunAsset.id][4]);
								}
							}
							if (global::Unturned_IMW.WeaponOptions.NoSpread)
							{
								if (global::Unturned_IMW.WeaponComponent.spreadAimField != null)
								{
									global::Unturned_IMW.WeaponComponent.spreadAimField.SetValue(itemGunAsset, 0f);
								}
								if (global::Unturned_IMW.WeaponComponent.spreadHipField != null)
								{
									global::Unturned_IMW.WeaponComponent.spreadHipField.SetValue(itemGunAsset, 0f);
								}
								if (global::Unturned_IMW.WeaponComponent.spreadYmaxField != null)
								{
									global::Unturned_IMW.WeaponComponent.spreadYmaxField.SetValue(itemGunAsset, 0f);
								}
								if (global::Unturned_IMW.WeaponComponent.recoilXminField != null)
								{
									global::Unturned_IMW.WeaponComponent.recoilXminField.SetValue(itemGunAsset, 0f);
								}
								if (global::Unturned_IMW.WeaponComponent.recoilYminField != null)
								{
									global::Unturned_IMW.WeaponComponent.recoilYminField.SetValue(itemGunAsset, 0f);
								}
								try
								{
									if (global::Unturned_IMW.WeaponComponent.updateCrosshairMethod != null)
									{
										if (global::Unturned_IMW.WeaponComponent.updateCrosshairMethod.IsStatic)
										{
											global::Unturned_IMW.WeaponComponent.updateCrosshairMethod.Invoke(null, new object[]
											{
												0f
											});
										}
										else if (global::SDG.Unturned.Player.LocalPlayer.equipment.useable != null)
										{
											global::Unturned_IMW.WeaponComponent.updateCrosshairMethod.Invoke(global::SDG.Unturned.Player.LocalPlayer.equipment.useable, new object[]
											{
												0f
											});
										}
									}
									goto IL_6DD;
								}
								catch
								{
									goto IL_6DD;
								}
							}
							if (global::Unturned_IMW.WeaponComponent.AssetBackups.ContainsKey(itemGunAsset.id))
							{
								if (global::Unturned_IMW.WeaponComponent.spreadAimField != null)
								{
									global::Unturned_IMW.WeaponComponent.spreadAimField.SetValue(itemGunAsset, global::Unturned_IMW.WeaponComponent.AssetBackups[itemGunAsset.id][5]);
								}
								if (global::Unturned_IMW.WeaponComponent.spreadHipField != null)
								{
									global::Unturned_IMW.WeaponComponent.spreadHipField.SetValue(itemGunAsset, global::Unturned_IMW.WeaponComponent.AssetBackups[itemGunAsset.id][6]);
								}
								if (global::Unturned_IMW.WeaponComponent.spreadYmaxField != null)
								{
									global::Unturned_IMW.WeaponComponent.spreadYmaxField.SetValue(itemGunAsset, global::Unturned_IMW.WeaponComponent.AssetBackups[itemGunAsset.id][7]);
								}
								if (global::Unturned_IMW.WeaponComponent.recoilXminField != null)
								{
									global::Unturned_IMW.WeaponComponent.recoilXminField.SetValue(itemGunAsset, global::Unturned_IMW.WeaponComponent.AssetBackups[itemGunAsset.id][8]);
								}
								if (global::Unturned_IMW.WeaponComponent.recoilYminField != null)
								{
									global::Unturned_IMW.WeaponComponent.recoilYminField.SetValue(itemGunAsset, global::Unturned_IMW.WeaponComponent.AssetBackups[itemGunAsset.id][9]);
								}
								try
								{
									if (global::Unturned_IMW.WeaponComponent.updateCrosshairMethod != null && global::SDG.Unturned.Player.LocalPlayer.equipment.useable != null)
									{
										if (global::Unturned_IMW.WeaponComponent.updateCrosshairMethod.IsStatic)
										{
											float num2 = global::Unturned_IMW.WeaponComponent.AssetBackups[itemGunAsset.id][5];
											global::SDG.Unturned.UseableGun useableGun = global::SDG.Unturned.Player.LocalPlayer.equipment.useable as global::SDG.Unturned.UseableGun;
											if (useableGun != null && useableGun.isAiming)
											{
												global::Unturned_IMW.WeaponComponent.updateCrosshairMethod.Invoke(null, new object[]
												{
													num2
												});
											}
											else
											{
												num2 = global::Unturned_IMW.WeaponComponent.AssetBackups[itemGunAsset.id][6];
												global::Unturned_IMW.WeaponComponent.updateCrosshairMethod.Invoke(null, new object[]
												{
													num2
												});
											}
										}
										else
										{
											global::Unturned_IMW.WeaponComponent.updateCrosshairMethod.Invoke(global::SDG.Unturned.Player.LocalPlayer.equipment.useable, null);
										}
									}
								}
								catch
								{
								}
							}
							IL_6DD:
							if (global::Unturned_IMW.WeaponOptions.AutoReload)
							{
								global::Unturned_IMW.WeaponComponent.Reload();
							}
						}
					}
				}
				else
				{
					this.<>1__state = -1;
				}
				this.<>2__current = new global::UnityEngine.WaitForSeconds(0.1f);
				this.<>1__state = 1;
				return true;
			}

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x060001AF RID: 431 RVA: 0x00017B4C File Offset: 0x00015D4C
			object global::System.Collections.Generic.IEnumerator<object>.Current
			{
				[global::System.Diagnostics.DebuggerHidden]
				get
				{
					return this.<>2__current;
				}
			}

			// Token: 0x060001B0 RID: 432 RVA: 0x00017B54 File Offset: 0x00015D54
			[global::System.Diagnostics.DebuggerHidden]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x060001B1 RID: 433 RVA: 0x00017B5B File Offset: 0x00015D5B
			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHidden]
				get
				{
					return this.<>2__current;
				}
			}

			// Token: 0x04000217 RID: 535
			private int <>1__state;

			// Token: 0x04000218 RID: 536
			private object <>2__current;
		}
	}
}
