using System;
using UnityEngine;

// Token: 0x020003F9 RID: 1017
[VisibleAtDesignLevel]
public class QuestObjectiveCompleteEvent : GameEvent, IPlayMakerEvent
{
	// Token: 0x0600216D RID: 8557 RVA: 0x000D0A40 File Offset: 0x000CEC40
	public QuestObjectiveCompleteEvent(QuestObjectiveModel questObjectiveParam)
	{
		this._questObjective = questObjectiveParam;
	}

	// Token: 0x170004B4 RID: 1204
	// (get) Token: 0x0600216E RID: 8558 RVA: 0x000D0A50 File Offset: 0x000CEC50
	public QuestObjectiveModel QuestObjective
	{
		get
		{
			return this._questObjective;
		}
	}

	// Token: 0x0600216F RID: 8559 RVA: 0x000D0A58 File Offset: 0x000CEC58
	public bool IsObjectiveBeingCompleted(int queryQuestObjective)
	{
		return this._questObjective.GetUniqueIdentifier() == queryQuestObjective;
	}

	// Token: 0x06002170 RID: 8560 RVA: 0x000D0A68 File Offset: 0x000CEC68
	public GameObject[] GetRelevantGameObjects()
	{
		return new GameObject[0];
	}

	// Token: 0x06002171 RID: 8561 RVA: 0x000D0A70 File Offset: 0x000CEC70
	public void UpdateFsmEventData()
	{
	}

	// Token: 0x0400195C RID: 6492
	private QuestObjectiveModel _questObjective;
}
