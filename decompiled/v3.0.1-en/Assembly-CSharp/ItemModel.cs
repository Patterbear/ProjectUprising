using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000586 RID: 1414
[Serializable]
public class ItemModel : GearModel
{
	// Token: 0x17000672 RID: 1650
	// (get) Token: 0x06002DB7 RID: 11703 RVA: 0x00108FA0 File Offset: 0x001071A0
	// (set) Token: 0x06002DB8 RID: 11704 RVA: 0x00108FB4 File Offset: 0x001071B4
	[Parameter("Salvage Result", "Fuse/Evo")]
	public SalvageModel salvageResult
	{
		get
		{
			return ModelCatalog<SalvageModel>.GetCatalog().GetModel(this.salvageResultModelID);
		}
		set
		{
			this.salvageResultModelID = ((!(value != null)) ? 0 : value.id);
		}
	}

	// Token: 0x17000673 RID: 1651
	// (get) Token: 0x06002DB9 RID: 11705 RVA: 0x00108FD4 File Offset: 0x001071D4
	[Parameter("Auto-Attack", "Abilities")]
	public AutoAttackSetModel autoAttackSet
	{
		get
		{
			if (this.autoAttackSetRef != null && !string.IsNullOrEmpty(this.autoAttackSetRef.fileName))
			{
				return (AutoAttackSetModel)this.autoAttackSetRef.LoadByType(typeof(AutoAttackSetModel));
			}
			return null;
		}
	}

	// Token: 0x17000674 RID: 1652
	// (get) Token: 0x06002DBA RID: 11706 RVA: 0x00109020 File Offset: 0x00107220
	public override string TexturePath
	{
		get
		{
			if (this.itemType == eItemType.Equipment || this.itemType == eItemType.Fragment)
			{
				if (this.itemArt != null)
				{
					return this.GetTexturePathForGender(CharacterManager.Instance.CurrentCharacter.GeneralRecord.gender);
				}
				return null;
			}
			else
			{
				if (this.icon == null)
				{
					return null;
				}
				if (this.iconLarge != null)
				{
					return this.iconLarge.fileName;
				}
				return this.icon.fileName;
			}
		}
	}

	// Token: 0x17000675 RID: 1653
	// (get) Token: 0x06002DBB RID: 11707 RVA: 0x001090A4 File Offset: 0x001072A4
	public string LargeTexturePath
	{
		get
		{
			if (this.iconLarge != null)
			{
				return this.iconLarge.fileName;
			}
			return null;
		}
	}

	// Token: 0x17000676 RID: 1654
	// (get) Token: 0x06002DBC RID: 11708 RVA: 0x001090C0 File Offset: 0x001072C0
	public override string DefaultSpriteName
	{
		get
		{
			if (this.itemType != eItemType.Equipment && this.itemType != eItemType.Fragment)
			{
				return string.Empty;
			}
			if (this.itemArt != null)
			{
				return this.itemArt.slot.GetDefaultSpriteName();
			}
			return string.Empty;
		}
	}

	// Token: 0x17000677 RID: 1655
	// (get) Token: 0x06002DBD RID: 11709 RVA: 0x00109114 File Offset: 0x00107314
	public override bool HasEvolution
	{
		get
		{
			return this.evolutionResult != null;
		}
	}

	// Token: 0x17000678 RID: 1656
	// (get) Token: 0x06002DBE RID: 11710 RVA: 0x00109124 File Offset: 0x00107324
	public int MaxEvoRarity
	{
		get
		{
			if (this.evolutionResult == null)
			{
				return (int)this.rarity;
			}
			return this.evolutionResult.MaxEvoRarity;
		}
	}

	// Token: 0x17000679 RID: 1657
	// (get) Token: 0x06002DBF RID: 11711 RVA: 0x0010914C File Offset: 0x0010734C
	public int DisplayRarity
	{
		get
		{
			return (int)(this.rarity + 1);
		}
	}

	// Token: 0x1700067A RID: 1658
	// (get) Token: 0x06002DC0 RID: 11712 RVA: 0x00109158 File Offset: 0x00107358
	public Color TierColor
	{
		get
		{
			if (this.isSpecialTier)
			{
				return GlobalUIData.Instance.specialTierColor;
			}
			return GlobalUIData.Instance.GetTierColor(this.tier);
		}
	}

	// Token: 0x1700067B RID: 1659
	// (get) Token: 0x06002DC1 RID: 11713 RVA: 0x0010918C File Offset: 0x0010738C
	public Color AlternativeTierColor
	{
		get
		{
			if (this.isSpecialTier)
			{
				return GlobalUIData.Instance.alternativeSpecialTierColor;
			}
			return GlobalUIData.Instance.GetAlternativeTierColor(this.tier);
		}
	}

