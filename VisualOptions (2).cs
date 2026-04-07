using System;

// Token: 0x02000044 RID: 68
public static class VisualOptions
{
	// Token: 0x17000018 RID: 24
	// (get) Token: 0x06000198 RID: 408 RVA: 0x0000492D File Offset: 0x00002B2D
	// (set) Token: 0x06000199 RID: 409 RVA: 0x0001D3BC File Offset: 0x0001B5BC
	[Binddable("Visual options", "Blur on menu")]
	[Save]
	public static bool blurOnMenu
	{
		get
		{
			return VisualOptions.DkIg6bv1OKi15tCFqK3ND9H3c;
		}
		set
		{
			bool menuOpened = CheatUI.m_menuOpened;
			if (menuOpened)
			{
				OVPlayerUI.DH6My48DQeoM5EBERjRvOtTzJ(value);
			}
			VisualOptions.DkIg6bv1OKi15tCFqK3ND9H3c = value;
		}
	}

	// Token: 0x17000019 RID: 25
	// (get) Token: 0x0600019A RID: 410 RVA: 0x00004934 File Offset: 0x00002B34
	// (set) Token: 0x0600019B RID: 411 RVA: 0x0001D3E0 File Offset: 0x0001B5E0
	[Binddable("Visual options", "Smooth open time")]
	[Save]
	public static float smoothOpenTime
	{
		get
		{
			return VisualOptions.DVu4Nv9n4OoZoch7hpXQ3Igqm;
		}
		set
		{
			bool flag = VisualOptions.DVu4Nv9n4OoZoch7hpXQ3Igqm != value;
			if (flag)
			{
				CheatUI.TimeAfterOpenMenuLasted = value;
			}
			VisualOptions.DVu4Nv9n4OoZoch7hpXQ3Igqm = value;
		}
	}

	// Token: 0x1700001A RID: 26
	// (get) Token: 0x0600019C RID: 412 RVA: 0x0000493B File Offset: 0x00002B3B
	// (set) Token: 0x0600019D RID: 413 RVA: 0x0001D40C File Offset: 0x0001B60C
	[Binddable("Visual options", "Chamsed repaint own skin")]
	[Save]
	public static bool chamsedRepaintOwnSkin
	{
		get
		{
			return VisualOptions.DEDCBqjK2XQtkoxSDQChYnsf0;
		}
		set
		{
			bool flag = false;
			bool flag2 = value != VisualOptions.DEDCBqjK2XQtkoxSDQChYnsf0;
			if (flag2)
			{
				flag = true;
			}
			VisualOptions.DEDCBqjK2XQtkoxSDQChYnsf0 = value;
			bool flag3 = flag;
			if (flag3)
			{
				try
				{
					DxqQoElYWIRjxKszo6THOr9R3.DkE7z0wvt0s3YvOIaVM0TIq3m();
				}
				catch
				{
				}
			}
		}
	}

	// Token: 0x0400016E RID: 366
	public static bool DK7vr9S8LJPC7cxQu3rQYuWoB = false;

	// Token: 0x0400016F RID: 367
	[Binddable("Visual options", "Menu width")]
	[Save]
	public static int menuWidth = 640;

	// Token: 0x04000170 RID: 368
	[Binddable("Visual options", "Menu height")]
	[Save]
	public static int menuHeight = 480;

	// Token: 0x04000171 RID: 369
	[Binddable("Visual options", "Draw tracers")]
	[Save]
	public static bool drawTracers = false;

	// Token: 0x04000172 RID: 370
	[Binddable("Visual options", "Use GL tracers")]
	[Save]
	public static bool useGLTracers = false;

	// Token: 0x04000173 RID: 371
	[Binddable("Visual options", "Tracer type")]
	[Save]
	public static DaFy3jC81gIs3ogO3tQrFBjZv tracerType = DaFy3jC81gIs3ogO3tQrFBjZv.BallisticMoved;

	// Token: 0x04000174 RID: 372
	[Binddable("Visual options", "Tracers width")]
	[Save]
	public static float tracersWidth = 0.15f;

	// Token: 0x04000175 RID: 373
	[Binddable("Visual options", "Tracers lifetime")]
	[Save]
	public static float tracersLifetime = 3f;

