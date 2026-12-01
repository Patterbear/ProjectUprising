using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000660 RID: 1632
	public class EBShadowMap : MonoBehaviour
	{
		// Token: 0x06002D6E RID: 11630 RVA: 0x000BCEC8 File Offset: 0x000BB0C8
		private void Setup()
		{
			if (this._Setup)
			{
				return;
			}
			GameObject gameObject = new GameObject("Shadow Camera", new Type[]
			{
				typeof(Camera),
				typeof(Skybox)
			});
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			this.ShadowCamera = gameObject.GetComponent<Camera>();
			this._Setup = true;
		}

		// Token: 0x06002D6F RID: 11631 RVA: 0x000BCF28 File Offset: 0x000BB128
		public void Init(EBShadowMap.Config config)
		{
			this.Setup();
			this._Config = config;
			this._DepthShader = Shader.Find(this._Config.ShadowDepthShader);
			this._RenderTexture = new RenderTexture(this._Config.ShadowSize[0], this._Config.ShadowSize[1], 24, this._Config.ShadowFormat);
			this._RenderTexture.isPowerOfTwo = true;
			this._RenderTexture.hideFlags = HideFlags.DontSave;
			this._RenderTexture.name = "ShadowmapTexture";
			this._RenderTexture.Create();
			this.ShadowCamera.enabled = false;
			this.ShadowCamera.transform.position = Vector3.zero;
			this.ShadowCamera.transform.rotation = Quaternion.identity;
			this.ShadowCamera.backgroundColor = Color.white;
			this.ShadowCamera.clearFlags = CameraClearFlags.Color;
			this.ShadowCamera.cullingMask = this._Config.CullingMask;
			this.ShadowCamera.nearClipPlane = this._Config.NearClipPlane;
			this.ShadowCamera.farClipPlane = this._Config.FarClipPlane;
			this.ShadowCamera.orthographicSize = this._Config.OrthographicSize;
			this.ShadowCamera.orthographic = this._Config.IsOrthoGraphic;
			this.ShadowCamera.fieldOfView = this._Config.FieldOfView;
			this.ShadowCamera.targetTexture = this._RenderTexture;
		}

		// Token: 0x06002D70 RID: 11632 RVA: 0x000BD0A8 File Offset: 0x000BB2A8
		public void DeInit()
		{
			Debug.Log("ShadowMap::DeInit", new object[0]);
			if (this.ShadowCamera)
			{
				this.ShadowCamera.targetTexture = null;
			}
			Coroutines.EndOfFrame(SafeAction.Wrap(this, delegate()
			{
				if (this._RenderTexture != null)
				{
					this._RenderTexture.Release();
					this._RenderTexture = null;
				}
			}));
		}

		// Token: 0x06002D71 RID: 11633 RVA: 0x000BD0FC File Offset: 0x000BB2FC
		public RenderTexture Render(Vector3 target, Vector3 lightPosition, ref Matrix4x4 shadowVPMatrix, Shader depthOverride = null)
		{
			if (this.ShadowCamera == null)
			{
				return null;
			}
			this.ShadowCamera.targetTexture.DiscardContents();
			this.ShadowCamera.transform.position = lightPosition;
			this.ShadowCamera.transform.LookAt(target, Vector3.up);
			this.ShadowCamera.RenderWithShader((!(depthOverride != null)) ? this._DepthShader : depthOverride, this._Config.ReplacementTag);
			shadowVPMatrix = GL.GetGPUProjectionMatrix(this.ShadowCamera.projectionMatrix, false) * this.ShadowCamera.worldToCameraMatrix;
			return this._RenderTexture;
		}

		// Token: 0x04001CA3 RID: 7331
		private EBShadowMap.Config _Config;

		// Token: 0x04001CA4 RID: 7332
		public Camera ShadowCamera;

		// Token: 0x04001CA5 RID: 7333
		private RenderTexture _RenderTexture;

		// Token: 0x04001CA6 RID: 7334
		private Shader _DepthShader;

		// Token: 0x04001CA7 RID: 7335
		private bool _Setup;

		// Token: 0x02000661 RID: 1633
		public class Config
		{
			// Token: 0x04001CA8 RID: 7336
			public int[] ShadowSize = new int[]
			{
				256,
				256
			};

			// Token: 0x04001CA9 RID: 7337
			public RenderTextureFormat ShadowFormat = RenderTextureFormat.RFloat;

			// Token: 0x04001CAA RID: 7338
			public string ShadowDepthShader = "EBG/Effects/DepthReplacement";

			// Token: 0x04001CAB RID: 7339
			public string ReplacementTag;

			// Token: 0x04001CAC RID: 7340
			public int CullingMask;

			// Token: 0x04001CAD RID: 7341
			public float NearClipPlane = 15f;

			// Token: 0x04001CAE RID: 7342
			public float FarClipPlane = 22f;

			// Token: 0x04001CAF RID: 7343
			public float FieldOfView = 60f;

			// Token: 0x04001CB0 RID: 7344
			public float OrthographicSize = 3f;

			// Token: 0x04001CB1 RID: 7345
			public bool IsOrthoGraphic = true;
		}
	}
}
