using System;
using System.Collections.Generic;
using EB.Replication;
using UnityEngine;

// Token: 0x02000510 RID: 1296
public class EffectSpawn : Effect
{
	// Token: 0x06002AA8 RID: 10920 RVA: 0x000FBBBC File Offset: 0x000F9DBC
	public override void Initialize(GameObject owner, EffectModel model, EffectContext context)
	{
		base.Initialize(owner, model, context);
	}

	// Token: 0x06002AA9 RID: 10921 RVA: 0x000FBBC8 File Offset: 0x000F9DC8
	protected override void Reset()
	{
		base.Reset();
		this._controller = null;
	}

	// Token: 0x06002AAA RID: 10922 RVA: 0x000FBBD8 File Offset: 0x000F9DD8
	protected override void ApplyAtPosition(Vector3 targetPosition)
	{
		base.ApplyAtPosition(targetPosition);
		this._controller = base.Context.Source.GetComponent<Controller>();
		if (Manager.IsHost)
		{
			EffectSpawnModel effectSpawnModel = base.Model as EffectSpawnModel;
			if (effectSpawnModel.characterModels != null && effectSpawnModel.characterModels.Count > 0)
			{
				List<CharacterModel> characterModels = effectSpawnModel.characterModels;
				Dictionary<SpawnerLocationComponent, List<TransformData>> dictionary = new Dictionary<SpawnerLocationComponent, List<TransformData>>();
				if (effectSpawnModel.spawnFromClosets)
				{
					List<SpawnerLocationComponent> activeSpawnersInRadius = SpawnerManager.Instance.GetActiveSpawnersInRadius(base.Context.Source.transform.position, effectSpawnModel.radius);
					if (activeSpawnersInRadius.Count == 0)
					{
						return;
					}
					for (int i = 0; i < effectSpawnModel.count; i++)
					{
						int index = UnityEngine.Random.Range(0, activeSpawnersInRadius.Count);
						SpawnerLocationComponent spawnerLocationComponent = activeSpawnersInRadius[index];
						if (!dictionary.ContainsKey(spawnerLocationComponent))
						{
							dictionary[spawnerLocationComponent] = new List<TransformData>();
						}
						int index2 = UnityEngine.Random.Range(0, characterModels.Count);
						CharacterModel cm = characterModels[index2];
						dictionary[spawnerLocationComponent].Add(new TransformData(cm, spawnerLocationComponent.transform.position, base.Context.Source.transform.rotation));
					}
				}
				else
				{
					List<Vector3> list;
					if (effectSpawnModel.count > 1 && effectSpawnModel.radius > 0f)
					{
						list = AStarPathfindingUtils.GetRandomPointsOnNavmesh(targetPosition, effectSpawnModel.count, effectSpawnModel.radius, 0f, 0f);
					}
					else
					{
						list = new List<Vector3>(1);
						list.Add(targetPosition);
					}
					List<TransformData> list2 = new List<TransformData>(effectSpawnModel.count);
					for (int j = 0; j < effectSpawnModel.count; j++)
					{
						int index3 = UnityEngine.Random.Range(0, characterModels.Count);
						CharacterModel cm2 = characterModels[index3];
						Vector3 pos = (j >= list.Count) ? targetPosition : list[j];
						list2.Add(new TransformData(cm2, pos, base.Context.Source.transform.rotation));
					}
					if (this._controller as EnemyController != null)
					{
						dictionary[(this._controller as EnemyController).ParentSpawnerLoc] = list2;
					}
					else
					{
						List<SpawnerLocationComponent> activeSpawnersInRadius2 = SpawnerManager.Instance.GetActiveSpawnersInRadius(base.Context.Source.transform.position, 0f);
						if (activeSpawnersInRadius2.Count > 0)
						{
							dictionary[activeSpawnersInRadius2[0]] = list2;
						}
					}
				}
				foreach (KeyValuePair<SpawnerLocationComponent, List<TransformData>> keyValuePair in dictionary)
				{
					keyValuePair.Key.SubSpawn(this._controller.gameObject, (int)effectSpawnModel.animationIndex, keyValuePair.Value);
				}
			}
			else
			{
				DebugSystem.Log("There is not a character model to transform to in effect", LogType.Error);
			}
		}
	}

	// Token: 0x06002AAB RID: 10923 RVA: 0x000FBEEC File Offset: 0x000FA0EC
	protected override void ApplyToTarget(GameObject target)
	{
		base.ApplyToTarget(target);
		this.ApplyAtPosition((!(target != null)) ? base.Context.Source.transform.position : target.transform.position);
	}

	// Token: 0x040033E2 RID: 13282
	private Controller _controller;
}
