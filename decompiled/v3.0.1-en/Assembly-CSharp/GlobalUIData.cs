using System;
using System.Collections.Generic;
using System.Reflection;
using EB;
using UnityEngine;

// Token: 0x02000ACB RID: 2763
[System.Serializable]
public class GlobalUIData : ScriptableObject
{
	// Token: 0x06005494 RID: 21652 RVA: 0x001B4BE8 File Offset: 0x001B2DE8
	public bool IsFirstLevelFinished()
	{
		return this.isFirstLevelFinishedCondition.EvaluateCondition();
	}

	// Token: 0x06005495 RID: 21653 RVA: 0x001B4BF8 File Offset: 0x001B2DF8
	public bool IsFTEFinished()
	{
		return this.isFTEFinishedCondition.EvaluateCondition();
	}

	// Token: 0x06005496 RID: 21654 RVA: 0x001B4C08 File Offset: 0x001B2E08
	public bool IsWideScreen()
	{
		return this.isWideScreen.EvaluateCondition();
	}

	// Token: 0x06005497 RID: 21655 RVA: 0x001B4C18 File Offset: 0x001B2E18
	public bool CanShowLoginBonusUI()
	{
		return this.canShowLoginBonus == null || (this.canShowOpportunities.EvaluateCondition() && this.canShowLoginBonus.EvaluateCondition());
	}

	// Token: 0x06005498 RID: 21656 RVA: 0x001B4C48 File Offset: 0x001B2E48
	public bool CanShowMOTD()
	{
		return this.canShowMOTD == null || this.canShowMOTD.EvaluateConditions();
	}

	// Token: 0x17000D78 RID: 3448
	// (get) Token: 0x06005499 RID: 21657 RVA: 0x001B4C64 File Offset: 0x001B2E64
	public static GlobalUIData Instance
	{
		get
		{
			if (GlobalUIData._instance == null)
			{
				GlobalUIData._instance = FusionLoader.Load<GlobalUIData>("Bundles/DataModels/GlobalUIData", eFileExtension.ASSET);
				if (GlobalUIData._instance == null)
				{
					GlobalUIData._instance = ScriptableObject.CreateInstance<GlobalUIData>();
					for (int i = 0; i < GlobalUIData._instance.gestureData.Length; i++)
					{
						GlobalUIData._instance.gestureData[i] = new GestureUIData();
					}
				}
				else
				{
					GlobalUIData._wasLoaded = true;
				}
			}
			return GlobalUIData._instance;
		}
	}

	// Token: 0x17000D79 RID: 3449
	// (get) Token: 0x0600549A RID: 21658 RVA: 0x001B4CEC File Offset: 0x001B2EEC
	public static bool WasLoaded
	{
		get
		{
			return GlobalUIData._wasLoaded;
		}
	}

	// Token: 0x0600549B RID: 21659 RVA: 0x001B4CF4 File Offset: 0x001B2EF4
	public GestureUIData GetGestureData(eSlotNumber gestureType)
	{
		return this.gestureData[this.SlotNumberToArrayIndex(gestureType)];
	}

	// Token: 0x0600549C RID: 21660 RVA: 0x001B4D04 File Offset: 0x001B2F04
	public Color GetColorByName(string name)
	{
		FieldInfo field = base.GetType().GetField(name);
		object obj = (field != null) ? field.GetValue(this) : null;
		if (field == null || !(obj is Color))
		{
			switch (name)
			{
			case "commonLootColor":
				return eItemRarity.Common.GetColor();
			case "magicLootColor":
				return eItemRarity.Magic.GetColor();
			case "rareLootColor":
				return eItemRarity.Rare.GetColor();
			case "epicLootColor":
				return eItemRarity.Epic.GetColor();
			case "legendaryLootColor":
				return eItemRarity.Legendary.GetColor();
			case "artifactLootColor":
				return eItemRarity.Artifact.GetColor();
			case "mythicLootColor":
				return eItemRarity.Mythic.GetColor();
			}
			DebugSystem.LogError((field != null) ? "Property value is not type Color!" : ("Property does not exist: " + name));
			return Color.magenta;
		}
		return (Color)obj;
	}

	// Token: 0x0600549D RID: 21661 RVA: 0x001B4E50 File Offset: 0x001B3050
	public static bool IsCurrentScene(GlobalUIData.eSceneType type)
	{
		return GameStateManager.Instance == null || (GameStateManager.Instance.State == eGameState.Overworld && (type & GlobalUIData.eSceneType.Overworld) != (GlobalUIData.eSceneType)0) || (GameStateManager.Instance.State == eGameState.Town && (type & GlobalUIData.eSceneType.Town) != (GlobalUIData.eSceneType)0) || (GameStateManager.Instance.State == eGameState.Dungeon && (type & GlobalUIData.eSceneType.Dungeon) != (GlobalUIData.eSceneType)0) || (GameStateManager.Instance.State == eGameState.NameSelector && (type & GlobalUIData.eSceneType.NameSelector) != (GlobalUIData.eSceneType)0);
	}

	// Token: 0x0600549E RID: 21662 RVA: 0x001B4EDC File Offset: 0x001B30DC
	public Color StatCategoryToAlternativeColor(eStatCategory category)
	{
		switch (category)
		{
		case eStatCategory.Offense:
			return this.offenseAlternativeColor;
		case eStatCategory.Defense:
			return this.defenseAlternativeColor;
		case eStatCategory.Utility:
			return this.utilityAlternativeColor;
		default:
			return Color.black;
		}
	}

	// Token: 0x0600549F RID: 21663 RVA: 0x001B4F20 File Offset: 0x001B3120
	public Color StatCategoryToPrimaryColor(eStatCategory category)
	{
		switch (category)
		{
		case eStatCategory.Offense:
			return this.offenseColor;
		case eStatCategory.Defense:
			return this.defenseColor;
		case eStatCategory.Utility:
			return this.utilityColor;
		default:
			return Color.magenta;
		}
	}

