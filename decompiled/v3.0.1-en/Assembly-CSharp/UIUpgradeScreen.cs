using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000789 RID: 1929
[Tutorial("Item Upgrade", null, null, false, -1, null)]
public class UIUpgradeScreen : UpgradeBase
{
	// Token: 0x0600386B RID: 14443 RVA: 0x0013EC6C File Offset: 0x0013CE6C
	public void Upgrade()
	{
		if (!base.MeetsRequirements || !base.HasValidUpgrade)
		{
			DebugSystem.LogError("Attempting to upgrade a Gear that can't be upgraded!");
			return;
		}
		this.screen.SetAllowBackAndClose(false);
		this.upgradeButton.isEnabled = false;
		switch (base.Gear.GearModel.GearType)
		{
		case eGearType.Spirit:
			this.UpgradeSpirit(base.Gear as SpiritInstance);
			break;
		case eGearType.Equipment:
		case eGearType.Component:
			this.UpgradeItem(base.Gear as ItemInstance);
			break;
		default:
			DebugSystem.LogError("Attempting to upgrade an unknown implementation of Gear!");
			break;
		}
		if (this.onUpgrading != null)
		{
			this.onUpgrading(base.Gear);
		}
	}

	// Token: 0x0600386C RID: 14444 RVA: 0x0013ED34 File Offset: 0x0013CF34
	protected override void Render()
	{
		if (base.Gear == null)
		{
			return;
		}
		this.titleLabel.text = base.Gear.GearModel.DisplayName;
		this.costLabel.LiteralText = base.UpgradeCost.ToString();
		if (GameStateManager.Instance.IsInHostileDungeon)
		{
			this.feedbackLabel.text = "ID_UI_NoUpgradeInDungeon";
		}
		else if (base.MeetsRequirements)
		{
			this.feedbackLabel.text = string.Empty;
			this.addSubtractContainer.SetActive(base.Gear.GearModel.GearType == eGearType.Component);
		}
		else
		{
			string str = base.Gear.GearModel.GearType.ToString().ToUpper();
			this.feedbackLabel.text = "ID_UI_" + str + "_UPGRADE_REQUIREMENTS_NEEDED";
			this.addSubtractContainer.SetActive(false);
		}
		this.upgradeButton.isEnabled = (base.MeetsRequirements && !GameStateManager.Instance.IsInHostileDungeon);
		if (base.MeetsRequirements && base.Gear.GearModel.GearType == eGearType.Component)
		{
			ItemModel model = (base.Gear as ItemInstance).Model;
			GameUtils.GetCurrentRecord().EquipmentRecord.MultiUpgrade(model, out this.items, out this.ingredients);
			this.UpdateMultiUpgradeUI();
		}
		this.RenderWidgets();
	}

	// Token: 0x0600386D RID: 14445 RVA: 0x0013EEAC File Offset: 0x0013D0AC
	private void Awake()
	{
		PlayerController playerController = PlayerManager.LocalPlayerController();
		this.itemInventoryComponent = playerController.gameObject.GetComponent<ItemInventoryComponent>();
		this.spiritInventoryComponent = playerController.gameObject.GetComponent<SpiritInventoryComponent>();
		this.blueprintWidget = Assets.Load<GameObject>("UIPrefabs/Recipes/BlueprintsRecipe_Widget");
		this.recipeWidget = Assets.Load<GameObject>("UIPrefabs/Recipes/UpgradeRecipe_Widget");
	}

	// Token: 0x0600386E RID: 14446 RVA: 0x0013EF04 File Offset: 0x0013D104
	private void OnDestroy()
	{
		Assets.Unload(this.blueprintWidget);
		Assets.Unload(this.recipeWidget);
	}

	// Token: 0x0600386F RID: 14447 RVA: 0x0013EF20 File Offset: 0x0013D120
	private void RenderWidgets()
	{
		this.CleanupWidgets();
		if (base.Gear.GearModel.GearType == eGearType.Spirit && (base.Gear as SpiritInstance).Model.HasBlueprints)
		{
			GameObject gameObject = NGUITools.AddChild(this.requirementsTable.gameObject, this.blueprintWidget);
			gameObject.GetComponent<UIBlueprintRequirements>().Gear = base.Gear;
			this.requirementWidgets.Add(gameObject);
		}
		GameObject gameObject2 = NGUITools.AddChild(this.requirementsTable.gameObject, this.recipeWidget);
		gameObject2.GetComponent<UIUpgradeRecipe>().Gear = base.Gear;
		this.requirementWidgets.Add(gameObject2);
	}

