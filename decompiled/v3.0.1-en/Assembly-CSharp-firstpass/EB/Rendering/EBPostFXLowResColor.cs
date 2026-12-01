using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000655 RID: 1621
	public class EBPostFXLowResColor
	{
		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06002D1D RID: 11549 RVA: 0x000B9FF4 File Offset: 0x000B81F4
		// (set) Token: 0x06002D1E RID: 11550 RVA: 0x000B9FFC File Offset: 0x000B81FC
		public Material LowResCompReplacementMaterial { get; private set; }

		// Token: 0x06002D1F RID: 11551 RVA: 0x000BA008 File Offset: 0x000B8208
		public void Begin()
		{
			this._LowResPassCompleted = false;
			this.LowResCompReplacementMaterial.SetTexture(this._BloomTextureProperty, EBImage.BlackTexture);
			this.LowResCompReplacementMaterial.SetTexture(this._VignetteTextureProperty, EBImage.WhiteTexture);
			this.LowResCompReplacementMaterial.SetTexture(this._MotionBlurTexProperty, EBImage.BlackTexture);
			this.LowResCompReplacementMaterial.SetTexture(this._LightsaberTextureProperty, EBImage.BlackTexture);
		}

		// Token: 0x06002D20 RID: 11552 RVA: 0x000BA074 File Offset: 0x000B8274
		public void Init(bool enabled, EBPostFXManager.Config config)
		{
			if (enabled && !this._LowResCompRenderTexture)
			{
				this._LowResCompReplacementShader = Shader.Find("EBG/Effects/LowResCompReplacement");
				this.LowResCompReplacementMaterial = new Material(this._LowResCompReplacementShader);
				this.LowResCompReplacementMaterial.hideFlags = HideFlags.NotEditable;
				this._LowResCompTextureProperty = Shader.PropertyToID(this._LowResCompTextureName);
				this._BloomTextureProperty = Shader.PropertyToID(this._BloomTextureName);
				this._LightsaberTextureProperty = Shader.PropertyToID(this._LightsaberTextureName);
				this._VignetteTextureProperty = Shader.PropertyToID(this._VignetteTextureName);
				this._MotionBlurTexProperty = Shader.PropertyToID(this._MotionBlurTexName);
				RenderTextureFormat[] array = new RenderTextureFormat[]
				{
					RenderTextureFormat.ARGB32,
					RenderTextureFormat.ARGB4444
				};
				this._LowResRenderTextureFormat = RenderTextureFormat.Default;
				foreach (RenderTextureFormat renderTextureFormat in array)
				{
					if (SystemInfo.SupportsRenderTextureFormat(renderTextureFormat))
					{
						this._LowResRenderTextureFormat = renderTextureFormat;
						break;
					}
				}
				int num = this._LowResBlurWidth.Length;
				this._LowResBlurTextures = new RenderTexture[num];
				for (int j = 0; j < num; j++)
				{
					this._LowResBlurTextures[j] = new RenderTexture(this._LowResBlurWidth[j], this._LowResBlurHeight[j], 0, this._LowResRenderTextureFormat);
					this._LowResBlurTextures[j].name = "LowResColorDownSampleTexture" + j;
					this._LowResBlurTextures[j].Create();
				}
				this._LowResCompRenderTexture = new RenderTexture(this._LowResCompRenderTextureWidth, this._LowResCompRenderTextureHeight, 0, this._LowResRenderTextureFormat);
				this._LowResCompRenderTexture.name = "LowResColorTexture";
				this._LowResCompRenderTexture.Create();
			}
			else if (!enabled && this._LowResCompRenderTexture != null)
			{
				int num2 = this._LowResBlurWidth.Length;
				for (int k = 0; k < num2; k++)
				{
					if (this._LowResBlurTextures[k] != null)
					{
						UnityEngine.Object.Destroy(this._LowResBlurTextures[k]);
					}
				}
				this._LowResBlurTextures = null;
				UnityEngine.Object.Destroy(this._LowResCompRenderTexture);
				this._LowResCompRenderTexture = null;
			}
		}

		// Token: 0x06002D21 RID: 11553 RVA: 0x000BA294 File Offset: 0x000B8494
		public RenderTexture Apply(RenderTexture baseTexture, Camera camera, EBPostFX.eRENDER_RESULT result)
		{
			if (this._LowResBlurTextures.Length > 0)
			{
				RenderTexture renderTexture = this._LowResBlurTextures[2];
				int num = this._LowResBlurWidth.Length;
				if (!this._LowResPassCompleted)
				{
					if (renderTexture == this._LowResBlurTextures[num - 1])
					{
						this._LowResBlurTextures[num - 1].DiscardContents();
					}
					this._LowResBlurTextures[0].DiscardContents();
					EBBlur.Apply(EBBlur.eBLUR_DIRECTION.All, EBBlur.eBLUR_MODE.Box, baseTexture, this._LowResBlurTextures[0], 1f, 1f, 1f, 1f);
					EBBlur.Apply(EBBlur.eBLUR_DIRECTION.Vertical, EBBlur.eBLUR_MODE.GaussianTap5, this._LowResBlurTextures[0], this._LowResBlurTextures[1], 1f, 1f, 1f, 1f);
					EBBlur.Apply(EBBlur.eBLUR_DIRECTION.Horizontal, EBBlur.eBLUR_MODE.GaussianTap5, this._LowResBlurTextures[1], renderTexture, 1f, 1f, 1f, 1f);
					this._LowResBlurTextures[1].DiscardContents();
					this._LowResPassCompleted = true;
				}
				return (result != EBPostFX.eRENDER_RESULT.FirstPass) ? renderTexture : this._LowResBlurTextures[0];
			}
			return null;
		}

		// Token: 0x06002D22 RID: 11554 RVA: 0x000BA39C File Offset: 0x000B859C
		public void End(Material material)
		{
			this._LowResCompRenderTexture.DiscardContents();
			Graphics.Blit(this._LowResBlurTextures[0], this._LowResCompRenderTexture, this.LowResCompReplacementMaterial, 0);
			material.SetTexture(this._LowResCompTextureProperty, this._LowResCompRenderTexture);
		}

		// Token: 0x04001C09 RID: 7177
		private RenderTextureFormat _LowResRenderTextureFormat;

		// Token: 0x04001C0A RID: 7178
		private int[] _LowResBlurWidth = new int[]
		{
			512,
			256,
			256
		};

		// Token: 0x04001C0B RID: 7179
		private int[] _LowResBlurHeight = new int[]
		{
			512,
			128,
			128
		};

		// Token: 0x04001C0C RID: 7180
		private RenderTexture[] _LowResBlurTextures;

		// Token: 0x04001C0D RID: 7181
		private bool _LowResPassCompleted;

		// Token: 0x04001C0E RID: 7182
		private Shader _LowResCompReplacementShader;

		// Token: 0x04001C0F RID: 7183
		private RenderTexture _LowResCompRenderTexture;

		// Token: 0x04001C10 RID: 7184
		private int _LowResCompRenderTextureWidth = 256;

		// Token: 0x04001C11 RID: 7185
		private int _LowResCompRenderTextureHeight = 128;

		// Token: 0x04001C12 RID: 7186
		private string _LowResCompTextureName = "_BMBVBlurTex";

		// Token: 0x04001C13 RID: 7187
		private string _BloomTextureName = "_BloomTex";

		// Token: 0x04001C14 RID: 7188
		private string _VignetteTextureName = "_VignetteTex";

		// Token: 0x04001C15 RID: 7189
		private string _MotionBlurTexName = "_MotionBlurTex";

		// Token: 0x04001C16 RID: 7190
		private string _LightsaberTextureName = "_LightsaberTex";

		// Token: 0x04001C17 RID: 7191
		private int _LowResCompTextureProperty = -1;

		// Token: 0x04001C18 RID: 7192
		private int _LightsaberTextureProperty = -1;

		// Token: 0x04001C19 RID: 7193
		private int _BloomTextureProperty = -1;

		// Token: 0x04001C1A RID: 7194
		private int _VignetteTextureProperty = -1;

		// Token: 0x04001C1B RID: 7195
		private int _MotionBlurTexProperty = -1;
	}
}
