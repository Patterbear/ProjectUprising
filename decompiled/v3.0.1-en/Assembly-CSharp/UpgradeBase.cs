using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009F3 RID: 2547
public abstract class UpgradeBase : MonoBehaviour
{
	// Token: 0x17000CAB RID: 3243
	// (get) Token: 0x06004DAB RID: 19883 RVA: 0x0018F5A8 File Offset: 0x0018D7A8
	// (set) Token: 0x06004DAC RID: 19884 RVA: 0x0018F5B0 File Offset: 0x0018D7B0
	public GearInstance Gear
	{
		get
		{
			return this.gear;
		}
		set
		{
			if (this.Gear == value)
			{
				return;
			}
			this.gear = value;
			this._upgradeRequirements = null;
			this.Render();
		}
	}

	// Token: 0x17000CAC RID: 3244
	// (get) Token: 0x06004DAD RID: 19885 RVA: 0x0018F5D4 File Offset: 0x0018D7D4
	public GearInstance NextUpgrade
	{
		get
		{
			if (this.Gear == null || !this.HasValidUpgrade)
			{
				return null;
			}
			switch (this.Gear.GearModel.GearType)
			{
			case eGearType.Spirit:
				return (this.gear as SpiritInstance).NextEvolution;
			case eGearType.Equipment:
			case eGearType.Component:
				return (this.gear as ItemInstance).NextEvolution;
			default:
				DebugSystem.LogError("Unknown implementation of GearInstance in UpgradeBase!");
				return null;
			}
		}
	}

	// Token: 0x17000CAD RID: 3245
	// (get) Token: 0x06004DAE RID: 19886 RVA: 0x0018F650 File Offset: 0x0018D850
	public bool MeetsRequirements
	{
		get
		{
			if (this.Gear == null)
			{
				return false;
			}
			switch (this.Gear.GearModel.GearType)
			{
			case eGearType.Spirit:
				return (this.gear as SpiritInstance).CanEvolve;
			case eGearType.Equipment:
			case eGearType.Component:
				return (this.gear as ItemInstance).CanEvolve;
			default:
				DebugSystem.LogError("Unknown implementation of GearInstance in UpgradeBase!");
				return false;
			}
		}
	}

	// Token: 0x17000CAE RID: 3246
	// (get) Token: 0x06004DAF RID: 19887 RVA: 0x0018F6C0 File Offset: 0x0018D8C0
	public bool HasValidUpgrade
	{
		get
		{
			if (this.Gear == null)
			{
				return false;
			}
			switch (this.Gear.GearModel.GearType)
			{
			case eGearType.Spirit:
				return (this.gear as SpiritInstance).Model.HasEvolution;
			case eGearType.Equipment:
			case eGearType.Component:
				return (this.gear as ItemInstance).Model.HasEvolution;
			default:
				DebugSystem.LogError("Unknown implementation of GearInstance in UpgradeBase!");
				return false;
			}
		}
	}

	// Token: 0x17000CAF RID: 3247
	// (get) Token: 0x06004DB0 RID: 19888 RVA: 0x0018F73C File Offset: 0x0018D93C
	public GearInstance CurrentUpgradeRequirement
	{
		get
		{
			if (this.Gear == null)
			{
				return null;
			}
			switch (this.Gear.GearModel.GearType)
			{
			case eGearType.Spirit:
			{
				SpiritInstance spiritInstance = this.gear as SpiritInstance;
				return new SpiritInstance(spiritInstance.SpiritId, spiritInstance.Model.maxLevel);
			}
			case eGearType.Equipment:
			case eGearType.Component:
			{
				ItemInstance itemInstance = this.gear as ItemInstance;
				return new ItemInstance(itemInstance.Model, itemInstance.Model.maxPowerUpLevel);
			}
			default:
				DebugSystem.LogError("Unknown implementation of GearInstance in UpgradeBase!");
				return null;
			}
		}
	}

	// Token: 0x17000CB0 RID: 3248
	// (get) Token: 0x06004DB1 RID: 19889 RVA: 0x0018F7D0 File Offset: 0x0018D9D0
	public List<GearModel> UpgradeRequirements
	{
		get
		{
			if (this._upgradeRequirements == null)
			{
				this._upgradeRequirements = new List<GearModel>();
				if (this.Gear != null)
				{
					switch (this.Gear.GearModel.GearType)
					{
					case eGearType.Spirit:
					{
						SpiritInstance spiritInstance = this.Gear as SpiritInstance;
						this._upgradeRequirements.AddRange(spiritInstance.Model.itemIngredients);
						this._upgradeRequirements.AddRange(spiritInstance.Model.evolutionIngredients);
						break;
					}
					case eGearType.Equipment:
					case eGearType.Component:
					{
						ItemInstance itemInstance = this.Gear as ItemInstance;
						this._upgradeRequirements.AddRange(itemInstance.Model.evolutionIngredients);
						break;
					}
					default:
						DebugSystem.LogError("Unknown implementation of GearType for upgrading!");
						break;
					}
				}
			}
			return this._upgradeRequirements;
		}
	}

	// Token: 0x17000CB1 RID: 3249
	// (get) Token: 0x06004DB2 RID: 19890 RVA: 0x0018F8A0 File Offset: 0x0018DAA0
	public int UpgradeCost
	{
		get
		{
			if (this.Gear == null)
			{
				return 0;
			}
			switch (this.Gear.GearModel.GearType)
			{
			case eGearType.Spirit:
				return (this.gear as SpiritInstance).CostToEvolve();
			case eGearType.Equipment:
			case eGearType.Component:
				return (this.gear as ItemInstance).CostToEvolve();
			default:
				return 0;
			}
		}
	}

	// Token: 0x06004DB3 RID: 19891
	protected abstract void Render();

	// Token: 0x04005203 RID: 20995
	protected GearInstance gear;

	// Token: 0x04005204 RID: 20996
	private List<GearModel> _upgradeRequirements;
}
