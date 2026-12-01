using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x0200065E RID: 1630
	public class EBPostFXWarp : EBPostFX
	{
		// Token: 0x06002D5E RID: 11614 RVA: 0x000BC5C0 File Offset: 0x000BA7C0
		public override void BindMaterial(Material composite, Material lowResComposite)
		{
			this.CompMaterial = composite;
		}

		// Token: 0x06002D5F RID: 11615 RVA: 0x000BC5CC File Offset: 0x000BA7CC
		public void SetWarpIntensity(Vector2 intensity)
		{
			this._WarpIntensity = intensity;
		}

		// Token: 0x06002D60 RID: 11616 RVA: 0x000BC5D8 File Offset: 0x000BA7D8
		public override void Init(EBPostFX.Config config)
		{
			RenderTextureFormat[] array = new RenderTextureFormat[3];
			array[0] = RenderTextureFormat.RGHalf;
			array[1] = RenderTextureFormat.RGFloat;
			RenderTextureFormat[] array2 = array;
			this._WarpRenderTextureFormat = RenderTextureFormat.Default;
			foreach (RenderTextureFormat renderTextureFormat in array2)
			{
				if (SystemInfo.SupportsRenderTextureFormat(renderTextureFormat))
				{
					this._WarpRenderTextureFormat = renderTextureFormat;
					break;
				}
			}
			this._WarpRenderTexture = new RenderTexture(this._WarpRenderTextureWidth, this._WarpRenderTextureHeight, 24, this._WarpRenderTextureFormat);
			this._WarpRenderTexture.isPowerOfTwo = true;
			this._WarpRenderTexture.hideFlags = HideFlags.HideAndDontSave;
			this._WarpRenderTexture.name = "WarpRenderTexture";
			this._WarpRenderTexture.Create();
			this._WarpCamera = new GameObject("Warp Camera", new Type[]
			{
				typeof(Camera),
				typeof(Skybox)
			})
			{
				hideFlags = HideFlags.HideAndDontSave
			}.GetComponent<Camera>();
			this._WarpCamera.enabled = false;
			this._WarpCamera.orthographic = false;
			this._WarpCamera.targetTexture = this._WarpRenderTexture;
			this._WarpCamera.backgroundColor = Color.gray;
			this._WarpCamera.clearFlags = CameraClearFlags.Color;
			this._WarpReplacementShader = Shader.Find("EBG/Effects/WarpReplacement");
			this._WarpTextureProperty = Shader.PropertyToID(this._WarpTextureName);
			this._WarpIntensityProperty = Shader.PropertyToID(this._WarpIntensityName);
		}

		// Token: 0x06002D61 RID: 11617 RVA: 0x000BC73C File Offset: 0x000BA93C
		public override void Destroy()
		{
			this._WarpRenderTexture.Release();
			this._WarpRenderTexture = null;
			UnityEngine.Object.Destroy(this._WarpCamera.gameObject);
			this._WarpCamera = null;
		}

		// Token: 0x06002D62 RID: 11618 RVA: 0x000BC768 File Offset: 0x000BA968
		public override void Apply(RenderTexture baseTexture, Camera camera)
		{
			this._WarpCamera.transform.position = camera.transform.position;
			this._WarpCamera.transform.rotation = camera.transform.rotation;
			this._WarpCamera.aspect = camera.aspect;
			this._WarpCamera.fieldOfView = camera.fieldOfView;
			this._WarpCamera.farClipPlane = camera.farClipPlane;
			this._WarpCamera.nearClipPlane = camera.nearClipPlane;
			this._WarpCamera.orthographic = camera.orthographic;
			this._WarpCamera.orthographicSize = camera.orthographicSize;
			if (this.DepthHandler != null)
			{
				this.DepthHandler(baseTexture, camera, EBPostFX.eRENDER_RESULT.Blurred);
			}
			this._WarpCamera.cullingMask = (1 << LayerMask.NameToLayer(this._WarpLayerName) | 1 << LayerMask.NameToLayer(this._WarpAndSceneLayerName));
			this._WarpCamera.RenderWithShader(this._WarpReplacementShader, string.Empty);
			this.CompMaterial.SetTexture(this._WarpTextureProperty, this._WarpRenderTexture);
			this.CompMaterial.SetVector(this._WarpIntensityProperty, this._WarpIntensity);
		}

		// Token: 0x04001C87 RID: 7303
		private string _WarpTextureName = "_WarpTex";

		// Token: 0x04001C88 RID: 7304
		private string _WarpIntensityName = "_PostFXWarpIntensity";

		// Token: 0x04001C89 RID: 7305
		private int _WarpTextureProperty = -1;

		// Token: 0x04001C8A RID: 7306
		private int _WarpIntensityProperty = -1;

		// Token: 0x04001C8B RID: 7307
		private RenderTextureFormat _WarpRenderTextureFormat;

		// Token: 0x04001C8C RID: 7308
		private RenderTexture _WarpRenderTexture;

		// Token: 0x04001C8D RID: 7309
		public Camera _WarpCamera;

		// Token: 0x04001C8E RID: 7310
		private int _WarpRenderTextureWidth = 256;

		// Token: 0x04001C8F RID: 7311
		private int _WarpRenderTextureHeight = 128;

		// Token: 0x04001C90 RID: 7312
		public string _WarpLayerName = "Warp";

		// Token: 0x04001C91 RID: 7313
		public string _WarpAndSceneLayerName = "WarpAndScene";

		// Token: 0x04001C92 RID: 7314
		private Vector2 _WarpIntensity = Vector2.zero;

		// Token: 0x04001C93 RID: 7315
		private Shader _WarpReplacementShader;
	}
}
