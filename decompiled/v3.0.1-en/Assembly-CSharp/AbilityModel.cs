using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Token: 0x020001DB RID: 475
[TestWith("AbilityModelTests")]
[Serializable]
public class AbilityModel : GearModel
{
	// Token: 0x06001065 RID: 4197 RVA: 0x000850F8 File Offset: 0x000832F8
	public static AbilityModel.AnimationList[] EnsureAnimationListSize(AbilityModel.AnimationList[] targetArray)
	{
		int num = Enum.GetNames(typeof(eWeaponVariety)).Length - 1;
		if (targetArray.Length < num)
		{
			AbilityModel.AnimationList[] array = new AbilityModel.AnimationList[targetArray.Length];
			targetArray.CopyTo(array, 0);
			targetArray = new AbilityModel.AnimationList[num];
			for (int i = 0; i < num; i++)
			{
				targetArray[i] = new AbilityModel.AnimationList();
			}
			array.CopyTo(targetArray, 0);
		}
		return targetArray;
	}

	// Token: 0x17000254 RID: 596
	// (get) Token: 0x06001066 RID: 4198 RVA: 0x00085160 File Offset: 0x00083360
	public static int NumAbilitySlots
	{
		get
		{
			return Enum.GetNames(typeof(eSlotNumber)).Length - 1;
		}
	}

	// Token: 0x17000255 RID: 597
	// (get) Token: 0x06001067 RID: 4199 RVA: 0x00085178 File Offset: 0x00083378
	public bool IsInstant
	{
		get
		{
			return this.duration == 0f;
		}
	}

	// Token: 0x17000256 RID: 598
	// (get) Token: 0x06001068 RID: 4200 RVA: 0x00085188 File Offset: 0x00083388
	public bool IsPermanent
	{
		get
		{
			return this.duration < 0f;
		}
	}

	// Token: 0x17000257 RID: 599
	// (get) Token: 0x06001069 RID: 4201 RVA: 0x00085198 File Offset: 0x00083398
	public bool IsTemporary
	{
		get
		{
			return this.duration > 0f;
		}
	}

	// Token: 0x17000258 RID: 600
	// (get) Token: 0x0600106A RID: 4202 RVA: 0x000851A8 File Offset: 0x000833A8
	public float Duration
	{
		get
		{
			return this.duration;
		}
	}

	// Token: 0x17000259 RID: 601
	// (get) Token: 0x0600106B RID: 4203 RVA: 0x000851B0 File Offset: 0x000833B0
	public int CastingAnimationIndex
	{
		get
		{
			if (this.castingAnimation != AbilityConstants.eAbilityAnimation.None)
			{
				return (int)this.castingAnimation;
			}
			return this.customAnimationIndex;
		}
	}

	// Token: 0x1700025A RID: 602
	// (get) Token: 0x0600106C RID: 4204 RVA: 0x000851CC File Offset: 0x000833CC
	public bool IsPassive
	{
		get
		{
			return this.slotNumber == eSlotNumber.Passive || this.slotNumber == eSlotNumber.Passive2;
		}
	}

	// Token: 0x1700025B RID: 603
	// (get) Token: 0x0600106D RID: 4205 RVA: 0x000851E8 File Offset: 0x000833E8
	public bool IsActive
	{
		get
		{
			return this.slotNumber != eSlotNumber.Passive && this.slotNumber != eSlotNumber.Passive2;
		}
	}

	// Token: 0x0600106E RID: 4206 RVA: 0x00085208 File Offset: 0x00083408
	public static bool IsPassiveSlot(eSlotNumber slotNumber)
	{
		return slotNumber == eSlotNumber.Passive || slotNumber == eSlotNumber.Passive2;
	}

	// Token: 0x0600106F RID: 4207 RVA: 0x00085218 File Offset: 0x00083418
	public static bool IsActiveSlot(eSlotNumber slotNumber)
	{
		return slotNumber != eSlotNumber.Passive && slotNumber != eSlotNumber.Passive2;
	}

	// Token: 0x1700025C RID: 604
	// (get) Token: 0x06001070 RID: 4208 RVA: 0x0008522C File Offset: 0x0008342C
	public bool IsUserControlledDuration
	{
		get
		{
			return this.inputMode == AbilityModel.eInputMode.Channeled || this.inputMode == AbilityModel.eInputMode.DirectionalChanneled || this.inputMode == AbilityModel.eInputMode.Charged || this.inputMode == AbilityModel.eInputMode.RangedCharged;
		}
	}

