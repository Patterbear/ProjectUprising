using System;
using EB.Rendering;
using UnityEngine;

// Token: 0x020002D9 RID: 729
public class GenericPoolSingleton : MonoBehaviour
{
	// Token: 0x170001D4 RID: 468
	// (get) Token: 0x06001119 RID: 4377 RVA: 0x00047E98 File Offset: 0x00046098
	public static GenericPoolSingleton Instance
	{
		get
		{
			if (GenericPoolSingleton._instance == null)
			{
				GameObject gameObject = new GameObject("GenericPoolSingleton");
				GenericPoolSingleton._instance = gameObject.AddComponent<GenericPoolSingleton>();
				GenericPoolSingleton._instance.Init();
				UnityEngine.Object.DontDestroyOnLoad(gameObject.gameObject);
			}
			return GenericPoolSingleton._instance;
		}
	}

	// Token: 0x0600111A RID: 4378 RVA: 0x00047EE8 File Offset: 0x000460E8
	public static bool IsInitialized()
	{
		return GenericPoolSingleton._instance != null;
	}

	// Token: 0x0600111B RID: 4379 RVA: 0x00047EF8 File Offset: 0x000460F8
	public void Init()
	{
		this.trailPool = new GenericPoolManager<GenericPool<GenericTrailRendererInstance>, GenericTrailRendererInstance>();
		this.trailPool.Start();
	}

	// Token: 0x0600111C RID: 4380 RVA: 0x00047F10 File Offset: 0x00046110
	public void Update()
	{
		if (GenericPoolSingleton._instance != null)
		{
			this.trailPool.Update();
		}
	}

	// Token: 0x04000C14 RID: 3092
	private static GenericPoolSingleton _instance;

	// Token: 0x04000C15 RID: 3093
	public GenericPoolManager<GenericPool<GenericTrailRendererInstance>, GenericTrailRendererInstance> trailPool;
}