	// Token: 0x060054A0 RID: 21664 RVA: 0x001B4F64 File Offset: 0x001B3164
	public Color GetTierColor(int tier)
	{
		tier--;
		if (this.tierColors != null && tier >= 0 && tier < this.tierColors.Count)
		{
			return this.tierColors[tier];
		}
		return Color.magenta;
	}

	// Token: 0x060054A1 RID: 21665 RVA: 0x001B4FAC File Offset: 0x001B31AC
	public Color GetAlternativeTierColor(int tier)
	{
		tier--;
		if (this.alternativeTierColors != null && tier >= 0 && tier < this.alternativeTierColors.Count)
		{
			return this.alternativeTierColors[tier];
		}
		return Color.magenta;
	}

	// Token: 0x060054A2 RID: 21666 RVA: 0x001B4FF4 File Offset: 0x001B31F4
	public GlobalUIData.LoadingScreenSettings GetRandomLoadingScreen()
	{
		List<GlobalUIData.LoadingScreenSettings> list = new List<GlobalUIData.LoadingScreenSettings>();
		for (int i = 0; i < this.loadingScreenGroups.Count; i++)
		{
			if (this.loadingScreenGroups[i].conditions.EvaluateConditions())
			{
				list.AddRange(this.loadingScreenGroups[i].settings);
			}
		}
		return list[UnityEngine.Random.Range(0, list.Count)];
	}

	// Token: 0x060054A3 RID: 21667 RVA: 0x001B5068 File Offset: 0x001B3268
	public GlobalUIData.ModelRevealSettings GetSettingsForFeaturedItem(GearModel gear)
	{
		if (gear == null)
		{
			return null;
		}
		if (gear is ItemModel)
		{
			ItemModel itemModel = gear as ItemModel;
			if (itemModel.IsEquipment)
			{
				switch (itemModel.slot)
				{
				case eItemSlot.Chest:
					return GlobalUIData.Instance.featuredChestSettings;
				case eItemSlot.Glove:
					return GlobalUIData.Instance.featuredGloveSettings;
				case eItemSlot.Helm:
					return GlobalUIData.Instance.featuredHelmSettings;
				case eItemSlot.Weapon:
					switch (itemModel.itemArt.WeaponVariety)
					{
					case eWeaponVariety.Pistol:
						return GlobalUIData.Instance.featuredRanged1HWeaponSettings;
					case eWeaponVariety.Rifle:
						return GlobalUIData.Instance.featuredRanged2HWeaponSettings;
					case eWeaponVariety.Melee:
						return GlobalUIData.Instance.featuredMelee1HWeaponSettings;
					case eWeaponVariety.Heavy:
						return GlobalUIData.Instance.featureHeavy2HWeaponSettings;
					case eWeaponVariety.Lightsaber:
						return GlobalUIData.Instance.featuredLightsaberWeaponSettings;
					case eWeaponVariety.Staff:
						return GlobalUIData.Instance.featuredMelee2HWeaponSettings;
					default:
						return this.GetSettingsForGear(gear);
					}
					break;
				case eItemSlot.Utility:
					return GlobalUIData.Instance.featuredBackPackSettings;
				}
				return this.GetSettingsForGear(gear);
			}
			if (itemModel.IsComponent)
			{
				return GlobalUIData.Instance.featuredComponentSettings;
			}
		}
		return null;
	}

	// Token: 0x060054A4 RID: 21668 RVA: 0x001B5194 File Offset: 0x001B3394
	public GlobalUIData.ModelRevealSettings GetSettingsForGear(GearInstance gear)
	{
		if (gear == null)
		{
			return null;
		}
		return this.GetSettingsForGear(gear.GearModel);
	}

	// Token: 0x060054A5 RID: 21669 RVA: 0x001B51AC File Offset: 0x001B33AC
	public GlobalUIData.ModelRevealSettings GetSettingsForGear(GearModel gear)
	{
		if (gear == null)
		{
			return null;
		}
		if (gear is SpiritModel)
		{
			return GlobalUIData.Instance.crewSettings;
		}
		if (gear is ItemModel)
		{
			ItemModel itemModel = gear as ItemModel;
			if (itemModel.IsEquipment || itemModel.IsFragment)
			{
				switch (itemModel.slot)
				{
				case eItemSlot.Glove:
					return GlobalUIData.Instance.gloveSettings;
				case eItemSlot.Weapon:
					switch (itemModel.itemArt.WeaponVariety)
					{
					case eWeaponVariety.Pistol:
						return GlobalUIData.Instance.ranged1HWeaponSettings;
					case eWeaponVariety.Rifle:
						return GlobalUIData.Instance.ranged2HWeaponSettings;
					case eWeaponVariety.Melee:
						return GlobalUIData.Instance.melee1HWeaponSettings;
					case eWeaponVariety.Heavy:
						return GlobalUIData.Instance.heavy2HWeaponSettings;
					case eWeaponVariety.Lightsaber:
						return GlobalUIData.Instance.lightsaberWeaponSettings;
					case eWeaponVariety.Staff:
						return GlobalUIData.Instance.melee2HWeaponSettings;
					default:
						return GlobalUIData.Instance.ranged2HWeaponSettings;
					}
					break;
				case eItemSlot.Utility:
					return GlobalUIData.Instance.backPackSettings;
				}
				return GlobalUIData.Instance.defaultEquipmentSettings;
			}
			if (itemModel.IsMaterial || itemModel.IsGem)
			{
				return GlobalUIData.Instance.componentSettings;
			}
		}
		return null;
	}

	// Token: 0x060054A6 RID: 21670 RVA: 0x001B52EC File Offset: 0x001B34EC
	private int SlotNumberToArrayIndex(eSlotNumber gestureType)
	{
		return gestureType - eSlotNumber.Mobility;
	}

	// Token: 0x060054A7 RID: 21671 RVA: 0x001B52F4 File Offset: 0x001B34F4
	private eSlotNumber ArrayIndexToSlotNumber(int index)
	{
		return index + eSlotNumber.Mobility;
	}

