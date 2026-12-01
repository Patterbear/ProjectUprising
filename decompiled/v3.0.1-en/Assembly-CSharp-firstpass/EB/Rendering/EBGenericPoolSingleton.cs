using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x0200062E RID: 1582
	public class EBGenericPoolSingleton : MonoBehaviour
	{
		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06002CA8 RID: 11432 RVA: 0x000B63FC File Offset: 0x000B45FC
		public static EBGenericPoolSingleton Instance
		{
			get
			{
				if (EBGenericPoolSingleton._instance == null)
				{
					GameObject gameObject = new GameObject("GenericPoolSingleton");
					EBGenericPoolSingleton._instance = gameObject.AddComponent<EBGenericPoolSingleton>();
					EBGenericPoolSingleton._instance.Init();
					UnityEngine.Object.DontDestroyOnLoad(gameObject.gameObject);
				}
				return EBGenericPoolSingleton._instance;
			}
		}

		// Token: 0x06002CA9 RID: 11433 RVA: 0x000B644C File Offset: 0x000B464C
		public static bool IsInitialized()
		{
			return EBGenericPoolSingleton._instance != null;
		}

		// Token: 0x06002CAA RID: 11434 RVA: 0x000B645C File Offset: 0x000B465C
		public void Init()
		{
			this.trailPool = new EBGenericPoolManager<EBGenericPool<EBGenericTrailRendererInstance>, EBGenericTrailRendererInstance>();
			this.lightPool = new EBGenericPoolManager<EBGenericPool<EBDynamicPointLightInstance>, EBDynamicPointLightInstance>();
			this.trailPool.Start();
			this.lightPool.Start();
		}

		// Token: 0x06002CAB RID: 11435 RVA: 0x000B6498 File Offset: 0x000B4698
		public void Update()
		{
			if (EBGenericPoolSingleton._instance != null)
			{
				this.trailPool.Update();
				this.lightPool.Update();
			}
		}

		// Token: 0x04001B33 RID: 6963
		private static EBGenericPoolSingleton _instance;

		// Token: 0x04001B34 RID: 6964
		public EBGenericPoolManager<EBGenericPool<EBGenericTrailRendererInstance>, EBGenericTrailRendererInstance> trailPool;

		// Token: 0x04001B35 RID: 6965
		public EBGenericPoolManager<EBGenericPool<EBDynamicPointLightInstance>, EBDynamicPointLightInstance> lightPool;
	}
}
