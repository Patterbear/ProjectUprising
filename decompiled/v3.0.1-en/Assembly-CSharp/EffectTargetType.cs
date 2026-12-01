using System;
using UnityEngine;

// Token: 0x020004E8 RID: 1256
[Serializable]
public class EffectTargetType
{
	// Token: 0x0600297E RID: 10622 RVA: 0x000F3784 File Offset: 0x000F1984
	public EffectTargetType()
	{
	}

	// Token: 0x0600297F RID: 10623 RVA: 0x000F3794 File Offset: 0x000F1994
	public EffectTargetType(EffectTargetType.eTeamGroup teamGroup)
	{
		this.teamGroup = teamGroup;
	}

	// Token: 0x06002980 RID: 10624 RVA: 0x000F37AC File Offset: 0x000F19AC
	public bool IsValidTarget(GameObject owner, GameObject other)
	{
		if (other.GetComponent<BaseStatsComponent>() == null)
		{
			return true;
		}
		bool flag = false;
		BaseStatsComponent baseStatsComponent = (!(owner == null)) ? owner.GetComponent<BaseStatsComponent>() : null;
		BaseStatsComponent component = other.GetComponent<BaseStatsComponent>();
		eTeamId us;
		if (baseStatsComponent == null)
		{
			us = eTeamId.Enemy;
		}
		else
		{
			us = baseStatsComponent.Team;
		}
		eTeamId team = component.Team;
		if ((this.teamGroup & EffectTargetType.eTeamGroup.Ally) != (EffectTargetType.eTeamGroup)0)
		{
			flag |= us.IsAlly(team);
		}
		if ((this.teamGroup & EffectTargetType.eTeamGroup.Enemy) != (EffectTargetType.eTeamGroup)0)
		{
			flag |= us.IsEnemy(team);
		}
		return flag;
	}

	// Token: 0x0400330A RID: 13066
	public EffectTargetType.eTeamGroup teamGroup = EffectTargetType.eTeamGroup.Ally | EffectTargetType.eTeamGroup.Enemy;

	// Token: 0x020004E9 RID: 1257
	[Flags]
	public enum eTeamGroup
	{
		// Token: 0x0400330C RID: 13068
		Ally = 1,
		// Token: 0x0400330D RID: 13069
		Enemy = 2
	}
}
