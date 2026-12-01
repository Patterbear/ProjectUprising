using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x0200065A RID: 1626
	public class EBPostFXMotionBlur : EBPostFX
	{
		// Token: 0x06002D41 RID: 11585 RVA: 0x000BB690 File Offset: 0x000B9890
		public override void BindMaterial(Material composite, Material lowResComposite)
		{
			this.CompMaterial = lowResComposite;
		}

		// Token: 0x06002D42 RID: 11586 RVA: 0x000BB69C File Offset: 0x000B989C
		public void SetMotionBlurContrast(float contrast)
		{
			this._MotionBlurContrast = contrast;
		}

		// Token: 0x06002D43 RID: 11587 RVA: 0x000BB6A8 File Offset: 0x000B98A8
		public void SetMotionBlurBrightness(float brightness)
		{
			this._MotionBlurBrightness = brightness;
		}

		// Token: 0x06002D44 RID: 11588 RVA: 0x000BB6B4 File Offset: 0x000B98B4
		public void SetMotionBlurAmount(float amount)
		{
			this._MotionBlurAmount = Mathf.Clamp01(amount);
		}

		// Token: 0x06002D45 RID: 11589 RVA: 0x000BB6C4 File Offset: 0x000B98C4
		public void SetMotionBlurRamp(float ramp)
		{
			this._MotionBlurRamp = ramp;
		}

		// Token: 0x06002D46 RID: 11590 RVA: 0x000BB6D0 File Offset: 0x000B98D0
		public void SetMotionBlurRange(Vector2 range)
		{
			this._MotionBlurRange.x = range.x;
			this._MotionBlurRange.y = Mathf.Max(range.x, range.y);
		}

		// Token: 0x06002D47 RID: 11591 RVA: 0x000BB710 File Offset: 0x000B9910
		public void SetMotionBlurDirection(float direction)
		{
			this._MotionBlurDirection = direction;
		}

		// Token: 0x06002D48 RID: 11592 RVA: 0x000BB71C File Offset: 0x000B991C
		public override void Init(EBPostFX.Config config)
		{
			RenderTextureFormat[] array = new RenderTextureFormat[]
			{
				RenderTextureFormat.ARGB32,
				RenderTextureFormat.ARGB4444
			};
			this._MotionBlurTextureFormat = RenderTextureFormat.Default;
			foreach (RenderTextureFormat renderTextureFormat in array)
			{
				if (SystemInfo.SupportsRenderTextureFormat(renderTextureFormat))
				{
					this._MotionBlurTextureFormat = renderTextureFormat;
					break;
				}
			}
			int num = this._MotionBlurTextureWidth.Length;
			this._MotionBlurTextures = new RenderTexture[num];
			for (int j = 0; j < num; j++)
			{
				this._MotionBlurTextures[j] = new RenderTexture(this._MotionBlurTextureWidth[j], this._MotionBlurTextureHeight[j], 0, this._MotionBlurTextureFormat);
				this._MotionBlurTextures[j].name = "MotionBlurDownSampleTexture" + j;
				this._MotionBlurTextures[j].Create();
			}
			this._MotionBlurReplacementShader = Shader.Find("EBG/Effects/PostFxMotionBlur");
			this._MotionBlurReplacementMaterial = new Material(this._MotionBlurReplacementShader);
			this._MotionBlurReplacementMaterial.hideFlags = HideFlags.NotEditable;
			this._MotionBlurTexProperty = Shader.PropertyToID(this._MotionBlurTexName);
			this._MotionBlurIntensityProperty = Shader.PropertyToID(this._MotionBlurIntensityName);
			this._MotionBlurRampProperty = Shader.PropertyToID(this._MotionBlurRampName);
			this._MotionBlurContrastProperty = Shader.PropertyToID(this._MotionBlurContrastName);
			this._MotionBlurBrightnessProperty = Shader.PropertyToID(this._MotionBlurBrightnessName);
			this._MotionBlurAmountProperty = Shader.PropertyToID(this._MotionBlurAmountName);
			this._MotionPrevVPMatrixProperty = Shader.PropertyToID(this._MotionPrevVPMatrixName);
			this._MotionCurrVPInverseMatrixProperty = Shader.PropertyToID(this._MotionCurrVPInverseMatrixName);
			this._MotionBlurDirectionProperty = Shader.PropertyToID(this._MotionBlurDirectionName);
		}

		// Token: 0x06002D49 RID: 11593 RVA: 0x000BB8B8 File Offset: 0x000B9AB8
		public override void Destroy()
		{
			int num = this._MotionBlurTextureWidth.Length;
			for (int i = 0; i < num; i++)
			{
				if (this._MotionBlurTextures[i] != null)
				{
					UnityEngine.Object.Destroy(this._MotionBlurTextures[i]);
				}
			}
			this._MotionBlurTextures = null;
		}

		// Token: 0x06002D4A RID: 11594 RVA: 0x000BB908 File Offset: 0x000B9B08
		public override void Apply(RenderTexture baseTexture, Camera camera)
		{
			RenderTexture texture = null;
			if (this.DepthHandler != null)
			{
				texture = this.DepthHandler(baseTexture, camera, EBPostFX.eRENDER_RESULT.Blurred);
			}
			RenderTexture renderTexture = baseTexture;
			if (this.LowResColorHandler != null)
			{
				renderTexture = this.LowResColorHandler(baseTexture, camera, EBPostFX.eRENDER_RESULT.FirstPass);
			}
			float magnitude = camera.velocity.magnitude;
			if (magnitude <= 0.01f || this._MotionBlurAmount <= 0f)
			{
				this.CompMaterial.SetTexture(this._MotionBlurTexProperty, EBImage.BlackTexture);
				return;
			}
			float num = this._MotionBlurRange.y - this._MotionBlurRange.x + Mathf.Epsilon;
			float value = Mathf.Lerp(0f, 1f, (magnitude - this._MotionBlurRange.x) / num);
			this._MotionBlurReplacementMaterial.SetFloat(this._MotionBlurIntensityProperty, value);
			Vector4 zero = Vector4.zero;
			Vector4 zero2 = Vector4.zero;
			zero.x = -1f;
			zero.y = 1f;
			zero2.x = 0.25f;
			zero2.y = 0.25f;
			this._MotionBlurReplacementMaterial.SetVector(EBBlur.BlurOffsetProperty, zero);
			this._MotionBlurReplacementMaterial.SetVector(EBBlur.BlurWeightProperty, zero2);
			this._MotionBlurReplacementMaterial.SetFloat(this._MotionBlurRampProperty, this._MotionBlurRamp);
			this._MotionBlurReplacementMaterial.SetFloat(this._MotionBlurContrastProperty, this._MotionBlurContrast);
			this._MotionBlurReplacementMaterial.SetFloat(this._MotionBlurBrightnessProperty, this._MotionBlurBrightness);
			this._MotionBlurReplacementMaterial.SetFloat(this._MotionBlurAmountProperty, this._MotionBlurAmount);
			Matrix4x4 rhs = this._GLMatrix * camera.transform.worldToLocalMatrix;
			this._MotionBlurReplacementMaterial.SetMatrix(this._MotionPrevVPMatrixProperty, this._PrevVPMatrix);
			Matrix4x4 matrix4x = GL.GetGPUProjectionMatrix(camera.projectionMatrix, false) * rhs;
			this._CurrVPInverseMatrix = Matrix4x4.Inverse(matrix4x);
			this._MotionBlurReplacementMaterial.SetMatrix(this._MotionCurrVPInverseMatrixProperty, this._CurrVPInverseMatrix);
			this._PrevVPMatrix = matrix4x;
			this._MotionBlurTextures[3].DiscardContents();
			Vector2 zero3 = Vector2.zero;
			zero3.x = 1f / (float)renderTexture.width;
			zero3.y = 1f / (float)renderTexture.height;
			this._MotionBlurReplacementMaterial.SetVector(EBBlur.BlurStepSizeProperty, zero3);
			this._MotionBlurReplacementMaterial.SetTexture(EBPostFXDepth.DepthBlurTextureProperty, texture);
			Graphics.Blit(renderTexture, this._MotionBlurTextures[0], this._MotionBlurReplacementMaterial, 0);
			EBBlur.Apply(EBBlur.eBLUR_DIRECTION.All, EBBlur.eBLUR_MODE.Box, this._MotionBlurTextures[0], this._MotionBlurTextures[1], 1f, 1f, 1f, 1f);
			this._MotionBlurTextures[0].DiscardContents();
			float value2 = (this._MotionBlurDirection - 1f) * 0.5f;
			this._MotionBlurReplacementMaterial.SetFloat(this._MotionBlurDirectionProperty, value2);
			Graphics.Blit(this._MotionBlurTextures[1], this._MotionBlurTextures[2], this._MotionBlurReplacementMaterial, 1);
			this._MotionBlurTextures[1].DiscardContents();
			Graphics.Blit(this._MotionBlurTextures[2], this._MotionBlurTextures[3], this._MotionBlurReplacementMaterial, 1);
			this._MotionBlurTextures[2].DiscardContents();
			this.CompMaterial.SetTexture(this._MotionBlurTexProperty, this._MotionBlurTextures[3]);
		}

		// Token: 0x04001C41 RID: 7233
		private Shader _MotionBlurReplacementShader;

		// Token: 0x04001C42 RID: 7234
		private Material _MotionBlurReplacementMaterial;

		// Token: 0x04001C43 RID: 7235
		private RenderTextureFormat _MotionBlurTextureFormat;

		// Token: 0x04001C44 RID: 7236
		private RenderTexture[] _MotionBlurTextures;

		// Token: 0x04001C45 RID: 7237
		private int[] _MotionBlurTextureWidth = new int[]
		{
			256,
			128,
			64,
			64
		};

		// Token: 0x04001C46 RID: 7238
		private int[] _MotionBlurTextureHeight = new int[]
		{
			256,
			128,
			128,
			128
		};

		// Token: 0x04001C47 RID: 7239
		private string _MotionBlurTexName = "_MotionBlurTex";

		// Token: 0x04001C48 RID: 7240
		private string _MotionBlurIntensityName = "_MotionBlurIntensity";

		// Token: 0x04001C49 RID: 7241
		private string _MotionBlurRampName = "_MotionBlurRamp";

		// Token: 0x04001C4A RID: 7242
		private string _MotionBlurContrastName = "_MotionBlurContrast";

		// Token: 0x04001C4B RID: 7243
		private string _MotionBlurBrightnessName = "_MotionBlurBrightness";

		// Token: 0x04001C4C RID: 7244
		private string _MotionBlurAmountName = "_MotionBlurAmount";

		// Token: 0x04001C4D RID: 7245
		private string _MotionPrevVPMatrixName = "_PrevVPMatrix";

		// Token: 0x04001C4E RID: 7246
		private string _MotionCurrVPInverseMatrixName = "_CurrVPInverseMatrix";

		// Token: 0x04001C4F RID: 7247
		private string _MotionBlurDirectionName = "_MotionBlurDirection";

		// Token: 0x04001C50 RID: 7248
		private int _MotionBlurTexProperty = -1;

		// Token: 0x04001C51 RID: 7249
		private int _MotionBlurIntensityProperty = -1;

		// Token: 0x04001C52 RID: 7250
		private int _MotionBlurRampProperty = -1;

		// Token: 0x04001C53 RID: 7251
		private int _MotionBlurContrastProperty = -1;

		// Token: 0x04001C54 RID: 7252
		private int _MotionBlurBrightnessProperty = -1;

		// Token: 0x04001C55 RID: 7253
		private int _MotionBlurAmountProperty = -1;

		// Token: 0x04001C56 RID: 7254
		private int _MotionPrevVPMatrixProperty = -1;

		// Token: 0x04001C57 RID: 7255
		private int _MotionCurrVPInverseMatrixProperty = -1;

		// Token: 0x04001C58 RID: 7256
		private int _MotionBlurDirectionProperty = -1;

		// Token: 0x04001C59 RID: 7257
		private float _MotionBlurContrast = 1f;

		// Token: 0x04001C5A RID: 7258
		private float _MotionBlurBrightness;

		// Token: 0x04001C5B RID: 7259
		private float _MotionBlurAmount;

		// Token: 0x04001C5C RID: 7260
		private float _MotionBlurRamp = 5f;

		// Token: 0x04001C5D RID: 7261
		private Vector2 _MotionBlurRange = new Vector2(20f, 30f);

		// Token: 0x04001C5E RID: 7262
		private Matrix4x4 _CurrVPInverseMatrix = Matrix4x4.identity;

		// Token: 0x04001C5F RID: 7263
		private Matrix4x4 _PrevVPMatrix = Matrix4x4.identity;

		// Token: 0x04001C60 RID: 7264
		private Matrix4x4 _GLMatrix = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(Vector3.zero), new Vector3(1f, 1f, -1f));

		// Token: 0x04001C61 RID: 7265
		private float _MotionBlurDirection;
	}
}
