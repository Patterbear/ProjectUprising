using System;

// Token: 0x02000531 RID: 1329
[EffectModel(typeof(EffectPlayerDropTarget), "Effect Player Drop Target", "If owned by a player, causes that player to drop their target. If owned by an enemy, causes all players to drop their target IF it is that enemy.", "39A78E")]
[Serializable]
public class EffectPlayerDropTargetModel : EffectModel
{
	// Token: 0x06002B00 RID: 11008 RVA: 0x000FCB60 File Offset: 0x000FAD60
	public override string[] GetIgnoredParameters()
	{
		return new string[]
		{
			"targetType",
			"inheritDuration",
			"duration",
			"endEvents"
		};
	}

	// Token: 0x06002B01 RID: 11009 RVA: 0x000FCB94 File Offset: 0x000FAD94
	public override void SetRequiredParameterValues()
	{
		this.duration = 0f;
	}
}