	// Token: 0x060054A8 RID: 21672 RVA: 0x001B52FC File Offset: 0x001B34FC
	public Color GetMaxLabelColor(GearInstance gearInstance)
	{
		if (!gearInstance.GearModel.HasEvolution)
		{
			return GlobalUIData.Instance.maxLabelNoUpgradeColor;
		}
		return (gearInstance.MissingUpgradeRequirements <= 0) ? GlobalUIData.Instance.maxLabelReadyToUpgradeColor : GlobalUIData.Instance.maxLabelNotReadyToUpgradeColor;
	}

	// Token: 0x04005937 RID: 22839
	public const int kUIVFXScale = 768;

	// Token: 0x04005938 RID: 22840
	public GestureUIData[] gestureData = new GestureUIData[4];

	// Token: 0x04005939 RID: 22841
	[HideInInspector]
	[SerializeField]
	public List<HierarchyHelper.DynamicPrefabData> uiLoadedOnStartup = new List<HierarchyHelper.DynamicPrefabData>();

	// Token: 0x0400593A RID: 22842
	[SerializeField]
	[HideInInspector]
	public List<HierarchyHelper.DynamicPrefabData> uiHudElementModels = new List<HierarchyHelper.DynamicPrefabData>();

	// Token: 0x0400593B RID: 22843
	[SerializeField]
	[HideInInspector]
	public Condition canAccessTrainersCondition = new Condition
	{
		conditionType = eLoadingCondition.StoryQuestLineComplete,
		storyQuestLineId = "1_"
	};

	// Token: 0x0400593C RID: 22844
	[SerializeField]
	[HideInInspector]
	public Condition isSpiritMissionsAvailable = new Condition();

	// Token: 0x0400593D RID: 22845
	[HideInInspector]
	[SerializeField]
	public Condition claimAllAvailable = new Condition
	{
		conditionType = eLoadingCondition.CharacterLevel,
		comparison = new ValueComparison
		{
			comparisonType = ValueComparison.eComparisonType.HigherThanOrEqualTo,
			value = 10f
		}
	};

	// Token: 0x0400593E RID: 22846
	[SerializeField]
	[HideInInspector]
	public Condition sectorBattlesAvailable = new Condition
	{
		conditionType = eLoadingCondition.CharacterLevel,
		comparison = new ValueComparison
		{
			comparisonType = ValueComparison.eComparisonType.HigherThanOrEqualTo,
			value = 15f
		}
	};

	// Token: 0x0400593F RID: 22847
	[SerializeField]
	[HideInInspector]
	public Condition canShowLoginBonus = new Condition();

	// Token: 0x04005940 RID: 22848
	[HideInInspector]
	[SerializeField]
	public Condition canShowOffers = new Condition();

	// Token: 0x04005941 RID: 22849
	[SerializeField]
	[HideInInspector]
	public Condition canShowOpportunities = new Condition();

	// Token: 0x04005942 RID: 22850
	[Parameter("Evo Material Darkened", "Colors")]
	public Color evoMaterialDarkenedColor;

	// Token: 0x04005943 RID: 22851
	[Parameter("Evo Material Owned", "Colors")]
	public Color evoMaterialOwnedColor;

	// Token: 0x04005944 RID: 22852
	[Parameter("Evo Material Unowned", "Colors")]
	public Color evoMaterialUnownedColor;

	// Token: 0x04005945 RID: 22853
	[Parameter("New Banner Gray", "Colors")]
	public Color newBannerGray;

	// Token: 0x04005946 RID: 22854
	[Parameter("New Banner Green", "Colors")]
	public Color newBannerGreen;

	// Token: 0x04005947 RID: 22855
	[Parameter("Generic Yellow", "Colors")]
	public Color genericYellow;

	// Token: 0x04005948 RID: 22856
	[Parameter("Generic Grey", "Colors")]
	public Color genericGrey;

	// Token: 0x04005949 RID: 22857
	[Parameter("Generic Red", "Colors")]
	public Color genericRed;

	// Token: 0x0400594A RID: 22858
	[Parameter("Generic Green", "Colors")]
	public Color genericGreen;

	// Token: 0x0400594B RID: 22859
	[Parameter("Generic Dark Blue", "Colors")]
	public Color genericDarkBlue;

	// Token: 0x0400594C RID: 22860
	[Parameter("Generic Alternative Grey", "Colors")]
	public Color genericAlternativeGrey;

	// Token: 0x0400594D RID: 22861
	[Parameter("Generic Alternative Red", "Colors")]
	public Color genericAlternativeRed;

	// Token: 0x0400594E RID: 22862
	[Parameter("Generic Alternative Green", "Colors")]
	public Color genericAlternativeGreen;

	// Token: 0x0400594F RID: 22863
	[Parameter("Offense Color", "Colors")]
	public Color offenseColor;

	// Token: 0x04005950 RID: 22864
	[Parameter("Defense Color", "Colors")]
	public Color defenseColor;

	// Token: 0x04005951 RID: 22865
	[Parameter("Utility Color", "Colors")]
	public Color utilityColor;

	// Token: 0x04005952 RID: 22866
	[Parameter("Espionage Color", "Colors")]
	public Color espionageColor;

	// Token: 0x04005953 RID: 22867
	[Parameter("Offense Alternative Color", "Colors")]
	public Color offenseAlternativeColor;

	// Token: 0x04005954 RID: 22868
	[Parameter("Defense Alternative Color", "Colors")]
	public Color defenseAlternativeColor;

	// Token: 0x04005955 RID: 22869
	[Parameter("Utility Alternative Color", "Colors")]
	public Color utilityAlternativeColor;

	// Token: 0x04005956 RID: 22870
	[Parameter("Espionage Alternative Color", "Colors")]
	public Color espionageAlternativeColor;

	// Token: 0x04005957 RID: 22871
	[Parameter("Highlight Frame Color", "Colors")]
	public Color highlightFrameColor;

	// Token: 0x04005958 RID: 22872
	[Parameter("Blocked Frame Color", "Colors")]
	public Color blockedFrameColor;

	// Token: 0x04005959 RID: 22873
	[Parameter("White Text Color", "Colors")]
	public Color whiteTextColor;

	// Token: 0x0400595A RID: 22874
	[Parameter("Level Text Color", "Colors")]
	public Color levelTextColor;

