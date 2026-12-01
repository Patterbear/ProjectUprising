using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000656 RID: 1622
	public class EBPostFXManager : MonoBehaviour
	{
		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06002D24 RID: 11556 RVA: 0x000BA3E8 File Offset: 0x000B85E8
		// (set) Token: 0x06002D25 RID: 11557 RVA: 0x000BA3F0 File Offset: 0x000B85F0
		public ePOSTFX_QUALITY Quality { get; private set; }

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06002D26 RID: 11558 RVA: 0x000BA3FC File Offset: 0x000B85FC
		public EBPostFX.Config PostFXConfig
		{
			get
			{
				if (this._PostFXConfig == null)
				{
					this._PostFXConfig = new EBPostFX.Config();
					if (EBPostFXManager._Config != null)
					{
						this._PostFXConfig.quality = EBPostFXManager._Config.quality;
						this._PostFXConfig.AquireVignetteTextureHandler = EBPostFXManager._Config.AquireVignetteTextureHandler;
						this._PostFXConfig.ReleaseVignetteTextureHandler = EBPostFXManager._Config.ReleaseVignetteTextureHandler;
					}
				}
				return this._PostFXConfig;
			}
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06002D27 RID: 11559 RVA: 0x000BA470 File Offset: 0x000B8670
		public static EBPostFXManager Instance
		{
			get
			{
				if (EBPostFXManager._this == null)
				{
					GameObject gameObject = GameObject.Find("PostFXManager");
					if (gameObject != null)
					{
						UnityEngine.Object.Destroy(gameObject);
					}
					gameObject = new GameObject("EBPostFXManager");
					EBPostFXManager._this = gameObject.AddComponent<EBPostFXManager>();
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
				}
				return EBPostFXManager._this;
			}
		}

		// Token: 0x06002D28 RID: 11560 RVA: 0x000BA4CC File Offset: 0x000B86CC
		private void Update()
		{
			if (this.resumedFromPause && this.frameCount++ >= 10)
			{
				this.resumedFromPause = false;
				this._Paused = false;
				this.frameCount = 0;
				this.Init(EBPostFXManager._PauseConfig);
			}
		}

		// Token: 0x06002D29 RID: 11561 RVA: 0x000BA51C File Offset: 0x000B871C
		public void UpdateSharedRTDepth()
		{
			float num = float.MinValue;
			Camera camera = null;
			if (this._LastRTSharedCameras != null)
			{
				for (int i = 0; i < this._LastRTSharedCameras.Length; i++)
				{
					Camera camera2 = this._LastRTSharedCameras[i];
					if (camera2.depth >= num)
					{
						num = camera2.depth;
						camera = camera2;
					}
				}
			}
			if (this._LastCamera != null && this._LastCamera.depth >= num)
			{
				camera = this._LastCamera;
				num = this._LastCamera.depth;
			}
			if (camera != this._LastCamera)
			{
				EBPostFXManagerTrigger component = this._LastCamera.gameObject.GetComponent<EBPostFXManagerTrigger>();
				component.enabled = false;
				camera.gameObject.AddComponent<EBPostFXManagerTrigger>();
			}
		}

		// Token: 0x06002D2A RID: 11562 RVA: 0x000BA5E0 File Offset: 0x000B87E0
		private bool AreConfigsEqual(EBPostFXManager.Config c0, EBPostFXManager.Config c1)
		{
			if (c0.camera != c1.camera)
			{
				return false;
			}
			if ((c0.PostFX != null && c1.PostFX == null) || (c0.PostFX != null && c1.PostFX == null))
			{
				return false;
			}
			if (c0.PostFX != null && c1.PostFX != null)
			{
				if (c0.PostFX.Length != c1.PostFX.Length)
				{
					return false;
				}
				for (int i = 0; i < c0.PostFX.Length; i++)
				{
					if (c0.PostFX[i] != c1.PostFX[i])
					{
						return false;
					}
				}
			}
			if (c0.msaa != c1.msaa)
			{
				return false;
			}
			if (c0.msaaScale != c1.msaaScale)
			{
				return false;
			}
			if (c0.depthCullingMask != c1.depthCullingMask)
			{
				return false;
			}
			if (c0.quality != c1.quality)
			{
				return false;
			}
			if ((c0.SharedRTCameras != null && c1.SharedRTCameras == null) || (c0.SharedRTCameras == null && c1.SharedRTCameras != null))
			{
				return false;
			}
			if (c0.SharedRTCameras != null && c1.SharedRTCameras != null)
			{
				if (c0.SharedRTCameras.Length != c1.SharedRTCameras.Length)
				{
					return false;
				}
				for (int j = 0; j < c0.SharedRTCameras.Length; j++)
				{
					if (c0.SharedRTCameras[j] != c1.SharedRTCameras[j])
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06002D2B RID: 11563 RVA: 0x000BA770 File Offset: 0x000B8970
		public void ResetTargetBuffers(Camera cam)
		{
			if (this._Inited && this._ScreenColorRenderTexture != null && this._ScreenDepthRenderTexture != null)
			{
				cam.SetTargetBuffers(this._ScreenColorRenderTexture.colorBuffer, this._ScreenDepthRenderTexture.depthBuffer);
			}
		}

		// Token: 0x06002D2C RID: 11564 RVA: 0x000BA7C8 File Offset: 0x000B89C8
		public void Init(EBPostFXManager.Config config)
		{
			this.InitBase();
			if (EBPostFXManager._Config != null && this._LastCamera != null && this.AreConfigsEqual(EBPostFXManager._Config, config))
			{
				return;
			}
			EBPostFXManager._Config = config;
			this._PostFXConfig = null;
			bool flag = this.IsDoingPostFX(config);
			EBLowResParticleToggler.SetConfig(new EBLowResParticleToggler.Config
			{
				LowResParticlesHandler = new EBLowResParticleToggler.Config.LowResParticlesEnabled(this.CheckPostFxForLowResParticles)
			});
			if (!SystemInfo.supportsImageEffects)
			{
				Debug.LogWarning("System does not support Image Effects.", new object[0]);
				return;
			}
			if (!SystemInfo.supportsRenderTextures)
			{
				Debug.LogWarning("System does not support Render to Textures.", new object[0]);
				return;
			}
			if (config.camera == null)
			{
				Debug.LogWarning("Couldn't init PostFX as we don't have a camera", new object[0]);
				return;
			}
			if (config.quality != this.Quality)
			{
				this._Depth.Init(false, EBPostFXManager._Config);
				this._LowResColor.Init(false, EBPostFXManager._Config);
				foreach (object obj in Enum.GetValues(typeof(ePOSTFX)))
				{
					ePOSTFX ePOSTFX = (ePOSTFX)((int)obj);
					if (this.IsActive(ePOSTFX))
					{
						this.EnablePostFX(ePOSTFX, false);
					}
				}
			}
			this.Quality = config.quality;
			bool flag2 = false;
			if (this._LastRTSharedCameras != null)
			{
				if (config.SharedRTCameras == null)
				{
					flag2 = false;
				}
				else if (this._LastRTSharedCameras.Length == config.SharedRTCameras.Length)
				{
					flag2 = true;
					for (int i = 0; i < this._LastRTSharedCameras.Length; i++)
					{
						if (this._LastRTSharedCameras[i] != config.SharedRTCameras[i])
						{
							flag2 = false;
						}
					}
				}
			}
			if (this._LastCamera != null && this._LastCamera.gameObject != null && this._LastCamera != config.camera)
			{
				EBPostFXManagerTrigger component = this._LastCamera.gameObject.GetComponent<EBPostFXManagerTrigger>();
				if (component != null)
				{
					component.enabled = false;
				}
				this._LastCamera.targetTexture = null;
			}
			if (!flag2 && this._LastRTSharedCameras != null)
			{
				for (int j = 0; j < this._LastRTSharedCameras.Length; j++)
				{
					if (this._LastRTSharedCameras[j] != null)
					{
						this._LastRTSharedCameras[j].targetTexture = null;
					}
				}
			}
			EBPostFXManagerTrigger component2 = config.camera.gameObject.GetComponent<EBPostFXManagerTrigger>();
			if (!flag)
			{
				if (this._ScreenColorRenderTexture != null)
				{
					if (this._LastRTSharedCameras != null)
					{
						for (int k = 0; k < this._LastRTSharedCameras.Length; k++)
						{
							if (this._LastRTSharedCameras[k] != null)
							{
								this._LastRTSharedCameras[k].targetTexture = null;
								this._LastRTSharedCameras[k] = null;
							}
						}
					}
					config.camera.targetTexture = null;
					this.DestroyScreenBuffers();
				}
				if (component2 != null)
				{
					this.DestroyEntity(component2);
					component2.enabled = false;
				}
				return;
			}
			this._Depth.Init(true, EBPostFXManager._Config);
			this._LowResColor.Init(true, EBPostFXManager._Config);
			if (this._LastMSAA != config.msaa || this._LastMSAAScale != config.msaaScale)
			{
				this.DestroyScreenBuffers();
			}
			this.SetupScreenBuffers(config.camera, config.msaa, config.msaaScale, config.SharedRTCameras);
			this._LastCamera = config.camera;
			this._LastMSAA = config.msaa;
			this._LastMSAAScale = config.msaaScale;
			this._LastRTSharedCameras = config.SharedRTCameras;
			if (component2 == null)
			{
				config.camera.gameObject.AddComponent<EBPostFXManagerTrigger>();
			}
			else
			{
				component2.enabled = true;
			}
			foreach (object obj2 in Enum.GetValues(typeof(ePOSTFX)))
			{
				ePOSTFX ePOSTFX2 = (ePOSTFX)((int)obj2);
				if (this.IsActive(ePOSTFX2) && Array.IndexOf<ePOSTFX>(config.PostFX, ePOSTFX2) == -1)
				{
					this.EnablePostFX(ePOSTFX2, false);
				}
				if (!this.IsActive(ePOSTFX2) && Array.IndexOf<ePOSTFX>(config.PostFX, ePOSTFX2) != -1)
				{
					this.EnablePostFX(ePOSTFX2, true);
				}
			}
			this.BuildCompositeMaterial();
			for (int l = 0; l < this._CurrentPostFX.Length; l++)
			{
				EBPostFX ebpostFX = this._CurrentPostFX[l];
				if (ebpostFX != null)
				{
					ebpostFX.BindMaterial(this._CompositeMaterial, this._LowResColor.LowResCompReplacementMaterial);
				}
			}
			this._Inited = true;
		}

		// Token: 0x06002D2D RID: 11565 RVA: 0x000BAD04 File Offset: 0x000B8F04
		private bool IsDoingPostFX(EBPostFXManager.Config config)
		{
			return config != null && config.quality != ePOSTFX_QUALITY.Off && config.PostFX != null && config.PostFX.Length != 0;
		}

		// Token: 0x06002D2E RID: 11566 RVA: 0x000BAD3C File Offset: 0x000B8F3C
		private bool DoPostFX()
		{
			return !this._Paused && this._Inited && this._PostFXComposite.Count > 0;
		}

		// Token: 0x06002D2F RID: 11567 RVA: 0x000BAD68 File Offset: 0x000B8F68
		public void PostRender(Camera camera, RenderTexture src = null, RenderTexture dst = null)
		{
			if (!this.DoPostFX())
			{
				this._ScreenColorRenderTexture.DiscardContents();
				this._ScreenDepthRenderTexture.DiscardContents();
				return;
			}
			if (this._ScreenColorRenderTexture != null)
			{
				src = this._ScreenColorRenderTexture;
			}
			this._Depth.Begin();
			this._LowResColor.Begin();
			for (int i = 0; i < this._CurrentPostFX.Length; i++)
			{
				EBPostFX ebpostFX = this._CurrentPostFX[i];
				if (ebpostFX != null)
				{
					ebpostFX.Apply(src, camera);
				}
			}
			this._LowResColor.End(this._CompositeMaterial);
			if (this._ScreenColorRenderTexture != null)
			{
				EBImage.BlitToNative(src, this._CompositeMaterial, 0, new Rect?(this._ScreenViewportRect));
			}
			else
			{
				EBImage.Blit(src, dst, this._CompositeMaterial);
			}
			if (this._ScreenColorRenderTexture != null && this._ScreenDepthRenderTexture != null)
			{
				this._ScreenColorRenderTexture.DiscardContents();
				this._ScreenDepthRenderTexture.DiscardContents();
			}
		}

		// Token: 0x06002D30 RID: 11568 RVA: 0x000BAE7C File Offset: 0x000B907C
		public void InitBase()
		{
			if (this._CurrentPostFX == null)
			{
				this._PostFXComposite = new List<ePOSTFX>(5);
				this._CurrentPostFX = new EBPostFX[5];
				foreach (object obj in Enum.GetValues(typeof(ePOSTFX)))
				{
					ePOSTFX ePOSTFX = (ePOSTFX)((int)obj);
					this._CurrentPostFX[(int)ePOSTFX] = null;
				}
				this._ScreenViewportRect = new Rect(0f, 0f, (float)Screen.width, (float)Screen.height);
				this._Depth = new EBPostFXDepth();
				this._LowResColor = new EBPostFXLowResColor();
			}
		}

		// Token: 0x06002D31 RID: 11569 RVA: 0x000BAF50 File Offset: 0x000B9150
		private void SetupScreenBuffers(Camera cam, EBPostFXManager.eMSAA msaa, float msaaScale, Camera[] sharedRTCameras)
		{
			if (this._ScreenColorRenderTexture == null)
			{
				int width = (int)((float)Screen.width);
				int height = (int)((float)Screen.height);
				this._ScreenColorRenderTexture = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
				this._ScreenColorRenderTexture.antiAliasing = (int)msaa;
				this._ScreenColorRenderTexture.name = "postfx:screenColorRT msaa:" + (int)msaa;
				this._ScreenDepthRenderTexture = new RenderTexture(width, height, 16, RenderTextureFormat.Depth);
				this._ScreenDepthRenderTexture.antiAliasing = (int)msaa;
				this._ScreenDepthRenderTexture.name = "postfx:screenDepthRT msaa:" + (int)msaa;
				this._ScreenDepthRenderTexture.filterMode = FilterMode.Point;
				if (!this._ScreenColorRenderTexture.Create() || !this._ScreenDepthRenderTexture.Create())
				{
					Debug.LogError("PostFXManager: Error creating target textures; bailing", new object[0]);
					return;
				}
				this._ScreenViewportRect = new Rect(0f, 0f, (float)this._ScreenColorRenderTexture.width, (float)this._ScreenColorRenderTexture.height);
			}
			if (sharedRTCameras != null)
			{
				for (int i = 0; i < sharedRTCameras.Length; i++)
				{
					sharedRTCameras[i].SetTargetBuffers(this._ScreenColorRenderTexture.colorBuffer, this._ScreenDepthRenderTexture.depthBuffer);
				}
			}
			cam.SetTargetBuffers(this._ScreenColorRenderTexture.colorBuffer, this._ScreenDepthRenderTexture.depthBuffer);
		}

		// Token: 0x06002D32 RID: 11570 RVA: 0x000BB0AC File Offset: 0x000B92AC
		private void DestroyScreenBuffers()
		{
			if (this._ScreenColorRenderTexture != null)
			{
				this._ScreenColorRenderTexture.Release();
				this._ScreenColorRenderTexture = null;
			}
			if (this._ScreenDepthRenderTexture != null)
			{
				this._ScreenDepthRenderTexture.Release();
				this._ScreenDepthRenderTexture = null;
			}
		}

		// Token: 0x06002D33 RID: 11571 RVA: 0x000BB100 File Offset: 0x000B9300
		private void DestroyEntity(UnityEngine.Object g)
		{
			UnityEngine.Object.Destroy(g);
		}

		// Token: 0x06002D34 RID: 11572 RVA: 0x000BB108 File Offset: 0x000B9308
		public T Get<T>() where T : EBPostFX
		{
			if (this._CurrentPostFX == null)
			{
				return (T)((object)null);
			}
			for (int i = 0; i < this._CurrentPostFX.Length; i++)
			{
				if (this._CurrentPostFX[i] is T)
				{
					return (T)((object)this._CurrentPostFX[i]);
				}
			}
			return (T)((object)null);
		}

		// Token: 0x06002D35 RID: 11573 RVA: 0x000BB168 File Offset: 0x000B9368
		public void Pause()
		{
			this._Paused = true;
		}

		// Token: 0x06002D36 RID: 11574 RVA: 0x000BB174 File Offset: 0x000B9374
		public void Resume()
		{
			this._Paused = false;
		}

		// Token: 0x06002D37 RID: 11575 RVA: 0x000BB180 File Offset: 0x000B9380
		private void EnablePostFX(ePOSTFX keyword, bool enabled)
		{
			if (enabled)
			{
				EBPostFX ebpostFX = EBPostFXFactory.Get(keyword, new EBPostFX.LowResColor(this._LowResColor.Apply), new EBPostFX.Depth(this._Depth.Apply));
				if (ebpostFX == null)
				{
					Debug.LogError("Not using " + keyword.ToString() + " in composite shader", new object[0]);
					return;
				}
				this._PostFXComposite.Add(keyword);
				this._CurrentPostFX[(int)keyword] = ebpostFX;
				ebpostFX.Init(this.PostFXConfig);
			}
			else
			{
				this._PostFXComposite.Remove(keyword);
				EBPostFX ebpostFX2 = this._CurrentPostFX[(int)keyword];
				if (ebpostFX2 != null)
				{
					this._CurrentPostFX[(int)keyword] = null;
					ebpostFX2.Destroy();
				}
			}
		}

		// Token: 0x06002D38 RID: 11576 RVA: 0x000BB23C File Offset: 0x000B943C
		private void BuildCompositeMaterial()
		{
			this._PostFXComposite.Sort();
			if (this._PostFXComposite.Count > 0)
			{
				string text = "EBG/PostFX/";
				foreach (ePOSTFX ePOSTFX in this._PostFXComposite)
				{
					text += ePOSTFX;
				}
				this._CompositeShader = Shader.Find(text);
				if (this._CompositeShader == null)
				{
					Debug.LogError("Could not load postfx shader " + text, new object[0]);
				}
				else
				{
					this._CompositeMaterial = new Material(this._CompositeShader);
					this._CompositeMaterial.hideFlags = HideFlags.NotEditable;
				}
			}
			else
			{
				this._CompositeMaterial = null;
				this._CompositeShader = null;
			}
		}

		// Token: 0x06002D39 RID: 11577 RVA: 0x000BB334 File Offset: 0x000B9534
		public bool IsActive(ePOSTFX postfx)
		{
			return this._CurrentPostFX[(int)postfx] != null;
		}

		// Token: 0x06002D3A RID: 11578 RVA: 0x000BB344 File Offset: 0x000B9544
		private bool CheckPostFxForLowResParticles()
		{
			return false;
		}

		// Token: 0x06002D3B RID: 11579 RVA: 0x000BB348 File Offset: 0x000B9548
		private void OnApplicationPause(bool paused)
		{
			if (paused)
			{
				if (EBPostFXManager._Config != null && EBPostFXManager._Config.quality != ePOSTFX_QUALITY.Off)
				{
					EBPostFXManager._PauseConfig = new EBPostFXManager.Config();
					EBPostFXManager._PauseConfig.camera = EBPostFXManager._Config.camera;
					EBPostFXManager._PauseConfig.depthCullingMask = EBPostFXManager._Config.depthCullingMask;
					EBPostFXManager._PauseConfig.msaa = EBPostFXManager._Config.msaa;
					EBPostFXManager._PauseConfig.msaaScale = EBPostFXManager._Config.msaaScale;
					if (EBPostFXManager._Config.PostFX != null)
					{
						EBPostFXManager._PauseConfig.PostFX = new ePOSTFX[EBPostFXManager._Config.PostFX.Length];
						EBPostFXManager._Config.PostFX.CopyTo(EBPostFXManager._PauseConfig.PostFX, 0);
					}
					EBPostFXManager._PauseConfig.quality = EBPostFXManager._Config.quality;
					if (EBPostFXManager._Config.SharedRTCameras != null)
					{
						EBPostFXManager._PauseConfig.SharedRTCameras = new Camera[EBPostFXManager._Config.SharedRTCameras.Length];
						EBPostFXManager._Config.SharedRTCameras.CopyTo(EBPostFXManager._PauseConfig.SharedRTCameras, 0);
					}
					EBPostFXManager.Config config = new EBPostFXManager.Config();
					config.camera = Camera.main;
					config.quality = ePOSTFX_QUALITY.Off;
					EBPostFXManager.Instance.Init(config);
					this._Paused = true;
				}
			}
			else
			{
				this.resumedFromPause = true;
			}
		}

		// Token: 0x04001C1D RID: 7197
		public EBPostFX.Config _PostFXConfig;

		// Token: 0x04001C1E RID: 7198
		public static EBPostFXManager.Config _PauseConfig;

		// Token: 0x04001C1F RID: 7199
		public static EBPostFXManager.Config _Config;

		// Token: 0x04001C20 RID: 7200
		public bool _Paused;

		// Token: 0x04001C21 RID: 7201
		public bool _Inited;

		// Token: 0x04001C22 RID: 7202
		public Camera _LastCamera;

		// Token: 0x04001C23 RID: 7203
		public EBPostFXManager.eMSAA _LastMSAA;

		// Token: 0x04001C24 RID: 7204
		public float _LastMSAAScale;

		// Token: 0x04001C25 RID: 7205
		public Camera[] _LastRTSharedCameras;

		// Token: 0x04001C26 RID: 7206
		public List<ePOSTFX> _PostFXComposite;

		// Token: 0x04001C27 RID: 7207
		public EBPostFX[] _CurrentPostFX;

		// Token: 0x04001C28 RID: 7208
		public Shader _CompositeShader;

		// Token: 0x04001C29 RID: 7209
		public Material _CompositeMaterial;

		// Token: 0x04001C2A RID: 7210
		public RenderTexture _ScreenColorRenderTexture;

		// Token: 0x04001C2B RID: 7211
		public RenderTexture _ScreenDepthRenderTexture;

		// Token: 0x04001C2C RID: 7212
		public Rect _ScreenViewportRect;

		// Token: 0x04001C2D RID: 7213
		public EBPostFXDepth _Depth;

		// Token: 0x04001C2E RID: 7214
		public EBPostFXLowResColor _LowResColor;

		// Token: 0x04001C2F RID: 7215
		private static EBPostFXManager _this;

		// Token: 0x04001C30 RID: 7216
		private bool resumedFromPause;

		// Token: 0x04001C31 RID: 7217
		private int frameCount;

		// Token: 0x02000657 RID: 1623
		public class Config
		{
			// Token: 0x04001C33 RID: 7219
			public Camera camera;

			// Token: 0x04001C34 RID: 7220
			public ePOSTFX[] PostFX;

			// Token: 0x04001C35 RID: 7221
			public EBPostFXManager.eMSAA msaa = EBPostFXManager.eMSAA.x1;

			// Token: 0x04001C36 RID: 7222
			public float msaaScale = 1f;

			// Token: 0x04001C37 RID: 7223
			public int depthCullingMask;

			// Token: 0x04001C38 RID: 7224
			public ePOSTFX_QUALITY quality = ePOSTFX_QUALITY.Off;

			// Token: 0x04001C39 RID: 7225
			public AquireVignetteTexture AquireVignetteTextureHandler;

			// Token: 0x04001C3A RID: 7226
			public ReleaseVignetteTexture ReleaseVignetteTextureHandler;

			// Token: 0x04001C3B RID: 7227
			public Camera[] SharedRTCameras;
		}

		// Token: 0x02000658 RID: 1624
		public enum eMSAA
		{
			// Token: 0x04001C3D RID: 7229
			x1 = 1,
			// Token: 0x04001C3E RID: 7230
			x2,
			// Token: 0x04001C3F RID: 7231
			x4 = 4,
			// Token: 0x04001C40 RID: 7232
			x8 = 8
		}
	}
}