	// Token: 0x04000176 RID: 374
	[Binddable("Visual options", "Waling tracers")]
	[Save]
	public static bool walkingTracers;

	// Token: 0x04000177 RID: 375
	[Binddable("Visual options", "See own walking tracers")]
	[Save]
	public static bool seeOwnWalkingTracers = true;

	// Token: 0x04000178 RID: 376
	[Binddable("Visual options", "Walking tracers width")]
	[Save]
	public static float walkingTracersWidth = 0.3f;

	// Token: 0x04000179 RID: 377
	[Binddable("Visual options", "Walking tracers lifetime")]
	[Save]
	public static float walkingTracersLifetime = 2f;

	// Token: 0x0400017A RID: 378
	[Binddable("Visual options", "Walking tracers draw distance")]
	[Save]
	public static int walkingTracersDrawDistance = 75;

	// Token: 0x0400017B RID: 379
	[Binddable("Visual options", "Draw horizontal info-panel")]
	[Save]
	public static bool drawHorizontalInfoPanel = false;

	// Token: 0x0400017C RID: 380
	[Binddable("Visual options", "Info-panel padding from screen")]
	[Save]
	public static int infoPanelPaddingFromScreen = 15;

	// Token: 0x0400017D RID: 381
	[Binddable("Visual options", "Info-panel size")]
	[Save]
	public static int infoPanelSize = 15;

	// Token: 0x0400017E RID: 382
	[Binddable("Visual options", "Draw info-panel padding")]
	[Save]
	public static bool drawInfoPanelPadding = true;

	// Token: 0x0400017F RID: 383
	[Binddable("Visual options", "Info-panel padding")]
	[Save]
	public static int infoPanelPadding = 3;

	// Token: 0x04000180 RID: 384
	[Binddable("Visual options", "Info-panel padding placement")]
	[Save]
	public static DdqHqYc9mIyEgKUuWFgZd5ptC infoPanelPaddingPlacement = DdqHqYc9mIyEgKUuWFgZd5ptC.Bottom;

	// Token: 0x04000181 RID: 385
	[Binddable("Visual options", "Use custom crosshair")]
	[Save]
	public static bool useCustomCrosshair = false;

	// Token: 0x04000182 RID: 386
	[Binddable("Visual options", "Force disable default crosshair")]
	[Save]
	public static bool forceDisableDefaultCrosshair = true;

	// Token: 0x04000183 RID: 387
	[Binddable("Visual options", "Crosshair type")]
	[Save]
	public static D59abS09nbWgt31mx1rRbNbIw crosshairType = D59abS09nbWgt31mx1rRbNbIw.Solid;

	// Token: 0x04000184 RID: 388
	[Binddable("Visual options", "Crosshair height")]
	[Save]
	public static int crosshairHeight = 6;

	// Token: 0x04000185 RID: 389
	[Binddable("Visual options", "Crosshair width")]
	[Save]
	public static int crosshairWidth = 2;

	// Token: 0x04000186 RID: 390
	[Binddable("Visual options", "Crosshair gap")]
	[Save]
	public static int crosshairGap = 2;

	// Token: 0x04000187 RID: 391
	[Binddable("Visual options", "Player tracers working distance")]
	[Save]
	public static int playerTracersWorkingDistance = 100;

	// Token: 0x04000188 RID: 392
	[Binddable("Visual options", "Max player tracer points")]
	[Save]
	public static int maxPlayerTracerPoints = 60;

	// Token: 0x04000189 RID: 393
	[Binddable("Visual options", "Draw damage hitmarks")]
	[Save]
	public static bool drawDamageHitmark = false;

	// Token: 0x0400018A RID: 394
	[Binddable("Visual options", "Damage hitmarks lifetime")]
	[Save]
	public static float damageHitmarksLifetime = 5f;

	// Token: 0x0400018B RID: 395
	[Binddable("Visual options", "Is damage hitmarkers combined")]
	[Save]
	public static bool isDamageHitmarkersCombined = false;

	// Token: 0x0400018C RID: 396
	[Binddable("Visual options", "Scale combined hitmarkers")]
	[Save]
	public static bool scaleCombinedHitmarkers = true;

	// Token: 0x0400018D RID: 397
	[Binddable("Visual options", "Damage hitmarks combine distance")]
	[Save]
	public static float damageHitmarksCombineDistance = 1.5f;

