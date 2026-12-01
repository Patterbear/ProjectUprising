using System;
using System.Text;
using EB.Rendering;
using EB.Sparx;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x0200062F RID: 1583
public class PerformanceManager
{
	// Token: 0x060032CD RID: 13005 RVA: 0x00121BC4 File Offset: 0x0011FDC4
	private PerformanceManager()
	{
		this.PerformanceInfo = null;
	}

	// Token: 0x17000734 RID: 1844
	// (get) Token: 0x060032CF RID: 13007 RVA: 0x00121C30 File Offset: 0x0011FE30
	public static global::PerformanceManager Instance
	{
		get
		{
			if (global::PerformanceManager._Instance == null)
			{
				global::PerformanceManager._Instance = new global::PerformanceManager();
			}
			return global::PerformanceManager._Instance;
		}
	}

	// Token: 0x060032D0 RID: 13008 RVA: 0x00121C4C File Offset: 0x0011FE4C
	public void DataLoaded(object data)
	{
		this.PerformanceInfo = new PerformanceInfo(data);
		DebugSystem.Log(string.Concat(new object[]
		{
			"Loaded profile ",
			this.PerformanceInfo.ProfileName,
			". Setting values for state = ",
			GameStateManager.Instance.State
		}), "PerformanceManager", LogType.Log);
		this.OnGameStateTransition(GameStateManager.Instance.State);
	}

	// Token: 0x060032D1 RID: 13009 RVA: 0x00121CBC File Offset: 0x0011FEBC
	public int GetEnemyFadeTime()
	{
		return global::PerformanceManager.EnemyFadeTime;
	}

	// Token: 0x060032D2 RID: 13010 RVA: 0x00121CC4 File Offset: 0x0011FEC4
	public int GetGlobalMaximumLOD()
	{
		if (this.PerformanceInfo != null)
		{
			PerformanceInfo.EnvironmentInfo environmentInfo = this.PerformanceInfo.Environments[0];
			if (environmentInfo != null)
			{
				return environmentInfo.lod;
			}
		}
		DebugSystem.Log("Can't read shader lod from PerformanceInfo", "PerformanceManager", LogType.Error);
		return 100;
	}

	// Token: 0x060032D3 RID: 13011 RVA: 0x00121D0C File Offset: 0x0011FF0C
	public int GetPlatform()
	{
		return 1;
	}

	// Token: 0x060032D4 RID: 13012 RVA: 0x00121D10 File Offset: 0x0011FF10
	public string GetCurrentProfileName()
	{
		return (this.PerformanceInfo == null) ? "None" : this.PerformanceInfo.ProfileName;
	}

	// Token: 0x060032D5 RID: 13013 RVA: 0x00121D40 File Offset: 0x0011FF40
	public void StartFPSCounter()
	{
		this.StopAndReportFPSCounter();
		Hub.Instance.PerformanceManager.LevelStarted();
		this._collectingFPS = true;
	}

	// Token: 0x060032D6 RID: 13014 RVA: 0x00121D6C File Offset: 0x0011FF6C
	public void StopAndReportFPSCounter()
	{
		if (this._collectingFPS)
		{
			string currentProfileId = (this.PerformanceInfo == null) ? string.Empty : this.PerformanceInfo.ProfileId;
			Hub.Instance.PerformanceManager.LevelEnded(SceneManager.GetActiveScene().name, currentProfileId, true, null);
			this._collectingFPS = false;
		}
	}

	// Token: 0x060032D7 RID: 13015 RVA: 0x00121DCC File Offset: 0x0011FFCC
	public void Update()
	{
		if (Hub.Instance != null && Hub.Instance.PerformanceManager != null)
		{
			Hub.Instance.PerformanceManager.Update();
		}
	}

	// Token: 0x060032D8 RID: 13016 RVA: 0x00121E08 File Offset: 0x00120008
	public int ConvertParticleQualityToLOD(PerformanceInfo.ePARTICLE_QUALITY quality)
	{
		if (quality == PerformanceInfo.ePARTICLE_QUALITY.High)
		{
			return 300;
		}
		if (quality == PerformanceInfo.ePARTICLE_QUALITY.Med)
		{
			return 200;
		}
		return 100;
	}