	// Token: 0x0400595B RID: 22875
	[Parameter("Rarity Star On", "Colors")]
	public Color rarityStarOn;

	// Token: 0x0400595C RID: 22876
	[Parameter("Rarity Star Off", "Colors")]
	public Color rarityStarOff;

	// Token: 0x0400595D RID: 22877
	[Parameter("Quest Complete Color", "Colors")]
	public Color questCompleteColor = Color.white;

	// Token: 0x0400595E RID: 22878
	[Parameter("Quest In Progress Color", "Colors")]
	public Color questInProgressColor = Color.red;

	// Token: 0x0400595F RID: 22879
	[Parameter("Quest Failed Color", "Colors")]
	public Color questFailedColor = Color.red;

	// Token: 0x04005960 RID: 22880
	[Parameter("Skill Header Color", "Colors")]
	public Color skillHeaderColor = Color.yellow;

	// Token: 0x04005961 RID: 22881
	[Parameter("Skill Body Color", "Colors")]
	public Color skillBodyColor = Color.blue;

	// Token: 0x04005962 RID: 22882
	[Parameter("Opportunity Frame Color", "Colors")]
	public Color opportunityFrameColor = Color.yellow;

	// Token: 0x04005963 RID: 22883
	[Parameter("Imperial Opportunity Color", "Colors")]
	public Color imperialOpportunityColor;

	// Token: 0x04005964 RID: 22884
	[Parameter("Energy Element Color", "Colors")]
	public Color energyElementColor = Color.blue;

	// Token: 0x04005965 RID: 22885
	[Parameter("Kinetic Element Color", "Colors")]
	public Color kineticElementColor = Color.red;

	// Token: 0x04005966 RID: 22886
	[Parameter("Player Damage Color", "Colors")]
	public Color playerDamageColor = new Color(0.7411765f, 0.02745098f, 0.02745098f);

	// Token: 0x04005967 RID: 22887
	[Parameter("Toxic Element Color", "Colors")]
	public Color toxicElementColor = new Color(0.4392157f, 0.75686276f, 0.17254902f);

	// Token: 0x04005968 RID: 22888
	[Parameter("Chemical Element Color", "Colors")]
	public Color chemicalElementColor = new Color(0.47843137f, 0.7529412f, 1f);

	// Token: 0x04005969 RID: 22889
	[Parameter("Explosive Element Color", "Colors")]
	public Color explosiveElementColor = new Color(0.9019608f, 0.3647059f, 0.015686275f);

	// Token: 0x0400596A RID: 22890
	[Parameter("Disruption Element Color", "Colors")]
	public Color disruptionElementColor = new Color(1f, 0.95686275f, 0.22352941f);

	// Token: 0x0400596B RID: 22891
	[Parameter("Omni Element Color", "Colors")]
	public Color omniElementColor = new Color(0.7372549f, 0.50980395f, 1f);

	// Token: 0x0400596C RID: 22892
	[Parameter("Recruit Rewards Color", "Colors")]
	public Color recruitRewardColor;

	// Token: 0x0400596D RID: 22893
	[Parameter("Lieutenant Rewards Color", "Colors")]
	public Color lieutenantRewardColor;

	// Token: 0x0400596E RID: 22894
	[Parameter("Captain Rewards Color", "Colors")]
	public Color captainRewardColor;

	// Token: 0x0400596F RID: 22895
	[Parameter("Commander Rewards Color", "Colors")]
	public Color commanderRewardColor;

	// Token: 0x04005970 RID: 22896
	[Parameter("General Rewards Color", "Colors")]
	public Color generalRewardColor;

	// Token: 0x04005971 RID: 22897
	[Parameter("Victory Color", "Colors")]
	public Color victoryColor;

	// Token: 0x04005972 RID: 22898
	[Parameter("Defeat Color", "Colors")]
	public Color defeatColor;

	// Token: 0x04005973 RID: 22899
	[Parameter("Resistance Color", "Colors")]
	public Color resistanceColor;

	// Token: 0x04005974 RID: 22900
	[Parameter("Imperial Color", "Colors")]
	public Color imperialColor;

	// Token: 0x04005975 RID: 22901
	[Parameter("Blue Button Color", "Colors")]
	public Color blueButtonColor;

	// Token: 0x04005976 RID: 22902
	[Parameter("Blue Button Text Color", "Colors")]
	public Color blueButtonTextColor;

	// Token: 0x04005977 RID: 22903
	[Parameter("Red Button Color", "Colors")]
	public Color redButtonColor;

	// Token: 0x04005978 RID: 22904
	[Parameter("Red Button Text Color", "Colors")]
	public Color redButtonTextColor;

	// Token: 0x04005979 RID: 22905
	[Parameter("Yellow Button Color", "Colors")]
	public Color yellowButtonColor;

	// Token: 0x0400597A RID: 22906
	[Parameter("Yellow Button Text Color", "Colors")]
	public Color yellowButtonTextColor;

	// Token: 0x0400597B RID: 22907
	[Parameter("Show Helmet Button Color", "Colors")]
	public Color showHelmetButtonColor;

	// Token: 0x0400597C RID: 22908
	[Parameter("Hide Helmet Button Color", "Colors")]
	public Color hideHelmetButtonColor;

	// Token: 0x0400597D RID: 22909
	[Parameter("Max Label Color - Not Ready To Upgrade", "Colors")]
	public Color maxLabelNotReadyToUpgradeColor = new Color32(89, 134, 231, byte.MaxValue);

	// Token: 0x0400597E RID: 22910
	[Parameter("Max Label Color - Ready To Upgrade", "Colors")]
	public Color maxLabelReadyToUpgradeColor = new Color32(71, 248, 96, byte.MaxValue);

	// Token: 0x0400597F RID: 22911
	[Parameter("Max Label Color - No Upgrade", "Colors")]
	public Color maxLabelNoUpgradeColor = new Color32(143, 143, 143, byte.MaxValue);

	// Token: 0x04005980 RID: 22912
	[Parameter("Healing Text Color", "Colors")]
	public Color healingTextColor = Color.blue;

