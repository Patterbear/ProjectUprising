using System;

// Token: 0x02000547 RID: 1351
[EffectModel(typeof(EffectTeleport), "Teleport", "Teleport the effect's owner to the target position instantly.", "B0E0E6")]
[Serializable]
public class EffectTeleportModel : EffectModel
{
	// Token: 0x06002B27 RID: 11047 RVA: 0x000FCF10 File Offset: 0x000FB110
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

	// Token: 0x06002B28 RID: 11048 RVA: 0x000FCF44 File Offset: 0x000FB144
	public override void SetRequiredParameterValues()
	{
		this.duration = 0f;
	}

	// Token: 0x040034D0 RID: 13520
	[AutoEditIgnore]
	[Parameter("Effect (applied to characters at end of teleport)", "")]
	public EffectModel effect;
}
