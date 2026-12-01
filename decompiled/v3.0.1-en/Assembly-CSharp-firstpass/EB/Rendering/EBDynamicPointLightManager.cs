using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000629 RID: 1577
	public class EBDynamicPointLightManager : MonoBehaviour
	{
		// Token: 0x06002C84 RID: 11396 RVA: 0x000B5A8C File Offset: 0x000B3C8C
		public static void SetConfig(EBDynamicPointLightManager.Config config)
		{
			EBDynamicPointLightManager._config = config;
		}

		// Token: 0x06002C85 RID: 11397 RVA: 0x000B5A94 File Offset: 0x000B3C94
		public bool IsEnabled()
		{
			return EBDynamicPointLightManager._config == null || EBDynamicPointLightManager._config.GetEnableHandler();
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06002C86 RID: 11398 RVA: 0x000B5AB4 File Offset: 0x000B3CB4
		public static EBDynamicPointLightManager Instance
		{
			get
			{
				if (!EBDynamicPointLightManager.markDontReMake && EBDynamicPointLightManager._this == null)
				{
					EBDynamicPointLightManager.InitializeInstance();
				}
				return EBDynamicPointLightManager._this;
			}
		}

		// Token: 0x06002C87 RID: 11399 RVA: 0x000B5AE8 File Offset: 0x000B3CE8
		public static void InitializeInstance()
		{
			EBDynamicPointLightManager._this = UnityEngine.Object.FindObjectOfType<EBDynamicPointLightManager>();
			if (EBDynamicPointLightManager._this == null)
			{
				GameObject gameObject = new GameObject("DynamicPointLightManager");
				EBDynamicPointLightManager._this = gameObject.AddComponent<EBDynamicPointLightManager>();
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
			EBDynamicPointLightManager._this.Init();
		}

		// Token: 0x06002C88 RID: 11400 RVA: 0x000B5B38 File Offset: 0x000B3D38
		public static bool IsInitialized()
		{
			return EBDynamicPointLightManager._this != null;
		}

		// Token: 0x06002C89 RID: 11401 RVA: 0x000B5B48 File Offset: 0x000B3D48
		public void Init()
		{
			this.lights = new List<EBDynamicPointLightInstance>(4);
		}

		// Token: 0x06002C8A RID: 11402 RVA: 0x000B5B58 File Offset: 0x000B3D58
		public void Sim()
		{
			if (!this.IsEnabled())
			{
				return;
			}
			Matrix4x4 mat = default(Matrix4x4);
			Matrix4x4 mat2 = default(Matrix4x4);
			Vector4 vec = default(Vector4);
			Vector4 vec2 = default(Vector4);
			for (int i = 0; i < this.lights.Count; i++)
			{
				EBDynamicPointLightInstance ebdynamicPointLightInstance = this.lights[i];
				float time = ebdynamicPointLightInstance.Lifetime % ebdynamicPointLightInstance.CycleTime / ebdynamicPointLightInstance.CycleTime;
				Color c = ebdynamicPointLightInstance.Gradient.Evaluate(time);
				mat.SetColumn(i, c);
				Vector3 position = ebdynamicPointLightInstance.gameObject.transform.position;
				mat2.SetRow(i, new Vector4(position.x, position.y, position.z, 0f));
				vec2[i] = ebdynamicPointLightInstance.Intensity.Evaluate(time) * ebdynamicPointLightInstance.IntensityMultiplier;
				float num = Mathf.Max(0.01f, ebdynamicPointLightInstance.IntensityFallOffDistance);
				vec[i] = 25f / (num * num);
			}
			for (int j = this.lights.Count; j < 4; j++)
			{
				mat2.SetRow(j, Vector4.zero);
				mat.SetColumn(j, Vector4.zero);
				vec[j] = 0f;
				vec2[j] = 1f;
			}
			Shader.SetGlobalMatrix("_EBPointLightColor", mat);
			Shader.SetGlobalMatrix("_EBPointLightPosition", mat2);
			Shader.SetGlobalVector("_EBPointLightMultiplier", vec);
			Shader.SetGlobalVector("_EBPointLightIntensity", vec2);
		}

		// Token: 0x06002C8B RID: 11403 RVA: 0x000B5D00 File Offset: 0x000B3F00
		private void Update()
		{
			this.Sim();
		}

		// Token: 0x06002C8C RID: 11404 RVA: 0x000B5D08 File Offset: 0x000B3F08
		public void Register(EBDynamicPointLightInstance light)
		{
			if (this.lights.Contains(light))
			{
				Debug.LogWarning("DynamicPointLight trying to register the same light!", new object[0]);
				return;
			}
			if (this.lights.Count < this.lights.Capacity)
			{
				this.lights.Add(light);
			}
			else
			{
				Debug.LogWarning("Too many DynamicPointLights!", new object[0]);
			}
		}

		// Token: 0x06002C8D RID: 11405 RVA: 0x000B5D74 File Offset: 0x000B3F74
		public void DeRegister(EBDynamicPointLightInstance light)
		{
			if (this.lights.Contains(light))
			{
			}
			this.lights.Remove(light);
		}

		// Token: 0x06002C8E RID: 11406 RVA: 0x000B5D94 File Offset: 0x000B3F94
		public void DeRegisterAll()
		{
			this.lights.Clear();
		}

		// Token: 0x06002C8F RID: 11407 RVA: 0x000B5DA4 File Offset: 0x000B3FA4
		private void OnApplicationQuit()
		{
			UnityEngine.Object.Destroy(base.gameObject);
			EBDynamicPointLightManager.markDontReMake = true;
		}

		// Token: 0x04001B27 RID: 6951
		private static EBDynamicPointLightManager _this;

		// Token: 0x04001B28 RID: 6952
		private static bool markDontReMake;

		// Token: 0x04001B29 RID: 6953
		private static EBDynamicPointLightManager.Config _config;

		// Token: 0x04001B2A RID: 6954
		private List<EBDynamicPointLightInstance> lights = new List<EBDynamicPointLightInstance>(4);

		// Token: 0x0200062A RID: 1578
		public class Config
		{
			// Token: 0x04001B2B RID: 6955
			public EBDynamicPointLightManager.Config.IsEnabled GetEnableHandler;

			// Token: 0x02000938 RID: 2360
			// (Invoke) Token: 0x06003CB1 RID: 15537
			public delegate bool IsEnabled();
		}
	}
}
