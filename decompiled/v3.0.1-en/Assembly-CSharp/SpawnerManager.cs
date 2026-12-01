using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200035E RID: 862
public class SpawnerManager : MonoBehaviour
{
	// Token: 0x17000404 RID: 1028
	// (get) Token: 0x06001D91 RID: 7569 RVA: 0x000C4B5C File Offset: 0x000C2D5C
	public static SpawnerManager Instance
	{
		get
		{
			if (SpawnerManager._instance == null)
			{
				GameObject gameObject = new GameObject("SpawnerManager");
				SpawnerManager._instance = gameObject.AddComponent<SpawnerManager>();
			}
			return SpawnerManager._instance;
		}
	}

	// Token: 0x06001D92 RID: 7570 RVA: 0x000C4B94 File Offset: 0x000C2D94
	public void RegisterSpawner(SpawnerComponent spawner)
	{
		if (spawner.SpawnerType == SpawnerComponent.eSpawnerType.MonsterSet || spawner.SpawnerType == SpawnerComponent.eSpawnerType.Boss)
		{
			this._spawners.Add(spawner);
		}
	}

	// Token: 0x06001D93 RID: 7571 RVA: 0x000C4BC8 File Offset: 0x000C2DC8
	public List<SpawnerLocationComponent> GetActiveSpawnersInRadius(Vector3 origin, float range)
	{
		List<SpawnerComponent> list = new List<SpawnerComponent>();
		List<SpawnerLocationComponent> spawnerLocations = new List<SpawnerLocationComponent>();
		if (Mathf.Abs(range) <= 0.001f)
		{
			for (int i = 0; i < this._spawners.Count; i++)
			{
				SpawnerComponent spawnerComponent = null;
				float num = float.MaxValue;
				foreach (SpawnerComponent spawnerComponent2 in this._spawners)
				{
					if (!list.Contains(spawnerComponent2))
					{
						float sqrMagnitude = (spawnerComponent2.transform.position - origin).sqrMagnitude;
						if (sqrMagnitude < num)
						{
							num = sqrMagnitude;
							spawnerComponent = spawnerComponent2;
						}
					}
				}
				list.Add(spawnerComponent);
				spawnerComponent.ForEachLocation(delegate(SpawnerLocationComponent loc)
				{
					if (loc.usableInRefillSpawn)
					{
						spawnerLocations.Add(loc);
					}
				});
				if (spawnerLocations.Count > 0)
				{
					break;
				}
			}
		}
		else
		{
			foreach (SpawnerComponent spawnerComponent3 in this._spawners)
			{
				spawnerComponent3.ForEachLocation(delegate(SpawnerLocationComponent loc)
				{
					if (loc.usableInRefillSpawn && (loc.transform.position - origin).sqrMagnitude < range * range)
					{
						spawnerLocations.Add(loc);
					}
				});
			}
		}
		return spawnerLocations;
	}

	// Token: 0x06001D94 RID: 7572 RVA: 0x000C4D70 File Offset: 0x000C2F70
	public void OnDestroy()
	{
		this._spawners.Clear();
		SpawnerManager._instance = null;
	}

	// Token: 0x06001D95 RID: 7573 RVA: 0x000C4D84 File Offset: 0x000C2F84
	public static SpawnerLocationComponent ProcedurallyCreateSpawnerAndStartSpawn(CharacterModel characterModel, string spawnerNamePreFix, Transform spawnerParent, SpawnerComponent.eSpawnTriggerType spawnTriggerType = SpawnerComponent.eSpawnTriggerType.Manual)
	{
		SpawnerLocationComponent result = null;
		GameObject gameObject = null;
		SpawnerComponent spawnerComponent;
		if (spawnerParent.childCount > 0)
		{
			spawnerComponent = spawnerParent.GetChild(0).gameObject.GetComponent<SpawnerComponent>();
			if (null != spawnerComponent && spawnerComponent.transform.childCount > 0)
			{
				gameObject = spawnerComponent.gameObject;
				result = spawnerComponent.transform.GetChild(0).GetComponent<SpawnerLocationComponent>();
			}
		}
		else
		{
			gameObject = new GameObject(string.Format("{0}Spawner", spawnerNamePreFix));
			GameObject gameObject2 = new GameObject("SpawnerLocation");
			gameObject.transform.parent = spawnerParent;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject2.transform.parent = gameObject.transform;
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.rotation = spawnerParent.rotation;
			gameObject.SetActive(false);
			spawnerComponent = gameObject.AddComponent<SpawnerComponent>();
			result = gameObject2.AddComponent<SpawnerLocationComponent>();
		}
		if (null == gameObject || null == spawnerComponent)
		{
			return null;
		}
		spawnerComponent.SpawnerType = SpawnerComponent.eSpawnerType.Character;
		spawnerComponent.spawnTriggerType = spawnTriggerType;
		SpecificGroupSpawning.SpecificGroupSpawningData specificGroupSpawningData = new SpecificGroupSpawning.SpecificGroupSpawningData();
		specificGroupSpawningData.characters = new CharacterModel[]
		{
			characterModel
		};
		SpecificGroupSpawning specificGroupSpawning = new SpecificGroupSpawning();
		specificGroupSpawning.SetData(specificGroupSpawningData);
		spawnerComponent.SpawningLogic = specificGroupSpawning;
		gameObject.SetActive(true);
		spawnerComponent.SpawnEnemies();
		return result;
	}

	// Token: 0x0400172B RID: 5931
	private static SpawnerManager _instance;

	// Token: 0x0400172C RID: 5932
	private HashSet<SpawnerComponent> _spawners = new HashSet<SpawnerComponent>();
}