	// Token: 0x1700067C RID: 1660
	// (get) Token: 0x06002DC2 RID: 11714 RVA: 0x001091C0 File Offset: 0x001073C0
	public override eGearType GearType
	{
		get
		{
			return (!this.IsComponent) ? eGearType.Equipment : eGearType.Component;
		}
	}

	// Token: 0x1700067D RID: 1661
	// (get) Token: 0x06002DC3 RID: 11715 RVA: 0x001091D4 File Offset: 0x001073D4
	public bool IsGem
	{
		get
		{
			return this.itemType == eItemType.Gem;
		}
	}

	// Token: 0x1700067E RID: 1662
	// (get) Token: 0x06002DC4 RID: 11716 RVA: 0x001091E0 File Offset: 0x001073E0
	public bool IsMaterial
	{
		get
		{
			return this.itemType == eItemType.Material;
		}
	}

	// Token: 0x1700067F RID: 1663
	// (get) Token: 0x06002DC5 RID: 11717 RVA: 0x001091EC File Offset: 0x001073EC
	public bool IsEquipment
	{
		get
		{
			return this.itemType == eItemType.Equipment;
		}
	}

	// Token: 0x17000680 RID: 1664
	// (get) Token: 0x06002DC6 RID: 11718 RVA: 0x001091F8 File Offset: 0x001073F8
	public bool IsFragment
	{
		get
		{
			return this.itemType == eItemType.Fragment;
		}
	}

	// Token: 0x17000681 RID: 1665
	// (get) Token: 0x06002DC7 RID: 11719 RVA: 0x00109204 File Offset: 0x00107404
	public bool IsComponent
	{
		get
		{
			return this.IsMaterial || this.IsGem || this.IsFragment;
		}
	}

	// Token: 0x17000682 RID: 1666
	// (get) Token: 0x06002DC8 RID: 11720 RVA: 0x00109228 File Offset: 0x00107428
	public override string DisplayName
	{
		get
		{
			return this.displayName;
		}
	}

	// Token: 0x17000683 RID: 1667
	// (get) Token: 0x06002DC9 RID: 11721 RVA: 0x00109230 File Offset: 0x00107430
	public override bool Sellable
	{
		get
		{
			return !this.cantSell;
		}
	}

	// Token: 0x17000684 RID: 1668
	// (get) Token: 0x06002DCA RID: 11722 RVA: 0x0010923C File Offset: 0x0010743C
	public override bool Salvageable
	{
		get
		{
			return this.salvageResultModelID != 0;
		}
	}

	// Token: 0x06002DCB RID: 11723 RVA: 0x0010924C File Offset: 0x0010744C
	public string GetTexturePathForGender(eGender gender)
	{
		if (this.IsMaterial || this.IsGem)
		{
			return this.TexturePath;
		}
		return this.itemArt.GetIconPathForGender(gender);
	}

	// Token: 0x06002DCC RID: 11724 RVA: 0x00109284 File Offset: 0x00107484
	public override string GetName()
	{
		return this.itemName;
	}

