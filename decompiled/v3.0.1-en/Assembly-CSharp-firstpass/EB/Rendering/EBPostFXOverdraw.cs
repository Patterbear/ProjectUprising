using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x0200065B RID: 1627
	public class EBPostFXOverdraw : EBPostFX
	{
		// Token: 0x06002D4D RID: 11597 RVA: 0x000BBCEC File Offset: 0x000B9EEC
		public override void BindMaterial(Material composite, Material lowResComposite)
		{
			this.CompMaterial = composite;
		}

		// Token: 0x06002D4E RID: 11598 RVA: 0x000BBCF8 File Offset: 0x000B9EF8
		public void SetOverdrawCutoff(float cutoff)
		{
			EBPostFXOverdraw.OverdrawCutoffValue = cutoff;
		}

		// Token: 0x06002D4F RID: 11599 RVA: 0x000BBD00 File Offset: 0x000B9F00
		public override void Init(EBPostFX.Config config)
		{
			RenderTextureFormat[] array = new RenderTextureFormat[1];
			this._OverdrawRenderTextureFormat = RenderTextureFormat.Default;
			foreach (RenderTextureFormat renderTextureFormat in array)
			{
				if (SystemInfo.SupportsRenderTextureFormat(renderTextureFormat))
				{
					this._OverdrawRenderTextureFormat = renderTextureFormat;
					break;
				}
			}
			this._OverdrawRenderTexture = new RenderTexture(this._OverdrawRenderTextureWidth, this._OverdrawRenderTextureHeight, 0, this._OverdrawRenderTextureFormat);
			this._OverdrawRenderTexture.isPowerOfTwo = true;
			this._OverdrawRenderTexture.hideFlags = HideFlags.HideAndDontSave;
			this._OverdrawRenderTexture.name = "OverdrawRenderTexture";
			this._OverdrawRenderTexture.Create();
			this._OverdrawCamera = new GameObject("Overdraw Camera", new Type[]
			{
				typeof(Camera),
				typeof(Skybox)
			})
			{
				hideFlags = HideFlags.HideAndDontSave
			}.GetComponent<Camera>();
			this._OverdrawCamera.enabled = false;
			this._OverdrawCamera.orthographic = false;
			this._OverdrawCamera.targetTexture = this._OverdrawRenderTexture;
			this._OverdrawCamera.backgroundColor = Color.black;
			this._OverdrawCamera.clearFlags = CameraClearFlags.Color;
			this._OverdrawCamera.cullingMask = 1 << LayerMask.NameToLayer(this._OverdrawLayerName);
			this._OverdrawCamera.cullingMask |= 1 << LayerMask.NameToLayer(this._WarpLayerName);
			this._OverdrawCamera.cullingMask |= 1 << LayerMask.NameToLayer(this._WarpAndSceneLayerName);
			this._OverdrawReplacementShader = Shader.Find("EBG/Effects/OverdrawReplacement");
			this._OverdrawTextureProperty = Shader.PropertyToID(this._OverdrawTextureName);
			this._OverdrawCutoffProperty = Shader.PropertyToID(this._OverdrawCutoffName);
			this._OverdrawColorProperty = Shader.PropertyToID(this._OverdrawColorName);
		}

		// Token: 0x06002D50 RID: 11600 RVA: 0x000BBED0 File Offset: 0x000BA0D0
		public override void Destroy()
		{
			this._OverdrawRenderTexture.Release();
			this._OverdrawRenderTexture = null;
			UnityEngine.Object.Destroy(this._OverdrawCamera.gameObject);
			this._OverdrawCamera = null;
		}

		// Token: 0x06002D51 RID: 11601 RVA: 0x000BBEFC File Offset: 0x000BA0FC
		public override void Apply(RenderTexture baseTexture, Camera camera)
		{
			this._OverdrawCamera.transform.position = camera.transform.position;
			this._OverdrawCamera.transform.rotation = camera.transform.rotation;
			this._OverdrawCamera.aspect = camera.aspect;
			this._OverdrawCamera.fieldOfView = camera.fieldOfView;
			this._OverdrawCamera.farClipPlane = camera.farClipPlane;
			this._OverdrawCamera.nearClipPlane = camera.nearClipPlane;
			this._OverdrawCamera.orthographic = camera.orthographic;
			this._OverdrawCamera.orthographicSize = camera.orthographicSize;
			if (this.DepthHandler != null)
			{
				this.DepthHandler(baseTexture, camera, EBPostFX.eRENDER_RESULT.Blurred);
			}
			this._OverdrawCamera.RenderWithShader(this._OverdrawReplacementShader, string.Empty);
			this.CompMaterial.SetTexture(this._OverdrawTextureProperty, this._OverdrawRenderTexture);
			this.CompMaterial.SetFloat(this._OverdrawCutoffProperty, EBPostFXOverdraw.OverdrawCutoffValue / 256f);
			this.CompMaterial.SetColor(this._OverdrawColorProperty, this._OverdrawColorValue);
		}

		// Token: 0x04001C62 RID: 7266
		private string _OverdrawTextureName = "_OverdrawTex";

		// Token: 0x04001C63 RID: 7267
		private string _OverdrawCutoffName = "_OverdrawCutoff";

		// Token: 0x04001C64 RID: 7268
		private string _OverdrawColorName = "_OverdrawColor";

		// Token: 0x04001C65 RID: 7269
		private int _OverdrawColorProperty = -1;

		// Token: 0x04001C66 RID: 7270
		private int _OverdrawTextureProperty = -1;

		// Token: 0x04001C67 RID: 7271
		private int _OverdrawCutoffProperty = -1;

		// Token: 0x04001C68 RID: 7272
		private RenderTextureFormat _OverdrawRenderTextureFormat;

		// Token: 0x04001C69 RID: 7273
		private RenderTexture _OverdrawRenderTexture;

		// Token: 0x04001C6A RID: 7274
		public Camera _OverdrawCamera;

		// Token: 0x04001C6B RID: 7275
		private int _OverdrawRenderTextureWidth = 256;

		// Token: 0x04001C6C RID: 7276
		private int _OverdrawRenderTextureHeight = 128;

		// Token: 0x04001C6D RID: 7277
		public string _OverdrawLayerName = "TransparentFX";

		// Token: 0x04001C6E RID: 7278
		public string _WarpLayerName = "Warp";

		// Token: 0x04001C6F RID: 7279
		public string _WarpAndSceneLayerName = "WarpAndScene";

		// Token: 0x04001C70 RID: 7280
		private Shader _OverdrawReplacementShader;

		// Token: 0x04001C71 RID: 7281
		public static float OverdrawCutoffValue = 21f;

		// Token: 0x04001C72 RID: 7282
		public Color _OverdrawColorValue = Color.red;
	}
}
