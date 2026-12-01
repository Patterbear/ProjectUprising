using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x0200065C RID: 1628
	public class EBPostFXParticleLowRes : EBPostFX
	{
		// Token: 0x06002D53 RID: 11603 RVA: 0x000BC09C File Offset: 0x000BA29C
		public override void BindMaterial(Material composite, Material lowResComposite)
		{
			this.CompMaterial = composite;
		}

		// Token: 0x06002D54 RID: 11604 RVA: 0x000BC0A8 File Offset: 0x000BA2A8
		public override void Init(EBPostFX.Config config)
		{
			RenderTextureFormat[] array = new RenderTextureFormat[]
			{
				RenderTextureFormat.ARGB32,
				RenderTextureFormat.ARGB4444
			};
			this._ParticleLowResRenderTextureFormat = RenderTextureFormat.Default;
			foreach (RenderTextureFormat renderTextureFormat in array)
			{
				if (SystemInfo.SupportsRenderTextureFormat(renderTextureFormat))
				{
					this._ParticleLowResRenderTextureFormat = renderTextureFormat;
					break;
				}
			}
			this._ParticleLowResRenderTexture = new RenderTexture(this._ParticleLowResRenderTextureWidth[(int)config.quality], this._ParticleLowResRenderTextureHeight[(int)config.quality], 24, this._ParticleLowResRenderTextureFormat);
			this._ParticleLowResRenderTexture.isPowerOfTwo = true;
			this._ParticleLowResRenderTexture.hideFlags = HideFlags.HideAndDontSave;
			this._ParticleLowResRenderTexture.name = "ParticleLowResRenderTexture";
			this._ParticleLowResRenderTexture.Create();
			this._ParticleLowResCamera = new GameObject("Particle LowRes Camera", new Type[]
			{
				typeof(Camera)
			})
			{
				hideFlags = HideFlags.HideAndDontSave
			}.GetComponent<Camera>();
			this._ParticleLowResCamera.enabled = false;
			this._ParticleLowResCamera.orthographic = false;
			this._ParticleLowResCamera.targetTexture = this._ParticleLowResRenderTexture;
			this._ParticleLowResCamera.backgroundColor = new Color(1f, 1f, 1f, 1f);
			this._ParticleLowResCamera.clearFlags = CameraClearFlags.Color;
			this._ParticleLowResAlphaReplacementShader = Shader.Find("EBG/Effects/LowResParticleAlphaReplacement");
			this._ParticleLowResAlphaReplacementMaterial = new Material(this._ParticleLowResAlphaReplacementShader);
			this._ParticleLowResAlphaReplacementMaterial.hideFlags = HideFlags.NotEditable;
			this._ParticleLowResTextureProperty = Shader.PropertyToID(this._ParticleLowResTextureName);
			this._ParticleLowResAlphaWriteReplacementProperty = Shader.PropertyToID(this._ParticleLowResAlphaWriteReplacement);
		}

		// Token: 0x06002D55 RID: 11605 RVA: 0x000BC238 File Offset: 0x000BA438
		public override void Destroy()
		{
			this._ParticleLowResRenderTexture.Release();
			this._ParticleLowResRenderTexture = null;
			UnityEngine.Object.Destroy(this._ParticleLowResCamera.gameObject);
			this._ParticleLowResCamera = null;
		}

		// Token: 0x06002D56 RID: 11606 RVA: 0x000BC264 File Offset: 0x000BA464
		public override void Apply(RenderTexture baseTexture, Camera camera)
		{
			if (this.DepthHandler != null)
			{
				this.DepthHandler(baseTexture, camera, EBPostFX.eRENDER_RESULT.Blurred);
			}
			this._ParticleLowResCamera.worldToCameraMatrix = camera.worldToCameraMatrix;
			this._ParticleLowResCamera.transform.position = camera.transform.position;
			this._ParticleLowResCamera.transform.rotation = camera.transform.rotation;
			this._ParticleLowResCamera.aspect = camera.aspect;
			this._ParticleLowResCamera.fieldOfView = camera.fieldOfView;
			this._ParticleLowResCamera.farClipPlane = camera.farClipPlane;
			this._ParticleLowResCamera.nearClipPlane = camera.nearClipPlane;
			this._ParticleLowResCamera.orthographic = camera.orthographic;
			this._ParticleLowResCamera.orthographicSize = camera.orthographicSize;
			this._ParticleLowResCamera.targetTexture.DiscardContents();
			RenderTexture source = baseTexture;
			if (this.LowResColorHandler != null)
			{
				source = this.LowResColorHandler(baseTexture, camera, EBPostFX.eRENDER_RESULT.FirstPass);
			}
			this._ParticleLowResAlphaReplacementMaterial.SetFloat(this._ParticleLowResAlphaWriteReplacementProperty, 0f);
			Graphics.Blit(source, this._ParticleLowResCamera.targetTexture, this._ParticleLowResAlphaReplacementMaterial);
			this._ParticleLowResCamera.clearFlags = CameraClearFlags.Depth;
			this._ParticleLowResCamera.cullingMask = 1 << LayerMask.NameToLayer(this._ParticleLowResLayerName);
			this._ParticleLowResCamera.Render();
			this.CompMaterial.SetTexture(this._ParticleLowResTextureProperty, this._ParticleLowResCamera.targetTexture);
		}

		// Token: 0x04001C73 RID: 7283
		private Shader _ParticleLowResAlphaReplacementShader;

		// Token: 0x04001C74 RID: 7284
		private Material _ParticleLowResAlphaReplacementMaterial;

		// Token: 0x04001C75 RID: 7285
		private string _ParticleLowResTextureName = "_ParticleLowResTex";

		// Token: 0x04001C76 RID: 7286
		private string _ParticleLowResAlphaWriteReplacement = "_AlphaWriteReplacement";

		// Token: 0x04001C77 RID: 7287
		private int _ParticleLowResTextureProperty = -1;

		// Token: 0x04001C78 RID: 7288
		private int _ParticleLowResAlphaWriteReplacementProperty = -1;

		// Token: 0x04001C79 RID: 7289
		private RenderTextureFormat _ParticleLowResRenderTextureFormat;

		// Token: 0x04001C7A RID: 7290
		public RenderTexture _ParticleLowResRenderTexture;

		// Token: 0x04001C7B RID: 7291
		public Camera _ParticleLowResCamera;

		// Token: 0x04001C7C RID: 7292
		private int[] _ParticleLowResRenderTextureWidth = new int[]
		{
			256,
			256
		};

		// Token: 0x04001C7D RID: 7293
		private int[] _ParticleLowResRenderTextureHeight = new int[]
		{
			128,
			128
		};

		// Token: 0x04001C7E RID: 7294
		private string _ParticleLowResLayerName = "ParticleLowRes";
	}
}
