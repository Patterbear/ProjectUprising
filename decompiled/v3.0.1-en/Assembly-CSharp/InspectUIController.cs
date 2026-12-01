using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009D2 RID: 2514
public class InspectUIController : FusionScreenUI
{
	// Token: 0x06004CAA RID: 19626 RVA: 0x0018A254 File Offset: 0x00188454
	public void SetCharacter(CharacterRecord character)
	{
		this.character3D = UIScene.LoadScene(false);
		this.rotation.scene = this.character3D;
		this.character3D.SetLocator(this.locator);
		this.character3D.PlaceBehindNewUI();
		this.itemSlots.MainDisplayMode = eGearDisplayMode.InspectScreen;
		TitleManager manager = Hub.Instance.GetManager<TitleManager>();
		TitleData titleData = manager.FindTitle(character.GeneralRecord.currentTitleId);
		this.characterName.LiteralText = UIUtils.GetFormattedTitle(titleData, character.GeneralRecord.name, UIUtils.titleColor, Color.white, false);
		this.itemSlots.SetCharacter(character);
		this.heroStats.SetStatSource(character.GeneralRecord, new RemotePlayerStats(character));
		for (int i = character.AbilitiesRecord.NumAbilitySlots - 1; i >= 0; i--)
		{
			AbilityModel model = character.AbilitiesRecord.GetAbilityModelInSlot((eSlotNumber)i);
			if (model != null)
			{
				AbilityGearController abilityGearController = this.abilities.Find((AbilityGearController c) => c.slot == model.slotNumber);
				if (abilityGearController != null)
				{
					abilityGearController.SetGearInstance(new AbilityInstance(model));
				}
			}
		}
		this.character3D.InitializePlayer(character, InventoryPlayerUIController.eAnimatorControllerType.Inventory, true);
	}

	// Token: 0x06004CAB RID: 19627 RVA: 0x0018A3A0 File Offset: 0x001885A0
	protected override void OnDestroy()
	{
		base.OnDestroy();
		this.character3D.Destroy();
	}

	// Token: 0x04005153 RID: 20819
	public UILabel characterName;

	// Token: 0x04005154 RID: 20820
	public InventoryEquipSlotsController itemSlots;

	// Token: 0x04005155 RID: 20821
	public HeroStatsUIController heroStats;

	// Token: 0x04005156 RID: 20822
	public UIWidget locator;

	// Token: 0x04005157 RID: 20823
	public RotateCharacter rotation;

	// Token: 0x04005158 RID: 20824
	public List<AbilityGearController> abilities;

	// Token: 0x04005159 RID: 20825
	private UIScene character3D;
}
