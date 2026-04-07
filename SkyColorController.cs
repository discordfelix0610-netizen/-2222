using System;
using UnityEngine;

namespace Unturned_IMW
{
	// Token: 0x0200000A RID: 10
	public class SkyColorController : global::UnityEngine.MonoBehaviour
	{
		// Token: 0x0600004F RID: 79 RVA: 0x000056B8 File Offset: 0x000038B8
		private void Start()
		{
			if (!global::Unturned_IMW.SkyColorController.originalColorSaved)
			{
				global::Unturned_IMW.SkyColorController.originalAmbientSkyColor = global::UnityEngine.RenderSettings.ambientSkyColor;
				global::Unturned_IMW.SkyColorController.originalSkyboxMaterial = global::UnityEngine.RenderSettings.skybox;
				global::Unturned_IMW.SkyColorController.originalColorSaved = true;
			}
			if (global::Unturned_IMW.SkyColorController.customSkyboxMaterial == null)
			{
				this.CreateCustomSkyboxMaterial();
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000056EE File Offset: 0x000038EE
		private void Update()
		{
			if (global::Unturned_IMW.AntiSpy.IsSpying || global::Unturned_IMW.Menu.Config.misc.antiSpyPanicMode)
			{
				this.RestoreOriginalSky();
				return;
			}
			if (global::Unturned_IMW.Menu.Config.misc.customSkyColor)
			{
				this.ApplyCustomSkyColor();
				return;
			}
			this.RestoreOriginalSky();
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00005730 File Offset: 0x00003930
		private void CreateCustomSkyboxMaterial()
		{
			global::UnityEngine.Shader shader = global::UnityEngine.Shader.Find("Skybox/6 Sided");
			if (shader == null)
			{
				shader = global::UnityEngine.Shader.Find("Skybox/Procedural");
			}
			if (shader != null)
			{
				global::Unturned_IMW.SkyColorController.customSkyboxMaterial = new global::UnityEngine.Material(shader);
				return;
			}
			global::Unturned_IMW.SkyColorController.customSkyboxMaterial = new global::UnityEngine.Material(global::UnityEngine.Shader.Find("Standard"));
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00005788 File Offset: 0x00003988
		private void ApplyCustomSkyColor()
		{
			global::UnityEngine.RenderSettings.ambientSkyColor = global::Unturned_IMW.Menu.Config.misc.skyColor;
			global::UnityEngine.Camera main = global::UnityEngine.Camera.main;
			if (main != null)
			{
				main.clearFlags = 2;
				main.backgroundColor = global::Unturned_IMW.Menu.Config.misc.skyColor;
			}
			global::UnityEngine.RenderSettings.ambientEquatorColor = global::Unturned_IMW.Menu.Config.misc.skyColor * 0.5f;
			global::UnityEngine.RenderSettings.ambientGroundColor = global::Unturned_IMW.Menu.Config.misc.skyColor * 0.2f;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00005810 File Offset: 0x00003A10
		private void RestoreOriginalSky()
		{
			global::UnityEngine.RenderSettings.ambientSkyColor = global::Unturned_IMW.SkyColorController.originalAmbientSkyColor;
			if (global::Unturned_IMW.SkyColorController.originalSkyboxMaterial != null)
			{
				global::UnityEngine.RenderSettings.skybox = global::Unturned_IMW.SkyColorController.originalSkyboxMaterial;
			}
			global::UnityEngine.Camera main = global::UnityEngine.Camera.main;
			if (main != null)
			{
				main.clearFlags = 1;
			}
			global::UnityEngine.RenderSettings.ambientEquatorColor = new global::UnityEngine.Color(0.114f, 0.125f, 0.133f, 1f);
			global::UnityEngine.RenderSettings.ambientGroundColor = new global::UnityEngine.Color(0.047f, 0.043f, 0.035f, 1f);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00005890 File Offset: 0x00003A90
		private void OnDestroy()
		{
			this.RestoreOriginalSky();
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00005898 File Offset: 0x00003A98
		public SkyColorController()
		{
		}

		// Token: 0x04000056 RID: 86
		private static global::UnityEngine.Color originalAmbientSkyColor;

		// Token: 0x04000057 RID: 87
		private static global::UnityEngine.Material originalSkyboxMaterial;

		// Token: 0x04000058 RID: 88
		private static global::UnityEngine.Material customSkyboxMaterial;

		// Token: 0x04000059 RID: 89
		private static bool originalColorSaved;
	}
}
