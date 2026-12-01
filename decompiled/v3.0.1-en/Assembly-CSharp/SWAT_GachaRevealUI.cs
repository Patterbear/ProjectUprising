using System;
using UnityEngine;

// Token: 0x02000756 RID: 1878
public class SWAT_GachaRevealUI : RelicRevealUI
{
	// Token: 0x060036E5 RID: 14053 RVA: 0x00134FE4 File Offset: 0x001331E4
	protected override void DerivedSetupGearInstance(GearInstance instance)
	{
		this.uniqueCrewContainer.SetActive(false);
		this.normalCrewContainer.SetActive(false);
		this.gearContainer.SetActive(false);
		if (instance is SpiritInstance)
		{
			SpiritInstance spiritInstance = instance as SpiritInstance;
			if (spiritInstance.Model.unique)
			{
				this.uniqueCrewContainer.SetActive(true);
			}
			else
			{
				this.normalCrewContainer.SetActive(true);
			}
			SWAT_CrewRevealIcons componentInChildren = base.GetComponentInChildren<SWAT_CrewRevealIcons>();
			if (componentInChildren != null)
			{
				componentInChildren.SetIcons(spiritInstance);
			}
		}
		else
		{
			ItemInstance itemInstance = instance as ItemInstance;
			if (!itemInstance.Model.IsComponent)
			{
				this.gearContainer.SetActive(true);
				UIItemComparison component = this.gearContainer.GetComponent<UIItemComparison>();
				if (component != null)
				{
					ItemInstance equippedItemBySlot = CharacterManager.Instance.CurrentCharacter.EquipmentRecord.GetEquippedItemBySlot(itemInstance.Model.slot);
					component.SetItem(itemInstance, equippedItemBySlot);
				}
			}
		}
	}

	// Token: 0x04003F99 RID: 16281
	public GameObject uniqueCrewContainer;

	// Token: 0x04003F9A RID: 16282
	public GameObject normalCrewContainer;

	// Token: 0x04003F9B RID: 16283
	public GameObject gearContainer;
}