	// Token: 0x1700025D RID: 605
	// (get) Token: 0x06001071 RID: 4209 RVA: 0x00085260 File Offset: 0x00083460
	// (set) Token: 0x06001072 RID: 4210 RVA: 0x00085268 File Offset: 0x00083468
	public bool IsValid { get; set; }

	// Token: 0x1700025E RID: 606
	// (get) Token: 0x06001073 RID: 4211 RVA: 0x00085274 File Offset: 0x00083474
	public string BackgroundIconPath
	{
		get
		{
			if (this.backgroundIconRef != null)
			{
				return this.backgroundIconRef.fileName;
			}
			return string.Empty;
		}
	}

	// Token: 0x06001074 RID: 4212 RVA: 0x00085294 File Offset: 0x00083494
	public void OnEnable()
	{
	}

	// Token: 0x06001075 RID: 4213 RVA: 0x00085298 File Offset: 0x00083498
	public bool EquippableInSlot(eSlotNumber slot)
	{
		return slot == this.slotNumber;
	}

	// Token: 0x06001076 RID: 4214 RVA: 0x000852A4 File Offset: 0x000834A4
	public override string GetName()
	{
		return this.abilityName;
	}

	// Token: 0x06001077 RID: 4215 RVA: 0x000852AC File Offset: 0x000834AC
	public override void SetName(string newName)
	{
		if (this.abilityName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.abilityName = newName;
	}

	// Token: 0x06001078 RID: 4216 RVA: 0x000852CC File Offset: 0x000834CC
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06001079 RID: 4217 RVA: 0x000852D4 File Offset: 0x000834D4
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x1700025F RID: 607
	// (get) Token: 0x0600107A RID: 4218 RVA: 0x000852F0 File Offset: 0x000834F0
	public override string TexturePath
	{
		get
		{
			if (this.backgroundIconRef != null)
			{
				return this.backgroundIconRef.fileName;
			}
			return string.Empty;
		}
	}

	// Token: 0x17000260 RID: 608
	// (get) Token: 0x0600107B RID: 4219 RVA: 0x00085310 File Offset: 0x00083510
	public override string DefaultSpriteName
	{
		get
		{
			return "Icon_Type_Placeholder";
		}
	}

	// Token: 0x17000261 RID: 609
	// (get) Token: 0x0600107C RID: 4220 RVA: 0x00085318 File Offset: 0x00083518
	public override string DisplayName
	{
		get
		{
			return this.displayName;
		}
	}

	// Token: 0x17000262 RID: 610
	// (get) Token: 0x0600107D RID: 4221 RVA: 0x00085320 File Offset: 0x00083520
	public override eGearType GearType
	{
		get
		{
			return eGearType.Ability;
		}
	}

	// Token: 0x0600107E RID: 4222 RVA: 0x00085324 File Offset: 0x00083524
	public string GetTypeIcon()
	{
		return this.element.GetSpriteName();
	}

	// Token: 0x17000263 RID: 611
	// (get) Token: 0x0600107F RID: 4223 RVA: 0x00085334 File Offset: 0x00083534
	public string WeaponRequirementString
	{
		get
		{
			if (this.weaponRequirements.Count == 0)
			{
				return string.Empty;
			}
			string message = "ID_UI_WEAPONREQUIREMENT";
			this.weaponRequirements.ForEach(delegate(eWeaponVariety req)
			{
				message = message + "_" + req.ToString();
			});
			return message.ToUpper();
		}
	}

	// Token: 0x06001080 RID: 4224 RVA: 0x0008538C File Offset: 0x0008358C
	public bool IsValidWeapon(eWeaponVariety variety)
	{
		foreach (eWeaponVariety eWeaponVariety in this.weaponRequirements)
		{
			if (eWeaponVariety == variety)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001081 RID: 4225 RVA: 0x000853FC File Offset: 0x000835FC
	public string GetGestureIcon()
	{
		switch (this.slotNumber)
		{
		case eSlotNumber.Mobility:
			return "SWK_Icon_Gesture_DoubleTap";
		case eSlotNumber.Charge:
			return "SWK_Icon_Gesture_DragHero";
		case eSlotNumber.AOE:
			return "SWK_Icon_Gesture_TapHero";
		case eSlotNumber.Ultimate:
			return "SWK_Icon_Gesture_Ultimate";
		case eSlotNumber.Passive:
		case eSlotNumber.Passive2:
			return "SWK_Icon_PartyMemberEmpty";
		default:
			return string.Empty;
		}
	}

	// Token: 0x06001082 RID: 4226 RVA: 0x00085458 File Offset: 0x00083658
	public void PreloadAudio()
	{
		if (AudioHierarchyHelper.Instance != null && GameStateManager.Instance.State == eGameState.Dungeon)
		{
			AudioHierarchyHelper.Instance.LoadLevelSounds(this.audioPrefab.Value as GameObject, this.audioLocation.Value);
		}
	}

	// Token: 0x06001083 RID: 4227 RVA: 0x000854AC File Offset: 0x000836AC
	public void PreloadEffects()
	{
		if (this.passiveEffects != null)
		{
			this.passiveEffects.Preload();
		}
		if (GameStateManager.Instance.State != eGameState.Dungeon)
		{
			return;
		}
		if (this.preparingEffectModel != null)
		{
			this.preparingEffectModel.Preload();
		}
		if (this.castingEffectModel != null)
		{
			this.castingEffectModel.Preload();
		}
		if (this.hitEffectModel != null)
		{
			this.hitEffectModel.Preload();
		}
		if (this.endEffectModel != null)
		{
			this.endEffectModel.Preload();
		}
	}

	// Token: 0x06001084 RID: 4228 RVA: 0x00085558 File Offset: 0x00083758
	public override bool MatchesFilter(uint filter)
	{
		return ((filter & 8U) == 0U || this.slotNumber == eSlotNumber.AOE) && ((filter & 4U) == 0U || this.slotNumber == eSlotNumber.Charge) && ((filter & 2U) == 0U || this.slotNumber == eSlotNumber.Mobility) && ((filter & 32U) == 0U || this.slotNumber == eSlotNumber.Passive) && ((filter & 64U) == 0U || this.slotNumber == eSlotNumber.Passive2) && ((filter & 16U) == 0U || this.slotNumber == eSlotNumber.Ultimate);
	}

	// Token: 0x06001085 RID: 4229 RVA: 0x000855E4 File Offset: 0x000837E4
	public override OrderedHashtable GetServerData()
	{
		OrderedHashtable serverData = base.GetServerData();
		OrderedHashtable orderedHashtable = new OrderedHashtable();
		foreach (FieldInfo fieldInfo in this.lootBoostData.GetType().GetFields())
		{
			if (fieldInfo.GetCustomAttributes(typeof(ServerDataAttribute), true).Length > 0)
			{
				object obj = fieldInfo.GetValue(this.lootBoostData);
				if (fieldInfo.FieldType == typeof(GenericFormulaValueModel))
				{
					obj = (obj as GenericFormulaValueModel).ToString();
					if (obj == null || string.Empty == obj.ToString())
					{
						Debug.LogError(this.GetName() + "." + fieldInfo.Name + " is empty");
						obj = "0";
					}
				}
				orderedHashtable[fieldInfo.Name] = obj;
			}
		}
		serverData["lootBoostData"] = orderedHashtable;
		return serverData;
	}

	// Token: 0x04000D08 RID: 3336
	[ServerData]
	public string abilityName = "Ability";

	// Token: 0x04000D09 RID: 3337
	[Localized(false)]
	public string displayName;

	// Token: 0x04000D0A RID: 3338
	[Localized(false)]
	public string description;

	// Token: 0x04000D0B RID: 3339
	public string line;

	// Token: 0x04000D0C RID: 3340
	public eElement element;

	// Token: 0x04000D0D RID: 3341
	public eSlotNumber slotNumber;

	// Token: 0x04000D0E RID: 3342
	public eClass classId = eClass.Invalid;

	// Token: 0x04000D0F RID: 3343
	public AbilityModel baseAbility;

	// Token: 0x04000D10 RID: 3344
	public int rank;

	// Token: 0x04000D11 RID: 3345
	public AbilityModel.eGesture gesture;

	// Token: 0x04000D12 RID: 3346
	public AbilityModel.eInputMode inputMode;

	// Token: 0x04000D13 RID: 3347
	public bool prioritizeEnemyTargets;

	// Token: 0x04000D14 RID: 3348
	public float cooldown;

	// Token: 0x04000D15 RID: 3349
	public float startingCooldown;

	// Token: 0x04000D16 RID: 3350
	public int tooltipManaCost;

	// Token: 0x04000D17 RID: 3351
	public List<AbilityRequirement> availabilityRequirements;

	// Token: 0x04000D18 RID: 3352
	public List<AbilityRequirement> targetRequirements;

	// Token: 0x04000D19 RID: 3353
	public List<AbilityRequirement> sustainRequirements;

	// Token: 0x04000D1A RID: 3354
	public List<eWeaponVariety> weaponRequirements;

	// Token: 0x04000D1B RID: 3355
	public float range;

	// Token: 0x04000D1C RID: 3356
	public float duration;

	// Token: 0x04000D1D RID: 3357
	public float leadingLocaionTime = 1f;

	// Token: 0x04000D1E RID: 3358
	public float locationHeightOffset;

	// Token: 0x04000D1F RID: 3359
	public float maxTurningTrackingRate = -1f;

	// Token: 0x04000D20 RID: 3360
	public bool castEndEffectsOnInterrupt;

	// Token: 0x04000D21 RID: 3361
	public AbilityRandomTargetInputData randomTargetInputData;

	// Token: 0x04000D22 RID: 3362
	public AbilityConstants.ePreparingAnimation preparingAnimation;

	// Token: 0x04000D23 RID: 3363
	public AbilityConstants.eAbilityAnimation castingAnimation = AbilityConstants.eAbilityAnimation.None;

	// Token: 0x04000D24 RID: 3364
	public int customAnimationIndex;

	// Token: 0x04000D25 RID: 3365
	public EffectModel preparingEffectModel;

	// Token: 0x04000D26 RID: 3366
	public EffectModel castingEffectModel;

	// Token: 0x04000D27 RID: 3367
	public EffectModel hitEffectModel;

	// Token: 0x04000D28 RID: 3368
	public EffectModel endEffectModel;

	// Token: 0x04000D29 RID: 3369
	public EffectModel passiveEffects;

	// Token: 0x04000D2A RID: 3370
	public ResourcesReference backgroundIconRef;

	// Token: 0x04000D2B RID: 3371
	public ResourcesReference audioPrefab;

	// Token: 0x04000D2C RID: 3372
	public SceneReference audioLocation = new SceneReference();

	// Token: 0x04000D2D RID: 3373
	public float channeledEffectsTickTime;

	// Token: 0x04000D2E RID: 3374
	public float secondaryRange;

	// Token: 0x04000D2F RID: 3375
	public bool canMoveWhileCasting;

	// Token: 0x04000D30 RID: 3376
	public bool useAttackSpeed;

	// Token: 0x04000D31 RID: 3377
	public bool hideEquippedWeapon;

	// Token: 0x04000D32 RID: 3378
	public AbilityModel.AnimationSet abilityAnimations;

	// Token: 0x04000D33 RID: 3379
	public bool AnimationIsComplex = true;

	// Token: 0x04000D34 RID: 3380
	public LootBoostData lootBoostData;

	// Token: 0x04000D35 RID: 3381
	public eGender animationGender;

	// Token: 0x04000D36 RID: 3382
	public eWeaponVariety animationWeaponType;

	// Token: 0x04000D37 RID: 3383
	public int id;

	// Token: 0x020001DC RID: 476
	public enum eInputMode
	{
		// Token: 0x04000D3A RID: 3386
		None,
		// Token: 0x04000D3B RID: 3387
		Bolt,
		// Token: 0x04000D3C RID: 3388
		Singularity,
		// Token: 0x04000D3D RID: 3389
		Location,
		// Token: 0x04000D3E RID: 3390
		SelfTarget,
		// Token: 0x04000D3F RID: 3391
		Channeled,
		// Token: 0x04000D40 RID: 3392
		RandomTargets,
		// Token: 0x04000D41 RID: 3393
		DirectionalChanneled,
		// Token: 0x04000D42 RID: 3394
		Charged,
		// Token: 0x04000D43 RID: 3395
		SingleTarget,
		// Token: 0x04000D44 RID: 3396
		MobilityLocation,
		// Token: 0x04000D45 RID: 3397
		Whirlwind,
		// Token: 0x04000D46 RID: 3398
		RangedCharged,
		// Token: 0x04000D47 RID: 3399
		mobility,
		// Token: 0x04000D48 RID: 3400
		LeadingLocation,
		// Token: 0x04000D49 RID: 3401
		FriendlyTarget
	}

	// Token: 0x020001DD RID: 477
	public enum eGesture
	{
		// Token: 0x04000D4B RID: 3403
		None,
		// Token: 0x04000D4C RID: 3404
		DoubleTapSelf,
		// Token: 0x04000D4D RID: 3405
		DoubleTapTarget,
		// Token: 0x04000D4E RID: 3406
		DragFromSelf,
		// Token: 0x04000D4F RID: 3407
		TwoFingerTarget,
		// Token: 0x04000D50 RID: 3408
		LongTouchTarget,
		// Token: 0x04000D51 RID: 3409
		DragReverse
	}

	// Token: 0x020001DE RID: 478
	[Serializable]
	public class AnimationList
	{
		// Token: 0x06001086 RID: 4230 RVA: 0x000856D8 File Offset: 0x000838D8
		public AnimationList()
		{
			this.anims = new ResourcesReference[3];
		}

		// Token: 0x04000D52 RID: 3410
		public ResourcesReference[] anims;
	}

	// Token: 0x020001DF RID: 479
	[Serializable]
	public class AnimationSet
	{
		// Token: 0x06001087 RID: 4231 RVA: 0x000856EC File Offset: 0x000838EC
		public AnimationSet()
		{
			int num = Enum.GetNames(typeof(eWeaponVariety)).Length - 1;
			this.maleAnims = new AbilityModel.AnimationList[num];
			for (int i = 0; i < num; i++)
			{
				this.maleAnims[i] = new AbilityModel.AnimationList();
			}
			this.femaleAnims = new AbilityModel.AnimationList[num];
			for (int j = 0; j < num; j++)
			{
				this.femaleAnims[j] = new AbilityModel.AnimationList();
			}
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x0008576C File Offset: 0x0008396C
		public bool IsComplex(eWeaponVariety weaponType, eGender gender)
		{
			AbilityModel.AnimationList[] array = (gender != eGender.Male) ? this.femaleAnims : this.maleAnims;
			return weaponType != eWeaponVariety.None && array.Length >= 1 && (eWeaponVariety)array.Length > weaponType && array[(int)weaponType].anims.Length >= 3 && (array[(int)weaponType].anims[0].Value != null && array[(int)weaponType].anims[1].Value != null) && array[(int)weaponType].anims[2].Value != null;
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x00085808 File Offset: 0x00083A08
		public AbilityModel.AnimationList GetAnimationSet(eWeaponVariety weaponType, eGender gender)
		{
			if (weaponType == eWeaponVariety.None)
			{
				return null;
			}
			AbilityModel.AnimationList[] array;
			if (gender == eGender.Male)
			{
				array = this.maleAnims;
			}
			else
			{
				array = this.femaleAnims;
			}
			array = AbilityModel.EnsureAnimationListSize(array);
			return array[(int)weaponType];
		}

		// Token: 0x0600108A RID: 4234 RVA: 0x00085848 File Offset: 0x00083A48
		public void SetAnimationList(eWeaponVariety weaponType, eGender gender, AbilityModel.AnimationList list)
		{
			if (gender == eGender.Male)
			{
				this.maleAnims = AbilityModel.EnsureAnimationListSize(this.maleAnims);
				this.maleAnims[(int)weaponType] = list;
			}
			else
			{
				this.femaleAnims = AbilityModel.EnsureAnimationListSize(this.femaleAnims);
				this.femaleAnims[(int)weaponType] = list;
			}
		}

		// Token: 0x0600108B RID: 4235 RVA: 0x00085894 File Offset: 0x00083A94
		public void Preload(eWeaponVariety weaponType, eGender gender)
		{
			if (gender == eGender.Male)
			{
				if (weaponType == eWeaponVariety.None)
				{
					for (int i = 0; i < this.maleAnims.Length; i++)
					{
						for (int j = 0; j < this.maleAnims[i].anims.Length; j++)
						{
							if (this.maleAnims[i].anims[j] != null)
							{
								this.maleAnims[i].anims[j].Preload();
							}
						}
					}
				}
				else if (weaponType < (eWeaponVariety)this.maleAnims.Length)
				{
					for (int k = 0; k < this.maleAnims[(int)weaponType].anims.Length; k++)
					{
						if (this.maleAnims[(int)weaponType].anims[k] != null)
						{
							this.maleAnims[(int)weaponType].anims[k].Preload();
						}
					}
				}
			}
			if (gender == eGender.Female)
			{
				if (weaponType == eWeaponVariety.None)
				{
					for (int l = 0; l < this.femaleAnims.Length; l++)
					{
						for (int m = 0; m < this.femaleAnims[l].anims.Length; m++)
						{
							if (this.femaleAnims[l].anims[m] != null)
							{
								this.femaleAnims[l].anims[m].Preload();
							}
						}
					}
				}
				else if (weaponType < (eWeaponVariety)this.femaleAnims.Length)
				{
					for (int n = 0; n < this.femaleAnims[(int)weaponType].anims.Length; n++)
					{
						if (this.femaleAnims[(int)weaponType].anims[n] != null)
						{
							this.femaleAnims[(int)weaponType].anims[n].Preload();
						}
					}
				}
			}
		}

		// Token: 0x04000D53 RID: 3411
		public AbilityModel.AnimationList[] maleAnims;

		// Token: 0x04000D54 RID: 3412
		public AbilityModel.AnimationList[] femaleAnims;
	}
}
