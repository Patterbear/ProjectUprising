using System;
using EB;
using UnityEngine;

// Token: 0x02000481 RID: 1153
public class QuestDisplayMarkerMonitor
{
	// Token: 0x06002513 RID: 9491 RVA: 0x000DFF8C File Offset: 0x000DE18C
	public void LoadAndDisplayMarkers(OverworldEnterLevel[] overworldEnterLevelMarkers)
	{
		this._overworldEnterLevelMarkers = overworldEnterLevelMarkers;
		this.LoadQuestInteractionMarker();
		this.DisplayObjectiveMarkers();
	}

	// Token: 0x06002514 RID: 9492 RVA: 0x000DFFA4 File Offset: 0x000DE1A4
	public GameObject GetOverworldEnterLevelMarker(DungeonModel dungeon)
	{
		return null;
	}

	// Token: 0x06002515 RID: 9493 RVA: 0x000DFFA8 File Offset: 0x000DE1A8
	public void TurnOnQuestInteractionMarker(bool on)
	{
		if (null != this._questInteractionMarker && on != this._questInteractionMarker.activeSelf)
		{
			this._questInteractionMarker.SetActive(on);
		}
	}

	// Token: 0x06002516 RID: 9494 RVA: 0x000DFFE4 File Offset: 0x000DE1E4
	public void SetQuestInteractionMarkerNPC(GameObject npc)
	{
		this.SetQuestInteractionMarkerParentAndTransform(npc, Quaternion.identity, new Vector3(0f, 2.5f, 0f));
	}

	// Token: 0x06002517 RID: 9495 RVA: 0x000E0014 File Offset: 0x000DE214
	public void SetQuestInteractionMarkerParentAndTransform(GameObject parent, Quaternion localRotation, Vector3 localPosition)
	{
		if (null != this._questInteractionMarker)
		{
			if (null == parent)
			{
				this._questInteractionMarker.transform.parent = null;
			}
			else if (this._questInteractionMarker.transform.parent != parent.transform)
			{
				this._questInteractionMarker.transform.parent = parent.transform;
			}
			this._questInteractionMarker.transform.localRotation = localRotation;
			this._questInteractionMarker.transform.localPosition = localPosition;
		}
	}

	// Token: 0x06002518 RID: 9496 RVA: 0x000E00AC File Offset: 0x000DE2AC
	public void OnLevelStart(LevelStartEvent e)
	{
		if (GameStateManager.Instance.State != eGameState.Overworld)
		{
			this._overworldEnterLevelMarkers = null;
		}
		this.LoadQuestInteractionMarker();
		this.DisplayObjectiveMarkers();
	}

	// Token: 0x06002519 RID: 9497 RVA: 0x000E00D4 File Offset: 0x000DE2D4
	public void DisplayObjectiveMarkers()
	{
		if (null != this._questInteractionMarker)
		{
			if (null != this._questInteractionMarker.transform.parent)
			{
				this._questInteractionMarker.transform.parent = null;
			}
			this._questInteractionMarker.SetActive(false);
		}
		if (GameStateManager.Instance.State == eGameState.Overworld && this._overworldEnterLevelMarkers != null)
		{
			DungeonModel dungeonModel = null;
			bool flag = false;
			QuestManager.Instance().GetCurrentObjectiveDungeon(ref dungeonModel, ref flag);
			foreach (OverworldEnterLevel y in this._overworldEnterLevelMarkers)
			{
				if (null != y)
				{
				}
			}
		}
	}

	// Token: 0x0600251A RID: 9498 RVA: 0x000E0188 File Offset: 0x000DE388
	private void LoadQuestInteractionMarker()
	{
		if (null == this._questInteractionMarker)
		{
			UnityEngine.Object @object = FusionLoader.Load("Bundles/VFX/FX_QuestMarker", eFileExtension.PREFAB);
			this._questInteractionMarker = (UnityEngine.Object.Instantiate(@object, Vector3.zero, Quaternion.identity) as GameObject);
			this._questInteractionMarker.name = "FX_QuestInteractionMarker";
			this._questInteractionMarker.SetActive(false);
			Assets.Unload(@object);
		}
	}

	// Token: 0x04003081 RID: 12417
	private OverworldEnterLevel[] _overworldEnterLevelMarkers;

	// Token: 0x04003082 RID: 12418
	private GameObject _questInteractionMarker;
}
