using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x0200065F RID: 1631
	[ExecuteInEditMode]
	public class FusionPostFXLightsaber : EBPostFX
	{
		// Token: 0x06002D63 RID: 11619 RVA: 0x000BC8A0 File Offset: 0x000BAAA0
		public FusionPostFXLightsaber()
		{
			this._LightsaberBlurWidth[0] = new int[]
			{
				64,
				64
			};
			this._LightsaberBlurHeight[0] = new int[]
			{
				32,
				32
			};
			this._LightsaberBlurWidth[1] = new int[]
			{
				128,
				128
			};
			this._LightsaberBlurHeight[1] = new int[]
			{
				128,
				128
			};
		}

		// Token: 0x06002D65 RID: 11621 RVA: 0x000BC974 File Offset: 0x000BAB74
		public static void SetLightsaberOverrideCamera(Camera cam)
		{
			if (cam == null)
			{
				FusionPostFXLightsaber.LightsaberOverrideCameras = null;
				return;
			}
			FusionPostFXLightsaber.LightsaberOverrideCameras = new Camera[]
			{
				cam
			};
		}

		// Token: 0x06002D66 RID: 11622 RVA: 0x000BC9A4 File Offset: 0x000BABA4
		public static void SetLightsaberOverrideCamera(Camera[] cams)
		{
			if (cams == null)
			{
				FusionPostFXLightsaber.LightsaberOverrideCameras = null;
				return;
			}
			FusionPostFXLightsaber.LightsaberOverrideCameras = cams;
		}

		// Token: 0x06002D67 RID: 11623 RVA: 0x000BC9BC File Offset: 0x000BABBC
		public override void BindMaterial(Material composite, Material lowResComposite)
		{
			this.CompMaterial = lowResComposite;
		}

		// Token: 0x06002D68 RID: 11624 RVA: 0x000BC9C8 File Offset: 0x000BABC8
		public override void Init(EBPostFX.Config config)
		{
			RenderTextureFormat[] array = new RenderTextureFormat[1];
			this._LightsaberRenderTextureFormat = RenderTextureFormat.Default;
			this._BloomDepthMaterial = new Material(Shader.Find("BloomLightsaberComposite"));
			foreach (RenderTextureFormat renderTextureFormat in array)
			{
				if (SystemInfo.SupportsRenderTextureFormat(renderTextureFormat))
				{
					this._LightsaberRenderTextureFormat = renderTextureFormat;
					break;
				}
			}
			this._LightsaberBlurTextures = new RenderTexture[this._LightsaberBlurTexturesCount];
			for (int j = 0; j < this._LightsaberBlurTexturesCount; j++)
			{
				this._LightsaberBlurTextures[j] = new RenderTexture(this._LightsaberBlurWidth[(int)config.quality][j], this._LightsaberBlurHeight[(int)config.quality][j], 0, RenderTextureFormat.ARGB32);
				this._LightsaberBlurTextures[j].name = "LightsaberBlurTextureCount" + j;
				this._LightsaberBlurTextures[j].Create();
			}
			this._LightsaberRenderTexture = new RenderTexture(this._LightsaberRenderTextureWidth, this._LightsaberRenderTextureHeight, 0, this._LightsaberRenderTextureFormat);
			this._LightsaberRenderTexture.isPowerOfTwo = true;
			this._LightsaberRenderTexture.hideFlags = HideFlags.HideAndDontSave;
			this._LightsaberRenderTexture.name = "LightsaberRenderTexture";
			this._LightsaberRenderTexture.Create();
			this.ResizeLSCameraArray(1);
			this._LightsaberReplacementShader = Shader.Find("Hidden/Fusion/Effects/LightsaberReplacement");
			this._LightsaberTextureProperty = Shader.PropertyToID(this._LightsaberTextureName);
		}

		// Token: 0x06002D69 RID: 11625 RVA: 0x000BCB30 File Offset: 0x000BAD30
		private void ResizeLSCameraArray(int newSize)
		{
			if (this._LightsaberCameras != null)
			{
				for (int i = 0; i < this._LightsaberCameras.Length; i++)
				{
					UnityEngine.Object.Destroy(this._LightsaberCameras[i].gameObject);
				}
			}
			this._LightsaberCameras = new Camera[newSize];
			this.InitializeLSCameras();
		}

		// Token: 0x06002D6A RID: 11626 RVA: 0x000BCB88 File Offset: 0x000BAD88
		private void InitializeLSCameras()
		{
			for (int i = 0; i < this._LightsaberCameras.Length; i++)
			{
				GameObject gameObject = new GameObject("Lightsaber Camera", new Type[]
				{
					typeof(Camera)
				});
				gameObject.hideFlags = HideFlags.HideAndDontSave;
				this._LightsaberCameras[i] = gameObject.GetComponent<Camera>();
				this._LightsaberCameras[i].enabled = false;
				this._LightsaberCameras[i].orthographic = false;
				this._LightsaberCameras[i].hideFlags = HideFlags.HideAndDontSave;
				this._LightsaberCameras[i].cullingMask = 1 << LayerMask.NameToLayer("Lightsaber");
				this._LightsaberCameras[i].targetTexture = this._LightsaberRenderTexture;
				this._LightsaberCameras[i].backgroundColor = Color.black;
				this._LightsaberCameras[i].clearFlags = CameraClearFlags.Color;
				this._LightsaberCameras[i].depth = (float)i;
				if (i > 0)
				{
					this._LightsaberCameras[i].clearFlags = CameraClearFlags.Nothing;
				}
			}
		}

		// Token: 0x06002D6B RID: 11627 RVA: 0x000BCC80 File Offset: 0x000BAE80
		public override void Destroy()
		{
			this._LightsaberRenderTexture.Release();
			for (int i = 0; i < this._LightsaberBlurTexturesCount; i++)
			{
				this._LightsaberBlurTextures[i].Release();
			}
			this.ResizeLSCameraArray(0);
		}

		// Token: 0x06002D6C RID: 11628 RVA: 0x000BCCC4 File Offset: 0x000BAEC4
		public override void Apply(RenderTexture baseTexture, Camera camera)
		{
			Camera[] array;
			if (FusionPostFXLightsaber.LightsaberOverrideCameras != null)
			{
				if (FusionPostFXLightsaber.LightsaberOverrideCameras.Length != this._LightsaberCameras.Length)
				{
					this.ResizeLSCameraArray(FusionPostFXLightsaber.LightsaberOverrideCameras.Length);
				}
				array = FusionPostFXLightsaber.LightsaberOverrideCameras;
			}
			else
			{
				if (this._LightsaberCameras.Length != 1)
				{
					this.ResizeLSCameraArray(1);
				}
				array = new Camera[]
				{
					camera
				};
			}
			this._LightsaberRenderTexture.DiscardContents();
			for (int i = 0; i < this._LightsaberCameras.Length; i++)
			{
				this._LightsaberCameras[i].CopyFrom(array[i]);
				this._LightsaberCameras[i].projectionMatrix = array[i].projectionMatrix;
				this._LightsaberCameras[i].cullingMask = 1 << LayerMask.NameToLayer("Lightsaber");
				this._LightsaberCameras[i].targetTexture = this._LightsaberRenderTexture;
				this._LightsaberCameras[i].backgroundColor = Color.black;
				this._LightsaberCameras[i].clearFlags = CameraClearFlags.Color;
				this._LightsaberCameras[i].depth = (float)i;
				if (i > 0)
				{
					this._LightsaberCameras[i].clearFlags = CameraClearFlags.Nothing;
				}
				this._LightsaberCameras[i].RenderWithShader(this._LightsaberReplacementShader, "Lightsaber");
			}
			this._BloomDepthMaterial.SetTexture("_BloomTex", baseTexture);
			this._LightsaberBlurTextures[1].DiscardContents();
			Graphics.Blit(this._LightsaberRenderTexture, this._LightsaberBlurTextures[1], this._BloomDepthMaterial);
			this._LightsaberBlurTextures[0].DiscardContents();
			EBBlur.Apply(EBBlur.eBLUR_DIRECTION.Vertical, EBBlur.eBLUR_MODE.GaussianTap9, this._LightsaberBlurTextures[1], this._LightsaberBlurTextures[0], 1f, 1.5f, FusionPostFXLightsaber.intensity, 1f);
			this._LightsaberBlurTextures[1].DiscardContents();
			EBBlur.Apply(EBBlur.eBLUR_DIRECTION.Horizontal, EBBlur.eBLUR_MODE.GaussianTap9, this._LightsaberBlurTextures[0], this._LightsaberBlurTextures[1], 1f, 1.5f, FusionPostFXLightsaber.intensity, 1f);
			this.CompMaterial.SetTexture(this._LightsaberTextureProperty, this._LightsaberBlurTextures[1]);
		}

		// Token: 0x04001C94 RID: 7316
		private RenderTextureFormat _LightsaberRenderTextureFormat;

		// Token: 0x04001C95 RID: 7317
		private RenderTexture _LightsaberRenderTexture;

		// Token: 0x04001C96 RID: 7318
		private int _LightsaberRenderTextureWidth = 256;

		// Token: 0x04001C97 RID: 7319
		private int _LightsaberRenderTextureHeight = 128;

		// Token: 0x04001C98 RID: 7320
		public Camera[] _LightsaberCameras;

		// Token: 0x04001C99 RID: 7321
		public static Camera[] LightsaberOverrideCameras;

		// Token: 0x04001C9A RID: 7322
		public Material _BloomDepthMaterial;

		// Token: 0x04001C9B RID: 7323
		private Shader _LightsaberReplacementShader;

		// Token: 0x04001C9C RID: 7324
		private int[][] _LightsaberBlurWidth = new int[2][];

		// Token: 0x04001C9D RID: 7325
		private int[][] _LightsaberBlurHeight = new int[2][];

		// Token: 0x04001C9E RID: 7326
		private RenderTexture[] _LightsaberBlurTextures;

		// Token: 0x04001C9F RID: 7327
		private string _LightsaberTextureName = "_LightsaberTex";

		// Token: 0x04001CA0 RID: 7328
		private int _LightsaberTextureProperty = -1;

		// Token: 0x04001CA1 RID: 7329
		private int _LightsaberBlurTexturesCount = 2;

		// Token: 0x04001CA2 RID: 7330
		public static float intensity = 1.5f;
	}
}
