using System;
using UnityEngine;

// Token: 0x02000786 RID: 1926
public class BlueprintWidget : UpgradeBase, ITooltippable<BlueprintModel>, ITooltippable
{
	// Token: 0x1700078A RID: 1930
	// (get) Token: 0x0600385C RID: 14428 RVA: 0x0013E7C8 File Offset: 0x0013C9C8
	public BlueprintModel Blueprint
	{
		get
		{
			eGearType gearType = base.Gear.GearModel.GearType;
			if (gearType != eGearType.Spirit)
			{
				DebugSystem.LogError("Unknown implementation for blueprint and gear type!");
				return null;
			}
			SpiritInstance spiritInstance = base.Gear as SpiritInstance;
			return (this.blueprintType != ArmorySetModel.eArmorySetType.Armor) ? spiritInstance.Model.weaponBlueprint : spiritInstance.Model.armorBlueprint;
		}
	}

	// Token: 0x1700078B RID: 1931
	// (get) Token: 0x0600385D RID: 14429 RVA: 0x0013E830 File Offset: 0x0013CA30
	public BlueprintModel TooltipData
	{
		get
		{
			return this.Blueprint;
		}
	}

	// Token: 0x0600385E RID: 14430 RVA: 0x0013E838 File Offset: 0x0013CA38
	public void OnTooltipped(ITooltipController tooltip)
	{
	}

	// Token: 0x0600385F RID: 14431 RVA: 0x0013E83C File Offset: 0x0013CA3C
	protected override void Render()
	{
		if (this.Blueprint == null)
		{
			base.gameObject.SetActive(false);
			return;
		}
		this.completeContainer.SetActive(this.Blueprint.Completed);
		this.neededContainer.SetActive(!this.Blueprint.Completed);
	}

	// Token: 0x04004160 RID: 16736
	public ArmorySetModel.eArmorySetType blueprintType;

	// Token: 0x04004161 RID: 16737
	public GameObject completeContainer;

	// Token: 0x04004162 RID: 16738
	public GameObject neededContainer;
}