	// Token: 0x04005981 RID: 22913
	[Parameter("Player Text Color", "Colors")]
	public Color playerTextColor = new Color(1f, 1f, 0.47f);

	// Token: 0x04005982 RID: 22914
	[Parameter("Relic Merchant Text Color", "Colors")]
	public Color relicMerchantTextColor = new Color(0.47f, 1f, 0.47f);

	// Token: 0x04005983 RID: 22915
	[Parameter("Tier Colors", "Colors")]
	public List<Color> tierColors;

	// Token: 0x04005984 RID: 22916
	[Parameter("Special Tier Color", "Colors")]
	public Color specialTierColor;

	// Token: 0x04005985 RID: 22917
	[Parameter("Alternative Tier Colors", "Colors")]
	public List<Color> alternativeTierColors;

	// Token: 0x04005986 RID: 22918
	[Parameter("Alternative Special Tier Color", "Colors")]
	public Color alternativeSpecialTierColor;

	// Token: 0x04005987 RID: 22919
	public static Vector3 kUIVFXScaleV = new Vector3(768f, 768f, 768f);

	// Token: 0x04005988 RID: 22920
	[Parameter("Exit Button Delay", "Constants")]
	public float exitButtonDelay = 5f;

	// Token: 0x04005989 RID: 22921
	[Parameter("Listed Quest Log Group Shrink", "Constants")]
	public int questGroupPixelShrink = 80;

	// Token: 0x0400598A RID: 22922
	[Parameter("Allow Sell Condition", "Constants")]
	public Condition allowSellCondition = new Condition();

	// Token: 0x0400598B RID: 22923
	[Parameter("Allow Armory Condition", "Constants")]
	public Condition allowArmoryCondition = new Condition();

	// Token: 0x0400598C RID: 22924
	[Parameter("MOTD Pop condition", "Constants")]
	public ConditionSets canShowMOTD = new ConditionSets();

	// Token: 0x0400598D RID: 22925
	[Parameter("Is First Level Finished", "Constants")]
	public Condition isFirstLevelFinishedCondition = new Condition();

	// Token: 0x0400598E RID: 22926
	[Parameter("Is FTE Finished", "Constants")]
	public Condition isFTEFinishedCondition = new Condition();

	// Token: 0x0400598F RID: 22927
	[Parameter("Lando Quest Proc ID", "Constants")]
	public string landoStoryQuestID = "289_";

	// Token: 0x04005990 RID: 22928
	[Parameter("Is Wide Screen", "Constants")]
	public Condition isWideScreen = new Condition();

	// Token: 0x04005991 RID: 22929
	[Parameter("Sector Map Tutorial Flag", "Constants")]
	public FlagsModel sectorMapTutorialFlag;

	// Token: 0x04005992 RID: 22930
	[Parameter("Sector Battle Ship Tutorial Flag", "Constants")]
	public FlagsModel sectorBattleShipTutorialFlag;

	// Token: 0x04005993 RID: 22931
	[Parameter("Max Notification", "Constants")]
	public int maxNotification = 9;

	// Token: 0x04005994 RID: 22932
	[Parameter("Rarity to Force Reveal", "Constants")]
	public int minRarityToAlwaysReveal;

	// Token: 0x04005995 RID: 22933
	[Parameter("Item Rarity to Confirm Sell/Salvage", "Constants")]
	public int minItemRarityToConfirmSellSalvage;

	// Token: 0x04005996 RID: 22934
	[Parameter("Crew Rarity to Confirm Sell/Salvage", "Constants")]
	public int minCrewRarityToConfirmSellSalvage;

	// Token: 0x04005997 RID: 22935
	[Parameter("Element VFX base UI Path", "Constants")]
	public string elementVFXBasePath = "Bundles/VFX/FX_SWAT_UI/SW_FX_UI_Element";

	// Token: 0x04005998 RID: 22936
	[Parameter("Min Rarity DungeonLootUI", "Constants")]
	public int minRarityDungeonLootUI;

	// Token: 0x04005999 RID: 22937
	[Parameter("Max Rarity DungeonLootUI", "Constants")]
	public int maxRarityDungeonLootUI = 4;

	// Token: 0x0400599A RID: 22938
	[Parameter("Rarity Data", "Constants")]
	public List<GlobalUIData.RarityData> rarityData;

	// Token: 0x0400599B RID: 22939
	[Parameter("Loading Screens", "")]
	public List<GlobalUIData.LoadingScreenGroup> loadingScreenGroups = new List<GlobalUIData.LoadingScreenGroup>();

	// Token: 0x0400599C RID: 22940
	[Parameter("Crew Settings", "Model Reveal Settings")]
	public GlobalUIData.ModelRevealSettings crewSettings = new GlobalUIData.ModelRevealSettings
	{
		restrictRotation = false,
		autoRotationSpeed = 0f,
		hoverCenter = -0.25f,
		hoverHeight = 0f,
		scale = 1.5f
	};

	// Token: 0x0400599D RID: 22941
	[Parameter("Ranged 1H Weapon Settings", "Model Reveal Settings")]
	public GlobalUIData.ModelRevealSettings ranged1HWeaponSettings = new GlobalUIData.ModelRevealSettings
	{
		restrictRotation = false,
		autoRotationSpeed = 25f,
		hoverCenter = 1f,
		hoverHeight = 0.1f,
		scale = 5f
	};

	// Token: 0x0400599E RID: 22942
	[Parameter("Ranged 2H Weapon Settings", "Model Reveal Settings")]
	public GlobalUIData.ModelRevealSettings ranged2HWeaponSettings = new GlobalUIData.ModelRevealSettings
	{
		restrictRotation = false,
		autoRotationSpeed = 25f,
		hoverCenter = 1f,
		hoverHeight = 0.1f,
		scale = 2.5f
	};

	// Token: 0x0400599F RID: 22943
	[Parameter("Melee 1H Weapon Settings", "Model Reveal Settings")]
	public GlobalUIData.ModelRevealSettings melee1HWeaponSettings = new GlobalUIData.ModelRevealSettings
	{
		restrictRotation = false,
		autoRotationSpeed = 25f,
		hoverCenter = 1f,
		hoverHeight = -0.1f,
		scale = 2.5f
	};

