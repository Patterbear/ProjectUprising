using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using EB;
using UnityEngine;

// Token: 0x0200022E RID: 558
[TestWith("CharacterModelTests")]
[System.Serializable]
public class CharacterModel : BaseDataModel
{
	// Token: 0x170002BE RID: 702
	// (get) Token: 0x060012E4 RID: 4836 RVA: 0x0008EF14 File Offset: 0x0008D114
	[Parameter("AI Behavior", "AI")]
	public ExternalBehaviorTree AIBehaviorTree
	{
		get
		{
			if (this.aiBehaviorTreeRef == null)
			{
				return null;
			}
			return this.aiBehaviorTreeRef.Value as ExternalBehaviorTree;
		}
	}

	// Token: 0x170002BF RID: 703
	// (get) Token: 0x060012E5 RID: 4837 RVA: 0x0008EF34 File Offset: 0x0008D134
	[Parameter("AI Trigger", "AI")]
	public FsmTemplate AITrigger
	{
		get
		{
			if (this.aiTriggerRef == null)
			{
				return null;
			}
			return this.aiTriggerRef.Value as FsmTemplate;
		}
	}

	// Token: 0x060012E6 RID: 4838 RVA: 0x0008EF54 File Offset: 0x0008D154
	public GlobalHolsteringData.HolsteredPosition GetHolsteredPosition()
	{
		if (null != this.holsteredWeaponSpecific)
		{
			return this.holsteredWeaponSpecific.GetHolsteredPosition(this.gender);
		}
		return GlobalHolsteringData.Instance.GetHolsteredPosition(this.weaponHolsteringVariety, this.gender);
	}

	// Token: 0x060012E7 RID: 4839 RVA: 0x0008EF9C File Offset: 0x0008D19C
	private string ModifyName(string name)
	{
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (currentCharacter != null)
		{
			RaceModel raceModel = currentCharacter.GeneralRecord.race;
			string newValue = raceModel.GetName().ToLower();
			string newValue2 = raceModel.DyeModelToName(DyeCatalog.Instance.GetModel(currentCharacter.CustomizationRecord.skinDyeID));
			name = name.Replace("{race}", newValue);
			name = name.Replace("{skin}", newValue2);
		}
		return name;
	}

	// Token: 0x170002C0 RID: 704
	// (get) Token: 0x060012E8 RID: 4840 RVA: 0x0008F00C File Offset: 0x0008D20C
	public string ModifiedPrefabName
	{
		get
		{
			if (!this.isRiley)
			{
				return this.prefabName;
			}
			return this.ModifyName(this.prefabName);
		}
	}

	// Token: 0x170002C1 RID: 705
	// (get) Token: 0x060012E9 RID: 4841 RVA: 0x0008F02C File Offset: 0x0008D22C
	public string ModifiedPortraitName
	{
		get
		{
			if (!this.isRiley)
			{
				return this.portraitName;
			}
			return this.ModifyName(this.portraitName);
		}
	}

	// Token: 0x170002C2 RID: 706
	// (get) Token: 0x060012EA RID: 4842 RVA: 0x0008F04C File Offset: 0x0008D24C
	public string ModifiedPIPPortraitName
	{
		get
		{
			if (string.IsNullOrEmpty(this.pipPortraitName))
			{
				return this.ModifiedPortraitName;
			}
			if (!this.isRiley)
			{
				return this.pipPortraitName;
			}
			return this.ModifyName(this.pipPortraitName);
		}
	}

	// Token: 0x170002C3 RID: 707
	// (get) Token: 0x060012EB RID: 4843 RVA: 0x0008F084 File Offset: 0x0008D284
	public string ModifiedDreamPortraitName
	{
		get
		{
			if (string.IsNullOrEmpty(this.dreamPortraitName))
			{
				return this.ModifiedPIPPortraitName;
			}
			if (!this.isRiley)
			{
				return this.dreamPortraitName;
			}
			return this.ModifyName(this.dreamPortraitName);
		}
	}

	// Token: 0x170002C4 RID: 708
	// (get) Token: 0x060012EC RID: 4844 RVA: 0x0008F0BC File Offset: 0x0008D2BC
	public float CharacterRadiusNormalized
	{
		get
		{
			return this.rvoRadius / 0.7f;
		}
	}

	// Token: 0x060012ED RID: 4845 RVA: 0x0008F0CC File Offset: 0x0008D2CC
	public override string GetName()
	{
		return this.name;
	}

