using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x0200066A RID: 1642
	public class EBBlur
	{
		// Token: 0x06002DB1 RID: 11697 RVA: 0x000BF9B0 File Offset: 0x000BDBB0
		static EBBlur()
		{
			EBBlur.Initialize();
		}

		// Token: 0x06002DB2 RID: 11698 RVA: 0x000BFA04 File Offset: 0x000BDC04
		private static void Initialize()
		{
			if (EBBlur._BlurShader == null)
			{
				EBBlur._BlurShader = Shader.Find("EBG/Effects/Blur");
				if (EBBlur._BlurShader == null)
				{
					Debug.LogError("Could not find EBG/Effects/Blur", new object[0]);
					return;
				}
				EBBlur._BlurMaterial = new Material(EBBlur._BlurShader);
				EBBlur._BlurMaterial.hideFlags = HideFlags.NotEditable;
				EBBlur.BlurOffsetProperty = Shader.PropertyToID(EBBlur._BlurOffsetName);
				EBBlur.BlurWeightProperty = Shader.PropertyToID(EBBlur._BlurWeightName);
				EBBlur.BlurStepSizeProperty = Shader.PropertyToID(EBBlur._BlurStepSizeName);
				EBBlur.BlurRampProperty = Shader.PropertyToID(EBBlur._BlurRampName);
			}
		}

		// Token: 0x06002DB3 RID: 11699 RVA: 0x000BFAA8 File Offset: 0x000BDCA8
		public static void Apply(EBBlur.eBLUR_DIRECTION dir, EBBlur.eBLUR_MODE mode, RenderTexture src, RenderTexture dst, float sigma, float ramp = 1f, float blurScale = 1f, float size = 1f)
		{
			EBBlur.eBLUR_PASS pass = EBBlur.eBLUR_PASS.Unknown;
			Vector4 zero = Vector4.zero;
			Vector4 zero2 = Vector4.zero;
			if (mode == EBBlur.eBLUR_MODE.Box)
			{
				zero.x = -1f;
				zero.y = 1f;
				zero2.x = 0.25f;
				zero2.y = 0.25f;
				pass = EBBlur.eBLUR_PASS.Box;
			}
			else if (mode == EBBlur.eBLUR_MODE.GaussianTap3 || mode == EBBlur.eBLUR_MODE.GaussianTap3Ramp)
			{
				zero.x = 0f;
				zero.y = 1f;
				zero2.x = 0.5f;
				zero2.y = 0.25f;
				pass = ((mode != EBBlur.eBLUR_MODE.GaussianTap3) ? EBBlur.eBLUR_PASS.GaussianTap3Ramp : EBBlur.eBLUR_PASS.GaussianTap3);
			}
			else if (mode == EBBlur.eBLUR_MODE.GaussianTap5 || mode == EBBlur.eBLUR_MODE.GaussianTap5Ramp)
			{
				zero.x = 0f;
				zero.y = 1.2f;
				zero2.x = 0.375f;
				zero2.y = 0.3125f;
				pass = ((mode != EBBlur.eBLUR_MODE.GaussianTap5) ? EBBlur.eBLUR_PASS.GaussianTap3Ramp : EBBlur.eBLUR_PASS.GaussianTap3);
			}
			else if (mode == EBBlur.eBLUR_MODE.GaussianTap7 || mode == EBBlur.eBLUR_MODE.GaussianTap7Ramp)
			{
				zero.x = 0f;
				zero.y = 1.3333334f;
				zero.z = 3f;
				zero2.x = 0.27559054f;
				zero2.y = 0.33070865f;
				zero2.z = 0.031496063f;
				pass = ((mode != EBBlur.eBLUR_MODE.GaussianTap7) ? EBBlur.eBLUR_PASS.GaussianTap7Ramp : EBBlur.eBLUR_PASS.GaussianTap7);
			}
			else if (mode == EBBlur.eBLUR_MODE.GaussianTap9 || mode == EBBlur.eBLUR_MODE.GaussianTap9Ramp)
			{
				zero.x = 0f;
				zero.y = 1.3846154f;
				zero.z = 3.2307692f;
				zero2.x = 0.22702703f;
				zero2.y = 0.31621623f;
				zero2.z = 0.07027027f;
				pass = ((mode != EBBlur.eBLUR_MODE.GaussianTap9) ? EBBlur.eBLUR_PASS.GaussianTap7Ramp : EBBlur.eBLUR_PASS.GaussianTap7);
			}
			EBBlur._BlurMaterial.SetFloat("_BlurPowerMult", blurScale);
			EBBlur._BlurMaterial.SetVector(EBBlur.BlurOffsetProperty, zero);
			EBBlur._BlurMaterial.SetVector(EBBlur.BlurWeightProperty, zero2);
			Vector2 zero3 = Vector2.zero;
			if ((dir & EBBlur.eBLUR_DIRECTION.Horizontal) != (EBBlur.eBLUR_DIRECTION)0)
			{
				zero3.x = size / (float)src.width;
			}
			if ((dir & EBBlur.eBLUR_DIRECTION.Vertical) != (EBBlur.eBLUR_DIRECTION)0)
			{
				zero3.y = size / (float)src.height;
			}
			EBBlur._BlurMaterial.SetVector(EBBlur.BlurStepSizeProperty, zero3);
			if (mode == EBBlur.eBLUR_MODE.GaussianTap3Ramp || mode == EBBlur.eBLUR_MODE.GaussianTap5Ramp || mode == EBBlur.eBLUR_MODE.GaussianTap7Ramp || mode == EBBlur.eBLUR_MODE.GaussianTap9Ramp)
			{
				EBBlur._BlurMaterial.SetFloat(EBBlur.BlurRampProperty, ramp);
			}
			Graphics.Blit(src, dst, EBBlur._BlurMaterial, (int)pass);
		}

		// Token: 0x04001D24 RID: 7460
		private static Shader _BlurShader;

		// Token: 0x04001D25 RID: 7461
		private static Material _BlurMaterial;

		// Token: 0x04001D26 RID: 7462
		private static string _BlurOffsetName = "_BlurOffset";

		// Token: 0x04001D27 RID: 7463
		private static string _BlurWeightName = "_BlurWeight";

		// Token: 0x04001D28 RID: 7464
		private static string _BlurStepSizeName = "_StepSize";

		// Token: 0x04001D29 RID: 7465
		private static string _BlurRampName = "_Ramp";

		// Token: 0x04001D2A RID: 7466
		public static int BlurOffsetProperty = -1;

		// Token: 0x04001D2B RID: 7467
		public static int BlurWeightProperty = -1;

		// Token: 0x04001D2C RID: 7468
		public static int BlurStepSizeProperty = -1;

		// Token: 0x04001D2D RID: 7469
		public static int BlurRampProperty = -1;

		// Token: 0x0200066B RID: 1643
		public enum eBLUR_DIRECTION
		{
			// Token: 0x04001D2F RID: 7471
			Horizontal = 1,
			// Token: 0x04001D30 RID: 7472
			Vertical,
			// Token: 0x04001D31 RID: 7473
			All
		}

		// Token: 0x0200066C RID: 1644
		public enum eBLUR_MODE
		{
			// Token: 0x04001D33 RID: 7475
			GaussianTap3,
			// Token: 0x04001D34 RID: 7476
			GaussianTap3Ramp,
			// Token: 0x04001D35 RID: 7477
			GaussianTap5,
			// Token: 0x04001D36 RID: 7478
			GaussianTap5Ramp,
			// Token: 0x04001D37 RID: 7479
			GaussianTap7,
			// Token: 0x04001D38 RID: 7480
			GaussianTap7Ramp,
			// Token: 0x04001D39 RID: 7481
			GaussianTap9,
			// Token: 0x04001D3A RID: 7482
			GaussianTap9Ramp,
			// Token: 0x04001D3B RID: 7483
			Box,
			// Token: 0x04001D3C RID: 7484
			NumTaps
		}

		// Token: 0x0200066D RID: 1645
		private enum eBLUR_PASS
		{
			// Token: 0x04001D3E RID: 7486
			Unknown = -1,
			// Token: 0x04001D3F RID: 7487
			GaussianTap3,
			// Token: 0x04001D40 RID: 7488
			GaussianTap3Ramp,
			// Token: 0x04001D41 RID: 7489
			GaussianTap5 = 0,
			// Token: 0x04001D42 RID: 7490
			GaussianTap5Ramp,
			// Token: 0x04001D43 RID: 7491
			GaussianTap7,
			// Token: 0x04001D44 RID: 7492
			GaussianTap7Ramp,
			// Token: 0x04001D45 RID: 7493
			GaussianTap9 = 2,
			// Token: 0x04001D46 RID: 7494
			GaussianTap9Ramp,
			// Token: 0x04001D47 RID: 7495
			Box,
			// Token: 0x04001D48 RID: 7496
			NumPasses
		}
	}
}
