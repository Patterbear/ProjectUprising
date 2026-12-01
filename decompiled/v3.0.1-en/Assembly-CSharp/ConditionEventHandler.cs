using System;
using UnityEngine;

// Token: 0x02000386 RID: 902
public class ConditionEventHandler
{
	// Token: 0x06001FA2 RID: 8098 RVA: 0x000CB974 File Offset: 0x000C9B74
	public void RegisterForEvents(ConditionMultiSets multiSetConditions)
	{
		if (Application.isPlaying)
		{
			this.multiSetConditions = multiSetConditions;
			EventManager.instance.AddListener<IntroCompleteEvent>(new EventManager.EventDelegate<IntroCompleteEvent>(this.OnGameEvent), 0);
			EventManager.instance.AddListener<ExitStoneAppearedEvent>(new EventManager.EventDelegate<ExitStoneAppearedEvent>(this.OnGameEvent), 0);
			CharacterPositionMonitor.OnPlayerZoneFirstEntry += this.OnPlayerZoneFirstEntry;
			EventManager.instance.AddListener<ZoneSpawnedEnemiesEvent>(new EventManager.EventDelegate<ZoneSpawnedEnemiesEvent>(this.OnZoneSpawnedEnemies), 0);
		}
	}

	// Token: 0x06001FA3 RID: 8099 RVA: 0x000CB9E8 File Offset: 0x000C9BE8
	public void UnregisterForEvents()
	{
		if (Application.isPlaying)
		{
			this.multiSetConditions = null;
			EventManager.instance.RemoveListener<IntroCompleteEvent>(new EventManager.EventDelegate<IntroCompleteEvent>(this.OnGameEvent));
			EventManager.instance.RemoveListener<ExitStoneAppearedEvent>(new EventManager.EventDelegate<ExitStoneAppearedEvent>(this.OnGameEvent));
			CharacterPositionMonitor.OnPlayerZoneFirstEntry -= this.OnPlayerZoneFirstEntry;
			EventManager.instance.RemoveListener<ZoneSpawnedEnemiesEvent>(new EventManager.EventDelegate<ZoneSpawnedEnemiesEvent>(this.OnZoneSpawnedEnemies));
		}
	}

	// Token: 0x06001FA4 RID: 8100 RVA: 0x000CBA5C File Offset: 0x000C9C5C
	private void OnGameEvent(GameEvent evt)
	{
		int numConditionsSatisfied = 0;
		this.ForEachEventBasedCondition(delegate(Condition condition)
		{
			if (this.IsCorrectEvent(condition, evt))
			{
				condition.SetEventConditionSatisfied();
				numConditionsSatisfied++;
			}
		});
		this.ConditionsSatisfied(numConditionsSatisfied);
	}

	// Token: 0x06001FA5 RID: 8101 RVA: 0x000CBAA4 File Offset: 0x000C9CA4
	private void OnPlayerZoneFirstEntry(int order)
	{
		int numConditionsSatisfied = 0;
		this.ForEachEventBasedCondition(delegate(Condition condition)
		{
			if (this.IsCorrectEvent(condition, Condition.eConditionEventTypeFired.dungeonZoneEnter))
			{
				if (condition.zone != order)
				{
					return;
				}
				condition.SetEventConditionSatisfied();
				numConditionsSatisfied++;
			}
		});
		this.ConditionsSatisfied(numConditionsSatisfied);
	}

	// Token: 0x06001FA6 RID: 8102 RVA: 0x000CBAEC File Offset: 0x000C9CEC
	private void OnZoneSpawnedEnemies(ZoneSpawnedEnemiesEvent evt)
	{
		int numConditionsSatisfied = 0;
		this.ForEachEventBasedCondition(delegate(Condition condition)
		{
			if (this.IsCorrectEvent(condition, evt))
			{
				int num = 0;
				if (!PlayerManager.LocalPlayerGameObject().GetComponent<RVOController>().positionMonitor.GetVisitOrder(evt.Zone, ref num))
				{
					return;
				}
				if (condition.zone != num)
				{
					return;
				}
				condition.SetEventConditionSatisfied();
				numConditionsSatisfied++;
			}
		});
		this.ConditionsSatisfied(numConditionsSatisfied);
	}

	// Token: 0x06001FA7 RID: 8103 RVA: 0x000CBB34 File Offset: 0x000C9D34
	private void ConditionsSatisfied(int numSatisfied)
	{
		if (numSatisfied > 0)
		{
			this.multiSetConditions.OnEventBasedConditionSatisfied();
		}
	}

	// Token: 0x06001FA8 RID: 8104 RVA: 0x000CBB48 File Offset: 0x000C9D48
	private void ForEachEventBasedCondition(Action<Condition> Func)
	{
		if (this.multiSetConditions == null)
		{
			return;
		}
		for (int i = 0; i < this.multiSetConditions.conditionSets.Count; i++)
		{
			ConditionSets conditionSets = this.multiSetConditions.conditionSets[i];
			for (int j = 0; j < conditionSets.conditions.Count; j++)
			{
				Condition condition = conditionSets.conditions[j];
				if (condition.conditionType == eLoadingCondition.EventOccurence)
				{
					Func(condition);
				}
			}
		}
	}

	// Token: 0x06001FA9 RID: 8105 RVA: 0x000CBBD4 File Offset: 0x000C9DD4
	private bool IsCorrectEvent(Condition condition, GameEvent eventTypeFired)
	{
		return !string.IsNullOrEmpty(condition.gameEventFired) && eventTypeFired.ToString().Equals(condition.gameEventFired);
	}

	// Token: 0x06001FAA RID: 8106 RVA: 0x000CBC08 File Offset: 0x000C9E08
	private bool IsCorrectEvent(Condition condition, Condition.eConditionEventTypeFired eventType)
	{
		return string.IsNullOrEmpty(condition.gameEventFired) && eventType == condition.conditionEventTypeFired;
	}

	// Token: 0x04001866 RID: 6246
	private ConditionMultiSets multiSetConditions;
}
