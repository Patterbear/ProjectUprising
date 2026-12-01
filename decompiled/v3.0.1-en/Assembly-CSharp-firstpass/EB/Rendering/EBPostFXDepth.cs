using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000654 RID: 1620
	public class EBPostFXDepth
	{
		// Token: 0x06002D19 RID: 11545 RVA: 0x000B9A08 File Offset: 0x000B7C08
		public void Begin()
		{
			this._DepthPassCompleted = false;
		}

		// Token: 0x06002D1A RID: 11546 RVA: 0x000B9A14 File Offset: 0x000B7C14
		public void Init(bool enabled, EBPostFXManager.Config config)
		{
			if (enabled && !this._DepthCamera)
			{
				RenderTextureFormat[] array = new RenderTextureFormat[3];
				array[0] = RenderTextureFormat.RGFloat;
				array[1] = RenderTextureFormat.RGHalf;
				RenderTextureFormat[] array2 = array;
				this._DepthRenderTextureFormat = RenderTextureFormat.Default;
				foreach (RenderTextureFormat renderTextureFormat in array2)
				{
					if (SystemInfo.SupportsRenderTextureFormat(renderTextureFormat))
					{
						this._DepthRenderTextureFormat = renderTextureFormat;
						Debug.Log("Depth is using format " + renderTextureFormat, new object[0]);
						break;
					}
				}
				this._DepthRenderTexture = new RenderTexture(this._DepthRenderTextureWidth[(int)config.quality], this._DepthRenderTextureHeight[(int)config.quality], 24, this._DepthRenderTextureFormat);
				this._DepthRenderTexture.isPowerOfTwo = true;
				this._DepthRenderTexture.hideFlags = HideFlags.HideAndDontSave;
				this._DepthRenderTexture.name = "PostFxDepthTexture";
				this._DepthRenderTexture.Create();
				this._DepthCamera = new GameObject("PostFx Depth Camera", new Type[]
				{
					typeof(Camera)
				})
				{
					hideFlags = HideFlags.HideAndDontSave
				}.GetComponent<Camera>();
				this._DepthCamera.enabled = false;
				this._DepthCamera.orthographic = false;
				this._DepthCamera.targetTexture = this._DepthRenderTexture;
				this._DepthCamera.backgroundColor = new Color(1f, 1f, 1f, 1f);
				this._DepthCamera.cullingMask = config.depthCullingMask;
				this._DepthReplacementShader = Shader.Find("EBG/Effects/PostFxDepthReplacement");
				this._DepthReplacementMaterial = new Material(this._DepthReplacementShader);
				this._DepthReplacementMaterial.hideFlags = HideFlags.NotEditable;
				EBPostFXDepth.DepthBlurTextureProperty = Shader.PropertyToID(this._DepthBlurTexture);
				int num = this._DepthBlurWidth.Length;
				this._DepthBlurTextures = new RenderTexture[num];
				for (int j = 0; j < num; j++)
				{
					this._DepthBlurTextures[j] = new RenderTexture(this._DepthBlurWidth[j], this._DepthBlurHeight[j], 0, this._DepthRenderTextureFormat);
					this._DepthBlurTextures[j].name = "PostFxDepthDownSampleTexture" + j;
					this._DepthBlurTextures[j].Create();
				}
			}
			else if (!enabled && this._DepthCamera != null)
			{
				this._DepthRenderTexture.Release();
				this._DepthRenderTexture = null;
				UnityEngine.Object.Destroy(this._DepthCamera.gameObject);
				this._DepthCamera = null;
				int num2 = this._DepthBlurWidth.Length;
				for (int k = 0; k < num2; k++)
				{
					if (this._DepthBlurTextures[k] != null)
					{
						UnityEngine.Object.Destroy(this._DepthBlurTextures[k]);
					}
				}
				this._DepthBlurTextures = null;
			}
		}

		// Token: 0x06002D1B RID: 11547 RVA: 0x000B9CE0 File Offset: 0x000B7EE0
		public RenderTexture Apply(RenderTexture baseTexture, Camera camera, EBPostFX.eRENDER_RESULT result)
		{
			if (this._DepthCamera)
			{
				int num = this._DepthBlurWidth.Length;
				if (!this._DepthPassCompleted)
				{
					this._DepthCamera.worldToCameraMatrix = camera.worldToCameraMatrix;
					this._DepthCamera.transform.position = camera.transform.position;
					this._DepthCamera.transform.rotation = camera.transform.rotation;
					this._DepthCamera.aspect = camera.aspect;
					this._DepthCamera.fieldOfView = camera.fieldOfView;
					this._DepthCamera.farClipPlane = camera.farClipPlane;
					this._DepthCamera.nearClipPlane = camera.nearClipPlane;
					this._DepthCamera.orthographic = camera.orthographic;
					this._DepthCamera.orthographicSize = camera.orthographicSize;
					this._DepthRenderTexture.DiscardContents();
					this._DepthCamera.clearFlags = CameraClearFlags.Color;
					this._DepthCamera.RenderWithShader(this._DepthReplacementShader, "EBGType");
					this._DepthBlurTextures[num - 1].DiscardContents();
					EBBlur.Apply(EBBlur.eBLUR_DIRECTION.Vertical, EBBlur.eBLUR_MODE.GaussianTap7, this._DepthCamera.targetTexture, this._DepthBlurTextures[0], 1f, 1f, 1f, 1f);
					EBBlur.Apply(EBBlur.eBLUR_DIRECTION.Horizontal, EBBlur.eBLUR_MODE.GaussianTap7, this._DepthBlurTextures[0], this._DepthBlurTextures[1], 1f, 1f, 1f, 1f);
					this._DepthBlurTextures[0].DiscardContents();
					for (int i = 2; i < num; i += 2)
					{
						EBBlur.Apply(EBBlur.eBLUR_DIRECTION.Vertical, EBBlur.eBLUR_MODE.GaussianTap3, this._DepthBlurTextures[i - 1], this._DepthBlurTextures[i], 1f, 1f, 1f, 1f);
						this._DepthBlurTextures[i - 1].DiscardContents();
						EBBlur.Apply(EBBlur.eBLUR_DIRECTION.Horizontal, EBBlur.eBLUR_MODE.GaussianTap3, this._DepthBlurTextures[i], this._DepthBlurTextures[i + 1], 1f, 1f, 1f, 1f);
						this._DepthBlurTextures[i].DiscardContents();
					}
					Shader.SetGlobalTexture(EBPostFXDepth.DepthBlurTextureProperty, this._DepthBlurTextures[num - 1]);
					this._DepthPassCompleted = true;
				}
				return (result != EBPostFX.eRENDER_RESULT.Blurred) ? this._DepthCamera.targetTexture : this._DepthBlurTextures[num - 1];
			}
			return null;
		}

		// Token: 0x04001BFC RID: 7164
		private Shader _DepthReplacementShader;

		// Token: 0x04001BFD RID: 7165
		private Material _DepthReplacementMaterial;

		// Token: 0x04001BFE RID: 7166
		private Camera _DepthCamera;

		// Token: 0x04001BFF RID: 7167
		private RenderTextureFormat _DepthRenderTextureFormat;

		// Token: 0x04001C00 RID: 7168
		private RenderTexture _DepthRenderTexture;

		// Token: 0x04001C01 RID: 7169
		private int[] _DepthRenderTextureWidth = new int[]
		{
			256,
			256
		};

		// Token: 0x04001C02 RID: 7170
		private int[] _DepthRenderTextureHeight = new int[]
		{
			128,
			128
		};

		// Token: 0x04001C03 RID: 7171
		private int[] _DepthBlurWidth = new int[]
		{
			256,
			256
		};

		// Token: 0x04001C04 RID: 7172
		private int[] _DepthBlurHeight = new int[]
		{
			128,
			128
		};

		// Token: 0x04001C05 RID: 7173
		private RenderTexture[] _DepthBlurTextures;

		// Token: 0x04001C06 RID: 7174
		private bool _DepthPassCompleted;

		// Token: 0x04001C07 RID: 7175
		private string _DepthBlurTexture = "_PostFXDepthBlurTexture";

		// Token: 0x04001C08 RID: 7176
		public static int DepthBlurTextureProperty = -1;
	}
}
