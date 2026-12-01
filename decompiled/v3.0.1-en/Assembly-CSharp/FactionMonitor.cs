using System;
using System.Collections.Generic;
using EB.Sparx;

// Token: 0x02000552 RID: 1362
public class FactionMonitor
{
	// Token: 0x06002B68 RID: 11112 RVA: 0x000FDFCC File Offset: 0x000FC1CC
	public void StartMonitoring()
	{
		EventManager.instance.AddListener<StoryQuestEvent>(new EventManager.EventDelegate<StoryQuestEvent>(this.OnStoryQuestEvent), 0);
		FusionGlobalSettingsFactionReputationData factionReputation = Hub.Instance.GetManager<FusionGlobalSettingsManager>().Settings.FactionReputation;
		for (int i = 0; i < 6; i++)
		{
			eFaction eFaction = (eFaction)i;
			if (!eFaction.CanSetAsPrimaryFaction())
			{
				List<EB.Sparx.Condition> list = null;
				factionReputation.PrimaryFactionCharacterConditions.TryGetValue(eFaction.ToServerString(), out list);
				if (list != null && list.Count > 0)
				{
					EB.Sparx.Condition condition = list[0];
					if (condition.Name == "quest_line_completed")
					{
						if (!this.factionUnlockLines.ContainsKey(condition.Value))
						{
							this.factionUnlockLines[condition.Value] = new List<eFaction>();
						}
						this.factionUnlockLines[condition.Value].Add(eFaction);
					}
				}
			}
		}
	}

	// Token: 0x06002B69 RID: 11113 RVA: 0x000FE0B4 File Offset: 0x000FC2B4
	public void StopMonitoring()
	{
		EventManager.instance.RemoveListener<StoryQuestEvent>(new EventManager.EventDelegate<StoryQuestEvent>(this.OnStoryQuestEvent));
	}

	// Token: 0x06002B6A RID: 11114 RVA: 0x000FE0CC File Offset: 0x000FC2CC
	public void OnStoryQuestEvent(StoryQuestEvent evt)
	{
		if (evt.GetEventType() == StoryQuestEvent.EventType.completeQuestLine && evt.Line != null && this.factionUnlockLines.ContainsKey(evt.Line.Id))
		{
			foreach (eFaction faction in this.factionUnlockLines[evt.Line.Id])
			{
				this.factionUnlockLines.Remove(evt.Line.Id);
				string localizedString = GlobalStringData.GetLocalizedString("ID_UI_PRIMARY_FACTION_UNLOCKED_TITLE", true);
				string body = string.Format(GlobalStringData.GetLocalizedString("ID_UI_PRIMARY_FACTION_UNLOCKED_BODY", true), faction.GetLocalizedName());
				UIModalModel.ShowNotification(localizedString, body, 3f, false, false);
			}
		}
	}

	// Token: 0x040034EE RID: 13550
	private Dictionary<string, List<eFaction>> factionUnlockLines = new Dictionary<string, List<eFaction>>();
}