	// Token: 0x0400018E RID: 398
	[Binddable("Visual options", "Disallow particles")]
	[Save]
	public static bool disallowParticles = false;

	// Token: 0x0400018F RID: 399
	[Binddable("Visual options", "Disallow weapon traces")]
	[Save]
	public static bool disallowWeaponTraces = false;

	// Token: 0x04000190 RID: 400
	[Binddable("Visual options", "Draw info")]
	[Save]
	public static bool drawInfo = true;

	// Token: 0x04000191 RID: 401
	[Binddable("Visual options", "Draw background blackout")]
	[Save]
	public static bool drawBackgroundBlackout = true;

	// Token: 0x04000192 RID: 402
	public static bool DkIg6bv1OKi15tCFqK3ND9H3c = true;

	// Token: 0x04000193 RID: 403
	[Binddable("Visual options", "Menu circling radius")]
	[Save]
	public static int menuCirclingRadius = 5;

	// Token: 0x04000194 RID: 404
	[Binddable("Visual options", "Smooth menu open")]
	[Save]
	public static bool smoothMenuOpen = true;

	// Token: 0x04000195 RID: 405
	public static float DVu4Nv9n4OoZoch7hpXQ3Igqm = 0.25f;

	// Token: 0x04000196 RID: 406
	[Binddable("Visual options", "Hide game elements on menu")]
	[Save]
	public static bool hideGameElementsOnMenu = false;

	// Token: 0x04000197 RID: 407
	[Binddable("Visual options", "Use legacy sliders")]
	[Save]
	public static bool useLegacySliders = false;

	// Token: 0x04000198 RID: 408
	[Binddable("Visual options", "Rainbow fading on menu header")]
	[Save]
	public static bool rainbowFadingOnMenuHeader = false;

	// Token: 0x04000199 RID: 409
	[Binddable("Visual options", "Enable user logger")]
	[Save]
	public static bool enableUserLogger = false;

	// Token: 0x0400019A RID: 410
	[Binddable("Visual options", "Logger text outline")]
	[Save]
	public static D0AV781xWWtYY2qCFm7HkKkVd loggerTextOutline = D0AV781xWWtYY2qCFm7HkKkVd.None;

	// Token: 0x0400019B RID: 411
	[Binddable("Visual options", "Logger text case")]
	[Save]
	public static DePaBRdin8seoNRxer5k6mm66 loggerTextCase = DePaBRdin8seoNRxer5k6mm66.Default;

	// Token: 0x0400019C RID: 412
	[Binddable("Visual options", "Player steps circle")]
	[Save]
	public static bool playerStepsCircle = false;

	// Token: 0x0400019D RID: 413
	[Binddable("Visual options", "See own steps")]
	[Save]
	public static bool seeOwnSteps = false;

	// Token: 0x0400019E RID: 414
	[Binddable("Visual options", "Steps draw distance")]
	[Save]
	public static int stepsDrawDistance = 100;

	// Token: 0x0400019F RID: 415
	[Binddable("Visual options", "Steps spreading distance")]
	[Save]
	public static float stepsSpreadingDistance = 1f;

	// Token: 0x040001A0 RID: 416
	[Binddable("Visual options", "Steps run distance multiplier")]
	[Save]
	public static float stepsRunDistanceMultiplier = 1.5f;

	// Token: 0x040001A1 RID: 417
	[Binddable("Visual options", "Steps drop distance multiplier")]
	[Save]
	public static float stepsDropDistanceMultiplier = 1.8f;

	// Token: 0x040001A2 RID: 418
	[Binddable("Visual options", "Steps lifetime")]
	[Save]
	public static float stepsLifetime = 1f;

	// Token: 0x040001A3 RID: 419
	[Binddable("Visual options", "Show fast reconnect control window")]
	[Save]
	public static bool showFastReconnectControlWindow = false;

	// Token: 0x040001A4 RID: 420
	[Binddable("Visual options", "Show current nickname in fast reconnect control window")]
	[Save]
	public static bool showCurrentNicknameInFastReconnectControlWindow = false;

	// Token: 0x040001A5 RID: 421
	public static bool DEDCBqjK2XQtkoxSDQChYnsf0 = false;
}
