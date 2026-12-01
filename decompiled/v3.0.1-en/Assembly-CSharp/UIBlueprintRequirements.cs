using System;

// Token: 0x02000787 RID: 1927
public class UIBlueprintRequirements : UpgradeBase
{
	// Token: 0x06003861 RID: 14433 RVA: 0x0013E8A0 File Offset: 0x0013CAA0
	protected override void Render()
	{
		if (base.Gear.GearModel.GearType == eGearType.Spirit)
		{
			this.armorBlueprint.Gear = base.Gear;
			this.weaponBlueprint.Gear = base.Gear;
		}
		else
		{
			DebugSystem.LogError("Unknown implementation for blueprints: " + base.Gear.GearModel.GearType);
		}
	}

	// Token: 0x04004163 RID: 16739
	public BlueprintWidget armorBlueprint;

	// Token: 0x04004164 RID: 16740
	public BlueprintWidget weaponBlueprint;
}
