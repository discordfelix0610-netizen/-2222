using System;
using SDG.Unturned;
using UnityEngine;

// Token: 0x02000038 RID: 56
public class VisualsTab : TabBase
{
	// Token: 0x06000145 RID: 325 RVA: 0x00004743 File Offset: 0x00002943
	public override string GetName()
	{
		return "Visuals";
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00004596 File Offset: 0x00002796
	public override TabCount GetTabCounts()
	{
		return TabCount.Three;
	}

	// Token: 0x06000147 RID: 327 RVA: 0x00017FC8 File Offset: 0x000161C8
	public override void DoTab(TabCount tc)
	{
		bool flag = tc == TabCount.One;
		if (flag)
		{
			VisualsTab.D0HBUrsrrdXkoP1uvcMRGNdW9 = GUILayout.BeginScrollView(VisualsTab.D0HBUrsrrdXkoP1uvcMRGNdW9, Array.Empty<GUILayoutOption>());
			base.DASl4VN3xc6lVBv0v4I15gyat("Preferences");
			VisualOptions.drawTracers = GUILayout.Toggle(VisualOptions.drawTracers, "Draw tracers", Array.Empty<GUILayoutOption>());
			bool drawTracers = VisualOptions.drawTracers;
			if (drawTracers)
			{
				VisualOptions.useGLTracers = GUILayout.Toggle(VisualOptions.useGLTracers, "Use GL tracers", Array.Empty<GUILayoutOption>());
				VisualOptions.tracerType = VisualOptions.tracerType.DwV7vJRTuMvTDQwbPnuO9NqwA("Tracer type: ", VisualOptions.tracerType.DjpI9MCEtFTHv4J2WKLghtS8N());
				VisualOptions.tracersLifetime = DaykZgFYUc6iiIYc7svVfIhkj.DU2tOW7wJR6tI2OjD0NmuPxvi("Tracer lifetime: ", VisualOptions.tracersLifetime, 0f, 6f, -1);
				VisualOptions.tracersWidth = DaykZgFYUc6iiIYc7svVfIhkj.DU2tOW7wJR6tI2OjD0NmuPxvi("Tracer width: ", VisualOptions.tracersWidth, 0f, 1f, -1);
			}
			VisualOptions.drawDamageHitmark = GUILayout.Toggle(VisualOptions.drawDamageHitmark, "Draw damage hitmark", Array.Empty<GUILayoutOption>());
			bool drawDamageHitmark = VisualOptions.drawDamageHitmark;
			if (drawDamageHitmark)
			{
				VisualOptions.damageHitmarksLifetime = DaykZgFYUc6iiIYc7svVfIhkj.DU2tOW7wJR6tI2OjD0NmuPxvi("Damage hitmarks: ", VisualOptions.damageHitmarksLifetime, 0f, 10f, -1);
				VisualOptions.isDamageHitmarkersCombined = GUILayout.Toggle(VisualOptions.isDamageHitmarkersCombined, "Use combined damage hitmarkers", Array.Empty<GUILayoutOption>());
				bool isDamageHitmarkersCombined = VisualOptions.isDamageHitmarkersCombined;
				if (isDamageHitmarkersCombined)
				{
					VisualOptions.damageHitmarksCombineDistance = DaykZgFYUc6iiIYc7svVfIhkj.DU2tOW7wJR6tI2OjD0NmuPxvi("Damage hitmarkers combine distance: ", VisualOptions.damageHitmarksCombineDistance, 0f, 5f, -1);
				}
			}
			VisualOptions.walkingTracers = GUILayout.Toggle(VisualOptions.walkingTracers, "Walking tracers", Array.Empty<GUILayoutOption>());
			bool walkingTracers = VisualOptions.walkingTracers;
			if (walkingTracers)
			{
				VisualOptions.seeOwnWalkingTracers = GUILayout.Toggle(VisualOptions.seeOwnWalkingTracers, "See own walking tracers", Array.Empty<GUILayoutOption>());
				VisualOptions.walkingTracersWidth = DaykZgFYUc6iiIYc7svVfIhkj.DU2tOW7wJR6tI2OjD0NmuPxvi("Walking tracers width: ", VisualOptions.walkingTracersWidth, 0.01f, 1f, -1);
				VisualOptions.walkingTracersLifetime = DaykZgFYUc6iiIYc7svVfIhkj.DU2tOW7wJR6tI2OjD0NmuPxvi("Walking tracers lifetime: ", VisualOptions.walkingTracersLifetime, 0f, 6f, -1);
				VisualOptions.walkingTracersDrawDistance = DaykZgFYUc6iiIYc7svVfIhkj.Dd8LO0vQsbLHzOIjORGxTPXFq("Walking tracers draw distnace: ", VisualOptions.walkingTracersDrawDistance, 10, 250, -1);
			}
			VisualOptions.useCustomCrosshair = GUILayout.Toggle(VisualOptions.useCustomCrosshair, "Use custom crosshair", Array.Empty<GUILayoutOption>());
			bool useCustomCrosshair = VisualOptions.useCustomCrosshair;
			if (useCustomCrosshair)
			{
				VisualOptions.forceDisableDefaultCrosshair = GUILayout.Toggle(VisualOptions.forceDisableDefaultCrosshair, "Force disable default crosshair", Array.Empty<GUILayoutOption>());
				VisualOptions.crosshairWidth = DaykZgFYUc6iiIYc7svVfIhkj.Dd8LO0vQsbLHzOIjORGxTPXFq("Crosshair width: ", VisualOptions.crosshairWidth, 1, 15, -1);
				VisualOptions.crosshairHeight = DaykZgFYUc6iiIYc7svVfIhkj.Dd8LO0vQsbLHzOIjORGxTPXFq("Crosshair height: ", VisualOptions.crosshairHeight, 2, 40, -1);
				bool flag2 = VisualOptions.crosshairType == D59abS09nbWgt31mx1rRbNbIw.Gap;
				if (flag2)
				{
					VisualOptions.crosshairGap = DaykZgFYUc6iiIYc7svVfIhkj.Dd8LO0vQsbLHzOIjORGxTPXFq("Crosshair gap: ", VisualOptions.crosshairGap, 0, 20, -1);
				}
				VisualOptions.crosshairType = VisualOptions.crosshairType.DwV7vJRTuMvTDQwbPnuO9NqwA("Crosshair type: ", VisualOptions.crosshairType.ToString());
			}
			VisualOptions.drawHorizontalInfoPanel = GUILayout.Toggle(VisualOptions.drawHorizontalInfoPanel, "Draw horizontal info-panel", Array.Empty<GUILayoutOption>());
			bool drawHorizontalInfoPanel = VisualOptions.drawHorizontalInfoPanel;
			if (drawHorizontalInfoPanel)
			{
				VisualOptions.infoPanelPaddingFromScreen = DaykZgFYUc6iiIYc7svVfIhkj.Dd8LO0vQsbLHzOIjORGxTPXFq("Info-panel padding from screen: ", VisualOptions.infoPanelPaddingFromScreen, 0, 50, -1);
				VisualOptions.infoPanelSize = DaykZgFYUc6iiIYc7svVfIhkj.Dd8LO0vQsbLHzOIjORGxTPXFq("Info-panel size: ", VisualOptions.infoPanelSize, 6, 35, -1);
				VisualOptions.drawInfoPanelPadding = GUILayout.Toggle(VisualOptions.drawInfoPanelPadding, "Draw info-panel padding", Array.Empty<GUILayoutOption>());
				bool drawInfoPanelPadding = VisualOptions.drawInfoPanelPadding;
				if (drawInfoPanelPadding)
				{
					VisualOptions.infoPanelPadding = DaykZgFYUc6iiIYc7svVfIhkj.Dd8LO0vQsbLHzOIjORGxTPXFq("Info-panel padding: ", VisualOptions.infoPanelPadding, 0, 5, -1);
					VisualOptions.infoPanelPaddingPlacement = VisualOptions.infoPanelPaddingPlacement.DwV7vJRTuMvTDQwbPnuO9NqwA("Padding placement: ", VisualOptions.infoPanelPaddingPlacement.ToString());
				}
			}
			VisualOptions.drawInfo = GUILayout.Toggle(VisualOptions.drawInfo, "Draw info", Array.Empty<GUILayoutOption>());
			VisualOptions.drawBackgroundBlackout = GUILayout.Toggle(VisualOptions.drawBackgroundBlackout, "Draw background blackout", Array.Empty<GUILayoutOption>());
			VisualOptions.blurOnMenu = GUILayout.Toggle(VisualOptions.blurOnMenu, "Blur on menu", Array.Empty<GUILayoutOption>());
			VisualOptions.smoothMenuOpen = GUILayout.Toggle(VisualOptions.smoothMenuOpen, "Smooth menu open", Array.Empty<GUILayoutOption>());
			bool smoothMenuOpen = VisualOptions.smoothMenuOpen;
			if (smoothMenuOpen)
			{
				VisualOptions.smoothOpenTime = DaykZgFYUc6iiIYc7svVfIhkj.DU2tOW7wJR6tI2OjD0NmuPxvi("Smooth open time: ", VisualOptions.smoothOpenTime, 0.05f, 0.5f, -1);
			}
			VisualOptions.hideGameElementsOnMenu = GUILayout.Toggle(VisualOptions.hideGameElementsOnMenu, "Hide game elements on menu", Array.Empty<GUILayoutOption>());
			VisualOptions.menuCirclingRadius = DaykZgFYUc6iiIYc7svVfIhkj.Dd8LO0vQsbLHzOIjORGxTPXFq("Menu circling: ", VisualOptions.menuCirclingRadius, 0, 20, -1);
			VisualOptions.enableUserLogger = GUILayout.Toggle(VisualOptions.enableUserLogger, "Use user logger", Array.Empty<GUILayoutOption>());
			bool enableUserLogger = VisualOptions.enableUserLogger;
			if (enableUserLogger)
			{
				VisualOptions.loggerTextOutline = VisualOptions.loggerTextOutline.DwV7vJRTuMvTDQwbPnuO9NqwA("Logger text outline: ", VisualOptions.loggerTextOutline.Dbv64prQrAUwD7X0MDj8Oy0KA());
				VisualOptions.loggerTextCase = VisualOptions.loggerTextCase.DwV7vJRTuMvTDQwbPnuO9NqwA("Logger text case: ", VisualOptions.loggerTextCase.DiSQHoIaUnyO003oVoPIUulb0());
			}
			VisualOptions.playerStepsCircle = GUILayout.Toggle(VisualOptions.playerStepsCircle, "Circle player steps", Array.Empty<GUILayoutOption>());
			bool playerStepsCircle = VisualOptions.playerStepsCircle;
			if (playerStepsCircle)
			{
				VisualOptions.seeOwnSteps = GUILayout.Toggle(VisualOptions.seeOwnSteps, "See own steps", Array.Empty<GUILayoutOption>());
				VisualOptions.stepsDrawDistance = DaykZgFYUc6iiIYc7svVfIhkj.Dd8LO0vQsbLHzOIjORGxTPXFq("Steps draw distance: ", VisualOptions.stepsDrawDistance, 5, 500, -1);
				VisualOptions.stepsLifetime = DaykZgFYUc6iiIYc7svVfIhkj.DU2tOW7wJR6tI2OjD0NmuPxvi("Steps lifetime: ", VisualOptions.stepsLifetime, 0.25f, 5f, -1);
				VisualOptions.stepsSpreadingDistance = DaykZgFYUc6iiIYc7svVfIhkj.DU2tOW7wJR6tI2OjD0NmuPxvi("Steps spreading distance: ", VisualOptions.stepsSpreadingDistance, 0f, 5f, -1);
				VisualOptions.stepsRunDistanceMultiplier = DaykZgFYUc6iiIYc7svVfIhkj.DU2tOW7wJR6tI2OjD0NmuPxvi("Steps run distance multiplier: ", VisualOptions.stepsRunDistanceMultiplier, 1f, 4f, -1);
				VisualOptions.stepsDropDistanceMultiplier = DaykZgFYUc6iiIYc7svVfIhkj.DU2tOW7wJR6tI2OjD0NmuPxvi("Steps drop distance multiplier: ", VisualOptions.stepsDropDistanceMultiplier, 1f, 4f, -1);
			}
			VisualOptions.chamsedRepaintOwnSkin = GUILayout.Toggle(VisualOptions.chamsedRepaintOwnSkin, "Chamsed repaint own skin", Array.Empty<GUILayoutOption>());
			GUILayout.EndScrollView();
		}
		else
		{
			bool flag3 = tc == TabCount.Two;
			if (flag3)
			{
				VisualsTab.DgQJJs3F4GRlDqMIE82HZJmol = GUILayout.BeginScrollView(VisualsTab.DgQJJs3F4GRlDqMIE82HZJmol, Array.Empty<GUILayoutOption>());
				base.DASl4VN3xc6lVBv0v4I15gyat("Optimization");
				DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Master texture limit: " + QualitySettings.masterTextureLimit.ToString(), -1, true);
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				for (int i = 0; i < 6; i++)
				{
					bool flag4 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW(i.ToString(), -1, true);
					if (flag4)
					{
						QualitySettings.masterTextureLimit = i;
					}
				}
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				for (int j = 6; j < 11; j++)
				{
					bool flag5 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW(j.ToString(), -1, true);
					if (flag5)
					{
						QualitySettings.masterTextureLimit = j;
					}
				}
				GUILayout.EndHorizontal();
				QualitySettings.lodBias = DaykZgFYUc6iiIYc7svVfIhkj.DU2tOW7wJR6tI2OjD0NmuPxvi("LOD scaling: ", QualitySettings.lodBias, 0.05f, 20f, -1);
				VisualOptions.disallowParticles = GUILayout.Toggle(VisualOptions.disallowParticles, "Disallow particles", Array.Empty<GUILayoutOption>());
				VisualOptions.disallowWeaponTraces = GUILayout.Toggle(VisualOptions.disallowWeaponTraces, "Disallow weapon traces", Array.Empty<GUILayoutOption>());
				bool flag6 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Delete skybox", -1, true);
				if (flag6)
				{
					RenderSettings.skybox = null;
				}
				bool flag7 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Remove All UIs", -1, true);
				if (flag7)
				{
					DaykZgFYUc6iiIYc7svVfIhkj.DW1M1JbVIAJB50PM9mr00lySi();
				}
				bool flag8 = DaykZgFYUc6iiIYc7svVfIhkj.DeSjXgOmTcIVIUW4IEyHLRpMW("Clear camera scripts", -1, true);
				if (flag8)
				{
					DhJgsQquZZVQBmcyqbWYET6ER.D4ZXLSiWMi46bnXMYQ0O7yaof();
				}
				GUILayout.EndScrollView();
			}
			else
			{
				base.DASl4VN3xc6lVBv0v4I15gyat("Viewmodel");
				Provider.preferenceData.Viewmodel.Field_Of_View_Aim = DaykZgFYUc6iiIYc7svVfIhkj.DU2tOW7wJR6tI2OjD0NmuPxvi("FOV aim: ", Provider.preferenceData.Viewmodel.Field_Of_View_Aim, 15f, 180f, -1);
				Provider.preferenceData.Viewmodel.Field_Of_View_Hip = DaykZgFYUc6iiIYc7svVfIhkj.DU2tOW7wJR6tI2OjD0NmuPxvi("FOV hip: ", Provider.preferenceData.Viewmodel.Field_Of_View_Hip, 15f, 180f, -1);
				Provider.preferenceData.Viewmodel.Offset_Depth = DaykZgFYUc6iiIYc7svVfIhkj.DU2tOW7wJR6tI2OjD0NmuPxvi("Offset depth: ", Provider.preferenceData.Viewmodel.Offset_Depth, -5f, 5f, -1);
				Provider.preferenceData.Viewmodel.Offset_Horizontal = DaykZgFYUc6iiIYc7svVfIhkj.DU2tOW7wJR6tI2OjD0NmuPxvi("Offset horizontal: ", Provider.preferenceData.Viewmodel.Offset_Horizontal, -5f, 5f, -1);
				Provider.preferenceData.Viewmodel.Offset_Vertical = DaykZgFYUc6iiIYc7svVfIhkj.DU2tOW7wJR6tI2OjD0NmuPxvi("Offset vertical: ", Provider.preferenceData.Viewmodel.Offset_Vertical, -5f, 5f, -1);
			}
		}
	}

	// Token: 0x04000098 RID: 152
	public static Vector2 DgQJJs3F4GRlDqMIE82HZJmol = Vector2.zero;

	// Token: 0x04000099 RID: 153
	public static Vector2 D0HBUrsrrdXkoP1uvcMRGNdW9 = Vector2.zero;
}
