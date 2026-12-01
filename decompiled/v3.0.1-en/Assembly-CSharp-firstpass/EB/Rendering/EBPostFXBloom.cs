using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000652 RID: 1618
	[ExecuteInEditMode]
	public class EBPostFXBloom : EBPostFX
	{
		// Token: 0x06002D06 RID: 11526 RVA: 0x000B94A8 File Offset: 0x000B76A8
		public EBPostFXBloom()
		{
			this._BloomBlurWidth[0] = new int[]
			{
				64,
				64
			};
			this._BloomBlurHeight[0] = new int[]
			{
				32,
				32
			};
			this._BloomBlurWidth[1] = new int[]
			{
				128,
				128
			};
			this._BloomBlurHeight[1] = new int[]
			{
				128,
				128
			};
		}

		// Token: 0x06002D07 RID: 11527 RVA: 0x000B95A4 File Offset: 0x000B77A4
		public override void BindMaterial(Material composite, Material lowResComposite)
		{
			this.CompMaterial = lowResComposite;
		}

		// Token: 0x06002D08 RID: 11528 RVA: 0x000B95B0 File Offset: 0x000B77B0
		public void SetBloomColor(Color bloomColor)
		{
			this._BloomColor = bloomColor;
		}

		// Token: 0x06002D09 RID: 11529 RVA: 0x000B95BC File Offset: 0x000B77BC
		public void SetBloomRamp(float bloomRamp)
		{
			this._BloomRamp = bloomRamp;
		}

		// Token: 0x06002D0A RID: 11530 RVA: 0x000B95C8 File Offset: 0x000B77C8
		public void SetBloomBlur(float bloomBlur)
		{
			this._BloomBlurSigma = bloomBlur;
		}

		// Token: 0x06002D0B RID: 11531 RVA: 0x000B95D4 File Offset: 0x000B77D4
		public void SetBloomIntensity(float intensity)
		{
			this._BloomIntensity = intensity;
		}

		// Token: 0x06002D0C RID: 11532 RVA: 0x000B95E0 File Offset: 0x000B77E0
		public override void Init(EBPostFX.Config config)
		{
			this._BloomBlurTexturesCount = this._BloomBlurWidth[(int)config.quality].Length;
			this._BloomBlurTextures = new RenderTexture[this._BloomBlurTexturesCount];
			for (int i = 0; i < this._BloomBlurTexturesCount; i++)
			{
				this._BloomBlurTextures[i] = new RenderTexture(this._BloomBlurWidth[(int)config.quality][i], this._BloomBlurHeight[(int)config.quality][i], 0, RenderTextureFormat.ARGB32);
				this._BloomBlurTextures[i].name = "BloomDownSampleTexture" + i;
				this._BloomBlurTextures[i].Create();
			}
			this._BloomColorProperty = Shader.PropertyToID(this._BloomColorName);
			this._BloomIntensityProperty = Shader.PropertyToID(this._BloomIntensityName);
			this._BloomTextureProperty = Shader.PropertyToID(this._BloomTextureName);
		}

		// Token: 0x06002D0D RID: 11533 RVA: 0x000B96B8 File Offset: 0x000B78B8
		public override void Destroy()
		{
			for (int i = 0; i < this._BloomBlurTexturesCount; i++)
			{
				if (this._BloomBlurTextures[i] != null)
				{
					UnityEngine.Object.Destroy(this._BloomBlurTextures[i]);
				}
			}
			this._BloomBlurTextures = null;
			this._BloomBlurTexturesCount = 0;
		}

		// Token: 0x06002D0E RID: 11534 RVA: 0x000B970C File Offset: 0x000B790C
		public override void Apply(RenderTexture baseTexture, Camera camera)
		{
			RenderTexture src = baseTexture;
			if (this.LowResColorHandler != null)
			{
				src = this.LowResColorHandler(baseTexture, camera, EBPostFX.eRENDER_RESULT.Blurred);
			}
			this._BloomBlurTextures[this._BloomBlurTexturesCount - 1].DiscardContents();
			EBBlur.Apply(EBBlur.eBLUR_DIRECTION.Horizontal, EBBlur.eBLUR_MODE.GaussianTap9Ramp, src, this._BloomBlurTextures[0], this._BloomBlurSigma, this._BloomRamp, 1f, 1f);
			EBBlur.Apply(EBBlur.eBLUR_DIRECTION.Vertical, EBBlur.eBLUR_MODE.GaussianTap9, this._BloomBlurTextures[0], this._BloomBlurTextures[1], this._BloomBlurSigma, 1f, 1f, 1f);
			this._BloomBlurTextures[0].DiscardContents();
			for (int i = 2; i < this._BloomBlurTexturesCount; i += 2)
			{
				EBBlur.Apply(EBBlur.eBLUR_DIRECTION.Horizontal, EBBlur.eBLUR_MODE.GaussianTap9, this._BloomBlurTextures[i - 1], this._BloomBlurTextures[i], this._BloomBlurSigma, 1f, 1f, 1f);
				this._BloomBlurTextures[i - 1].DiscardContents();
				EBBlur.Apply(EBBlur.eBLUR_DIRECTION.Vertical, EBBlur.eBLUR_MODE.GaussianTap9, this._BloomBlurTextures[i], this._BloomBlurTextures[i + 1], this._BloomBlurSigma, 1f, 1f, 1f);
				this._BloomBlurTextures[i].DiscardContents();
			}
			this.CompMaterial.SetColor(this._BloomColorProperty, this._BloomColor);
			this.CompMaterial.SetFloat(this._BloomIntensityProperty, this._BloomIntensity);
			this.CompMaterial.SetTexture(this._BloomTextureProperty, this._BloomBlurTextures[this._BloomBlurTexturesCount - 1]);
		}

		// Token: 0x04001BEB RID: 7147
		private string _BloomColorName = "_PostFXBloomColor";

		// Token: 0x04001BEC RID: 7148
		private string _BloomIntensityName = "_PostFXBloomIntensity";

		// Token: 0x04001BED RID: 7149
		private string _BloomTextureName = "_BloomTex";

		// Token: 0x04001BEE RID: 7150
		private int _BloomColorProperty = -1;

		// Token: 0x04001BEF RID: 7151
		private int _BloomIntensityProperty = -1;

		// Token: 0x04001BF0 RID: 7152
		private int _BloomTextureProperty = -1;

		// Token: 0x04001BF1 RID: 7153
		private Color _BloomColor = Color.black;

		// Token: 0x04001BF2 RID: 7154
		private float _BloomIntensity = 1f;

		// Token: 0x04001BF3 RID: 7155
		private float _BloomRamp = 1f;

		// Token: 0x04001BF4 RID: 7156
		private int[][] _BloomBlurWidth = new int[2][];

		// Token: 0x04001BF5 RID: 7157
		private int[][] _BloomBlurHeight = new int[2][];

		// Token: 0x04001BF6 RID: 7158
		private RenderTexture[] _BloomBlurTextures;

		// Token: 0x04001BF7 RID: 7159
		private float _BloomBlurSigma = 1f;

		// Token: 0x04001BF8 RID: 7160
		private int _BloomBlurTexturesCount;
	}
}
