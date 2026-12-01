using System;
using UnityEngine;

// Token: 0x02000584 RID: 1412
public static class ItemExtensions
{
	// Token: 0x06002DA7 RID: 11687 RVA: 0x00108B8C File Offset: 0x00106D8C
	private static GlobalUIData.RarityData GetRarityData(eItemRarity rarity)
	{
		if (rarity >= eItemRarity.Common && rarity < (eItemRarity)GlobalUIData.Instance.rarityData.Count)
		{
			return GlobalUIData.Instance.rarityData[(int)rarity];
		}
		return null;
	}

	// Token: 0x06002DA8 RID: 11688 RVA: 0x00108BCC File Offset: 0x00106DCC
	public static Color GetColor(this eItemRarity rarity)
	{
		GlobalUIData.RarityData rarityData = ItemExtensions.GetRarityData(rarity);
		return (rarityData == null) ? Color.white : rarityData.lootColor;
	}

	// Token: 0x06002DA9 RID: 11689 RVA: 0x00108BF8 File Offset: 0x00106DF8
	public static string GetFrameName(this eItemRarity rarity)
	{
		GlobalUIData.RarityData rarityData = ItemExtensions.GetRarityData(rarity);
		return (rarityData == null) ? "Frame_ItemWhite" : rarityData.frameName;
	}

	// Token: 0x06002DAA RID: 11690 RVA: 0x00108C24 File Offset: 0x00106E24
	public static string GetLabel(this eItemRarity rarity)
	{
		GlobalUIData.RarityData rarityData = ItemExtensions.GetRarityData(rarity);
		return (rarityData == null) ? string.Empty : string.Format("ID_UI_ITEM_RARITY_{0}", (int)rarity);
	}

	// Token: 0x06002DAB RID: 11691 RVA: 0x00108C58 File Offset: 0x00106E58
	public static void GetVFXPrefabNames(this eItemRarity rarity, out string starVFX, out string celebrationVFX)
	{
		GlobalUIData.RarityData rarityData = ItemExtensions.GetRarityData(rarity);
		string arg = (rarityData == null) ? "Grey" : rarityData.vfxPrefabSpecifier;
		starVFX = string.Format("Bundles/VFX/FX_SWAT_UI/SW_FX_UI_Star_{0}", arg);
		celebrationVFX = string.Format("Bundles/VFX/FX_SWAT_UI/SW_FX_UI_EvoStarsCelebration_{0}", arg);
	}

	// Token: 0x06002DAC RID: 11692 RVA: 0x00108CA0 File Offset: 0x00106EA0
	public static float GetHaloHeight(this eItemRarity rarity)
	{
		GlobalUIData.RarityData rarityData = ItemExtensions.GetRarityData(rarity);
		return (rarityData == null) ? 1f : rarityData.haloHeight;
	}

	// Token: 0x06002DAD RID: 11693 RVA: 0x00108CCC File Offset: 0x00106ECC
	public static bool UseCustomSettings(this eItemRarity rarity)
	{
		GlobalUIData.RarityData rarityData = ItemExtensions.GetRarityData(rarity);
		return rarityData != null && rarityData.useCustomSettings;
	}

	// Token: 0x06002DAE RID: 11694 RVA: 0x00108CF4 File Offset: 0x00106EF4
	public static string GetFullStarSpriteName(this eItemRarity rarity)
	{
		GlobalUIData.RarityData rarityData = ItemExtensions.GetRarityData(rarity);
		return (rarityData == null || !rarityData.useCustomSettings || string.IsNullOrEmpty(rarityData.customStarSpriteName)) ? "SWK_Icon_RarityStar_Full" : rarityData.customStarSpriteName;
	}

	// Token: 0x06002DAF RID: 11695 RVA: 0x00108D3C File Offset: 0x00106F3C
	public static string GetItemFrameSpriteName(this eItemRarity rarity)
	{
		GlobalUIData.RarityData rarityData = ItemExtensions.GetRarityData(rarity);
		return (rarityData == null || !rarityData.useCustomSettings || string.IsNullOrEmpty(rarityData.customItemFrameSpriteName)) ? "SWK_Frame_Gear" : rarityData.customItemFrameSpriteName;
	}

	// Token: 0x06002DB0 RID: 11696 RVA: 0x00108D84 File Offset: 0x00106F84
	public static string GetComponentFrameSpriteName(this eItemRarity rarity)
	{
		GlobalUIData.RarityData rarityData = ItemExtensions.GetRarityData(rarity);
		return (rarityData == null || !rarityData.useCustomSettings || string.IsNullOrEmpty(rarityData.customComponentFrameSpriteName)) ? "SWK_Frame_Gear" : rarityData.customComponentFrameSpriteName;
	}

	// Token: 0x06002DB1 RID: 11697 RVA: 0x00108DCC File Offset: 0x00106FCC
	public static string GetStackedFrameSpriteName(this eItemRarity rarity)
	{
		GlobalUIData.RarityData rarityData = ItemExtensions.GetRarityData(rarity);
		return (rarityData == null || !rarityData.useCustomSettings || string.IsNullOrEmpty(rarityData.customStackedFrameSpriteName)) ? "SWK_Frame_Stacking" : rarityData.customStackedFrameSpriteName;
	}

	// Token: 0x06002DB2 RID: 11698 RVA: 0x00108E14 File Offset: 0x00107014
	public static void AssignLabelGradient(eItemRarity rarity, UILabel label)
	{
		if (label == null)
		{
			return;
		}
		GlobalUIData.RarityData rarityData = ItemExtensions.GetRarityData(rarity);
		bool flag = rarityData != null && rarityData.useCustomSettings;
		label.applyGradient = flag;
		if (flag)
		{
			label.gradientBottom = rarityData.customLabelGradientBottom;
			label.gradientTop = rarityData.customLabelGradientTop;
		}
		else
		{
			label.color = rarityData.lootColor;
		}
	}

	// Token: 0x06002DB3 RID: 11699 RVA: 0x00108E7C File Offset: 0x0010707C
	public static string GetTexturePath(this eItemSlot slot)
	{
		switch (slot)
		{
		case eItemSlot.Chest:
			return "Bundles/UI/UI_Equipment/SWK_Icon_SlotTorso";
		case eItemSlot.Leg:
			return "Bundles/UI/UI_Equipment/SWK_Icon_SlotLegs";
		case eItemSlot.Glove:
			return "Bundles/UI/UI_Equipment/SWK_Icon_SlotHands";
		case eItemSlot.Helm:
			return "Bundles/UI/UI_Equipment/SWK_Icon_SlotHead";
		case eItemSlot.Weapon:
			return "Bundles/UI/UI_Equipment/SWK_Icon_SlotWeapon";
		case eItemSlot.Utility:
			return "Bundles/UI/UI_Equipment/SWK_Icon_SlotBackpack";
		}
		return string.Empty;
	}
}