	// Token: 0x060032D9 RID: 13017 RVA: 0x00121E28 File Offset: 0x00120028
	private EBPostFXManager.eMSAA ConvertToPostFXManagerMSAA(PerformanceInfo.eMSAA msaa)
	{
		if (msaa == PerformanceInfo.eMSAA.x1)
		{
			return EBPostFXManager.eMSAA.x1;
		}
		if (msaa == PerformanceInfo.eMSAA.x2)
		{
			return EBPostFXManager.eMSAA.x2;
		}
		if (msaa == PerformanceInfo.eMSAA.x4)
		{
			return EBPostFXManager.eMSAA.x4;
		}
		if (msaa == PerformanceInfo.eMSAA.x8)
		{
			return EBPostFXManager.eMSAA.x8;
		}
		return EBPostFXManager.eMSAA.x1;
	}

	// Token: 0x060032DA RID: 13018 RVA: 0x00121E5C File Offset: 0x0012005C
	public void OnGameStateTransition(eGameState newGameState)
	{
		if (this.PerformanceInfo == null)
		{
			DebugSystem.Log("There is no performance info in transition to state = " + newGameState, "PerformanceManager", LogType.Log);
			return;
		}
		DebugSystem.Log("Transition to state = " + newGameState, "PerformanceManager", LogType.Log);
		PerformanceInfo.EnvironmentInfo environmentInfo = this.PerformanceInfo.Environments[0];
		if (environmentInfo != null)
		{
			Application.targetFrameRate = environmentInfo.targetFrameRate;
			Shader.globalMaximumLOD = environmentInfo.lod;
			global::PerformanceManager.MSAA = this.ConvertToPostFXManagerMSAA(environmentInfo.msaa);
			global::PerformanceManager.MSAAScale = (float)environmentInfo.msaaScale * 0.01f;
			global::PerformanceManager.ReflectionQuality = environmentInfo.reflectionQuality;
			global::PerformanceManager.PlanarReflectionsEnabled = (environmentInfo.reflectionQuality != PerformanceInfo.eREFLECTION_QUALITY.Off);
			global::PerformanceManager.ReflectionLayerMask = environmentInfo.reflectedLayers;
			global::PerformanceManager.ParticleQuality = environmentInfo.particleQuality;
			global::PerformanceManager.SocialSpaceQuality = environmentInfo.socialSpaceQuality;
			global::PerformanceManager.PostFXQuality = environmentInfo.postFXQuality;
			global::PerformanceManager.UIResolution = environmentInfo.uiResolution;
			global::PerformanceManager.NormalMapsEnabled = (environmentInfo.lod >= 700);
			global::PerformanceManager.SpecularReflectionsEnabled = (environmentInfo.lod >= 400);
			global::PerformanceManager.CubeMapReflectionsEnabled = (environmentInfo.lod >= 500);
			global::PerformanceManager.FacialExpressionsEnabled = environmentInfo.facialExpressionsEnabled;
			global::PerformanceManager.DynamicShadowsEnabled = (environmentInfo.shadowQuality == PerformanceInfo.eSHADOW_QUALITY.High);
			global::PerformanceManager.BlobShadowsEnabled = (environmentInfo.shadowQuality != PerformanceInfo.eSHADOW_QUALITY.Off);
			global::PerformanceManager.ObjectManagerPolicy = (ObjectManager.ePolicy)environmentInfo.objectManagerPolicy;
			global::PerformanceManager.DynamicPointLightsEnabled = (environmentInfo.lod >= 300);
			global::PerformanceManager.VertexColorEnabled = (environmentInfo.lod >= 300);
			global::PerformanceManager.TransitionQuality = environmentInfo.transitionQuality;
			global::PerformanceManager.EnemyFadeTime = environmentInfo.enemyFadeTime;
			global::PerformanceManager.ResolutionScale = (float)environmentInfo.resolutionScale / 100f;
			global::PerformanceManager.UseLightmaps = (environmentInfo.lod > 50);
			global::PerformanceManager.WipeTransitionEnabled = (environmentInfo.transitionQuality == PerformanceInfo.eTRANSITION_QUALITY.High);
			global::PerformanceManager.UseLowSetDressing = (environmentInfo.lod <= 300);
			if (SystemInfo.deviceModel.Contains("Nexus 6") && SystemInfo.operatingSystem.Contains("5.1"))
			{
				global::PerformanceManager.PostFXQuality = PerformanceInfo.ePOSTFX_QUALITY.Off;
			}
			global::PerformanceManager.BloomEnabled = false;
			global::PerformanceManager.LowResParticlesEnabled = false;
			global::PerformanceManager.VignetteEnabled = false;
			global::PerformanceManager.WarpEnabled = false;
			if (global::PerformanceManager.PostFXQuality != PerformanceInfo.ePOSTFX_QUALITY.Off)
			{
				for (int i = 0; i < environmentInfo.postFX.Length; i++)
				{
					PerformanceInfo.ePOSTFX ePOSTFX = environmentInfo.postFX[i];
					if (ePOSTFX == PerformanceInfo.ePOSTFX.Bloom)
					{
						global::PerformanceManager.BloomEnabled = true;
					}
					if (ePOSTFX == PerformanceInfo.ePOSTFX.LowResParticles)
					{
						global::PerformanceManager.LowResParticlesEnabled = true;
					}
					if (ePOSTFX == PerformanceInfo.ePOSTFX.Vignette)
					{
						global::PerformanceManager.VignetteEnabled = true;
					}
					if (ePOSTFX == PerformanceInfo.ePOSTFX.Warp)
					{
						global::PerformanceManager.WarpEnabled = true;
					}
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("\tPERFORMANCE PROFILE:");
			stringBuilder.AppendLine("\tMSAA: " + global::PerformanceManager.MSAA);
			stringBuilder.AppendLine("\tMSAAScale: " + global::PerformanceManager.MSAAScale);
			stringBuilder.AppendLine("\tReflectionQuality: " + global::PerformanceManager.ReflectionQuality);
			stringBuilder.AppendLine("\tPlanarReflectionsEnabled: " + global::PerformanceManager.PlanarReflectionsEnabled);
			stringBuilder.AppendLine("\tReflectionLayerMask: " + global::PerformanceManager.ReflectionLayerMask);
			stringBuilder.AppendLine("\tParticleQuality: " + global::PerformanceManager.ParticleQuality);
			stringBuilder.AppendLine("\tSocialSpaceQuality: " + global::PerformanceManager.SocialSpaceQuality);
			stringBuilder.AppendLine("\tPostFXQuality: " + global::PerformanceManager.PostFXQuality);
			stringBuilder.AppendLine("\tLowResParticlesEnabled: " + global::PerformanceManager.LowResParticlesEnabled);
			stringBuilder.AppendLine("\tVignetteEnabled: " + global::PerformanceManager.VignetteEnabled);
			stringBuilder.AppendLine("\tWarpEnabled: " + global::PerformanceManager.WarpEnabled);
			stringBuilder.AppendLine("\tUIResolution: " + global::PerformanceManager.UIResolution);
			stringBuilder.AppendLine("\tNormalMapsEnabled: " + global::PerformanceManager.NormalMapsEnabled);
			stringBuilder.AppendLine("\tSpecularReflectionsEnabled: " + global::PerformanceManager.SpecularReflectionsEnabled);
			stringBuilder.AppendLine("\tCubeMapReflectionsEnabled: " + global::PerformanceManager.CubeMapReflectionsEnabled);
			stringBuilder.AppendLine("\tFacialExpressionsEnabled: " + global::PerformanceManager.FacialExpressionsEnabled);
			stringBuilder.AppendLine("\tObjectManagerPolicy: " + environmentInfo.objectManagerPolicy);
			stringBuilder.AppendLine("\tTargetFrameRate: " + environmentInfo.targetFrameRate);
			stringBuilder.AppendLine("\tDynamicPointLightsEnabled: " + global::PerformanceManager.DynamicPointLightsEnabled);
			stringBuilder.AppendLine("\tShaderLOD: " + environmentInfo.lod);
			stringBuilder.AppendLine("\tResolutionScale: " + global::PerformanceManager.ResolutionScale);
			stringBuilder.AppendLine("\tEnemyFadeTime:: " + global::PerformanceManager.EnemyFadeTime);
			DebugSystem.Log(stringBuilder.ToString(), "PerformanceManager", LogType.Log);
			LightingUtils.RevertLighting(true);
		}
		else
		{
			DebugSystem.Log("No EnvironmentInfo for state " + newGameState, "PerformanceManager", LogType.Log);
		}
	}

	// Token: 0x060032DB RID: 13019 RVA: 0x00122388 File Offset: 0x00120588
	private string EnumArrayToString<T>(T[] array)
	{
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			text += array[i].ToString();
			if (i < array.Length - 1)
			{
				text += ", ";
			}
		}
		return text;
	}

	// Token: 0x04003ABB RID: 15035
	public const int NORMAL_MAP_LOD = 700;

	// Token: 0x04003ABC RID: 15036
	public const int SPECULAR_LOD = 400;

	// Token: 0x04003ABD RID: 15037
	public const int CUBEMAP_LOD = 500;

	// Token: 0x04003ABE RID: 15038
	public const int FOUR_LIGHT_LOD = 300;

	// Token: 0x04003ABF RID: 15039
	public const int EIGHT_LIGHT_LOD = 600;

	// Token: 0x04003AC0 RID: 15040
	public const int VERTEX_COLOR_LOD = 300;

	// Token: 0x04003AC1 RID: 15041
	public const int LIGHTMAP_LOD = 50;

	// Token: 0x04003AC2 RID: 15042
	public static bool FacialExpressionsEnabled;

	// Token: 0x04003AC3 RID: 15043
	public static bool VertexColorEnabled;

	// Token: 0x04003AC4 RID: 15044
	public static bool DynamicShadowsEnabled;

	// Token: 0x04003AC5 RID: 15045
	public static bool BlobShadowsEnabled;

	// Token: 0x04003AC6 RID: 15046
	public static bool WipeTransitionEnabled = true;

	// Token: 0x04003AC7 RID: 15047
	public static bool PlanarReflectionsEnabled;

	// Token: 0x04003AC8 RID: 15048
	public static bool BloomEnabled;

	// Token: 0x04003AC9 RID: 15049
	public static bool VignetteEnabled;

	// Token: 0x04003ACA RID: 15050
	public static bool WarpEnabled;

	// Token: 0x04003ACB RID: 15051
	public static bool LowResParticlesEnabled;

	// Token: 0x04003ACC RID: 15052
	public static int ParticleLOD = 300;

	// Token: 0x04003ACD RID: 15053
	public static EBPostFXManager.eMSAA MSAA = EBPostFXManager.eMSAA.x1;

	// Token: 0x04003ACE RID: 15054
	public static float MSAAScale = 1f;

	// Token: 0x04003ACF RID: 15055
	public static float ResolutionScale = 1f;

	// Token: 0x04003AD0 RID: 15056
	public static int ReflectionLayerMask = 1;

	// Token: 0x04003AD1 RID: 15057
	public static bool DynamicPointLightsEnabled;

	// Token: 0x04003AD2 RID: 15058
	public static bool UseLowSetDressing;

	// Token: 0x04003AD3 RID: 15059
	public static bool UseLightmaps;

	// Token: 0x04003AD4 RID: 15060
	public static int EnemyFadeTime = 5;

	// Token: 0x04003AD5 RID: 15061
	public static ObjectManager.ePolicy ObjectManagerPolicy = ObjectManager.ePolicy.ImprovePerformance;

	// Token: 0x04003AD6 RID: 15062
	public static PerformanceInfo.eREFLECTION_QUALITY ReflectionQuality = PerformanceInfo.eREFLECTION_QUALITY.Off;

	// Token: 0x04003AD7 RID: 15063
	public static PerformanceInfo.ePARTICLE_QUALITY ParticleQuality;

	// Token: 0x04003AD8 RID: 15064
	public static PerformanceInfo.eSOCIAL_SPACE_QUALITY SocialSpaceQuality;

	// Token: 0x04003AD9 RID: 15065
	public static PerformanceInfo.ePOSTFX_QUALITY PostFXQuality = PerformanceInfo.ePOSTFX_QUALITY.Off;

	// Token: 0x04003ADA RID: 15066
	public static PerformanceInfo.eTRANSITION_QUALITY TransitionQuality;

	// Token: 0x04003ADB RID: 15067
	public static PerformanceInfo.eUI_RESOLUTION UIResolution = PerformanceInfo.eUI_RESOLUTION.Default;

	// Token: 0x04003ADC RID: 15068
	public static bool NormalMapsEnabled;

	// Token: 0x04003ADD RID: 15069
	public static bool SpecularReflectionsEnabled;

	// Token: 0x04003ADE RID: 15070
	public static bool CubeMapReflectionsEnabled;

	// Token: 0x04003ADF RID: 15071
	private bool _collectingFPS;

	// Token: 0x04003AE0 RID: 15072
	private static global::PerformanceManager _Instance;

	// Token: 0x04003AE1 RID: 15073
	private PerformanceInfo PerformanceInfo;
}