	// Token: 0x06003870 RID: 14448 RVA: 0x0013EFCC File Offset: 0x0013D1CC
	private void CleanupWidgets()
	{
		foreach (GameObject obj in this.requirementWidgets)
		{
			UnityEngine.Object.Destroy(obj);
		}
		this.requirementWidgets.Clear();
	}

	// Token: 0x06003871 RID: 14449 RVA: 0x0013F03C File Offset: 0x0013D23C
	private void UpgradeSpirit(SpiritInstance spirit)
	{
		DebugSystem.Log("Upgrading spirit: " + spirit.Model.GetName() + " ...", LogType.Log);
		this.spiritInventoryComponent.SpiritEvolveEvent += this.OnSpiritEvo;
		this.spiritInventoryComponent.ResponseFailureEvent += this.OnSpiritEvoFailed;
		this.spiritInventoryComponent.EvolveSpirit(spirit);
		EventManager.instance.Raise(new FuseOrPowerUpStartEvent());
	}

	// Token: 0x06003872 RID: 14450 RVA: 0x0013F0B4 File Offset: 0x0013D2B4
	private void OnSpiritEvo(SpiritInstance newSpirit)
	{
		DebugSystem.Log("Successful upgrade! New evolution: " + newSpirit.Model.GetName(), LogType.Log);
		this.spiritInventoryComponent.SpiritEvolveEvent -= this.OnSpiritEvo;
		this.spiritInventoryComponent.ResponseFailureEvent -= this.OnSpiritEvoFailed;
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_Spirit_Evolve, true);
		GameObject evoScreen = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/GachaMachine/UI_GachaReveal_Container", UIHierarchyHelper.eUIType.None, null, false);
		evoScreen.GetComponent<RelicRevealUI>().RevealSpirit(newSpirit, delegate
		{
			if (this == null)
			{
				return;
			}
			this.UpgradeComplete(true, newSpirit);
			evoScreen.GetComponent<RelicRevealUI>().Close();
		}, null, null, true, base.Gear as SpiritInstance);
	}

	// Token: 0x06003873 RID: 14451 RVA: 0x0013F180 File Offset: 0x0013D380
	private void OnSpiritEvoFailed()
	{
		DebugSystem.LogError("Spirit evolution has failed!");
		this.spiritInventoryComponent.SpiritEvolveEvent -= this.OnSpiritEvo;
		this.spiritInventoryComponent.ResponseFailureEvent -= this.OnSpiritEvoFailed;
		this.UpgradeComplete(false, base.Gear);
	}

	// Token: 0x06003874 RID: 14452 RVA: 0x0013F1D4 File Offset: 0x0013D3D4
	private void UpgradeItem(ItemInstance item)
	{
		if (item.Model.IsComponent && this.selectedNumber > 1)
		{
			UnityEngine.Debug.Log(string.Concat(new object[]
			{
				"Upgrading item: ",
				item.Model.GetName(),
				", number: ",
				this.selectedNumber
			}));
			List<ItemInstance> range = this.items.GetRange(0, this.selectedNumber);
			List<List<ItemInstance>> range2 = this.ingredients.GetRange(0, this.selectedNumber);
			this.itemInventoryComponent.MultiItemEvolveEvent += this.OnMultiItemEvo;
			this.itemInventoryComponent.ResponseFailureEvent += this.OnMultiItemEvoFailed;
			this.itemInventoryComponent.MultiUpgradeItem(range, range2);
			EventManager.instance.Raise(new FuseOrPowerUpStartEvent());
			EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.EvoButtonPressed));
		}
		else
		{
			DebugSystem.Log("Upgrading item: " + item.Model.GetName() + " ...", LogType.Log);
			this.itemInventoryComponent.ItemEvolveEvent += this.OnItemEvo;
			this.itemInventoryComponent.ResponseFailureEvent += this.OnItemEvoFailed;
			this.itemInventoryComponent.EvolveItem(item);
			EventManager.instance.Raise(new FuseOrPowerUpStartEvent());
			EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.EvoButtonPressed));
		}
	}

	// Token: 0x06003875 RID: 14453 RVA: 0x0013F338 File Offset: 0x0013D538
	private void OnItemEvo(ItemInstance newItem)
	{
		if (this == null)
		{
			return;
		}
		if (this.itemInventoryComponent != null)
		{
			this.itemInventoryComponent.ItemEvolveEvent -= this.OnItemEvo;
			this.itemInventoryComponent.ResponseFailureEvent -= this.OnItemEvoFailed;
		}
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_Spirit_Evolve, true);
		GameObject evoScreen = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/GachaMachine/UI_GachaReveal_Container", UIHierarchyHelper.eUIType.None, null, false);
		if (evoScreen != null)
		{
			evoScreen.GetComponent<RelicRevealUI>().RevealItem(newItem, delegate
			{
				if (this == null)
				{
					return;
				}
				this.UpgradeComplete(true, newItem);
				if (evoScreen != null)
				{
					evoScreen.GetComponent<RelicRevealUI>().Close();
				}
			}, null, null, true, base.Gear as ItemInstance);
		}
	}

	// Token: 0x06003876 RID: 14454 RVA: 0x0013F414 File Offset: 0x0013D614
	private void OnItemEvoFailed()
	{
		DebugSystem.LogError("Item evolution has failed!");
		this.itemInventoryComponent.ItemEvolveEvent -= this.OnItemEvo;
		this.itemInventoryComponent.ResponseFailureEvent -= this.OnItemEvoFailed;
		this.UpgradeComplete(false, base.Gear);
	}

	// Token: 0x06003877 RID: 14455 RVA: 0x0013F468 File Offset: 0x0013D668
	private void OnMultiItemEvo(List<ItemInstance> newItems)
	{
		if (newItems.Count <= 0)
		{
			return;
		}
		if (this.itemInventoryComponent != null)
		{
			this.itemInventoryComponent.MultiItemEvolveEvent -= this.OnMultiItemEvo;
			this.itemInventoryComponent.ResponseFailureEvent -= this.OnMultiItemEvoFailed;
		}
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_Spirit_Evolve, true);
		GameObject evoScreen = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/GachaMachine/UI_GachaReveal_Container", UIHierarchyHelper.eUIType.None, null, false);
		if (evoScreen != null)
		{
			evoScreen.GetComponent<RelicRevealUI>().RevealItem(newItems[0], delegate
			{
				if (this == null)
				{
					return;
				}
				this.UpgradeComplete(true, newItems[0]);
				if (evoScreen != null)
				{
					evoScreen.GetComponent<RelicRevealUI>().Close();
				}
			}, null, null, true, base.Gear as ItemInstance);
		}
	}

	// Token: 0x06003878 RID: 14456 RVA: 0x0013F550 File Offset: 0x0013D750
	private void OnMultiItemEvoFailed()
	{
		DebugSystem.LogError("Multi item evolution has failed!");
		this.itemInventoryComponent.MultiItemEvolveEvent -= this.OnMultiItemEvo;
		this.itemInventoryComponent.ResponseFailureEvent -= this.OnMultiItemEvoFailed;
	}

	// Token: 0x06003879 RID: 14457 RVA: 0x0013F598 File Offset: 0x0013D798
	private void UpgradeComplete(bool success, GearInstance newGear)
	{
		if (this.onUpgraded != null)
		{
			this.onUpgraded(success, newGear);
		}
		if (this.screen != null)
		{
			this.screen.SetAllowBackAndClose(true);
			this.screen.Close();
		}
	}

	// Token: 0x0600387A RID: 14458 RVA: 0x0013F5E8 File Offset: 0x0013D7E8
	private void UpdateMultiUpgradeUI()
	{
		if (this.items == null || this.items.Count <= 0)
		{
			this.addSubtractContainer.SetActive(false);
			return;
		}
		if (this.items.Count <= 1)
		{
			this.quantityLabel.LiteralText = this.selectedNumber.ToString();
			this.quantityLabel.color = GlobalUIData.Instance.genericGrey;
			this.addBtn.isEnabled = false;
			this.subtractBtn.isEnabled = false;
			this.clearBtn.isEnabled = false;
			this.maxBtn.isEnabled = false;
			return;
		}
		this.addSubtractContainer.SetActive(true);
		this.addBtn.isEnabled = (this.selectedNumber + 1 <= this.items.Count);
		this.subtractBtn.isEnabled = (this.selectedNumber > 1);
		this.quantityLabel.LiteralText = this.selectedNumber.ToString();
		this.quantityLabel.color = Color.white;
		this.clearBtn.isEnabled = true;
		this.maxBtn.isEnabled = true;
		this.costLabel.LiteralText = (base.UpgradeCost * this.selectedNumber).ToString();
		for (int i = 0; i < this.requirementWidgets.Count; i++)
		{
			this.requirementWidgets[i].GetComponent<UIUpgradeRecipe>().UpgradeMultiEvoNumber(this.selectedNumber);
		}
	}

	// Token: 0x0600387B RID: 14459 RVA: 0x0013F764 File Offset: 0x0013D964
	public void OnClearBtnClick()
	{
		this.selectedNumber = 1;
		this.UpdateMultiUpgradeUI();
	}

	// Token: 0x0600387C RID: 14460 RVA: 0x0013F774 File Offset: 0x0013D974
	public void OnMaxBtnClick()
	{
		this.selectedNumber = this.items.Count;
		this.UpdateMultiUpgradeUI();
	}

	// Token: 0x0600387D RID: 14461 RVA: 0x0013F790 File Offset: 0x0013D990
	public void OnAddBtnClick()
	{
		this.selectedNumber++;
		this.UpdateMultiUpgradeUI();
	}

	// Token: 0x0600387E RID: 14462 RVA: 0x0013F7A8 File Offset: 0x0013D9A8
	public void OnSubtractBtnClick()
	{
		this.selectedNumber--;
		this.UpdateMultiUpgradeUI();
	}

	// Token: 0x0400416A RID: 16746
	public UILabel titleLabel;

	// Token: 0x0400416B RID: 16747
	public UILabel feedbackLabel;

	// Token: 0x0400416C RID: 16748
	public UILabel costLabel;

	// Token: 0x0400416D RID: 16749
	[Tutorial("Upgrade Button", null, null, true, -1, null)]
	public UIButton upgradeButton;

	// Token: 0x0400416E RID: 16750
	public UITable requirementsTable;

	// Token: 0x0400416F RID: 16751
	public FusionScreenUI screen;

	// Token: 0x04004170 RID: 16752
	public GameObject addSubtractContainer;

	// Token: 0x04004171 RID: 16753
	public UIButton addBtn;

	// Token: 0x04004172 RID: 16754
	public UIButton subtractBtn;

	// Token: 0x04004173 RID: 16755
	public UIButton clearBtn;

	// Token: 0x04004174 RID: 16756
	public UIButton maxBtn;

	// Token: 0x04004175 RID: 16757
	public UILabel quantityLabel;

	// Token: 0x04004176 RID: 16758
	public System.Action<GearInstance> onUpgrading;

	// Token: 0x04004177 RID: 16759
	public System.Action<bool, GearInstance> onUpgraded;

	// Token: 0x04004178 RID: 16760
	private List<GameObject> requirementWidgets = new List<GameObject>();

	// Token: 0x04004179 RID: 16761
	private GameObject blueprintWidget;

	// Token: 0x0400417A RID: 16762
	private GameObject recipeWidget;

	// Token: 0x0400417B RID: 16763
	private SpiritInventoryComponent spiritInventoryComponent;

	// Token: 0x0400417C RID: 16764
	private ItemInventoryComponent itemInventoryComponent;

	// Token: 0x0400417D RID: 16765
	private List<ItemInstance> items = new List<ItemInstance>();

	// Token: 0x0400417E RID: 16766
	private List<List<ItemInstance>> ingredients = new List<List<ItemInstance>>();

	// Token: 0x0400417F RID: 16767
	private int selectedNumber = 1;
}