	// Token: 0x040059A0 RID: 22944
	[Parameter("Melee 2H Weapon Settings", "Model Reveal Settings")]
	public GlobalUIData.ModelRevealSettings melee2HWeaponSettings = new GlobalUIData.ModelRevealSettings
	{
		restrictRotation = false,
		autoRotationSpeed = 25f,
		hoverCenter = 1f,
		hoverHeight = -0.1f,
		scale = 2.5f
	};

	// Token: 0x040059A1 RID: 22945
	[Parameter("Heavy 2H Weapon Settings", "Model Reveal Settings")]
	public GlobalUIData.ModelRevealSettings heavy2HWeaponSettings = new GlobalUIData.ModelRevealSettings
	{
		restrictRotation = false,
		autoRotationSpeed = 25f,
		hoverCenter = 1f,
		hoverHeight = 0.1f,
		scale = 2.5f
	};

	// Token: 0x040059A2 RID: 22946
	[Parameter("Lightsaber Weapon Settings", "Model Reveal Settings")]
	public GlobalUIData.ModelRevealSettings lightsaberWeaponSettings = new GlobalUIData.ModelRevealSettings
	{
		restrictRotation = false,
		autoRotationSpeed = 25f,
		hoverCenter = 1f,
		hoverHeight = -0.1f,
		scale = 2.5f
	};

	// Token: 0x040059A3 RID: 22947
	[Parameter("Component Settings", "Model Reveal Settings")]
	public GlobalUIData.ModelRevealSettings componentSettings = new GlobalUIData.ModelRevealSettings
	{
		restrictRotation = false,
		autoRotationSpeed = 25f,
		hoverCenter = 1.2f,
		hoverHeight = 0.1f,
		vertRotation = -10f,
		scale = 2f
	};

	// Token: 0x040059A4 RID: 22948
	[Parameter("Inventory Crystal Settings", "Model Reveal Settings")]
	public GlobalUIData.ModelRevealSettings inventoryCrystalSettings = new GlobalUIData.ModelRevealSettings
	{
		restrictRotation = false,
		autoRotationSpeed = 25f,
		hoverCenter = 1.2f,
		hoverHeight = 0.1f,
		vertRotation = -10f,
		scale = 2f
	};

	// Token: 0x040059A5 RID: 22949
	[Parameter("Backpack Settings", "Model Reveal Settings")]
	public GlobalUIData.ModelRevealSettings backPackSettings = new GlobalUIData.ModelRevealSettings
	{
		restrictRotation = true,
		rotationRange = new Vector2(105f, -105f),
		autoRotationSpeed = 25f,
		hoverCenter = 0f,
		hoverHeight = 0.1f,
		scale = 1f
	};

	// Token: 0x040059A6 RID: 22950
	[Parameter("Glove Settings", "Model Reveal Settings")]
	public GlobalUIData.ModelRevealSettings gloveSettings = new GlobalUIData.ModelRevealSettings
	{
		restrictRotation = true,
		rotationRange = new Vector2(-75f, 75f),
		autoRotationSpeed = 25f,
		hoverCenter = 0f,
		hoverHeight = 0.1f,
		scale = 1f
	};

	// Token: 0x040059A7 RID: 22951
	[Parameter("Default Equipment Settings", "Model Reveal Settings")]
	public GlobalUIData.ModelRevealSettings defaultEquipmentSettings = new GlobalUIData.ModelRevealSettings
	{
		restrictRotation = false,
		autoRotationSpeed = 25f,
		hoverCenter = 0f,
		hoverHeight = 0.1f,
		scale = 1f
	};

	// Token: 0x040059A8 RID: 22952
	[Parameter("Character Model", "Model Reveal Settings")]
	public GlobalUIData.ModelRevealSettings characterModelSettings = new GlobalUIData.ModelRevealSettings
	{
		restrictRotation = false,
		autoRotationSpeed = 0f,
		hoverCenter = 0f,
		hoverHeight = 0f,
		scale = 1f
	};

	// Token: 0x040059A9 RID: 22953
	[Parameter("Featured Chest Settings", "Featured Item Settings")]
	public GlobalUIData.ModelRevealSettings featuredChestSettings = new GlobalUIData.ModelRevealSettings
	{
		defaultOrientation = new Vector3(0f, 135f, 0f),
		restrictRotation = false,
		autoRotationSpeed = 25f,
		hoverCenter = -3f,
		hoverHeight = 0f,
		scale = 3f
	};

	// Token: 0x040059AA RID: 22954
	[Parameter("Featured Helm Settings", "Featured Item Settings")]
	public GlobalUIData.ModelRevealSettings featuredHelmSettings = new GlobalUIData.ModelRevealSettings
	{
		defaultOrientation = new Vector3(0f, 135f, 0f),
		restrictRotation = false,
		autoRotationSpeed = 25f,
		hoverCenter = -2.5f,
		hoverHeight = 0.1f,
		scale = 3f
	};

	// Token: 0x040059AB RID: 22955
	[Parameter("Featured Backpack Settings", "Featured Item Settings")]
	public GlobalUIData.ModelRevealSettings featuredBackPackSettings = new GlobalUIData.ModelRevealSettings
	{
		restrictRotation = true,
		defaultOrientation = new Vector3(0f, 135f, 0f),
		rotationRange = new Vector2(135f, 225f),
		autoRotationSpeed = 25f,
		hoverCenter = -3f,
		hoverHeight = 0f,
		scale = 3f
	};

	// Token: 0x040059AC RID: 22956
	[Parameter("Featured Glove Settings", "Featured Item Settings")]
	public GlobalUIData.ModelRevealSettings featuredGloveSettings = new GlobalUIData.ModelRevealSettings
	{
		restrictRotation = true,
		defaultOrientation = new Vector3(0f, 135f, 0f),
		rotationRange = new Vector2(135f, 225f),
		autoRotationSpeed = 25f,
		hoverCenter = -3f,
		hoverHeight = 0f,
		scale = 3f
	};