	// Token: 0x060012EE RID: 4846 RVA: 0x0008F0D4 File Offset: 0x0008D2D4
	public override void SetName(string newName)
	{
		if (this.name != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.name = newName;
	}

	// Token: 0x060012EF RID: 4847 RVA: 0x0008F0F4 File Offset: 0x0008D2F4
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x060012F0 RID: 4848 RVA: 0x0008F0FC File Offset: 0x0008D2FC
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x060012F1 RID: 4849 RVA: 0x0008F118 File Offset: 0x0008D318
	public string PrefabNameFromGender(eGender gender)
	{
		string newValue = (gender != eGender.Male) ? "F" : "M";
		return this.ResourcePrefabName.Replace("{Gender}", newValue);
	}

	// Token: 0x170002C5 RID: 709
	// (get) Token: 0x060012F2 RID: 4850 RVA: 0x0008F14C File Offset: 0x0008D34C
	public string OverrideResourcePrefabName
	{
		get
		{
			if (!string.IsNullOrEmpty(this.overridePrefabName))
			{
				return string.Format("Bundles/{0}/{1}", this.resourceDirectory, this.overridePrefabName);
			}
			return this.ResourcePrefabName;
		}
	}

	// Token: 0x170002C6 RID: 710
	// (get) Token: 0x060012F3 RID: 4851 RVA: 0x0008F18C File Offset: 0x0008D38C
	public string ResourcePrefabName
	{
		get
		{
			return string.Format("Bundles/{0}/{1}", this.resourceDirectory, this.ModifiedPrefabName);
		}
	}

	// Token: 0x170002C7 RID: 711
	// (get) Token: 0x060012F4 RID: 4852 RVA: 0x0008F1AC File Offset: 0x0008D3AC
	public string ResourcePortraitPath
	{
		get
		{
			return string.Format("Bundles/UI/UI_Character_Portraits/{0}.png", this.ModifiedPortraitName);
		}
	}

	// Token: 0x170002C8 RID: 712
	// (get) Token: 0x060012F5 RID: 4853 RVA: 0x0008F1C0 File Offset: 0x0008D3C0
	public string ResourcePIPPortraitPath
	{
		get
		{
			return string.Format("Bundles/UI/UI_Character_Portraits/{0}.png", this.ModifiedPIPPortraitName);
		}
	}

	// Token: 0x170002C9 RID: 713
	// (get) Token: 0x060012F6 RID: 4854 RVA: 0x0008F1D4 File Offset: 0x0008D3D4
	public string ResourceDreamPortraitPath
	{
		get
		{
			return string.Format("Bundles/UI/UI_Character_Portraits/{0}.png", this.ModifiedDreamPortraitName);
		}
	}

	// Token: 0x060012F7 RID: 4855 RVA: 0x0008F1E8 File Offset: 0x0008D3E8
	public override OrderedHashtable GetServerData()
	{
		OrderedHashtable serverData = base.GetServerData();
		if (this.statPackageModel != null)
		{
			serverData["StatPackage"] = this.statPackageModel.GetId();
		}
		return serverData;
	}

	// Token: 0x060012F8 RID: 4856 RVA: 0x0008F22C File Offset: 0x0008D42C
	public void PreloadWithGender(eGender gender, bool overworld = false)
	{
		if (!string.IsNullOrEmpty(this.ResourcePrefabName) && this.isPlayer)
		{
			string text = this.PrefabNameFromGender(gender);
			if (overworld)
			{
				text += "_OW";
			}
			ObjectManager.instance.Preload(text, string.Empty);
		}
		this.Preload();
	}

	// Token: 0x060012F9 RID: 4857 RVA: 0x0008F288 File Offset: 0x0008D488
	public AbilityModel GetDefaultAbility(eSlotNumber slot)
	{
		foreach (AbilityModel abilityModel in this.defaultAbilities)
		{
			if (abilityModel.slotNumber == slot)
			{
				return abilityModel;
			}
		}
		return null;
	}

	// Token: 0x060012FA RID: 4858 RVA: 0x0008F300 File Offset: 0x0008D500
	private int HowManyPreSpawn()
	{
		switch (this.monsterType)
		{
		case eMonsterType.Minion:
			return 8;
		case eMonsterType.Standard:
			return 8;
		case eMonsterType.Champion:
			return 2;
		case eMonsterType.Boss:
			return 1;
		default:
			return 1;
		}
	}

	// Token: 0x060012FB RID: 4859 RVA: 0x0008F338 File Offset: 0x0008D538
	public override void Preload()
	{
		if (GameStateManager.Instance.State == eGameState.Dungeon)
		{
			eWeaponVariety monsterWeaponType = this.abilities.GetForLevel(GameStateManager.Instance.GetDungeonLevel()).monsterWeaponType;
			eGender monsterGender = this.abilities.GetForLevel(GameStateManager.Instance.GetDungeonLevel()).monsterGender;
			List<AbilityModel> list = this.abilities.GetForLevel(GameStateManager.Instance.GetDungeonLevel()).abilities;
			for (int i = 0; i < list.Count; i++)
			{
				list[i].abilityAnimations.Preload(monsterWeaponType, monsterGender);
				list[i].PreloadEffects();
				list[i].PreloadAudio();
			}
			foreach (AbilityModel abilityModel in this.defaultAbilities)
			{
				abilityModel.PreloadEffects();
			}
		}
		List<AbilityModel> list2 = this.abilities.GetCurrent().abilities;
		if (list2 != null && GameStateManager.Instance.State == eGameState.Dungeon)
		{
			for (int j = 0; j < list2.Count; j++)
			{
				if (list2[j] != null)
				{
					list2[j].PreloadEffects();
				}
			}
		}
		EffectModel effect = this.onDeathEffects.GetCurrent().effect;
		if (effect != null && GameStateManager.Instance.State == eGameState.Dungeon)
		{
			effect.Preload();
		}
		EffectModel effect2 = this.onSpawnEffects.GetCurrent().effect;
		if (effect2 != null && GameStateManager.Instance.State == eGameState.Dungeon)
		{
			effect2.Preload();
		}
		List<EffectModel> passives = this.abilities.GetCurrent().passives;
		if (passives != null && GameStateManager.Instance.State == eGameState.Dungeon)
		{
			for (int k = 0; k < passives.Count; k++)
			{
				if (passives[k] != null)
				{
					passives[k].Preload();
				}
			}
		}
		if (this.autoAttack != null && GameStateManager.Instance.State == eGameState.Dungeon)
		{
			this.autoAttack.Preload();
		}
		if (!string.IsNullOrEmpty(this.ResourcePrefabName) && !this.isPlayer)
		{
			ObjectManager.ResourceInfo resourceInfo = ObjectManager.instance.Preload(this.ResourcePrefabName, string.Empty);
			if (resourceInfo != null && resourceInfo.unavailableInstance != null)
			{
				GameObject gameObject = resourceInfo.unavailableInstance as GameObject;
				if (this.resourceDirectory == eResourceDirectory.Enemies)
				{
					for (int l = 0; l < gameObject.transform.childCount; l++)
					{
						Renderer component = gameObject.transform.GetChild(l).GetComponent<Renderer>();
						if (component != null && component.sharedMaterials.Length < 2 && component.sharedMaterial != null && component.sharedMaterial.shader != null)
						{
							string arg = component.sharedMaterial.shader.name + "-Alpha";
							Shader shader = Shader.Find(arg);
							if (shader != null)
							{
								Material sharedMaterial = component.sharedMaterial;
								Material material = component.material;
								component.material = sharedMaterial;
								material.shader = shader;
								component.sharedMaterials = new List<Material>(component.sharedMaterials)
								{
									material
								}.ToArray();
								DebugSystem.Log(string.Format("Preloaded shader {0} for instance {1}", arg, gameObject.name), "CharacterModel", LogType.Log);
							}
						}
					}
				}
			}
		}
		if (GameStateManager.Instance.State != eGameState.Overworld && this.audioPrefabs != null)
		{
			GameObject[] array = new GameObject[this.audioPrefabs.Count];
			for (int m = 0; m < this.audioPrefabs.Count; m++)
			{
				if (this.audioPrefabs[m] != null && this.audioPrefabs[m].Value != null)
				{
					array[m] = (this.audioPrefabs[m].Value as GameObject);
				}
			}
			AudioHierarchyHelper.Instance.LoadLevelSounds(array, this.audioTargetLocation.Value);
		}
		if (this.AIBehaviorTree != null)
		{
			ObjectManager.instance.Preload(this.AIBehaviorTree);
			this.AIBehaviorTree.BehaviorSource.Owner = this.AIBehaviorTree;
			this.AIBehaviorTree.BehaviorSource.CheckForSerialization(false, null);
			if (ObjectManager.instance.Pooled("EnemyCharacter", this.name) <= 0)
			{
				ObjectManager.instance.Pool(FusionLoader.Load("EnemyCharacter", eFileExtension.PREFAB), this.HowManyPreSpawn(), this.name, delegate(UnityEngine.Object obj)
				{
					GameObject gameObject2 = (GameObject)obj;
					BehaviorTree component2 = gameObject2.GetComponent<BehaviorTree>();
					component2.ExternalBehavior = this.AIBehaviorTree;
					component2.EnableBehavior();
				});
			}
		}
		if (this.AITrigger != null)
		{
			ObjectManager.instance.Preload(this.AITrigger);
		}
		if (!string.IsNullOrEmpty(this.portraitName))
		{
			UITextureAsync.PreloadTexture(this.ResourcePortraitPath);
		}
	}

	// Token: 0x060012FC RID: 4860 RVA: 0x0008F8A4 File Offset: 0x0008DAA4
	public void TryTurnOffShadowPlane(GameObject obj)
	{
		Transform transform = obj.transform.Find("ShadowPlane");
		if (!this.useShadowPlane || (PerformanceManager.DynamicShadowsEnabled && GameConstants.ProductSupportsRealtimeShadows) || !PerformanceManager.BlobShadowsEnabled)
		{
			if (transform != null)
			{
				transform.gameObject.SetActive(false);
			}
		}
		else if (this.useShadowPlane && transform != null)
		{
			transform.gameObject.SetActive(true);
		}
	}

	// Token: 0x04000ECA RID: 3786
	public static string[] AllowedVariables = new string[]
	{
		"Level",
		"DungeonScalar",
		"DungeonScalarMetapower",
		"DungeonScalarDamage",
		"DungeonScalarHealth"
	};

	// Token: 0x04000ECB RID: 3787
	[ServerData]
	[Parameter("Name", "Basics")]
	public new string name = "New Character";

	// Token: 0x04000ECC RID: 3788
	[Parameter("Auto Attack", "Basics")]
	public AutoAttackSetModel autoAttack;

	// Token: 0x04000ECD RID: 3789
	[Parameter("Portrait Name", "Basics")]
	public string portraitName;

	// Token: 0x04000ECE RID: 3790
	[Parameter("PIP Portrait Name", "Basics")]
	public string pipPortraitName;

	// Token: 0x04000ECF RID: 3791
	[Parameter("Dream Portrait Name", "Basics")]
	public string dreamPortraitName;

	// Token: 0x04000ED0 RID: 3792
	[Parameter("Resource Directory", "Basics")]
	public eResourceDirectory resourceDirectory = eResourceDirectory.Enemies;

	// Token: 0x04000ED1 RID: 3793
	[Parameter("Prefab Name", "Basics")]
	public string prefabName;

	// Token: 0x04000ED2 RID: 3794
	[Parameter("Override Prefab Name", "Basics")]
	public string overridePrefabName = string.Empty;

	// Token: 0x04000ED3 RID: 3795
	[Parameter("Elemental Type", "Basics")]
	public eDamageType elementalType;

	// Token: 0x04000ED4 RID: 3796
	[Parameter("Audio Name", "Basics")]
	public string audioName;

	// Token: 0x04000ED5 RID: 3797
	[Parameter("Footstep Sound Name", "Basics")]
	public string footstepSoundName;

	// Token: 0x04000ED6 RID: 3798
	[Nullable]
	[Parameter("Override Indicator", "Basics")]
	public ResourcesReference overrideIndicator;

	// Token: 0x04000ED7 RID: 3799
	[Parameter("Is NPC", "Basics")]
	[ServerData]
	public bool isNPC;

	// Token: 0x04000ED8 RID: 3800
	[Parameter("Is Merchant?", "Basics")]
	public bool isMerchant;

	// Token: 0x04000ED9 RID: 3801
	[Parameter("Merchant Type", "Basics")]
	public eMerchantType merchantType;

	// Token: 0x04000EDA RID: 3802
	[Parameter("Monster Class", "Basics")]
	public eMonsterClass monsterClass = eMonsterClass.Unknown;

	// Token: 0x04000EDB RID: 3803
	[Parameter("Faction", "Basics")]
	public eFaction faction = eFaction.Neutral;

	// Token: 0x04000EDC RID: 3804
	[Parameter("Runtime Generated NPC", "Basics")]
	public bool isRuntimeGeneratedNPC;

	// Token: 0x04000EDD RID: 3805
	[Parameter("Dialogue Text Color", "Basics")]
	public Color dialogueTextColor = GameConstants.DefaultDialogueColor;

	// Token: 0x04000EDE RID: 3806
	[Parameter("Ability Resource Type", "Class")]
	public eResourceType abilityResourceType = eResourceType.Energy;

	// Token: 0x04000EDF RID: 3807
	[Parameter("Default Abilities", "Class")]
	public List<AbilityModel> defaultAbilities;

	// Token: 0x04000EE0 RID: 3808
	[Parameter("Do Not Destroy On Death", "Class")]
	public bool doNotDestroyOnDeath;

	// Token: 0x04000EE1 RID: 3809
	[Parameter("Fade Immediately On Death", "Class")]
	public bool fadeImmediatelyOnDeath;

	// Token: 0x04000EE2 RID: 3810
	[Parameter("Play Fade On Death", "Class")]
	public bool playFadeOnDeath = true;

	// Token: 0x04000EE3 RID: 3811
	[Parameter("Play Death Animation", "Class")]
	public bool playDeathAnim = true;

	// Token: 0x04000EE4 RID: 3812
	[Parameter("Monster Abilities", "Class")]
	public CharacterModel.LevelSpecificAbilitiesSet abilities = new CharacterModel.LevelSpecificAbilitiesSet();

	// Token: 0x04000EE5 RID: 3813
	[Parameter("Spawn Effect", "Class")]
	public CharacterModel.LevelSpecificEffectSet onSpawnEffects = new CharacterModel.LevelSpecificEffectSet();

	// Token: 0x04000EE6 RID: 3814
	[Parameter("Death Effect", "Class")]
	public CharacterModel.LevelSpecificEffectSet onDeathEffects = new CharacterModel.LevelSpecificEffectSet();

	// Token: 0x04000EE7 RID: 3815
	[Parameter("Display Name", "UI")]
	public CharacterModel.LevelSpecificNameSet displayNamesLevelSpecific = new CharacterModel.LevelSpecificNameSet();

	// Token: 0x04000EE8 RID: 3816
	[Parameter("Show Name Above Character", "UI")]
	public bool showName;

	// Token: 0x04000EE9 RID: 3817
	[Parameter("Name Color", "UI")]
	public Color nameColor = new Color(0.9882353f, 0.654902f, 0.007843138f);

	// Token: 0x04000EEA RID: 3818
	[Parameter("UI Y Offset", "UI")]
	public float yOffset;

	// Token: 0x04000EEB RID: 3819
	[Parameter("Stat Package Override", "Stats")]
	public StatPackageModel statPackageModel;

	// Token: 0x04000EEC RID: 3820
	[ServerData]
	[Parameter("Damage", "Offensive Stats")]
	public GenericFormulaValueModel damageFormula;

	// Token: 0x04000EED RID: 3821
	[Parameter("Crit Rating", "Offensive Stats")]
	[ServerData]
	public GenericFormulaValueModel critRatingFormula;

	// Token: 0x04000EEE RID: 3822
	[ServerData]
	[Parameter("Crit Magnitude", "Offensive Stats")]
	public GenericFormulaValueModel critMagnitudeFormula;

	// Token: 0x04000EEF RID: 3823
	[ServerData]
	[Parameter("Crit", "Offensive Stats")]
	public GenericFormulaValueModel critFormula;

	// Token: 0x04000EF0 RID: 3824
	[ServerData]
	[Parameter("Attack Speed Rating", "Offensive Stats")]
	public GenericFormulaValueModel attackSpeedRatingFormula;

	// Token: 0x04000EF1 RID: 3825
	[ServerData]
	[Parameter("Base Attack Speed", "Offensive Stats")]
	public float attackSpeed = 1f;

	// Token: 0x04000EF2 RID: 3826
	[ServerData]
	[Parameter("Attack Speed Variation Per Character", "Offensive Stats")]
	public float attackSpeedVariation;

	// Token: 0x04000EF3 RID: 3827
	[Parameter("Armor Penetration Rating", "Offensive Stats")]
	[ServerData]
	public GenericFormulaValueModel armorPenetrationRatingFormula;

	// Token: 0x04000EF4 RID: 3828
	[ServerData]
	[Parameter("Armor Penetration", "Offensive Stats")]
	public GenericFormulaValueModel armorPenetrationFormula;

	// Token: 0x04000EF5 RID: 3829
	[Parameter("Power Rating", "Offensive Stats")]
	[ServerData]
	public GenericFormulaValueModel powerRatingFormula;

	// Token: 0x04000EF6 RID: 3830
	[Parameter("Accuracy Rating", "Offensive Stats")]
	[ServerData]
	public GenericFormulaValueModel accuracyRatingFormula;

	// Token: 0x04000EF7 RID: 3831
	[Parameter("Accuracy", "Offensive Stats")]
	[ServerData]
	public GenericFormulaValueModel accuracyFormula;

	// Token: 0x04000EF8 RID: 3832
	[ServerData]
	[Parameter("Max Health", "Defensive Stats")]
	public GenericFormulaValueModel maxHitPointsFormula;

	// Token: 0x04000EF9 RID: 3833
	[Parameter("Armor Rating", "Defensive Stats")]
	[ServerData]
	public GenericFormulaValueModel armorRatingFormula;

	// Token: 0x04000EFA RID: 3834
	[ServerData]
	[Parameter("Deflection", "Defensive Stats")]
	public GenericFormulaValueModel deflectionFormula;

	// Token: 0x04000EFB RID: 3835
	[ServerData]
	[Parameter("Deflection Rating", "Defensive Stats")]
	public GenericFormulaValueModel deflectionRatingFormula;

	// Token: 0x04000EFC RID: 3836
	[Parameter("Protection Rating", "Defensive Stats")]
	[ServerData]
	public GenericFormulaValueModel protectionRatingFormula;

	// Token: 0x04000EFD RID: 3837
	[Parameter("Dodge Rating", "Defensive Stats")]
	[ServerData]
	public GenericFormulaValueModel dodgeRatingFormula;

	// Token: 0x04000EFE RID: 3838
	[Parameter("Dodge", "Defensive Stats")]
	[ServerData]
	public GenericFormulaValueModel dodgeFormula;

	// Token: 0x04000EFF RID: 3839
	public List<ConditionComponent.eCondition> conditionImmunities = new List<ConditionComponent.eCondition>();

	// Token: 0x04000F00 RID: 3840
	public List<EffectDoT.eType> dotImmunities = new List<EffectDoT.eType>();

	// Token: 0x04000F01 RID: 3841
	[ServerData]
	[Parameter("Shove Immunity", "Immunities")]
	public bool shoveImmunity;

	// Token: 0x04000F02 RID: 3842
	[Parameter("Pull Immunity", "Immunities")]
	[ServerData]
	public bool pullImmunity;

	// Token: 0x04000F03 RID: 3843
	[ServerData]
	[Parameter("Bonus Movement Speed", "Utility Stats")]
	public GenericFormulaValueModel bonusMovementSpeedFormula;

	// Token: 0x04000F04 RID: 3844
	[Parameter("Control Rating", "Utility Stats")]
	[ServerData]
	public GenericFormulaValueModel controlRatingFormula;

	// Token: 0x04000F05 RID: 3845
	[ServerData]
	[Parameter("Control", "Utility Stats")]
	public GenericFormulaValueModel controlFormula;

	// Token: 0x04000F06 RID: 3846
	[Parameter("Resistance Rating", "Utility Stats")]
	[ServerData]
	public GenericFormulaValueModel resistanceRatingFormula;

	// Token: 0x04000F07 RID: 3847
	[Parameter("Resistance", "Utility Stats")]
	[ServerData]
	public GenericFormulaValueModel resistanceFormula;

	// Token: 0x04000F08 RID: 3848
	[Parameter("Recovery Rating", "Utility Stats")]
	[ServerData]
	public int recoveryRating;

	// Token: 0x04000F09 RID: 3849
	[Parameter("Max Energy", "Utility Stats")]
	[ServerData]
	public int maxEnergy;

	// Token: 0x04000F0A RID: 3850
	[Parameter("Starting Energy", "Utility Stats")]
	[ServerData]
	public int startingEnergy;

	// Token: 0x04000F0B RID: 3851
	[ServerData]
	[Parameter("Max Mana", "Utility Stats")]
	public int maxMana;

	// Token: 0x04000F0C RID: 3852
	[ServerData]
	[Parameter("Starting Mana", "Utility Stats")]
	public int startingMana;

	// Token: 0x04000F0D RID: 3853
	[ServerData]
	[Parameter("Mana Regeneration", "Utility Stats")]
	public float manaRegen;

	// Token: 0x04000F0E RID: 3854
	[ServerData]
	[Parameter("Health Regeneration", "Utility Stats")]
	public GenericFormulaValueModel healthRegenFormula;

	// Token: 0x04000F0F RID: 3855
	[Parameter("Monster Type", "Loot")]
	[ServerData]
	public eMonsterType monsterType;

	// Token: 0x04000F10 RID: 3856
	[Parameter("HP Reward Chance", "Loot")]
	[ServerData]
	public float hpRewardChance;

	// Token: 0x04000F11 RID: 3857
	[Parameter("Mana Reward Chance", "Loot")]
	[ServerData]
	public float manaRewardChance;

	// Token: 0x04000F12 RID: 3858
	[ServerData]
	[Parameter("XP Reward Radius", "Loot")]
	public float xpRewardRadius;

	// Token: 0x04000F13 RID: 3859
	[ServerData]
	[Parameter("Drops Loot From Children", "Loot")]
	public bool onlyDropsLootFromChildren;

	// Token: 0x04000F14 RID: 3860
	[ServerData]
	[Parameter("Speed", "Movement")]
	public float speed;

	// Token: 0x04000F15 RID: 3861
	[Parameter("Angular Speed Multipler", "Movement")]
	[ServerData]
	public float angularSpeedMultipler = 1f;

	// Token: 0x04000F16 RID: 3862
	[ServerData]
	[Parameter("Speed Variation Per Character", "Movement")]
	public float speedVariation;

	// Token: 0x04000F17 RID: 3863
	[Parameter("Overworld Speed", "Movement")]
	[ServerData]
	public float overworldSpeed;

	// Token: 0x04000F18 RID: 3864
	[ServerData]
	[Parameter("RVO Radius", "Movement")]
	public float rvoRadius;

	// Token: 0x04000F19 RID: 3865
	[Parameter("Height Offset", "Movement")]
	[ServerData]
	public float heightOffset;

	// Token: 0x04000F1A RID: 3866
	[ServerData]
	[Parameter("Size Scaling", "Movement")]
	public float sizeScale = 1f;

	// Token: 0x04000F1B RID: 3867
	[ServerData]
	[Parameter("Disable RVO When Stopped", "Movement")]
	public bool disableRVOWhenStopped;

	// Token: 0x04000F1C RID: 3868
	[Parameter("Audio Prefabs", "Audio")]
	public List<ResourcesReference> audioPrefabs;

	// Token: 0x04000F1D RID: 3869
	[Parameter("Location", "Audio")]
	public SceneReference audioTargetLocation = new SceneReference();

	// Token: 0x04000F1E RID: 3870
	[Parameter("Char State Sounds", "Audio")]
	public List<CharacterStateAudioTriggerModel> characterStateAudioTriggers;

	// Token: 0x04000F1F RID: 3871
	[Parameter("Show state triggers", "Audio")]
	public bool showCharacterStateTriggers;

	// Token: 0x04000F20 RID: 3872
	[Parameter("Slot Size", "AI")]
	public int slotSize = 1;

	// Token: 0x04000F21 RID: 3873
	[Parameter("Difficulty Rating", "AI")]
	[ServerData]
	public int difficultyRating;

	// Token: 0x04000F22 RID: 3874
	[Parameter("Detection Area", "AI")]
	public float detectionArea;

	// Token: 0x04000F23 RID: 3875
	public ResourcesReference aiBehaviorTreeRef;

	// Token: 0x04000F24 RID: 3876
	public ResourcesReference aiTriggerRef;

	// Token: 0x04000F25 RID: 3877
	[Parameter("Override Global Leash Range With Local", "AI")]
	public bool overrideLeash;

	// Token: 0x04000F26 RID: 3878
	[Parameter("Leash Distance", "AI")]
	public float leashDistance;

	// Token: 0x04000F27 RID: 3879
	[Parameter("Team", "AI")]
	public eTeamId team;

	// Token: 0x04000F28 RID: 3880
	[Parameter("Slot Access Priority Modifier", "AI")]
	public int slotPriority = 1;

	// Token: 0x04000F29 RID: 3881
	[Parameter("Min Level", "Spawning")]
	[ServerData]
	public int minLevel = 1;

	// Token: 0x04000F2A RID: 3882
	[ServerData]
	[Parameter("Max Level", "Spawning")]
	public int maxLevel = 99;

	// Token: 0x04000F2B RID: 3883
	[Parameter("Optional Kill", "Spawning")]
	public bool optionalKill;

	// Token: 0x04000F2C RID: 3884
	[Parameter("NPC Gender", "Basics")]
	public eGender gender;

	// Token: 0x04000F2D RID: 3885
	[Parameter("Shadow Plane", "Basics")]
	public bool useShadowPlane = true;

	// Token: 0x04000F2E RID: 3886
	[Parameter("Race", "Basics")]
	public RaceModel race;

	// Token: 0x04000F2F RID: 3887
	[Parameter("Filler Type", "Basics")]
	public SocialSpaceFillerSpawnerComponent.FillerType fillerType;

	// Token: 0x04000F30 RID: 3888
	[Parameter("NPC Equipment Class", "NPC")]
	public eClass characterClass;

	// Token: 0x04000F31 RID: 3889
	[Parameter("NPC Equipment", "NPC")]
	public List<EquipmentModel> npcEquipmentPrefabRefs;

	// Token: 0x04000F32 RID: 3890
	[Parameter("Skin Dye", "NPC")]
	public DyeModel skinDye;

	// Token: 0x04000F33 RID: 3891
	[Parameter("Hair Dye", "NPC")]
	public DyeModel hairDye;

	// Token: 0x04000F34 RID: 3892
	[Parameter("Armor Dye", "NPC")]
	public DyeModel armorDye;

	// Token: 0x04000F35 RID: 3893
	[Parameter("Percent HP Event", "Percent Events")]
	public List<PercentEventModel> percentEvents;

	// Token: 0x04000F36 RID: 3894
	[Parameter("ID", "Basics")]
	public int id;

	// Token: 0x04000F37 RID: 3895
	public bool isPlayer;

	// Token: 0x04000F38 RID: 3896
	[Parameter("Is Hologram", "Basics")]
	public bool isHologram;

	// Token: 0x04000F39 RID: 3897
	[Parameter("Is Riley", "Basics")]
	public bool isRiley;

	// Token: 0x04000F3A RID: 3898
	[Parameter("Holstering Variety", "Basics")]
	public eWeaponVariety weaponHolsteringVariety = eWeaponVariety.None;

	// Token: 0x04000F3B RID: 3899
	[Parameter("Title Id", "Basics")]
	public string titleId;

	// Token: 0x04000F3C RID: 3900
	[Nullable]
	[Parameter("Holstered Weapon", "Basics")]
	public EquipmentModel holsteredWeaponSpecific;

	// Token: 0x04000F3D RID: 3901
	[Parameter("Uses Animation Swap", "Basics")]
	public bool requiresAnimationSwapSystem;

	// Token: 0x0200022F RID: 559
	[System.Serializable]
	public abstract class LevelSpecificData
	{
		// Token: 0x04000F3E RID: 3902
		public int minLevel = 1;
	}

	// Token: 0x02000230 RID: 560
	[System.Serializable]
	public class LevelSpecificName : CharacterModel.LevelSpecificData
	{
		// Token: 0x04000F3F RID: 3903
		[Localized(false)]
		[Parameter("Display Name", "")]
		public string displayName = string.Empty;
	}

	// Token: 0x02000231 RID: 561
	[System.Serializable]
	public class LevelSpecificAbilities : CharacterModel.LevelSpecificData
	{
		// Token: 0x04000F40 RID: 3904
		[Parameter("Monster Weapon Type", "")]
		public eWeaponVariety monsterWeaponType = eWeaponVariety.None;

		// Token: 0x04000F41 RID: 3905
		[Parameter("Monster Gender", "")]
		public eGender monsterGender;

		// Token: 0x04000F42 RID: 3906
		[Parameter("Monster Abilities", "")]
		public List<AbilityModel> abilities = new List<AbilityModel>();

		// Token: 0x04000F43 RID: 3907
		[Parameter("Passive Abilities", "")]
		public List<EffectModel> passives = new List<EffectModel>();
	}

	// Token: 0x02000232 RID: 562
	[System.Serializable]
	public class LevelSpecificEffect : CharacterModel.LevelSpecificData
	{
		// Token: 0x04000F44 RID: 3908
		[Parameter("Effect", "")]
		public EffectModel effect;
	}

	// Token: 0x02000233 RID: 563
	[System.Serializable]
	public abstract class LevelSpecificDataSet<T> where T : CharacterModel.LevelSpecificData, new()
	{
		// Token: 0x06001303 RID: 4867 RVA: 0x0008F9DC File Offset: 0x0008DBDC
		public T GetCurrent()
		{
			int dungeonLevel = GameStateManager.Instance.GetDungeonLevel();
			return this.GetForLevel(dungeonLevel);
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x0008F9FC File Offset: 0x0008DBFC
		public T GetForLevel(int level)
		{
			T t = (T)((object)null);
			for (int i = 0; i < this.dataSet.Count; i++)
			{
				if (this.dataSet[i] != null)
				{
					if (level < this.dataSet[i].minLevel)
					{
						break;
					}
					t = this.dataSet[i];
				}
			}
			if (t == null)
			{
				t = Activator.CreateInstance<T>();
			}
			return t;
		}

		// Token: 0x04000F45 RID: 3909
		public List<T> dataSet = new List<T>
		{
			(T)((object)null)
		};
	}

	// Token: 0x02000234 RID: 564
	[System.Serializable]
	public class LevelSpecificNameSet : CharacterModel.LevelSpecificDataSet<CharacterModel.LevelSpecificName>
	{
	}

	// Token: 0x02000235 RID: 565
	[System.Serializable]
	public class LevelSpecificEffectSet : CharacterModel.LevelSpecificDataSet<CharacterModel.LevelSpecificEffect>
	{
	}

	// Token: 0x02000236 RID: 566
	[System.Serializable]
	public class LevelSpecificAbilitiesSet : CharacterModel.LevelSpecificDataSet<CharacterModel.LevelSpecificAbilities>
	{
	}
}