	// Token: 0x06002DCD RID: 11725 RVA: 0x0010928C File Offset: 0x0010748C
	public override void SetName(string newName)
	{
		if (this.itemName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.itemName = newName;
	}

	// Token: 0x06002DCE RID: 11726 RVA: 0x001092AC File Offset: 0x001074AC
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002DCF RID: 11727 RVA: 0x001092B4 File Offset: 0x001074B4
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x06002DD0 RID: 11728 RVA: 0x001092D0 File Offset: 0x001074D0
	public int CostToEvolve()
	{
		if (this.evoCost == -1)
		{
			int num = 0;
			foreach (ItemModel itemModel in this.evolutionIngredients)
			{
				num += itemModel.feedPriceConstant;
			}
			return num;
		}
		return this.evoCost;
	}

	// Token: 0x06002DD1 RID: 11729 RVA: 0x00109350 File Offset: 0x00107550
	public bool isClassFit(eClass inClass)
	{
		return this.classRequirement == (eClass)0 || ((inClass & this.classRequirement) > (eClass)0 && this.itemArt != null && (inClass & this.itemArt.availableClass) > (eClass)0);
	}

	// Token: 0x06002DD2 RID: 11730 RVA: 0x001093A0 File Offset: 0x001075A0
	public string GetClassString()
	{
		foreach (object obj in Enum.GetValues(typeof(eClass)))
		{
			eClass eClass = (eClass)((int)obj);
			if (eClass != eClass.Invalid && (this.classRequirement & eClass) > (eClass)0)
			{
				return eClass.ToString();
			}
		}
		return string.Empty;
	}

	// Token: 0x06002DD3 RID: 11731 RVA: 0x00109444 File Offset: 0x00107644
	public List<ItemTagModel> GetAllItemTags()
	{
		if (this.Salvageable && this.salvageTags != null && this.salvageTags.Count > 0)
		{
			List<ItemTagModel> list = new List<ItemTagModel>(this.itemTags);
			list.AddRange(this.salvageTags);
			return list;
		}
		return this.itemTags;
	}

	// Token: 0x06002DD4 RID: 11732 RVA: 0x00109498 File Offset: 0x00107698
	public override OrderedHashtable GetServerData()
	{
		OrderedHashtable serverData = base.GetServerData();
		List<ItemAffixModel> list = this.FindAllowedAffixes();
		ArrayList arrayList = new ArrayList();
		foreach (ItemAffixModel itemAffixModel in list)
		{
			arrayList.Add(itemAffixModel.GetId());
		}
		serverData["itemType"] = this.itemType;
		serverData["allowedAffixes"] = arrayList;
		serverData["curveId"] = ((!(this.xpCurve == null)) ? this.xpCurve.GetId() : 0);
		serverData["evolutionResult"] = ((!(this.evolutionResult == null)) ? this.evolutionResult.GetId() : 0);
		serverData["salvageResult"] = this.salvageResultModelID;
		ArrayList arrayList2 = new ArrayList();
		foreach (ItemModel itemModel in this.evolutionIngredients)
		{
			if (itemModel == null)
			{
				Debug.LogError("The item has invalid ingredient: " + this.itemName);
				break;
			}
			arrayList2.Add(itemModel.GetId());
		}
		serverData["evolutionIngredients"] = arrayList2;
		ArrayList arrayList3 = new ArrayList();
		foreach (StatModifierModel statModifierModel in this.statModifiers)
		{
			Hashtable hashtable = new Hashtable();
			hashtable["affectedStat"] = statModifierModel.affectedStat;
			hashtable["combinationType"] = statModifierModel.combinationType;
			hashtable["parameter"] = statModifierModel.parameter;
			hashtable["amount"] = statModifierModel.amountFormula.Formula;
			arrayList3.Add(hashtable);
		}
		serverData["statModifiers"] = arrayList3;
		return serverData;
	}

	// Token: 0x06002DD5 RID: 11733 RVA: 0x00109730 File Offset: 0x00107930
	public List<ItemAffixModel> FindAllowedAffixes()
	{
		List<ItemAffixModel> list = new List<ItemAffixModel>();
		foreach (ItemAffixModel itemAffixModel in ItemAffixCatalog.Instance.LoadAndGetAllModels())
		{
			bool flag = itemAffixModel.requirements.Count == 0;
			foreach (LootListFilter lootListFilter in itemAffixModel.requirements)
			{
				flag = (flag || lootListFilter.TestItem(this));
				if (flag)
				{
					break;
				}
			}
			if (flag)
			{
				list.Add(itemAffixModel);
			}
		}
		return list;
	}

	// Token: 0x06002DD6 RID: 11734 RVA: 0x00109824 File Offset: 0x00107A24
	public ItemInstance MakeRandomItemInstance(int dungeonLevel)
	{
		int num = this.numberOfAffixes;
		ArrayList arrayList = new ArrayList();
		List<ItemAffixModel> list = new List<ItemAffixModel>();
		List<ItemAffixModel> list2 = this.FilterAllowedAffixes(this, num, list);
		while (list2.Count > 0 && num > 0)
		{
			ItemAffixModel itemAffixModel = this.ChooseAffixFromList(list2);
			num -= itemAffixModel.affixBudgetCost;
			arrayList.Add(itemAffixModel.id);
			if (itemAffixModel.isUnique)
			{
				list.Add(itemAffixModel);
			}
			list2 = this.FilterAllowedAffixes(this, num, list);
		}
		return new ItemInstance(this.id, this.rarity, arrayList)
		{
			UID = SecureCharacterRecordEntry.GetNextUID()
		};
	}

	// Token: 0x06002DD7 RID: 11735 RVA: 0x001098CC File Offset: 0x00107ACC
	public void SetupRarityFrame(UISprite rarityFrame)
	{
		BaseItemIcon.SetupRarityFrame(rarityFrame, this.rarity, (!this.IsComponent) ? BaseItemIcon.eFrameType.Default : BaseItemIcon.eFrameType.Component);
	}

	// Token: 0x06002DD8 RID: 11736 RVA: 0x001098EC File Offset: 0x00107AEC
	public void SetupStarSprite(UISprite star)
	{
		BaseItemIcon.SetupStarSprite(star, this.rarity);
	}

	// Token: 0x06002DD9 RID: 11737 RVA: 0x001098FC File Offset: 0x00107AFC
	public override bool MatchesFilter(uint filter)
	{
		return base.MatchesFilter(filter) && (((filter & 4U) != 0U && this.IsGem) || ((filter & 1U) != 0U && this.IsEquipment) || ((filter & 2U) != 0U && this.IsMaterial) || ((filter & 8U) != 0U && this.IsFragment)) && ((filter & 1073741824U) == 0U || this.Salvageable);
	}

	// Token: 0x06002DDA RID: 11738 RVA: 0x0010997C File Offset: 0x00107B7C
	private List<ItemAffixModel> FilterAllowedAffixes(ItemModel chosenItem, int affixBudget, List<ItemAffixModel> ignoredAffixes)
	{
		List<ItemAffixModel> list = new List<ItemAffixModel>();
		float num = 0f;
		foreach (ItemAffixModel itemAffixModel in ItemAffixCatalog.Instance.LoadAndGetAllModels())
		{
			if (itemAffixModel.affixBudgetCost <= affixBudget)
			{
				bool flag = false;
				if (itemAffixModel.requirements.Count == 0)
				{
					flag = true;
				}
				else
				{
					foreach (LootListFilter lootListFilter in itemAffixModel.requirements)
					{
						flag = (flag || lootListFilter.TestItem(chosenItem));
						if (flag)
						{
							break;
						}
					}
				}
				if (flag)
				{
					list.Add(itemAffixModel);
					num += itemAffixModel.affixWeight;
				}
			}
		}
		return list;
	}

	// Token: 0x06002DDB RID: 11739 RVA: 0x00109AA0 File Offset: 0x00107CA0
	private ItemAffixModel ChooseAffixFromList(List<ItemAffixModel> allowedAffixes)
	{
		float num = 0f;
		foreach (ItemAffixModel itemAffixModel in allowedAffixes)
		{
			num += itemAffixModel.affixWeight;
		}
		float num2 = UnityEngine.Random.Range(0f, num);
		float num3 = 0f;
		foreach (ItemAffixModel itemAffixModel2 in allowedAffixes)
		{
			num3 += itemAffixModel2.affixWeight;
			if (num2 <= num3)
			{
				return itemAffixModel2;
			}
		}
		return allowedAffixes[0];
	}

	// Token: 0x0400363E RID: 13886
	private const int kEvoCostNotSpecified = -1;

	// Token: 0x0400363F RID: 13887
	public static string[] AllowedVariables = new string[]
	{
		"Level",
		"Rarity",
		"PowerUpLevel",
		"MajorArmorElementProtection",
		"MinorArmorElementProtection"
	};

	// Token: 0x04003640 RID: 13888
	[Parameter("Internal Name", "Basics")]
	[ServerData]
	public string itemName = "New Item";

	// Token: 0x04003641 RID: 13889
	[Parameter("Display Name", "Basics")]
	[Localized(false)]
	public string displayName = "New Item";

	// Token: 0x04003642 RID: 13890
	[Localized(false)]
	[Parameter("Description", "Basics")]
	public string description = "New Item";

	// Token: 0x04003643 RID: 13891
	[Parameter("Show Desc, Not Stats", "Basics")]
	public bool showDescNotStats;

	// Token: 0x04003644 RID: 13892
	[Parameter("ID", "Basics")]
	public int id;

	// Token: 0x04003645 RID: 13893
	[Parameter("Item Type", "Basics")]
	[ServerData]
	public eItemType itemType;

	// Token: 0x04003646 RID: 13894
	[Parameter("Element Type", "Basics")]
	[ServerData]
	public eElement elementType;

	// Token: 0x04003647 RID: 13895
	[Parameter("Sell Constant", "Basics")]
	[ServerData]
	public int sellConstant = 1;

	// Token: 0x04003648 RID: 13896
	[Parameter("Can't Sell", "Basics")]
	public bool cantSell;

	// Token: 0x04003649 RID: 13897
	[Parameter("Is Vanity", "Basics")]
	public bool isVanity;

	// Token: 0x0400364A RID: 13898
	[ServerData]
	[Parameter("Tier", "Basics")]
	public int tier;

	// Token: 0x0400364B RID: 13899
	[Parameter("Is Special Tier", "Basics")]
	public bool isSpecialTier;

	// Token: 0x0400364C RID: 13900
	[Parameter("Rarity", "Basics")]
	[ServerData]
	public eItemRarity rarity;

	// Token: 0x0400364D RID: 13901
	[Parameter("Class Requirement", "Basics")]
	[ServerData]
	public eClass classRequirement;

	// Token: 0x0400364E RID: 13902
	[Parameter("Always Skip Reveal", "Basics")]
	public bool alwaysSkipRevealSequence;

	// Token: 0x0400364F RID: 13903
	[Parameter("Item Tags", "Basics")]
	[CSV(4)]
	public List<ItemTagModel> itemTags;

	// Token: 0x04003650 RID: 13904
	[CSV(4)]
	public List<ItemTagModel> salvageTags;

	// Token: 0x04003651 RID: 13905
	[Parameter("Material Type", "Material")]
	public eMaterialType materialType;

	// Token: 0x04003652 RID: 13906
	[Parameter("Equipment Slot", "Equipment")]
	public eItemSlot slot;

	// Token: 0x04003653 RID: 13907
	[Parameter("Item Art", "Equipment")]
	[Nullable]
	public EquipmentModel itemArt;

	// Token: 0x04003654 RID: 13908
	[Parameter("Equip SFX Override", "Equipment")]
	public FusionAudio.eEvent equipSfx;

	// Token: 0x04003655 RID: 13909
	[Parameter("Equippable", "Equipment")]
	[ServerData]
	public bool equippable = true;

	// Token: 0x04003656 RID: 13910
	[Parameter("Icon", "Non-Equipment")]
	[ResourcesReference(typeof(Texture2D), false)]
	public ResourcesReference icon;

	// Token: 0x04003657 RID: 13911
	[ResourcesReference(typeof(Texture2D), false)]
	[Parameter("Icon Large", "Non-Equipment")]
	public ResourcesReference iconLarge;

	// Token: 0x04003658 RID: 13912
	[Parameter("Reveal Model", "Non-Equipment")]
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference revealModel;

	// Token: 0x04003659 RID: 13913
	[Parameter("No Drop In Dungeon", "Loot Drops")]
	[ServerData]
	public bool noDropInDungeon;

	// Token: 0x0400365A RID: 13914
	[Parameter("Min Base Level", "Loot Drops")]
	[ServerData]
	public int minLevel = 1;

	// Token: 0x0400365B RID: 13915
	[Parameter("Max Base Level", "Loot Drops")]
	[ServerData]
	public int maxLevel = 1;

	// Token: 0x0400365C RID: 13916
	[ServerData]
	[Parameter("Power Constant", "Fuse/Evo")]
	public int powerConstant = 50;

	// Token: 0x0400365D RID: 13917
	[ServerData]
	[Parameter("Feed Price Constant", "Fuse/Evo")]
	public int feedPriceConstant;

	// Token: 0x0400365E RID: 13918
	[Parameter("Evo Cost", "Fuse/Evo")]
	[ServerData]
	public int evoCost = -1;

	// Token: 0x0400365F RID: 13919
	[Parameter("XP Curve", "Fuse/Evo")]
	public SpiritXPCurveModel xpCurve;

	// Token: 0x04003660 RID: 13920
	[Parameter("Evolution Stage", "Fuse/Evo")]
	public int evolutionStage;

	// Token: 0x04003661 RID: 13921
	[Nullable]
	[Parameter("Evolution Results", "Fuse/Evo")]
	public ItemModel evolutionResult;

	// Token: 0x04003662 RID: 13922
	[CSV(5)]
	[Parameter("Evolution Ingredients", "Fuse/Evo")]
	public List<ItemModel> evolutionIngredients;

	// Token: 0x04003663 RID: 13923
	[ServerData]
	[Parameter("Evolution Result Level", "Fuse/Evo")]
	public int evolutionResultLevel = 1;

	// Token: 0x04003664 RID: 13924
	public int noInstanceUILevel = 1;

	// Token: 0x04003665 RID: 13925
	[Parameter("Max Power Up Level", "Fuse/Evo")]
	[ServerData]
	public int maxPowerUpLevel = 1;

	// Token: 0x04003666 RID: 13926
	[Parameter("ID", "Basics")]
	public int salvageResultModelID;

	// Token: 0x04003667 RID: 13927
	[Parameter("Stat Modifiers", "Stats")]
	[CSV(8)]
	public List<StatModifierModel> statModifiers;

	// Token: 0x04003668 RID: 13928
	[Parameter("Number Of Affixes", "Stats")]
	[ServerData]
	public int numberOfAffixes;

	// Token: 0x04003669 RID: 13929
	public ResourcesReference autoAttackSetRef;
}