	// Token: 0x040059AD RID: 22957
	[Parameter("Featured Crew Settings", "Featured Item Settings")]
	public GlobalUIData.ModelRevealSettings featuredCrewSettings = new GlobalUIData.ModelRevealSettings
	{
		defaultOrientation = new Vector3(0f, 180f, 0f),
		restrictRotation = false,
		autoRotationSpeed = 0f,
		hoverCenter = -1.88f,
		hoverHeight = 0f,
		scale = 1.95f,
		fov = 20f
	};

	// Token: 0x040059AE RID: 22958
	[Parameter("Featured Component Settings", "Featured Item Settings")]
	public GlobalUIData.ModelRevealSettings featuredComponentSettings = new GlobalUIData.ModelRevealSettings
	{
		defaultOrientation = new Vector3(0f, 180f, 0f),
		restrictRotation = false,
		autoRotationSpeed = 25f,
		hoverCenter = -0.25f,
		hoverHeight = 0f,
		vertRotation = -10f,
		scale = 5.5f
	};

	// Token: 0x040059AF RID: 22959
	[Parameter("Featured Ranged 1H Weapon Settings", "Featured Item Settings")]
	public GlobalUIData.ModelRevealSettings featuredRanged1HWeaponSettings = new GlobalUIData.ModelRevealSettings
	{
		defaultOrientation = new Vector3(-30f, -135f, 0f),
		restrictRotation = false,
		autoRotationSpeed = 25f,
		hoverCenter = 1f,
		hoverHeight = 0.1f,
		scale = 5f
	};

	// Token: 0x040059B0 RID: 22960
	[Parameter("Featured Ranged 2H Weapon Settings", "Featured Item Settings")]
	public GlobalUIData.ModelRevealSettings featuredRanged2HWeaponSettings = new GlobalUIData.ModelRevealSettings
	{
		defaultOrientation = new Vector3(-30f, -135f, 0f),
		restrictRotation = false,
		autoRotationSpeed = 25f,
		hoverCenter = 0f,
		hoverHeight = 0.1f,
		scale = 6f
	};

	// Token: 0x040059B1 RID: 22961
	[Parameter("Featured Melee 1H Weapon Settings", "Featured Item Settings")]
	public GlobalUIData.ModelRevealSettings featuredMelee1HWeaponSettings = new GlobalUIData.ModelRevealSettings
	{
		defaultOrientation = new Vector3(20f, -135f, 0f),
		restrictRotation = false,
		autoRotationSpeed = 25f,
		hoverCenter = -0.5f,
		hoverHeight = 0f,
		scale = 4.5f
	};

	// Token: 0x040059B2 RID: 22962
	[Parameter("Featured Melee 2H Weapon Settings", "Featured Item Settings")]
	public GlobalUIData.ModelRevealSettings featuredMelee2HWeaponSettings = new GlobalUIData.ModelRevealSettings
	{
		defaultOrientation = new Vector3(20f, -135f, 0f),
		restrictRotation = false,
		autoRotationSpeed = 25f,
		hoverCenter = 0f,
		hoverHeight = -0.1f,
		scale = 4.5f
	};

	// Token: 0x040059B3 RID: 22963
	[Parameter("Featured Heavy 2H Weapon Settings", "Featured Item Settings")]
	public GlobalUIData.ModelRevealSettings featureHeavy2HWeaponSettings = new GlobalUIData.ModelRevealSettings
	{
		defaultOrientation = new Vector3(-30f, -135f, 0f),
		restrictRotation = false,
		autoRotationSpeed = 25f,
		hoverCenter = 1f,
		hoverHeight = 0.1f,
		scale = 4f
	};

	// Token: 0x040059B4 RID: 22964
	[Parameter("Featured Lightsaber Weapon Settings", "Featured Item Settings")]
	public GlobalUIData.ModelRevealSettings featuredLightsaberWeaponSettings = new GlobalUIData.ModelRevealSettings
	{
		defaultOrientation = new Vector3(20f, -135f, 0f),
		restrictRotation = false,
		autoRotationSpeed = 25f,
		hoverCenter = 1f,
		hoverHeight = -0.1f,
		scale = 4f
	};

	// Token: 0x040059B5 RID: 22965
	private static GlobalUIData _instance = null;

	// Token: 0x040059B6 RID: 22966
	private static bool _wasLoaded = false;

	// Token: 0x02000ACC RID: 2764
	[Flags]
	public enum eSceneType
	{
		// Token: 0x040059B9 RID: 22969
		Overworld = 1,
		// Token: 0x040059BA RID: 22970
		Dungeon = 2,
		// Token: 0x040059BB RID: 22971
		Town = 4,
		// Token: 0x040059BC RID: 22972
		Lobby = 8,
		// Token: 0x040059BD RID: 22973
		NameSelector = 16
	}

	// Token: 0x02000ACD RID: 2765
	[System.Serializable]
	public class StaticPrefabModel
	{
		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x060054AA RID: 21674 RVA: 0x001B5354 File Offset: 0x001B3554
		public GameObject Prefab
		{
			get
			{
				if (this.prefabRef == null)
				{
					return null;
				}
				return this.prefabRef.Value as GameObject;
			}
		}

		// Token: 0x040059BE RID: 22974
		public ResourcesReference prefabRef;

		// Token: 0x040059BF RID: 22975
		public UIAnchor.Side side;

		// Token: 0x040059C0 RID: 22976
		public GlobalUIData.eSceneType sceneType;

		// Token: 0x040059C1 RID: 22977
		public UIHierarchyHelper.eUIType uiType;

		// Token: 0x040059C2 RID: 22978
		public GameObject instance;
	}

	// Token: 0x02000ACE RID: 2766
	public enum eLoadingScreenType
	{
		// Token: 0x040059C4 RID: 22980
		TIP,
		// Token: 0x040059C5 RID: 22981
		GEAR,
		// Token: 0x040059C6 RID: 22982
		NPC,
		// Token: 0x040059C7 RID: 22983
		NONE,
		// Token: 0x040059C8 RID: 22984
		LOCATION
	}

