using System;
using UnityEngine;

// Token: 0x02000036 RID: 54
public class SettingsTab : TabBase
{
	// Token: 0x0600013C RID: 316 RVA: 0x000046C4 File Offset: 0x000028C4
	public override string GetName()
	{
		return "Settings";
	}

	// Token: 0x0600013D RID: 317 RVA: 0x00004596 File Offset: 0x00002796
	public override TabCount GetTabCounts()
	{
		return TabCount.Three;
	}

	// Token: 0x0600013E RID: 318 RVA: 0x00017824 File Offset: 0x00015A24
	public override void DoTab(TabCount tc)
	{
		bool flag = tc == TabCount.One;
		if (flag)
		{
			base.DASl4VN3xc6lVBv0v4I15gyat("Customizing colors");
			GUILayout.Label("Search colors:", Array.Empty<GUILayoutOption>());
			this.DtHnD8bGCs64SC3RXpCLgxxLg = GUILayout.TextField(this.DtHnD8bGCs64SC3RXpCLgxxLg, Array.Empty<GUILayoutOption>());
			this.DsRo5zjEcopSClEGGPm07HcY4 = GUILayout.BeginScrollView(this.DsRo5zjEcopSClEGGPm07HcY4, Array.Empty<GUILayoutOption>());
			for (int i = 0; i < ColorSettings.DTJRzsyMN8O6SW3nv6EssY08B.Length; i++)
			{
				for (int j = 0; j < ColorSettings.DTJRzsyMN8O6SW3nv6EssY08B[i].DE93z3Ws7yae2CBBNvY8vXyYj.Length; j++)
				{
					bool flag2 = DaykZgFYUc6iiIYc7svVfIhkj.Duo7nWlPqZtk9Elgp6KrbmL2k(ColorSettings.DTJRzsyMN8O6SW3nv6EssY08B[i].DE93z3Ws7yae2CBBNvY8vXyYj[j].D0LWgH0vw2W0N1trzJXPZeAvC, ColorSettings.DTJRzsyMN8O6SW3nv6EssY08B[i].DE93z3Ws7yae2CBBNvY8vXyYj[j].D2DHy54YkWoE7T5uh7kiBnUuj, -1, true);
					if (flag2)
					{
						this.Ds2L1fexfazSUnhBlIs0GiPcU = true;
						this.DPndNVVkMe6qjHcF42vs81E0H = i;
						this.DUehXqAJDaoKDCO4TWtFL9wsn = j;
					}
				}
			}
			for (int k = 0; k < DWK9DMjzE0wRZcqckpmpdih9e.DZ0DkM6mh07U75WuMeOHxRJdl.Length; k++)
			{
				bool flag3 = DaykZgFYUc6iiIYc7svVfIhkj.Duo7nWlPqZtk9Elgp6KrbmL2k(DWK9DMjzE0wRZcqckpmpdih9e.DZ0DkM6mh07U75WuMeOHxRJdl[k].D0LWgH0vw2W0N1trzJXPZeAvC, DWK9DMjzE0wRZcqckpmpdih9e.DZ0DkM6mh07U75WuMeOHxRJdl[k].settedColor, -1, true);
				if (flag3)
				{
					this.Ds2L1fexfazSUnhBlIs0GiPcU = false;
					this.DPndNVVkMe6qjHcF42vs81E0H = k;
				}
			}
			GUILayout.EndScrollView();
		}
		else
		{
			bool flag4 = tc == TabCount.Two;
			if (flag4)
			{
				base.DASl4VN3xc6lVBv0v4I15gyat("Change colors");
				bool ds2L1fexfazSUnhBlIs0GiPcU = this.Ds2L1fexfazSUnhBlIs0GiPcU;
				if (ds2L1fexfazSUnhBlIs0GiPcU)
				{
					SettingsTab.DT2jTB7vWut8TbFblnKP3ht80(ref ColorSettings.DTJRzsyMN8O6SW3nv6EssY08B[this.DPndNVVkMe6qjHcF42vs81E0H].DE93z3Ws7yae2CBBNvY8vXyYj[this.DUehXqAJDaoKDCO4TWtFL9wsn]);
				}
				else
				{
					SettingsTab.DT2jTB7vWut8TbFblnKP3ht80(ref DWK9DMjzE0wRZcqckpmpdih9e.DZ0DkM6mh07U75WuMeOHxRJdl[this.DPndNVVkMe6qjHcF42vs81E0H]);
				}
			}
			else
			{
				ConfigManager.CurrentConfigName = GUILayout.TextField(ConfigManager.CurrentConfigName, Array.Empty<GUILayoutOption>());
				bool flag5 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Save config", -1, true);
				if (flag5)
				{
					ConfigManager.SaveConfig(ConfigManager.CurrentConfigName);
					ConfigManager.RefreshConfigList();
				}
				GUILayout.Space(15f);
				this.DCvcwF304yryTOmj0hIWhxxPD = GUILayout.BeginScrollView(this.DCvcwF304yryTOmj0hIWhxxPD, Array.Empty<GUILayoutOption>());
				foreach (string text in ConfigManager.ConfigFiles)
				{
					bool flag6 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW(text, -1, true);
					if (flag6)
					{
						ConfigManager.LoadConfig(text);
					}
				}
				GUILayout.EndScrollView();
				GUILayout.Space(5f);
				bool flag7 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Unhook cheat", -1, true);
				if (flag7)
				{
					CheatMain.DJgLrhYvpSK2Li0ESSVJpbHEs();
				}
			}
		}
	}

