using System;
using UnityEngine;

// Token: 0x020005C4 RID: 1476
[Serializable]
public class LightingProfileModel
{
	// Token: 0x06002F0F RID: 12047 RVA: 0x0010FF88 File Offset: 0x0010E188
	public LightingProfileModel()
	{
	}

	// Token: 0x06002F10 RID: 12048 RVA: 0x001101F8 File Offset: 0x0010E3F8
	public LightingProfileModel(LightingProfileModel clone)
	{
		if (clone != null)
		{
			this.prettyName = clone.prettyName;
			this.description = clone.description;
			this.bakeLightmaps = clone.bakeLightmaps;
			this.skylightColor = clone.skylightColor;
			this.skylightIntensity = clone.skylightIntensity;
			this.ambientOcclusion = clone.ambientOcclusion;
			this.aoMaxDistance = clone.aoMaxDistance;
			this.indirectIntensity = clone.indirectIntensity;
			this.bounceBoost = clone.bounceBoost;
			this.blurAmount = clone.blurAmount;
			this.directionalLightColor = clone.directionalLightColor;
			this.directionalLightIntensity = clone.directionalLightIntensity;
			this.runtimeSceneAmbientColor = clone.runtimeSceneAmbientColor;
			this.shadowStrength = clone.shadowStrength;
			this.fogColor = clone.fogColor;
			this.fogDistStart = clone.fogDistStart;
			this.fogDistEnd = clone.fogDistEnd;
			this.fogHeightStart = clone.fogHeightStart;
			this.fogHeightEnd = clone.fogHeightEnd;
			this.groundHeight = clone.groundHeight;
			this.useCustomCameraClearColor = clone.useCustomCameraClearColor;
			this.customCameraClearColor = clone.customCameraClearColor;
			this.useAtlasOverride = clone.useAtlasOverride;
			this.AtlasOverrideID = clone.AtlasOverrideID;
			this.isExpanded = clone.isExpanded;
			this.LightingProfileType = clone.LightingProfileType;
		}
	}

	// Token: 0x170006C3 RID: 1731
	// (get) Token: 0x06002F11 RID: 12049 RVA: 0x001105A8 File Offset: 0x0010E7A8
	// (set) Token: 0x06002F12 RID: 12050 RVA: 0x001105B0 File Offset: 0x0010E7B0
	public Color LightmapTint
	{
		get
		{
			return this._lightmapTint;
		}
		set
		{
			this._lightmapTint = value;
			if (EnvironmentHelper.ActiveLightingProfile == this)
			{
				Shader.SetGlobalColor("_TintColor", this._lightmapTint);
			}
		}
	}

	// Token: 0x170006C4 RID: 1732
	// (get) Token: 0x06002F13 RID: 12051 RVA: 0x001105E0 File Offset: 0x0010E7E0
	// (set) Token: 0x06002F14 RID: 12052 RVA: 0x001105E8 File Offset: 0x0010E7E8
	public float LuminosityBoost
	{
		get
		{
			return this._luminosityBoost;
		}
		set
		{
			this._luminosityBoost = value;
			if (EnvironmentHelper.ActiveLightingProfile == this)
			{
				Shader.SetGlobalFloat("_LuminosityBoost", this._luminosityBoost);
			}
		}
	}

	// Token: 0x170006C5 RID: 1733
	// (get) Token: 0x06002F15 RID: 12053 RVA: 0x00110618 File Offset: 0x0010E818
	// (set) Token: 0x06002F16 RID: 12054 RVA: 0x00110620 File Offset: 0x0010E820
	public string SkyboxObjectName
	{
		get
		{
			return this.skyboxObjectName;
		}
		set
		{
		}
	}

	// Token: 0x170006C6 RID: 1734
	// (get) Token: 0x06002F17 RID: 12055 RVA: 0x00110624 File Offset: 0x0010E824
	// (set) Token: 0x06002F18 RID: 12056 RVA: 0x00110650 File Offset: 0x0010E850
	public string AtlasOverrideID
	{
		get
		{
			if (this.useAtlasOverride && !string.IsNullOrEmpty(this.atlasOverrideID))
			{
				return this.atlasOverrideID;
			}
			return string.Empty;
		}
		set
		{
			if (value == "Unset")
			{
				this.atlasOverrideID = string.Empty;
			}
			else
			{
				this.atlasOverrideID = value;
			}
		}
	}

	// Token: 0x040037D0 RID: 14288
	public bool bakeLightmaps = true;

	// Token: 0x040037D1 RID: 14289
	[Tooltip("The internal name used by the art team to identify this lighting profile; eg: 'NarHypa-Dusk'")]
	public string prettyName;

	// Token: 0x040037D2 RID: 14290
	[Tooltip("Notes about this lighting profile.")]
	public string description;

	// Token: 0x040037D3 RID: 14291
	public Color skylightColor = new Color(1f, 1f, 1f);

	// Token: 0x040037D4 RID: 14292
	public float skylightIntensity = 1f;

	// Token: 0x040037D5 RID: 14293
	public float ambientOcclusion = 0.5f;

	// Token: 0x040037D6 RID: 14294
	public float aoMaxDistance = 0.5f;

	// Token: 0x040037D7 RID: 14295
	public float indirectIntensity = 1f;

	// Token: 0x040037D8 RID: 14296
	public float bounceBoost = 1f;

	// Token: 0x040037D9 RID: 14297
	public int blurAmount = 2;

