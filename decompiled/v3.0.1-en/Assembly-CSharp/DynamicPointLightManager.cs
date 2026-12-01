using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000709 RID: 1801
[ExecuteInEditMode]
public class DynamicPointLightManager : MonoBehaviour
{
	// Token: 0x1700073F RID: 1855
	// (get) Token: 0x0600354B RID: 13643 RVA: 0x0012B0FC File Offset: 0x001292FC
	public static DynamicPointLightManager Instance
	{
		get
		{
			if (DynamicPointLightManager._this == null)
			{
				DynamicPointLightManager.InitializeInstance();
			}
			return DynamicPointLightManager._this;
		}
	}

	// Token: 0x0600354C RID: 13644 RVA: 0x0012B118 File Offset: 0x00129318
	public static void InitializeInstance()
	{
		DynamicPointLightManager._this = UnityEngine.Object.FindObjectOfType<DynamicPointLightManager>();
		if (DynamicPointLightManager._this == null)
		{
			GameObject gameObject = new GameObject("DynamicPointLightManager");
			DynamicPointLightManager._this = gameObject.AddComponent<DynamicPointLightManager>();
			if (Application.isPlaying)
			{
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
		}
		DynamicPointLightManager._this.InitializeBuckets();
		EventManager.instance.AddListener<GameStateChangedEvent>(new EventManager.EventDelegate<GameStateChangedEvent>(DynamicPointLightManager._this.OnGameStateChanged), 0);
		DynamicPointLightManager._this.Init();
	}

	// Token: 0x0600354D RID: 13645 RVA: 0x0012B194 File Offset: 0x00129394
	public void OnGameStateChanged(GameStateChangedEvent evt)
	{
		this.InitializeBuckets();
	}

	// Token: 0x0600354E RID: 13646 RVA: 0x0012B19C File Offset: 0x0012939C
	private void InitializeBuckets()
	{
		if (Application.isPlaying)
		{
			if (GameStateManager.Instance.State == eGameState.Dungeon || GameStateManager.Instance.State == eGameState.SpiritRealm)
			{
				this.bucketSizes = new Dictionary<DynamicPointLightInstance.LightPool, int>
				{
					{
						DynamicPointLightInstance.LightPool.VFX,
						6
					},
					{
						DynamicPointLightInstance.LightPool.Environment,
						2
					}
				};
			}
			else
			{
				this.bucketSizes = new Dictionary<DynamicPointLightInstance.LightPool, int>
				{
					{
						DynamicPointLightInstance.LightPool.VFX,
						2
					},
					{
						DynamicPointLightInstance.LightPool.Environment,
						6
					}
				};
			}
		}
		else
		{
			this.bucketSizes = new Dictionary<DynamicPointLightInstance.LightPool, int>
			{
				{
					DynamicPointLightInstance.LightPool.VFX,
					2
				},
				{
					DynamicPointLightInstance.LightPool.Environment,
					6
				}
			};
		}
	}

	// Token: 0x0600354F RID: 13647 RVA: 0x0012B238 File Offset: 0x00129438
	public static bool IsInitialized()
	{
		return DynamicPointLightManager._this != null;
	}

	// Token: 0x06003550 RID: 13648 RVA: 0x0012B248 File Offset: 0x00129448
	public void Init()
	{
		this.shaderLights = new DynamicPointLightInstance[8];
		this.lightBuckets = (Enum.GetValues(typeof(DynamicPointLightInstance.LightPool)) as DynamicPointLightInstance.LightPool[]);
		foreach (DynamicPointLightInstance.LightPool key in this.lightBuckets)
		{
			int capacity = 0;
			if (this.bucketSizes.ContainsKey(key))
			{
				capacity = this.bucketSizes[key];
			}
			this.renderedLights[key] = new List<DynamicPointLightInstance>(capacity);
		}
	}

	// Token: 0x06003551 RID: 13649 RVA: 0x0012B2CC File Offset: 0x001294CC
	public void Log()
	{
		this.logNext = true;
	}

	// Token: 0x06003552 RID: 13650 RVA: 0x0012B2D8 File Offset: 0x001294D8
	public void Sim()
	{
		if (Application.isPlaying)
		{
			if (!PerformanceManager.DynamicPointLightsEnabled)
			{
				return;
			}
		}
		else if (this.renderedLights == null)
		{
			UnityEngine.Object.DestroyImmediate(base.gameObject);
			return;
		}
		if (this.shaderLights == null || this.lightBuckets == null)
		{
			UnityEngine.Object.DestroyImmediate(base.gameObject);
			return;
		}
		if (!DynamicPointLightManager.IsInitialized())
		{
			this.Init();
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < this.shaderLights.Length; i++)
		{
			this.shaderLights[i] = null;
		}
		for (int j = 0; j < this.lightBuckets.Length; j++)
		{
			List<DynamicPointLightInstance> list;
			if (!this.renderedLights.TryGetValue(this.lightBuckets[j], out list))
			{
				this.Init();
				return;
			}
			for (int k = 0; k < list.Count; k++)
			{
				if (k < this.bucketSizes[this.lightBuckets[j]])
				{
					this.shaderLights[num2++] = list[k];
				}
			}
		}
		Vector4 zero = Vector4.zero;
		if (Camera.main != null)
		{
			zero.x = Camera.main.transform.position.x;
			zero.y = Camera.main.transform.position.y;
			zero.z = Camera.main.transform.position.z;
		}
		zero.w = 1f;
		for (int l = 0; l < 2; l++)
		{
			for (int m = 0; m < 4; m++)
			{
				this.position.SetRow(m, zero);
				this.lighting.SetColumn(m, Vector4.zero);
				this.multiplier[m] = 0f;
				this.intensity[m] = 0f;
				DynamicPointLightInstance dynamicPointLightInstance = this.shaderLights[num++];
				if (!(dynamicPointLightInstance == null))
				{
					float time = dynamicPointLightInstance.Lifetime % dynamicPointLightInstance.CycleTime / dynamicPointLightInstance.CycleTime;
					Color c = dynamicPointLightInstance.Gradient.Evaluate(time);
					this.lighting.SetColumn(m, c);
					Vector3 vector = dynamicPointLightInstance.gameObject.transform.position;
					this.row.x = vector.x;
					this.row.y = vector.y;
					this.row.z = vector.z;
					this.row.w = 1f;
					this.position.SetRow(m, this.row);
					this.intensity[m] = dynamicPointLightInstance.Intensity.Evaluate(time) * dynamicPointLightInstance.IntensityMultiplier;
					float num3 = Mathf.Max(0.01f, dynamicPointLightInstance.IntensityFallOffDistance);
					this.multiplier[m] = 25f / (num3 * num3);
				}
			}
			Shader.SetGlobalMatrix(this.lightColorUniforms[l], this.lighting);
			Shader.SetGlobalMatrix(this.positionUniforms[l], this.position);
			Shader.SetGlobalVector(this.multiplierUniforms[l], this.multiplier);
			Shader.SetGlobalVector(this.intensityUniforms[l], this.intensity);
			if (this.logNext)
			{
				DebugSystem.Log(string.Concat(new object[]
				{
					"Light Position Matrix ",
					l,
					": ",
					this.position.ToString()
				}), "DynamicPointLightManager", LogType.Log);
				DebugSystem.Log(string.Concat(new object[]
				{
					"Light Color Matrix",
					l,
					": ",
					this.lighting.ToString()
				}), "DynamicPointLightManager", LogType.Log);
				DebugSystem.Log(string.Concat(new object[]
				{
					"Intensities",
					l,
					": ",
					this.intensity.ToString()
				}), "DynamicPointLightManager", LogType.Log);
				DebugSystem.Log(string.Concat(new object[]
				{
					"Multiplier",
					l,
					": ",
					this.multiplier.ToString()
				}), "DynamicPointLightManager", LogType.Log);
			}
		}
		this.logNext = false;
	}

	// Token: 0x06003553 RID: 13651 RVA: 0x0012B758 File Offset: 0x00129958
	private void Update()
	{
		this.Sim();
	}

	// Token: 0x06003554 RID: 13652 RVA: 0x0012B760 File Offset: 0x00129960
	public void Register(DynamicPointLightInstance light)
	{
		if (this.allLights.Contains(light))
		{
			return;
		}
		this.allLights.Add(light);
		this.AddLightToList(light.lightPool, light);
	}

	// Token: 0x06003555 RID: 13653 RVA: 0x0012B790 File Offset: 0x00129990
	private void AddLightToList(DynamicPointLightInstance.LightPool pool, DynamicPointLightInstance light)
	{
		bool isLowPriority = light.isLowPriority;
		List<DynamicPointLightInstance> list;
		if (!this.renderedLights.TryGetValue(pool, out list))
		{
			this.Init();
			this.AddLightToList(pool, light);
			return;
		}
		if (this.renderedLights[pool].Count >= this.bucketSizes[pool])
		{
			int i = 0;
			int num = this.bucketSizes[pool];
			while (i < num)
			{
				if (list[i].isLowPriority)
				{
					DynamicPointLightInstance item = list[i];
					list.RemoveAt(i);
					list.Insert(num - 1, light);
					list.Add(item);
					return;
				}
				i++;
			}
			if (!isLowPriority)
			{
				DynamicPointLightInstance item2 = list[0];
				list.RemoveAt(0);
				list.Insert(num - 1, light);
				list.Add(item2);
			}
			else
			{
				list.Add(light);
			}
		}
		else
		{
			list.Add(light);
		}
	}

	// Token: 0x06003556 RID: 13654 RVA: 0x0012B87C File Offset: 0x00129A7C
	public void DeRegister(DynamicPointLightInstance light)
	{
		if (!this.allLights.Contains(light))
		{
			return;
		}
		this.allLights.Remove(light);
		if (this.renderedLights.ContainsKey(light.lightPool))
		{
			this.renderedLights[light.lightPool].Remove(light);
		}
	}

	// Token: 0x06003557 RID: 13655 RVA: 0x0012B8D8 File Offset: 0x00129AD8
	private void OnDestroy()
	{
		EventManager.instance.RemoveListener<GameStateChangedEvent>(new EventManager.EventDelegate<GameStateChangedEvent>(this.OnGameStateChanged));
	}

	// Token: 0x06003558 RID: 13656 RVA: 0x0012B8F0 File Offset: 0x00129AF0
	public void DeRegisterAll()
	{
		this.renderedLights.Clear();
	}

	// Token: 0x06003559 RID: 13657 RVA: 0x0012B900 File Offset: 0x00129B00
	private void OnApplicationQuit()
	{
		this.DeRegisterAll();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x04003D59 RID: 15705
	private const int MAX_RENDERED_LIGHTS = 8;

	// Token: 0x04003D5A RID: 15706
	private bool logNext;

	// Token: 0x04003D5B RID: 15707
	private Matrix4x4 lighting = default(Matrix4x4);

	// Token: 0x04003D5C RID: 15708
	private Matrix4x4 position = default(Matrix4x4);

	// Token: 0x04003D5D RID: 15709
	private Vector4 multiplier = default(Vector4);

	// Token: 0x04003D5E RID: 15710
	private Vector4 intensity = default(Vector4);

	// Token: 0x04003D5F RID: 15711
	private Dictionary<DynamicPointLightInstance.LightPool, int> bucketSizes = new Dictionary<DynamicPointLightInstance.LightPool, int>
	{
		{
			DynamicPointLightInstance.LightPool.VFX,
			6
		},
		{
			DynamicPointLightInstance.LightPool.Environment,
			2
		}
	};

	// Token: 0x04003D60 RID: 15712
	private string[] lightColorUniforms = new string[]
	{
		"_EBGPointLightColor0",
		"_EBGPointLightColor1",
		"_EBGPointLightColor2",
		"_EBGPointLightColor3"
	};

	// Token: 0x04003D61 RID: 15713
	private string[] positionUniforms = new string[]
	{
		"_EBGPointLightPosition0",
		"_EBGPointLightPosition1",
		"_EBGPointLightPosition2",
		"_EBGPointLightPosition3"
	};

	// Token: 0x04003D62 RID: 15714
	private string[] multiplierUniforms = new string[]
	{
		"_EBGPointLightMultiplier0",
		"_EBGPointLightMultiplier1",
		"_EBGPointLightMultiplier2",
		"_EBGPointLightMultiplier3"
	};

	// Token: 0x04003D63 RID: 15715
	private string[] intensityUniforms = new string[]
	{
		"_EBGPointLightIntensity0",
		"_EBGPointLightIntensity1",
		"_EBGPointLightIntensity2",
		"_EBGPointLightIntensity3"
	};

	// Token: 0x04003D64 RID: 15716
	private Vector4 row = Vector4.zero;

	// Token: 0x04003D65 RID: 15717
	public DynamicPointLightInstance[] shaderLights;

	// Token: 0x04003D66 RID: 15718
	public Dictionary<DynamicPointLightInstance.LightPool, List<DynamicPointLightInstance>> renderedLights = new Dictionary<DynamicPointLightInstance.LightPool, List<DynamicPointLightInstance>>();

	// Token: 0x04003D67 RID: 15719
	private DynamicPointLightInstance.LightPool[] lightBuckets;

	// Token: 0x04003D68 RID: 15720
	private List<DynamicPointLightInstance> allLights = new List<DynamicPointLightInstance>();

	// Token: 0x04003D69 RID: 15721
	private static DynamicPointLightManager _this;
}
