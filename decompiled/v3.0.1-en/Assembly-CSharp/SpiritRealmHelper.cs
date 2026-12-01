using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020004B5 RID: 1205
public static class SpiritRealmHelper
{
	// Token: 0x17000582 RID: 1410
	// (get) Token: 0x06002726 RID: 10022 RVA: 0x000E926C File Offset: 0x000E746C
	// (set) Token: 0x06002727 RID: 10023 RVA: 0x000E9274 File Offset: 0x000E7474
	public static bool DebugAnimateAll { get; set; }

	// Token: 0x06002728 RID: 10024 RVA: 0x000E927C File Offset: 0x000E747C
	public static float GetTrackCompletion(SpiritRealmTrack track)
	{
		int num = 0;
		float num2 = 0f;
		foreach (SpiritRealmNode node in track.Nodes.Values)
		{
			num2 += SpiritRealmHelper.GetXPPercent(node);
			num++;
		}
		return num2 / (float)num;
	}

	// Token: 0x06002729 RID: 10025 RVA: 0x000E92FC File Offset: 0x000E74FC
	public static int GetXPForNode(SpiritRealmNode node)
	{
		QuestLine questLine = StoryDataInterface.FindQuestLine(node.QuestLineId);
		if (!(questLine != null))
		{
			return 0;
		}
		if (StoryLogQuery.HasQuestLineEverBeenCompleted(node.QuestLineId))
		{
			return questLine.XpRequired;
		}
		return StoryLogQuery.GetQuestLineXPAccrued(questLine);
	}

	// Token: 0x0600272A RID: 10026 RVA: 0x000E9340 File Offset: 0x000E7540
	public static bool IsNodeCompleted(SpiritRealmNode node)
	{
		return SpiritRealmHelper.GetXPPercent(node) >= 1f;
	}

	// Token: 0x0600272B RID: 10027 RVA: 0x000E9354 File Offset: 0x000E7554
	public static bool IsNodeAvailable(SpiritRealmNode node)
	{
		QuestLine questLine = StoryDataInterface.FindQuestLine(node.QuestLineId);
		if (questLine != null)
		{
			if (questLine.Type == QuestLine.eType.Daily && StoryLogQuery.HasQuestLineEverBeenCompleted(questLine.Id))
			{
				return false;
			}
			if (StoryPrereqs.AreQuestLinePrereqsMet(questLine))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600272C RID: 10028 RVA: 0x000E93A8 File Offset: 0x000E75A8
	public static float GetXPPercent(SpiritRealmNode node)
	{
		QuestLine questLine = StoryDataInterface.FindQuestLine(node.QuestLineId);
		if (questLine != null)
		{
			float result;
			if (StoryLogQuery.HasQuestLineEverBeenCompleted(node.QuestLineId))
			{
				result = 1f;
			}
			else
			{
				result = (float)StoryLogQuery.GetQuestLineXPAccrued(questLine) / (float)questLine.XpRequired;
			}
			return result;
		}
		return 0f;
	}

	// Token: 0x0600272D RID: 10029 RVA: 0x000E9408 File Offset: 0x000E7608
	public static IEnumerator MonitorSpiritRealmEvent()
	{
		SpiritRealmManager manager = Hub.Instance.GetManager<SpiritRealmManager>();
		WaitForSeconds wait = new WaitForSeconds(1f);
		for (;;)
		{
			CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
			if (currentCharacter != null)
			{
				SpiritRealmData spiritRealmData = currentCharacter.SparxCharacterData.SpiritRealmData;
				if (spiritRealmData.nextUpdateTimestamp > 0 && EB.Time.Now > spiritRealmData.nextUpdateTimestamp)
				{
					manager.CheckEligibleTracks(currentCharacter.Id, spiritRealmData);
				}
			}
			yield return wait;
		}
		yield break;
	}
}