	// Token: 0x040037DA RID: 14298
	public LightingProfileModel.eShaderGlowType shaderGlowType = LightingProfileModel.eShaderGlowType.SineGlow;

	// Token: 0x040037DB RID: 14299
	public Color spiritGlowColorA = new Color(0f, 0f, 0f, 0f);

	// Token: 0x040037DC RID: 14300
	public Color spiritGlowColorB = new Color(0f, 0f, 0f, 0f);

	// Token: 0x040037DD RID: 14301
	public float cubemapReflectionIntensity = 1f;

	// Token: 0x040037DE RID: 14302
	public ResourcesReference cubemap = new ResourcesReference();

	// Token: 0x040037DF RID: 14303
	public Vector3 wiggleDirection = Vector3.zero;

	// Token: 0x040037E0 RID: 14304
	public Vector3 wiggleIntensity = Vector3.zero;

	// Token: 0x040037E1 RID: 14305
	public float wiggleSpeed;

	// Token: 0x040037E2 RID: 14306
	public bool usePlanarReflections;

	// Token: 0x040037E3 RID: 14307
	public Color planarReflectionClearColor = Color.black;

	// Token: 0x040037E4 RID: 14308
	public float planarReflectionRamp = 1f;

	// Token: 0x040037E5 RID: 14309
	public Color planarReflectionColor = Color.gray;

	// Token: 0x040037E6 RID: 14310
	public float planarReflectionIntensity = 1f;

	// Token: 0x040037E7 RID: 14311
	public bool useBloom;

	// Token: 0x040037E8 RID: 14312
	public Color bloomColor = Color.black;

	// Token: 0x040037E9 RID: 14313
	public float bloomIntensity;

	// Token: 0x040037EA RID: 14314
	public float bloomRamp = 1f;

	// Token: 0x040037EB RID: 14315
	public float characterBloom;

	// Token: 0x040037EC RID: 14316
	public bool useWarp;

	// Token: 0x040037ED RID: 14317
	public Vector2 warpIntensity = new Vector2(0.07f, 0.07f);

	// Token: 0x040037EE RID: 14318
	public bool useVignette;

	// Token: 0x040037EF RID: 14319
	public float vignetteIntensity = 0.15f;

	// Token: 0x040037F0 RID: 14320
	public bool useLowResParticles;

	// Token: 0x040037F1 RID: 14321
	[SerializeField]
	private Color _lightmapTint = new Color(1f, 1f, 1f, 1f);

	// Token: 0x040037F2 RID: 14322
	[SerializeField]
	private float _luminosityBoost;

	// Token: 0x040037F3 RID: 14323
	public Color directionalLightColor = new Color(1f, 1f, 1f);

	// Token: 0x040037F4 RID: 14324
	public float directionalLightIntensity = 1f;

	// Token: 0x040037F5 RID: 14325
	public Vector3 directionalLightAngle = Vector3.zero;

	// Token: 0x040037F6 RID: 14326
	public Color runtimeSceneAmbientColor = RenderSettings.ambientLight;

	// Token: 0x040037F7 RID: 14327
	public float ambientIntensity = 1f;

	// Token: 0x040037F8 RID: 14328
	public Vector3 specularLightAngle = Vector3.zero;

	// Token: 0x040037F9 RID: 14329
	public Vector3 specularLightDir = Vector3.zero;

	// Token: 0x040037FA RID: 14330
	public Color specularLightColor = new Color(1f, 1f, 1f);

	// Token: 0x040037FB RID: 14331
	public float specularLightIntensity = 1f;

	// Token: 0x040037FC RID: 14332
	public float minimumDiffuseValue = 0.55f;

	// Token: 0x040037FD RID: 14333
	public float shadowStrength = 0.215f;

	// Token: 0x040037FE RID: 14334
	public float dynamicLightIntensityMultiplier = 1f;

	// Token: 0x040037FF RID: 14335
	public Color fogColor = new Color(1f, 1f, 1f, 1f);

	// Token: 0x04003800 RID: 14336
	public float fogDistStart = 35f;

	// Token: 0x04003801 RID: 14337
	public float fogDistEnd = 50f;

	// Token: 0x04003802 RID: 14338
	public float fogHeightStart;

	// Token: 0x04003803 RID: 14339
	public float fogHeightEnd;

	// Token: 0x04003804 RID: 14340
	public float groundHeight;

	// Token: 0x04003805 RID: 14341
	public bool useCustomCameraClearColor;

	// Token: 0x04003806 RID: 14342
	public Color customCameraClearColor = new Color(0.5f, 0.5f, 0.5f, 1f);

	// Token: 0x04003807 RID: 14343
	[HideInInspector]
	public string skyboxObjectName = string.Empty;

	// Token: 0x04003808 RID: 14344
	public bool useSkybox;

	// Token: 0x04003809 RID: 14345
	public bool useAtlasOverride;

	// Token: 0x0400380A RID: 14346
	[HideInInspector]
	public string atlasOverrideID = string.Empty;

	// Token: 0x0400380B RID: 14347
	[HideInInspector]
	public bool isExpanded;

	// Token: 0x0400380C RID: 14348
	[SerializeField]
	public eLightingProfileType LightingProfileType;

	// Token: 0x020005C5 RID: 1477
	[HideInInspector]
	public enum eShaderGlowType
	{
		// Token: 0x0400380E RID: 14350
		TextureBoost,
		// Token: 0x0400380F RID: 14351
		SineGlow
	}
}