	// Token: 0x0600013F RID: 319 RVA: 0x00017AAC File Offset: 0x00015CAC
	public static void DT2jTB7vWut8TbFblnKP3ht80(ref DDSkC4O7mhA7NaljJrQwqFpAI cheatColor)
	{
		Color32 settedColor = cheatColor.settedColor;
		bool flag = !cheatColor.isGradient;
		if (flag)
		{
			GUILayout.Label(string.Format("Red: {0}, Green: {1}, Blue: {2}", settedColor.r, settedColor.g, settedColor.b), Array.Empty<GUILayoutOption>());
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			settedColor.r = (byte)DaykZgFYUc6iiIYc7svVfIhkj.DsjqvZeWOjJfMui18A7TyPd9H((float)settedColor.r, 0f, 255f, -1);
			GUILayout.Space(5f);
			settedColor.g = (byte)DaykZgFYUc6iiIYc7svVfIhkj.DsjqvZeWOjJfMui18A7TyPd9H((float)settedColor.g, 0f, 255f, -1);
			GUILayout.Space(5f);
			settedColor.b = (byte)DaykZgFYUc6iiIYc7svVfIhkj.DsjqvZeWOjJfMui18A7TyPd9H((float)settedColor.b, 0f, 255f, -1);
			GUILayout.EndHorizontal();
		}
		settedColor.a = (byte)DaykZgFYUc6iiIYc7svVfIhkj.Dd8LO0vQsbLHzOIjORGxTPXFq("Alpha: ", (int)settedColor.a, 0, 255, -1);
		cheatColor.isGradient = GUILayout.Toggle(cheatColor.isGradient, "Is rainbow", Array.Empty<GUILayoutOption>());
		bool isGradient = cheatColor.isGradient;
		if (isGradient)
		{
			GUILayout.Label("Rainbow progression multiplayer: " + cheatColor.D0tf0SqqycbnppqLHVjFHjiJL.ToString(), Array.Empty<GUILayoutOption>());
			cheatColor.D0tf0SqqycbnppqLHVjFHjiJL = DaykZgFYUc6iiIYc7svVfIhkj.DsjqvZeWOjJfMui18A7TyPd9H(cheatColor.D0tf0SqqycbnppqLHVjFHjiJL, 0.05f, 1f, -1);
		}
		cheatColor.settedColor = settedColor;
	}

	// Token: 0x0400008E RID: 142
	public Vector2 DsRo5zjEcopSClEGGPm07HcY4 = Vector2.zero;

	// Token: 0x0400008F RID: 143
	public Vector2 DCvcwF304yryTOmj0hIWhxxPD = Vector2.zero;

	// Token: 0x04000090 RID: 144
	public bool Ds2L1fexfazSUnhBlIs0GiPcU = true;

	// Token: 0x04000091 RID: 145
	public int DPndNVVkMe6qjHcF42vs81E0H = 0;

	// Token: 0x04000092 RID: 146
	public int DUehXqAJDaoKDCO4TWtFL9wsn = 0;

	// Token: 0x04000093 RID: 147
	public string DtHnD8bGCs64SC3RXpCLgxxLg = "";
}