	// Token: 0x02000ACF RID: 2767
	[System.Serializable]
	public class RarityData
	{
		// Token: 0x040059C9 RID: 22985
		[Parameter("Loot Color", "")]
		public Color lootColor;

		// Token: 0x040059CA RID: 22986
		[Parameter("Frame Name", "")]
		public string frameName;

		// Token: 0x040059CB RID: 22987
		[Parameter("VFX Prefab Specifier", "")]
		public string vfxPrefabSpecifier;

		// Token: 0x040059CC RID: 22988
		[Parameter("Halo height", "")]
		public float haloHeight;

		// Token: 0x040059CD RID: 22989
		[Parameter("Use Custom Settings", "")]
		public bool useCustomSettings;

		// Token: 0x040059CE RID: 22990
		[Parameter("Custom Star Sprite Name", "Custom Rarity")]
		public string customStarSpriteName;

		// Token: 0x040059CF RID: 22991
		[Parameter("Custom Item Frame Sprite Name", "Custom Rarity")]
		public string customItemFrameSpriteName;

		// Token: 0x040059D0 RID: 22992
		[Parameter("Custom Component Frame Sprite Name", "Custom Rarity")]
		public string customComponentFrameSpriteName;

		// Token: 0x040059D1 RID: 22993
		[Parameter("Custom Stacked Frame Sprite Name", "Custom Rarity")]
		public string customStackedFrameSpriteName;

		// Token: 0x040059D2 RID: 22994
		[Parameter("Custom Label Top Gradient", "Custom Rarity")]
		public Color customLabelGradientTop;

		// Token: 0x040059D3 RID: 22995
		[Parameter("Custom Label Bottom Gradient", "Custom Rarity")]
		public Color customLabelGradientBottom;
	}

	// Token: 0x02000AD0 RID: 2768
	[System.Serializable]
	public class LoadingScreenSettings
	{
		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x060054AD RID: 21677 RVA: 0x001B5384 File Offset: 0x001B3584
		[Parameter("Armor Set", "Item")]
		public ArmorySetModel armoryModel
		{
			get
			{
				if (this.armorySetModelRef != null && !string.IsNullOrEmpty(this.armorySetModelRef.fileName))
				{
					return (ArmorySetModel)this.armorySetModelRef.LoadByType(typeof(ArmorySetModel));
				}
				return null;
			}
		}

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x060054AE RID: 21678 RVA: 0x001B53D0 File Offset: 0x001B35D0
		[Parameter("NPC", "NPC")]
		public CharacterModel npcModel
		{
			get
			{
				if (this.npcModelRef != null && !string.IsNullOrEmpty(this.npcModelRef.fileName))
				{
					return (CharacterModel)this.npcModelRef.LoadByType(typeof(CharacterModel));
				}
				return null;
			}
		}

		// Token: 0x060054AF RID: 21679 RVA: 0x001B541C File Offset: 0x001B361C
		public void UnloadResourceReferences()
		{
			if (this.npcModelRef != null)
			{
				this.npcModelRef.UnloadAsset();
			}
			if (this.armorySetModelRef != null)
			{
				this.armorySetModelRef.UnloadAsset();
			}
			if (this.image != null)
			{
				this.image.UnloadAsset();
			}
		}

		// Token: 0x040059D4 RID: 22996
		[ResourcesReference(typeof(Texture), false)]
		[Parameter("Texture", "")]
		public ResourcesReference image;

		// Token: 0x040059D5 RID: 22997
		[Parameter("Screen Type", "")]
		public GlobalUIData.eLoadingScreenType type;

		// Token: 0x040059D6 RID: 22998
		[SerializeField]
		private ResourcesReference armorySetModelRef;

		// Token: 0x040059D7 RID: 22999
		[Parameter("Override Display Name", "Item")]
		[Localized(false)]
		public string displayNameOverride;

		// Token: 0x040059D8 RID: 23000
		[SerializeField]
		private ResourcesReference npcModelRef;

		// Token: 0x040059D9 RID: 23001
		[Localized(false)]
		[Parameter("Location Name 1", "Location")]
		public string locationName1;

		// Token: 0x040059DA RID: 23002
		[Parameter("Location Name 2", "Location")]
		[Localized(false)]
		public string locationName2;
	}

	// Token: 0x02000AD1 RID: 2769
	[System.Serializable]
	public class LoadingScreenGroup
	{
		// Token: 0x040059DB RID: 23003
		public List<GlobalUIData.LoadingScreenSettings> settings = new List<GlobalUIData.LoadingScreenSettings>();

		// Token: 0x040059DC RID: 23004
		public ConditionMultiSets conditions = new ConditionMultiSets();
	}

	// Token: 0x02000AD2 RID: 2770
	[System.Serializable]
	public class ModelRevealSettings
	{
		// Token: 0x040059DD RID: 23005
		[Parameter("Restrict Rotation", "")]
		public bool restrictRotation;

		// Token: 0x040059DE RID: 23006
		[Parameter("Default Orientation (Euler Angles)", "")]
		public Vector3 defaultOrientation;

		// Token: 0x040059DF RID: 23007
		[Parameter("Rotation Range", "")]
		public Vector2 rotationRange;

		// Token: 0x040059E0 RID: 23008
		[Parameter("Auto Rotation Speed", "")]
		public float autoRotationSpeed;

		// Token: 0x040059E1 RID: 23009
		[Parameter("Hover Center", "")]
		public float hoverCenter;

		// Token: 0x040059E2 RID: 23010
		[Parameter("Hover Height", "")]
		public float hoverHeight;

		// Token: 0x040059E3 RID: 23011
		[Parameter("Vert Rotation", "")]
		public float vertRotation;

		// Token: 0x040059E4 RID: 23012
		[Parameter("Scale", "")]
		public float scale;

		// Token: 0x040059E5 RID: 23013
		[Parameter("Depth Offset", "")]
		public float depthOffset;

		// Token: 0x040059E6 RID: 23014
		[Parameter("Field of view", "")]
		public float fov = 50f;

		// Token: 0x040059E7 RID: 23015
		[Parameter("Center Bounding Box", "")]
		public bool centerBoundingBox;
	}
}
