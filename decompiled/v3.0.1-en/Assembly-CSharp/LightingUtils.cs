using System;
using System.Collections.Generic;
using EB.Rendering;
using UnityEngine;

// Token: 0x0200045E RID: 1118
[ExecuteInEditMode]
public static class LightingUtils
{
	// Token: 0x17000510 RID: 1296
	// (get) Token: 0x0600240C RID: 9228 RVA: 0x000DA87C File Offset: 0x000D8A7C
	public static Light MainLight
	{
		get
		{
			if (LightingUtils._mainLight == null)
			{
				GameObject gameObject = GameObject.Find("Main Light");
				if (gameObject == null)
				{
					gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("Levels/Main Light"));
				}
				gameObject.name = "Main Light";
				LightingUtils._mainLight = gameObject.GetComponent<Light>();
			}
			return LightingUtils._mainLight;
		}
	}

	// Token: 0x0600240D RID: 9229 RVA: 0x000DA8E0 File Offset: 0x000D8AE0
	public static void SetZoomDistance(float dist)
	{
		LightingUtils._cachedCameraZoom = dist;
		Shader.SetGlobalFloat("_CameraZoomDistance", dist);
	}

	// Token: 0x0600240E RID: 9230 RVA: 0x000DA8F4 File Offset: 0x000D8AF4
	public static void ClearZoomDistance()
	{
		Shader.SetGlobalFloat("_CameraZoomDistance", 0f);
	}

	// Token: 0x0600240F RID: 9231 RVA: 0x000DA908 File Offset: 0x000D8B08
	public static LightingProfileModel GetDefaultLightingProfile()
	{
		LightingProfileModel lightingProfileModel = (!(LevelDescriptor.current == null)) ? new LightingProfileModel(LevelDescriptor.current.LightingProfile) : new LightingProfileModel();
		lightingProfileModel.directionalLightIntensity = GameVars.MainLightIntensity;
		lightingProfileModel.directionalLightColor = GameVars.MainLightColor;
		lightingProfileModel.directionalLightAngle = GameVars.MainLightAngle;
		lightingProfileModel.runtimeSceneAmbientColor = GameVars.GlobalAmbient;
		return lightingProfileModel;
	}

	// Token: 0x06002410 RID: 9232 RVA: 0x000DA96C File Offset: 0x000D8B6C
	public static void SetDefaultLightingSettings()
	{
		LightingUtils.SetLightingProfile(LightingUtils.GetDefaultLightingProfile(), false, true, null, null, false);
	}

	// Token: 0x06002411 RID: 9233 RVA: 0x000DA980 File Offset: 0x000D8B80
	public static void RestoreLastUILighting()
	{
		LightingUtils.ToggleUILighting(true, LightingUtils.LastUILightingSetup.sharedRTCameras, LightingUtils.LastUILightingSetup.modelCamera, LightingUtils.LastUILightingSetup.enablePostFX, null);
	}

	// Token: 0x06002412 RID: 9234 RVA: 0x000DA9A8 File Offset: 0x000D8BA8
	public static void ToggleUILighting(bool UI, List<Camera> sharedRTCameras = null, Camera modelCamera = null, bool enablePostFX = false, string environmentModelName = null)
	{
		if (!GameEngine.Instance.AreBundlesAvailable)
		{
			return;
		}
		if (UI)
		{
			LightingUtils.LastUILightingSetup.sharedRTCameras = sharedRTCameras;
			LightingUtils.LastUILightingSetup.modelCamera = modelCamera;
			LightingUtils.LastUILightingSetup.enablePostFX = enablePostFX;
			LightingUtils.LastUILightingSetup.isUI = true;
			if (environmentModelName == null)
			{
				LightingUtils.LastUILightingSetup.lightingModel = EnvironmentCatalog.Instance.GetModel("UI").GetLightingModel("Neutral");
				LightingUtils.SetLightingProfile(LightingUtils.LastUILightingSetup.lightingModel, true, false, sharedRTCameras, modelCamera, enablePostFX);
			}
			else
			{
				LightingUtils.LastUILightingSetup.lightingModel = EnvironmentCatalog.Instance.GetModel(environmentModelName).GetLightingModel("Neutral");
				LightingUtils.SetLightingProfile(LightingUtils.LastUILightingSetup.lightingModel, true, false, sharedRTCameras, modelCamera, enablePostFX);
			}
		}
		else
		{
			LightingUtils.RevertLighting(true);
		}
		LightsaberController.SetTrail(true);
	}

	// Token: 0x06002413 RID: 9235 RVA: 0x000DAA80 File Offset: 0x000D8C80
	public static void RevertLighting(bool enablePostFX = true)
	{
		if (LevelDescriptor.current != null)
		{
			LightingUtils.SetLightingProfile(LevelDescriptor.current.LightingProfile, false, enablePostFX, null, null, false);
		}
		else
		{
			LightingUtils.SetDefaultLightingSettings();
		}
	}

	// Token: 0x06002414 RID: 9236 RVA: 0x000DAAC0 File Offset: 0x000D8CC0
	public static void CacheCurrentLightingProfile()
	{
		LightingUtils._cachedLightingProfile = EnvironmentHelper.ActiveLightingProfile;
	}

	// Token: 0x06002415 RID: 9237 RVA: 0x000DAACC File Offset: 0x000D8CCC
	public static void RestoreCachedLightingProfile()
	{
		if (LightingUtils._cachedLightingProfile != null)
		{
			LightingUtils.SetLightingProfile(LightingUtils._cachedLightingProfile, false, true, null, null, false);
		}
		else
		{
			LightingUtils.RevertLighting(true);
		}
	}

	// Token: 0x06002416 RID: 9238 RVA: 0x000DAB00 File Offset: 0x000D8D00
	public static void RestoreLastLightingSetup()
	{
		LightingUtils.SetLightingProfile(LightingUtils.LastLightingSetup.lightingModel, LightingUtils.LastLightingSetup.isUI, true, LightingUtils.LastLightingSetup.sharedRTCameras, LightingUtils.LastLightingSetup.modelCamera, true);
	}

	// Token: 0x06002417 RID: 9239 RVA: 0x000DAB34 File Offset: 0x000D8D34
	public static void SetLightingProfile(LightingProfileModel model, bool isUI = false, bool usePostFXGame = true, List<Camera> sharedRTCameras = null, Camera modelCamera = null, bool initPostFXUi = false)
	{
		if (model == null)
		{
			return;
		}
		DebugSystem.Log("Setting Lighting Profile: " + model.prettyName, LogType.Log);
		if (isUI)
		{
			LightingUtils.ClearZoomDistance();
			LightingUtils.inUI = true;
		}
		else
		{
			LightingUtils.SetZoomDistance(LightingUtils._cachedCameraZoom);
			LightingUtils.inUI = false;
		}
		LightingUtils.LastLightingSetup.sharedRTCameras = LightingUtils.CurrentLightingSetup.sharedRTCameras;
		LightingUtils.LastLightingSetup.modelCamera = LightingUtils.CurrentLightingSetup.modelCamera;
		LightingUtils.LastLightingSetup.enablePostFX = LightingUtils.CurrentLightingSetup.enablePostFX;
		LightingUtils.LastLightingSetup.isUI = LightingUtils.CurrentLightingSetup.isUI;
		LightingUtils.LastLightingSetup.lightingModel = LightingUtils.CurrentLightingSetup.lightingModel;
		LightingUtils.CurrentLightingSetup.sharedRTCameras = sharedRTCameras;
		LightingUtils.CurrentLightingSetup.modelCamera = modelCamera;
		LightingUtils.CurrentLightingSetup.enablePostFX = true;
		LightingUtils.CurrentLightingSetup.isUI = isUI;
		LightingUtils.CurrentLightingSetup.lightingModel = model;
		EnvironmentHelper.ActiveLightingProfile = model;
		LightingUtils.MainLight.color = model.directionalLightColor;
		LightingUtils.MainLight.intensity = model.directionalLightIntensity;
		LightingUtils.MainLight.transform.rotation = Quaternion.Euler(GameConstants.MainLightRotation);
		if (model.directionalLightAngle != Vector3.zero)
		{
			LightingUtils.MainLight.transform.rotation = Quaternion.Euler(model.directionalLightAngle);
		}
		if (PerformanceManager.DynamicShadowsEnabled)
		{
			LightingUtils.MainLight.shadows = GameConstants.ShadowType;
			LightingUtils.MainLight.shadowStrength = model.shadowStrength;
		}
		else
		{
			LightingUtils.MainLight.shadows = LightShadows.None;
		}
		RenderSettings.ambientLight = model.runtimeSceneAmbientColor;
		RenderSettings.ambientIntensity = model.ambientIntensity;
		if (Application.isPlaying && GameStateManager.Instance.State == eGameState.Dungeon && Camera.main != null)
		{
			Camera.main.clearFlags = CameraClearFlags.Color;
			if (model.useCustomCameraClearColor)
			{
				Camera.main.backgroundColor = new Color(model.customCameraClearColor.r, model.customCameraClearColor.g, model.customCameraClearColor.b, 0f);
			}
			else
			{
				Camera.main.backgroundColor = new Color(model.fogColor.r, model.fogColor.g, model.fogColor.b, 0f);
			}
		}
		Vector4 vec;
		vec.x = Mathf.Min(2f, model.specularLightColor.r * model.specularLightIntensity);
		vec.y = Mathf.Min(2f, model.specularLightColor.g * model.specularLightIntensity);
		vec.z = Mathf.Min(2f, model.specularLightColor.b * model.specularLightIntensity);
		vec.w = 0f;
		Shader.SetGlobalVector("_SpecLightColorIntensity", vec);
		Shader.SetGlobalColor("_TintColor", model.LightmapTint);
		Shader.SetGlobalFloat("_LuminosityBoost", model.LuminosityBoost);
		Shader.SetGlobalColor("_FogColor", model.fogColor);
		Shader.SetGlobalColor("_GlowColorA", model.spiritGlowColorA);
		Shader.SetGlobalColor("_GlowColorB", model.spiritGlowColorB);
		Shader.SetGlobalFloat("_MinDiffuseVal", model.minimumDiffuseValue);
		Shader.SetGlobalFloat("_CubemapReflIntensity", model.cubemapReflectionIntensity);
		Shader.SetGlobalVector("_SpecLightDir", model.specularLightDir);
		Shader.SetGlobalFloat("_CharacterBloomAmount", model.characterBloom);
		Shader.SetGlobalFloat("_PlanarReflIntensity", model.planarReflectionIntensity);
		Shader.SetGlobalColor("_ReflColor", model.planarReflectionColor);
		Shader.SetGlobalFloat("_DynamicLightMultiplier", model.dynamicLightIntensityMultiplier);
		LightingUtils.currentCubemap = null;
		if (PerformanceManager.CubeMapReflectionsEnabled)
		{
			if (model.cubemap == null || model.cubemap.Value == null)
			{
				Shader.globalMaximumLOD = 400;
			}
			else
			{
				LightingUtils.currentCubemap = (model.cubemap.Value as Cubemap);
				Shader.SetGlobalTexture("_ReflectionMap", LightingUtils.currentCubemap);
				Shader.globalMaximumLOD = PerformanceManager.Instance.GetGlobalMaximumLOD();
			}
		}
		if (Application.isPlaying && ((!isUI && usePostFXGame) || (isUI && initPostFXUi)))
		{
			if (PerformanceManager.PostFXQuality != PerformanceInfo.ePOSTFX_QUALITY.Off)
			{
				FusionPostFXLightsaber.SetLightsaberOverrideCamera(null);
				Camera camera = null;
				GameObject gameObject = GameObject.Find("BackgroundCamera");
				GameObject gameObject2 = GameObject.Find("ClearCam");
				if (isUI)
				{
					if (sharedRTCameras != null)
					{
						float num = float.MinValue;
						Camera camera2 = null;
						for (int i = 0; i < LightingUtils.CurrentLightingSetup.sharedRTCameras.Count; i++)
						{
							if (LightingUtils.CurrentLightingSetup.sharedRTCameras[i] != null && LightingUtils.CurrentLightingSetup.sharedRTCameras[i].depth >= num)
							{
								num = LightingUtils.CurrentLightingSetup.sharedRTCameras[i].depth;
								camera2 = LightingUtils.CurrentLightingSetup.sharedRTCameras[i];
							}
						}
						if (gameObject != null)
						{
							Camera component = gameObject.GetComponent<Camera>();
							if (!LightingUtils.CurrentLightingSetup.sharedRTCameras.Contains(component))
							{
								LightingUtils.CurrentLightingSetup.sharedRTCameras.Add(component);
							}
						}
						if (gameObject2 != null)
						{
							Camera component2 = gameObject2.GetComponent<Camera>();
							if (!LightingUtils.CurrentLightingSetup.sharedRTCameras.Contains(component2))
							{
								LightingUtils.CurrentLightingSetup.sharedRTCameras.Add(component2);
							}
						}
						if (modelCamera != null)
						{
							FusionPostFXLightsaber.SetLightsaberOverrideCamera(modelCamera);
						}
						else
						{
							FusionPostFXLightsaber.SetLightsaberOverrideCamera(camera2);
						}
						camera = camera2;
					}
				}
				else
				{
					GameObject gameObject3 = GameObject.Find("Main Camera");
					if (gameObject3 != null)
					{
						camera = gameObject3.GetComponent<Camera>();
					}
				}
				if (camera != null)
				{
					LightingUtils._cachedPostFXConfig = new EBPostFXManager.Config();
					LightingUtils._cachedPostFXConfig.camera = camera;
					LightingUtils._cachedPostFXConfig.SharedRTCameras = ((LightingUtils.CurrentLightingSetup.sharedRTCameras != null) ? LightingUtils.CurrentLightingSetup.sharedRTCameras.ToArray() : null);
					LightingUtils._cachedPostFXConfig.quality = (ePOSTFX_QUALITY)PerformanceManager.PostFXQuality;
					LightingUtils._cachedPostFXConfig.depthCullingMask = (1 << LayerMask.NameToLayer("Ground") | 1 << LayerMask.NameToLayer("Obstacle"));
					LightingUtils._cachedPostFXConfig.msaa = PerformanceManager.MSAA;
					LightingUtils._cachedPostFXConfig.msaaScale = PerformanceManager.MSAAScale;
					List<ePOSTFX> list = new List<ePOSTFX>();
					if (PerformanceManager.BloomEnabled)
					{
						list.Add(ePOSTFX.Bloom);
						list.Add(ePOSTFX.Lightsaber);
					}
					if (model.useWarp && PerformanceManager.WarpEnabled)
					{
						list.Add(ePOSTFX.Warp);
					}
					LightingUtils._cachedPostFXConfig.PostFX = list.ToArray();
					EBPostFXManager.Instance.Init(LightingUtils._cachedPostFXConfig);
					if (PerformanceManager.BloomEnabled)
					{
						EBPostFXBloom ebpostFXBloom = EBPostFXManager.Instance.Get<EBPostFXBloom>();
						if (ebpostFXBloom != null)
						{
							ebpostFXBloom.SetBloomRamp(model.bloomRamp);
							ebpostFXBloom.SetBloomIntensity(Mathf.Max(1f, model.bloomIntensity));
						}
					}
					if (model.useWarp && PerformanceManager.WarpEnabled)
					{
						EBPostFXWarp ebpostFXWarp = EBPostFXManager.Instance.Get<EBPostFXWarp>();
						if (ebpostFXWarp != null)
						{
							ebpostFXWarp.SetWarpIntensity(model.warpIntensity);
						}
					}
					if (model.useVignette && PerformanceManager.VignetteEnabled)
					{
						EBPostFXVignette ebpostFXVignette = EBPostFXManager.Instance.Get<EBPostFXVignette>();
						if (ebpostFXVignette != null)
						{
							ebpostFXVignette.SetVignetteIntensity(model.vignetteIntensity);
						}
					}
				}
			}
			if (model.usePlanarReflections && PerformanceManager.PlanarReflectionsEnabled)
			{
				EBPlanarReflectionManager.Config config = new EBPlanarReflectionManager.Config();
				config.Quality = (EBPlanarReflectionManager.eQUALITY)PerformanceManager.ReflectionQuality;
				config.RenderMode = EBPlanarReflectionManager.eRENDER_MODE.WithoutReplacementShaders;
				config.ReflectionLayerMask = PerformanceManager.ReflectionLayerMask;
				config.GetReflectionPlaneModeHandler = new EBPlanarReflectionManager.Config.GetReflectionPlaneMode(LightingUtils.GetReflectionPlaneMode);
				config.GetReflectionPlanePositionHandler = new EBPlanarReflectionManager.Config.GetReflectionPlanePosition(LightingUtils.GetReflectionPosition);
				config.GetReflectionPlaneNormalHandler = new EBPlanarReflectionManager.Config.GetReflectionPlaneNormal(LightingUtils.GetReflectionNormal);
				config.UseObliqueCamera = true;
				EBPlanarReflectionManager.Instance.Init(config);
				EBPlanarReflectionManager.Instance.SetPlanarReflectionRamp(model.planarReflectionRamp);
				EBPlanarReflectionManager.Instance.SetBackgroundColor(model.planarReflectionClearColor);
			}
		}
		else if (PerformanceManager.PostFXQuality != PerformanceInfo.ePOSTFX_QUALITY.Off)
		{
			EBPostFXManager.Config config2 = new EBPostFXManager.Config();
			config2.camera = Camera.main;
			config2.quality = ePOSTFX_QUALITY.Off;
			EBPostFXManager.Instance.Init(config2);
		}
		Vector4 vec2;
		vec2.x = model.fogDistStart;
		vec2.y = 1f / (model.fogDistEnd - model.fogDistStart);
		vec2.z = model.groundHeight + model.fogHeightEnd;
		vec2.w = 1f / (model.fogHeightEnd - model.fogHeightStart);
		Shader.SetGlobalVector("_FogParams", vec2);
		PerFrameShaderCalculations.SetWiggleSpeed(model.wiggleSpeed);
		PerFrameShaderCalculations.SetWiggleIntensity(model.wiggleIntensity);
		PerFrameShaderCalculations.SetWiggleDirection(model.wiggleDirection.normalized);
	}

	// Token: 0x06002418 RID: 9240 RVA: 0x000DB404 File Offset: 0x000D9604
	private static EBPlanarReflectionManager.ePLANE_MODE GetReflectionPlaneMode()
	{
		return EBPlanarReflectionManager.ePLANE_MODE.Callback;
	}

	// Token: 0x06002419 RID: 9241 RVA: 0x000DB408 File Offset: 0x000D9608
	private static Vector3 GetReflectionPosition()
	{
		Vector3 result = Vector3.zero;
		if (PlayerManager.LocalPlayerGameObject() != null)
		{
			result = PlayerManager.LocalPlayerGameObject().transform.position;
		}
		return result;
	}

	// Token: 0x0600241A RID: 9242 RVA: 0x000DB43C File Offset: 0x000D963C
	private static Vector3 GetReflectionNormal()
	{
		return Vector3.up;
	}

	// Token: 0x0600241B RID: 9243 RVA: 0x000DB444 File Offset: 0x000D9644
	public static bool WillAdjustResolution()
	{
		return Application.platform == RuntimePlatform.Android && PerformanceManager.ResolutionScale < 0.99f;
	}

	// Token: 0x0600241C RID: 9244 RVA: 0x000DB464 File Offset: 0x000D9664
	public static void ResolutionAdjust()
	{
		if (Application.platform == RuntimePlatform.Android && PerformanceManager.ResolutionScale < 0.99f)
		{
			if (!PlayerPrefs.HasKey("FSN_ORIGINAL_WIDTH"))
			{
				PlayerPrefs.SetInt("FSN_ORIGINAL_WIDTH", Screen.width);
				PlayerPrefs.SetInt("FSN_ORIGINAL_HEIGHT", Screen.height);
			}
			Screen.SetResolution((int)((float)PlayerPrefs.GetInt("FSN_ORIGINAL_WIDTH") * PerformanceManager.ResolutionScale), (int)((float)PlayerPrefs.GetInt("FSN_ORIGINAL_HEIGHT") * PerformanceManager.ResolutionScale), true);
		}
	}

	// Token: 0x0600241D RID: 9245 RVA: 0x000DB4E4 File Offset: 0x000D96E4
	public static void ResolutionRestore()
	{
		if (Application.platform == RuntimePlatform.Android && PerformanceManager.ResolutionScale < 0.99f)
		{
			Screen.SetResolution(PlayerPrefs.GetInt("FSN_ORIGINAL_WIDTH"), PlayerPrefs.GetInt("FSN_ORIGINAL_HEIGHT"), true);
		}
	}

	// Token: 0x0600241E RID: 9246 RVA: 0x000DB51C File Offset: 0x000D971C
	public static Rect FixedPixelRect(this Camera camera)
	{
		Rect pixelRect = camera.pixelRect;
		float resolutionScale = PerformanceManager.ResolutionScale;
		pixelRect.x /= resolutionScale;
		pixelRect.y /= resolutionScale;
		pixelRect.width /= resolutionScale;
		pixelRect.height /= resolutionScale;
		return pixelRect;
	}

	// Token: 0x04003000 RID: 12288
	public static bool inUI;

	// Token: 0x04003001 RID: 12289
	private static LightingSetup CurrentLightingSetup;

	// Token: 0x04003002 RID: 12290
	private static LightingSetup LastUILightingSetup;

	// Token: 0x04003003 RID: 12291
	private static LightingSetup LastLightingSetup;

	// Token: 0x04003004 RID: 12292
	private static LightingProfileModel _cachedLightingProfile;

	// Token: 0x04003005 RID: 12293
	private static LightingProfileModel _lastNonUILightingProfile;

	// Token: 0x04003006 RID: 12294
	private static EBPostFXManager.Config _cachedPostFXConfig;

	// Token: 0x04003007 RID: 12295
	private static float _cachedCameraZoom = 1f;

	// Token: 0x04003008 RID: 12296
	public static Cubemap currentCubemap;

	// Token: 0x04003009 RID: 12297
	private static Light _mainLight;
}
