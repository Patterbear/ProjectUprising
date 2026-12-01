using System;
using EB.Sparx;

// Token: 0x02000823 RID: 2083
public static class eMissionSetExtensions
{
	// Token: 0x06003C6A RID: 15466 RVA: 0x0014D93C File Offset: 0x0014BB3C
	public static eMissionQueue GetNormalQueue(this eMissionSet missionSet)
	{
		if (missionSet == eMissionSet.Normal)
		{
			return eMissionQueue.Normal;
		}
		if (missionSet != eMissionSet.Battle)
		{
			DebugSystem.LogError("Returning none as normal mission queue, this is bad!");
			return eMissionQueue.None;
		}
		return eMissionQueue.Battle;
	}

	// Token: 0x06003C6B RID: 15467 RVA: 0x0014D970 File Offset: 0x0014BB70
	public static eMissionQueue GetOpportunityQueue(this eMissionSet missionSet)
	{
		if (missionSet == eMissionSet.Normal)
		{
			return eMissionQueue.Opportunity;
		}
		if (missionSet != eMissionSet.Battle)
		{
			DebugSystem.LogError("Returning none as opportunity mission queue, this is bad!");
			return eMissionQueue.None;
		}
		return eMissionQueue.BattleOpportunity;
	}

	// Token: 0x06003C6C RID: 15468 RVA: 0x0014D9A4 File Offset: 0x0014BBA4
	public static int GetMaxActive(this eMissionSet missionSet)
	{
		return Hub.Instance.GetManager<FusionGlobalSettingsManager>().Settings.MissionSetQueueSize;
	}
}
