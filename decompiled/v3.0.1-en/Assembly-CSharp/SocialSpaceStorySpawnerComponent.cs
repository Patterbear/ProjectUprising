using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000354 RID: 852
public class SocialSpaceStorySpawnerComponent : SpawnerComponent
{
	// Token: 0x06001D2A RID: 7466 RVA: 0x000C29C4 File Offset: 0x000C0BC4
	public override void Awake()
	{
		this.spawnTriggerType = SpawnerComponent.eSpawnTriggerType.Overworld;
		this._spawnerType = SpawnerComponent.eSpawnerType.Character;
		base.Awake();
	}

	// Token: 0x06001D2B RID: 7467 RVA: 0x000C29DC File Offset: 0x000C0BDC
	public override void AutoNameSpawnLocations()
	{
		GameObject locationRoot = base.GetLocationRoot();
		SpawnerLocationComponent[] componentsInChildren = locationRoot.GetComponentsInChildren<SpawnerLocationComponent>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			SpawnerLocationComponent spawnerLocationComponent = componentsInChildren[i];
			if (i < 20)
			{
				string text = this.GenerateLocationName(i);
				if (text != spawnerLocationComponent.name)
				{
					spawnerLocationComponent.name = text;
				}
			}
			else
			{
				spawnerLocationComponent.name = "StorySpawnSlot ERROR OUT OF RANGE";
			}
		}
	}

	// Token: 0x06001D2C RID: 7468 RVA: 0x000C2A4C File Offset: 0x000C0C4C
	public bool GetSocialSpaceSpawningPackage(string socialSpace, out QuestLine.SocialSpaceSpawnPackage outPackage, out QuestLine outQuestLine)
	{
		outQuestLine = null;
		outPackage = null;
		List<QuestLine> currentQuestLinesInLogAwaitingCompletion = StoryLogQuery.GetCurrentQuestLinesInLogAwaitingCompletion(null);
		currentQuestLinesInLogAwaitingCompletion.Sort(delegate(QuestLine x, QuestLine y)
		{
			int num = x.Type.CompareTo(y.Type);
			if (num != 0)
			{
				return num;
			}
			return QuestLine.QuestLineIdComp(y.Id, x.Id);
		});
		if (currentQuestLinesInLogAwaitingCompletion != null)
		{
			for (int i = 0; i < currentQuestLinesInLogAwaitingCompletion.Count; i++)
			{
				if (null != currentQuestLinesInLogAwaitingCompletion[i])
				{
					QuestLine.SocialSpaceSpawnPackage socialSpaceSpawningPackage = currentQuestLinesInLogAwaitingCompletion[i].GetSocialSpaceSpawningPackage(socialSpace);
					if (socialSpaceSpawningPackage != null)
					{
						outQuestLine = currentQuestLinesInLogAwaitingCompletion[i];
						outPackage = socialSpaceSpawningPackage;
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06001D2D RID: 7469 RVA: 0x000C2AE4 File Offset: 0x000C0CE4
	protected override void SpawnOverworldCharacters()
	{
		GameStateOverworld gameState = GameStateManager.Instance.GetGameState<GameStateOverworld>();
		if (gameState == null)
		{
			return;
		}
		List<CharacterModel> list = null;
		QuestLine.SocialSpaceSpawnPackage socialSpaceSpawnPackage = null;
		QuestLine questLine = null;
		this.GetSocialSpaceSpawningPackage(gameState.Region.GetName(), out socialSpaceSpawnPackage, out questLine);
		if (socialSpaceSpawnPackage != null && socialSpaceSpawnPackage.toSpawn.Count > 0)
		{
			list = new List<CharacterModel>();
			for (int i = 0; i < 20; i++)
			{
				string text;
				if (socialSpaceSpawnPackage.toSpawn.TryGetValue(i + 1, out text))
				{
					text = ((text != null) ? text : string.Empty);
					list.Add(CharacterCatalog.Instance.GetModel(text));
				}
				else
				{
					list.Add(null);
				}
			}
		}
		if (list == null)
		{
			list = gameState.Region.defaultStorySpawning;
		}
		SpawnerLocationComponent[] componentsInChildren = base.GetLocationRoot().GetComponentsInChildren<SpawnerLocationComponent>();
		if (componentsInChildren != null && list != null)
		{
			int num = 0;
			while (num < componentsInChildren.Length && num < list.Count)
			{
				CharacterModel characterModel = list[num];
				if (!(null == characterModel))
				{
					GameObject value = componentsInChildren[num].Spawn(characterModel, eSpawnAnimation.None, false, null, new CharacterTuningData(), false);
					if (componentsInChildren[num].HasSpawned())
					{
						GameUtils.AssignPlayMakerGlobal(value, componentsInChildren[num].name);
					}
				}
				num++;
			}
		}
	}

	// Token: 0x06001D2E RID: 7470 RVA: 0x000C2C44 File Offset: 0x000C0E44
	private void OnEnable()
	{
	}

	// Token: 0x06001D2F RID: 7471 RVA: 0x000C2C48 File Offset: 0x000C0E48
	private void OnDisable()
	{
		for (int i = 0; i < 20; i++)
		{
			GameUtils.AssignPlayMakerGlobal(null, this.GenerateLocationName(i));
		}
	}

	// Token: 0x06001D30 RID: 7472 RVA: 0x000C2C78 File Offset: 0x000C0E78
	private string GenerateLocationName(int locationIndex)
	{
		return string.Format("StorySpawnSlot{0}", locationIndex + 1);
	}
}
