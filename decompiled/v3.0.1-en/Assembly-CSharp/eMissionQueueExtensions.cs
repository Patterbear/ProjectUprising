using System;
using EB.Sparx;

// Token: 0x02000822 RID: 2082
public static class eMissionQueueExtensions
{
	// Token: 0x06003C66 RID: 15462 RVA: 0x0014D8BC File Offset: 0x0014BABC
	public static eMissionSet GetMissionSet(this eMissionQueue queue)
	{
		switch (queue)
		{
		case eMissionQueue.Normal:
		case eMissionQueue.Opportunity:
			return eMissionSet.Normal;
		case eMissionQueue.Battle:
		case eMissionQueue.BattleOpportunity:
			return eMissionSet.Battle;
		default:
			DebugSystem.LogError("Returning none as mission set, this is bad!");
			return eMissionSet.None;
		}
	}

	// Token: 0x06003C67 RID: 15463 RVA: 0x0014D8F8 File Offset: 0x0014BAF8
	public static bool IsNormal(this eMissionQueue queue)
	{
		return queue == eMissionQueue.Normal || queue == eMissionQueue.Battle;
	}

	// Token: 0x06003C68 RID: 15464 RVA: 0x0014D908 File Offset: 0x0014BB08
	public static bool IsOpportunity(this eMissionQueue queue)
	{
		return queue == eMissionQueue.Opportunity || queue == eMissionQueue.BattleOpportunity;
	}

	// Token: 0x06003C69 RID: 15465 RVA: 0x0014D918 File Offset: 0x0014BB18
	public static int GetQueueMax(this eMissionQueue queue)
	{
		return Hub.Instance.GetManager<FusionGlobalSettingsManager>().Settings.MaximumQueueSize;
	}
}
