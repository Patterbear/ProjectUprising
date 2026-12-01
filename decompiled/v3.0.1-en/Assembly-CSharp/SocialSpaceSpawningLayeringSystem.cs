using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000353 RID: 851
public class SocialSpaceSpawningLayeringSystem : MonoBehaviour
{
	// Token: 0x170003F4 RID: 1012
	// (get) Token: 0x06001D1E RID: 7454 RVA: 0x000C28A8 File Offset: 0x000C0AA8
	public static SocialSpaceSpawningLayeringSystem Instance
	{
		get
		{
			return SocialSpaceSpawningLayeringSystem._instance;
		}
	}

	// Token: 0x06001D1F RID: 7455 RVA: 0x000C28B0 File Offset: 0x000C0AB0
	public GameObject GetGameObjectForLayer(PerformanceInfo.eSOCIAL_SPACE_QUALITY qualitySetting)
	{
		return this.layers[(int)qualitySetting];
	}

	// Token: 0x06001D20 RID: 7456 RVA: 0x000C28BC File Offset: 0x000C0ABC
	public static void SetStatusToOnlineAndWaitForProxyPlayers(int numProxyPlayersRequired)
	{
		HashSet<long> recentGlobalMessageSenders = Hub.Instance.GetManager<FusionChatManager>().GetRecentGlobalMessageSenders(numProxyPlayersRequired);
		long[] array = null;
		if (recentGlobalMessageSenders != null)
		{
			array = new long[recentGlobalMessageSenders.Count];
			recentGlobalMessageSenders.CopyTo(array);
		}
		OverworldInfoHandler.Instance.SetStatusToOnlineAndLoadProxyPlayers(numProxyPlayersRequired, array);
	}

	// Token: 0x06001D21 RID: 7457 RVA: 0x000C2904 File Offset: 0x000C0B04
	public int CalculateNumProxyPlayersRequired()
	{
		int num = 0;
		int socialSpaceQuality = (int)this.GetSocialSpaceQuality();
		for (int i = 0; i < this.layers.Length; i++)
		{
			if (socialSpaceQuality >= i)
			{
				num += this.CalculateNumProxyPlayersInLayer(this.layers[i]);
			}
		}
		return num;
	}

	// Token: 0x06001D22 RID: 7458 RVA: 0x000C294C File Offset: 0x000C0B4C
	public IEnumerator Spawn<T>() where T : SocialSpaceLayeringSpawner
	{
		int socialSpaceQuality = (int)this.GetSocialSpaceQuality();
		T[][] theSpawners = new T[this.layers.Length][];
		for (int individualLayer = 0; individualLayer < this.layers.Length; individualLayer++)
		{
			if (socialSpaceQuality >= individualLayer && null != this.layers[individualLayer])
			{
				theSpawners[individualLayer] = this.layers[individualLayer].GetComponentsInChildren<T>();
				for (int spawner = 0; spawner < theSpawners[individualLayer].Length; spawner++)
				{
					theSpawners[individualLayer][spawner].PreSpawn();
				}
			}
		}
		for (int individualLayer2 = 0; individualLayer2 < this.layers.Length; individualLayer2++)
		{
			if (socialSpaceQuality >= individualLayer2 && theSpawners[individualLayer2] != null)
			{
				for (int spawner2 = 0; spawner2 < theSpawners[individualLayer2].Length; spawner2++)
				{
					T individualSpawner = theSpawners[individualLayer2][spawner2];
					individualSpawner.Spawn();
				}
			}
		}
		for (;;)
		{
			bool hasSpawningCompleted = true;
			for (int individualLayer3 = 0; individualLayer3 < this.layers.Length; individualLayer3++)
			{
				if (socialSpaceQuality >= individualLayer3 && theSpawners[individualLayer3] != null)
				{
					for (int spawner3 = 0; spawner3 < theSpawners[individualLayer3].Length; spawner3++)
					{
						hasSpawningCompleted = (hasSpawningCompleted && theSpawners[individualLayer3][spawner3].HasSpawningCompleted());
					}
				}
			}
			if (hasSpawningCompleted)
			{
				break;
			}
			yield return null;
		}
		yield return null;
		yield return null;
		yield break;
	}

	// Token: 0x06001D23 RID: 7459 RVA: 0x000C2968 File Offset: 0x000C0B68
	private PerformanceInfo.eSOCIAL_SPACE_QUALITY GetSocialSpaceQuality()
	{
		return global::PerformanceManager.SocialSpaceQuality;
	}

	// Token: 0x06001D24 RID: 7460 RVA: 0x000C2970 File Offset: 0x000C0B70
	private void Awake()
	{
		SocialSpaceSpawningLayeringSystem._instance = this;
	}

	// Token: 0x06001D25 RID: 7461 RVA: 0x000C2978 File Offset: 0x000C0B78
	private void OnDestroy()
	{
		SocialSpaceSpawningLayeringSystem._instance = null;
	}

	// Token: 0x06001D26 RID: 7462 RVA: 0x000C2980 File Offset: 0x000C0B80
	private void OnEnable()
	{
	}

	// Token: 0x06001D27 RID: 7463 RVA: 0x000C2984 File Offset: 0x000C0B84
	private void OnDisable()
	{
	}

	// Token: 0x06001D28 RID: 7464 RVA: 0x000C2988 File Offset: 0x000C0B88
	private int CalculateNumProxyPlayersInLayer(GameObject objLayer)
	{
		if (null != objLayer)
		{
			SocialSpaceLayeringProxyPlayerSpawner[] componentsInChildren = objLayer.GetComponentsInChildren<SocialSpaceLayeringProxyPlayerSpawner>();
			return (componentsInChildren == null) ? 0 : componentsInChildren.Length;
		}
		return 0;
	}

	// Token: 0x040016D3 RID: 5843
	public GameObject[] layers = new GameObject[3];

	// Token: 0x040016D4 RID: 5844
	private static SocialSpaceSpawningLayeringSystem _instance;
}
