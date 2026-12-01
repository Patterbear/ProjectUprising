using System;
using UnityEngine;

// Token: 0x02000788 RID: 1928
public class UIRequirementItem : MonoBehaviour
{
	// Token: 0x06003863 RID: 14435 RVA: 0x0013E918 File Offset: 0x0013CB18
	private void Awake()
	{
		this.itemInventory = PlayerManager.LocalPlayerController().ItemInventory;
		this.spiritInventory = PlayerManager.LocalPlayerController().SpiritInventory;
	}

	// Token: 0x06003864 RID: 14436 RVA: 0x0013E948 File Offset: 0x0013CB48
	public void SetupRecipe(GearModel gear, int total, GearInstance source)
	{
		int owned = this.GetOwned(gear, source);
		bool flag = owned >= total;
		this.itemIcon.SetGearInstance(this.CreateGearInstance(gear), true, flag, true);
		this.completeIcon.gameObject.SetActive(flag);
		this.feedbackLabel.color = ((!flag) ? GlobalUIData.Instance.genericRed : GlobalUIData.Instance.genericGreen);
		this.feedbackLabel.LiteralText = ((!flag) ? (owned + "/" + total) : total.ToString());
	}

	// Token: 0x06003865 RID: 14437 RVA: 0x0013E9EC File Offset: 0x0013CBEC
	public void SetupRecipe(GearInstance instance)
	{
		this.itemIcon.SetGearInstance(instance, true, true, true);
		this.feedbackLabel.color = ((!GearUtils.IsMaxLevel(instance)) ? GlobalUIData.Instance.genericRed : GlobalUIData.Instance.genericGreen);
		this.feedbackLabel.text = ((instance.GearModel.GearType != eGearType.Component) ? "ID_UI_MAX" : "1");
		this.completeIcon.gameObject.SetActive(this.IsMaxLevel(instance));
	}

	// Token: 0x06003866 RID: 14438 RVA: 0x0013EA7C File Offset: 0x0013CC7C
	public void SetupResult(GearInstance result, bool meetRequirement = false)
	{
		this.itemIcon.SetGearInstance(result, true, true, false);
		if (meetRequirement)
		{
			this.feedbackLabel.alpha = 1f;
			this.feedbackLabel.color = GlobalUIData.Instance.genericGreen;
			this.feedbackLabel.text = "1";
		}
		else
		{
			this.feedbackLabel.alpha = 0f;
			this.feedbackLabel.color = GlobalUIData.Instance.genericRed;
		}
		this.completeIcon.gameObject.SetActive(false);
	}

	// Token: 0x06003867 RID: 14439 RVA: 0x0013EB10 File Offset: 0x0013CD10
	private bool IsMaxLevel(GearInstance gear)
	{
		switch (gear.GearModel.GearType)
		{
		case eGearType.Spirit:
			return (gear as SpiritInstance).IsMaxLevel;
		case eGearType.Equipment:
		case eGearType.Component:
			return (gear as ItemInstance).IsMaxLevel;
		default:
			DebugSystem.LogError("Unknown implementation of GearModel for UIRequirementItem!");
			return false;
		}
	}

	// Token: 0x06003868 RID: 14440 RVA: 0x0013EB64 File Offset: 0x0013CD64
	private int GetOwned(GearModel gear, GearInstance source)
	{
		int num = (gear.GetId() != source.GearModel.GetId()) ? 0 : -1;
		switch (gear.GearType)
		{
		case eGearType.Spirit:
			return this.spiritInventory.GetTotalByModel(gear as SpiritModel) + num;
		case eGearType.Equipment:
		case eGearType.Component:
			return this.itemInventory.GetTotalByModel(gear as ItemModel) + num;
		default:
			DebugSystem.LogError("Unknown implementation of GearModel for UIRequirementItem!");
			return 0;
		}
	}

	// Token: 0x06003869 RID: 14441 RVA: 0x0013EBE0 File Offset: 0x0013CDE0
	private GearInstance CreateGearInstance(GearModel gear)
	{
		switch (gear.GearType)
		{
		case eGearType.Spirit:
			return new SpiritInstance(gear as SpiritModel);
		case eGearType.Equipment:
		case eGearType.Component:
			return new ItemInstance(gear as ItemModel);
		default:
			DebugSystem.LogError("Unknown implementation of GearModel for UIRequirementItem!");
			return null;
		}
	}

	// Token: 0x04004165 RID: 16741
	public BaseItemIcon itemIcon;

	// Token: 0x04004166 RID: 16742
	public UILabel feedbackLabel;

	// Token: 0x04004167 RID: 16743
	public UISprite completeIcon;

	// Token: 0x04004168 RID: 16744
	private ItemInventoryComponent itemInventory;

	// Token: 0x04004169 RID: 16745
	private SpiritInventoryComponent spiritInventory;
}
