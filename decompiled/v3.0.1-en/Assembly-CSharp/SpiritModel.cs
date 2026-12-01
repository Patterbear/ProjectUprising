using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020008DA RID: 2266
[TestWith("SpiritModelTests")]
[System.Serializable]
public class SpiritModel : GearModel
{
	// Token: 0x17000AD5 RID: 2773
	// (get) Token: 0x060043B6 RID: 17334 RVA: 0x00162AE0 File Offset: 0x00160CE0
	public int MaxEvoRarity
	{
		get
		{
			if (this.evolutionResult == null)
			{
				return this.rarity;
			}
			return this.evolutionResult.MaxEvoRarity;
		}
	}

	// Token: 0x17000AD6 RID: 2774
	// (get) Token: 0x060043B7 RID: 17335 RVA: 0x00162B08 File Offset: 0x00160D08
	public override string TexturePath
	{
		get
		{
			if (this.iconRef != null)
			{
				return this.iconRef.fileName;
			}
			return string.Empty;
		}
	}

	// Token: 0x17000AD7 RID: 2775
	// (get) Token: 0x060043B8 RID: 17336 RVA: 0x00162B28 File Offset: 0x00160D28
	public override string DefaultSpriteName
	{
		get
		{
			return "Icon_Spirit_Empty";
		}
	}

	// Token: 0x17000AD8 RID: 2776
	// (get) Token: 0x060043B9 RID: 17337 RVA: 0x00162B30 File Offset: 0x00160D30
	public override string DisplayName
	{
		get
		{
			return this.displayName;
		}
	}

	// Token: 0x17000AD9 RID: 2777
	// (get) Token: 0x060043BA RID: 17338 RVA: 0x00162B38 File Offset: 0x00160D38
	public override eGearType GearType
	{
		get
		{
			return eGearType.Spirit;
		}
	}

	// Token: 0x17000ADA RID: 2778
	// (get) Token: 0x060043BB RID: 17339 RVA: 0x00162B3C File Offset: 0x00160D3C
	public override bool Sellable
	{
		get
		{
			return this.canDestroy;
		}
	}

	// Token: 0x17000ADB RID: 2779
	// (get) Token: 0x060043BC RID: 17340 RVA: 0x00162B44 File Offset: 0x00160D44
	public bool HasBlueprints
	{
		get
		{
			return this.Blueprints.Count > 0;
		}
	}

	// Token: 0x17000ADC RID: 2780
	// (get) Token: 0x060043BD RID: 17341 RVA: 0x00162B54 File Offset: 0x00160D54
	public bool BlueprintsCompleted
	{
		get
		{
			foreach (BlueprintModel blueprintModel in this.Blueprints)
			{
				if (blueprintModel == null)
				{
					DebugSystem.LogError(this.internalName + " has a null blueprint assigned!");
				}
				else if (!blueprintModel.Completed)
				{
					return false;
				}
			}
			return true;
		}
	}

	// Token: 0x17000ADD RID: 2781
	// (get) Token: 0x060043BE RID: 17342 RVA: 0x00162BF0 File Offset: 0x00160DF0
	public int TotalBlueprintsCompleted
	{
		get
		{
			int num = 0;
			foreach (BlueprintModel blueprintModel in this.Blueprints)
			{
				if (blueprintModel == null)
				{
					DebugSystem.LogError(this.internalName + " has a null blueprint assigned!");
				}
				else if (blueprintModel.Completed)
				{
					num++;
				}
			}
			return num;
		}
	}

	// Token: 0x17000ADE RID: 2782
	// (get) Token: 0x060043BF RID: 17343 RVA: 0x00162C88 File Offset: 0x00160E88
	public List<BlueprintModel> Blueprints
	{
		get
		{
			if (this.blueprints == null || this.blueprints.Count == 0)
			{
				this.blueprints = new List<BlueprintModel>();
				if (this.armorBlueprint != null)
				{
					this.blueprints.Add(this.armorBlueprint);
				}
				if (this.weaponBlueprint != null)
				{
					this.blueprints.Add(this.weaponBlueprint);
				}
			}
			return this.blueprints;
		}
	}

	// Token: 0x17000ADF RID: 2783
	// (get) Token: 0x060043C0 RID: 17344 RVA: 0x00162D08 File Offset: 0x00160F08
	public string FullPortraitPath
	{
		get
		{
			if (this.FullPortraitRef != null)
			{
				return this.FullPortraitRef.fileName;
			}
			return string.Empty;
		}
	}

	// Token: 0x17000AE0 RID: 2784
	// (get) Token: 0x060043C1 RID: 17345 RVA: 0x00162D28 File Offset: 0x00160F28
	public ResourcesReference FullPortraitRef
	{
		get
		{
			if (string.IsNullOrEmpty(this.overridePrefabPath))
			{
				return this.fullPortraitRef;
			}
			if (this.cachedPortraitRef == null)
			{
				this.cachedPortraitRef = new ResourcesReference();
				CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
				if (currentCharacter == null)
				{
					UnityEngine.Debug.LogError("CharacterRecord is null");
					this.cachedPortraitRef = null;
					return this.fullPortraitRef;
				}
				RaceModel race = currentCharacter.GeneralRecord.race;
				string newValue = race.GetName().ToLower();
				string newValue2 = race.DyeModelToName(DyeCatalog.Instance.GetModel(currentCharacter.CustomizationRecord.skinDyeID));
				this.cachedPortraitRef.fileName = this.overridePrefabPath.Replace("{race}", newValue).Replace("{skin}", newValue2);
			}
			return this.cachedPortraitRef;
		}
	}

	// Token: 0x17000AE1 RID: 2785
	// (get) Token: 0x060043C2 RID: 17346 RVA: 0x00162DEC File Offset: 0x00160FEC
	public string PortraitImagePath
	{
		get
		{
			if (string.IsNullOrEmpty(this.overridePortraitPath) && this.portraitImageRef != null)
			{
				return this.portraitImageRef.fileName;
			}
			CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
			if (currentCharacter == null)
			{
				UnityEngine.Debug.LogError("CharacterRecord is null");
				return string.Empty;
			}
			RaceModel race = currentCharacter.GeneralRecord.race;
			string newValue = race.GetName().ToLower();
			string newValue2 = race.DyeModelToName(DyeCatalog.Instance.GetModel(currentCharacter.CustomizationRecord.skinDyeID));
			return this.overridePortraitPath.Replace("{race}", newValue).Replace("{skin}", newValue2);
		}
	}

	// Token: 0x17000AE2 RID: 2786
	// (get) Token: 0x060043C3 RID: 17347 RVA: 0x00162E94 File Offset: 0x00161094
	public bool CanEquip
	{
		get
		{
			return this.spiritType != SpiritModel.eType.EvoMaterial;
		}
	}

	// Token: 0x17000AE3 RID: 2787
	// (get) Token: 0x060043C4 RID: 17348 RVA: 0x00162EA4 File Offset: 0x001610A4
	public eItemRarity Rarity
	{
		get
		{
			return (eItemRarity)(this.rarity - 1);
		}
	}

	// Token: 0x17000AE4 RID: 2788
	// (get) Token: 0x060043C5 RID: 17349 RVA: 0x00162EB0 File Offset: 0x001610B0
	public Color RarityColor
	{
		get
		{
			return this.Rarity.GetColor();
		}
	}

	// Token: 0x17000AE5 RID: 2789
	// (get) Token: 0x060043C6 RID: 17350 RVA: 0x00162EC0 File Offset: 0x001610C0
	public Color TierColor
	{
		get
		{
			return GlobalUIData.Instance.GetTierColor(this.tier);
		}
	}

	// Token: 0x17000AE6 RID: 2790
	// (get) Token: 0x060043C7 RID: 17351 RVA: 0x00162ED4 File Offset: 0x001610D4
	public Color AlternativeTierColor
	{
		get
		{
			return GlobalUIData.Instance.GetAlternativeTierColor(this.tier);
		}
	}

	// Token: 0x060043C8 RID: 17352 RVA: 0x00162EE8 File Offset: 0x001610E8
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x060043C9 RID: 17353 RVA: 0x00162EF0 File Offset: 0x001610F0
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x060043CA RID: 17354 RVA: 0x00162F0C File Offset: 0x0016110C
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x060043CB RID: 17355 RVA: 0x00162F14 File Offset: 0x00161114
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x060043CC RID: 17356 RVA: 0x00162F34 File Offset: 0x00161134
	public int CostToEvolve()
	{
		return this.maxLevel * 100 * (this.evolutionIngredients.Count + this.itemIngredients.Count);
	}

	// Token: 0x060043CD RID: 17357 RVA: 0x00162F58 File Offset: 0x00161158
	public string GetSpiritElementIcon()
	{
		return this.element.GetSpriteName();
	}

	// Token: 0x060043CE RID: 17358 RVA: 0x00162F68 File Offset: 0x00161168
	public string GetSpiritElementName()
	{
		return this.element.GetLocalizedLabelForElement();
	}

	// Token: 0x060043CF RID: 17359 RVA: 0x00162F78 File Offset: 0x00161178
	public eElement? GetSpiritWeakElement()
	{
		return this.element.StrongAgainst();
	}

	// Token: 0x060043D0 RID: 17360 RVA: 0x00162F88 File Offset: 0x00161188
	public static string GetSpiritTypeString(SpiritModel.eType spiritType)
	{
		if (spiritType == SpiritModel.eType.EvoMaterial)
		{
			return "ID_UI_SPIRIT_EVOLVE_MATERIAL";
		}
		if (spiritType == SpiritModel.eType.EnhanceMaterial)
		{
			return "ID_UI_SPIRIT_POWERUP_MATERIAL";
		}
		return string.Format("ID_SPIRIT_{0}", spiritType.ToString());
	}

	// Token: 0x060043D1 RID: 17361 RVA: 0x00162FC4 File Offset: 0x001611C4
	public string GetSpiritTypeString()
	{
		return SpiritModel.GetSpiritTypeString(this.spiritType);
	}

	// Token: 0x060043D2 RID: 17362 RVA: 0x00162FD4 File Offset: 0x001611D4
	public string GetBackgroundIcon()
	{
		return this.background.GetIcon();
	}

	// Token: 0x060043D3 RID: 17363 RVA: 0x00162FE4 File Offset: 0x001611E4
	public string GetBackgroundPortraitTexture()
	{
		return this.background.GetPortraitTexture();
	}

	// Token: 0x060043D4 RID: 17364 RVA: 0x00162FF4 File Offset: 0x001611F4
	public string GetTypeIcon()
	{
		return SpiritModel.GetTypeIconString(this.spiritType);
	}

	// Token: 0x060043D5 RID: 17365 RVA: 0x00163004 File Offset: 0x00161204
	public static string GetTypeIconString(SpiritModel.eType spiritType)
	{
		switch (spiritType)
		{
		case SpiritModel.eType.Offensive:
			return "SWK_Icon_CrewPreference_Offensive";
		case SpiritModel.eType.Defensive:
			return "SWK_Icon_CrewPreference_Defensive";
		case SpiritModel.eType.Support:
			return "SWK_Icon_CrewPreference_Stealth";
		case SpiritModel.eType.Espionage:
			return "SWK_Icon_CrewPreference_Espionage";
		}
		return string.Empty;
	}

	// Token: 0x060043D6 RID: 17366 RVA: 0x0016305C File Offset: 0x0016125C
	public int GetDesiredSlot()
	{
		if (this.equippableInAutoAttack)
		{
			return 0;
		}
		if (this.equippableSlots.Count > 0)
		{
			return (int)this.equippableSlots[0];
		}
		return 0;
	}

	// Token: 0x060043D7 RID: 17367 RVA: 0x00163098 File Offset: 0x00161298
	public Color GetAlternativeTypeColor()
	{
		return SpiritModel.GetAlternativeSpiritTypeColor(this.spiritType);
	}

	// Token: 0x060043D8 RID: 17368 RVA: 0x001630A8 File Offset: 0x001612A8
	public static Color GetAlternativeSpiritTypeColor(SpiritModel.eType spiritType)
	{
		switch (spiritType)
		{
		case SpiritModel.eType.Offensive:
			return GlobalUIData.Instance.offenseAlternativeColor;
		case SpiritModel.eType.Defensive:
			return GlobalUIData.Instance.defenseAlternativeColor;
		case SpiritModel.eType.Support:
			return GlobalUIData.Instance.utilityAlternativeColor;
		case SpiritModel.eType.Espionage:
			return GlobalUIData.Instance.espionageAlternativeColor;
		}
		return Color.magenta;
	}

	// Token: 0x060043D9 RID: 17369 RVA: 0x00163114 File Offset: 0x00161314
	public Color GetTypeColor()
	{
		return SpiritModel.GetSpiritTypeColor(this.spiritType);
	}

	// Token: 0x060043DA RID: 17370 RVA: 0x00163124 File Offset: 0x00161324
	public static Color GetSpiritTypeColor(SpiritModel.eType spiritType)
	{
		switch (spiritType)
		{
		case SpiritModel.eType.Offensive:
			return GlobalUIData.Instance.offenseColor;
		case SpiritModel.eType.Defensive:
			return GlobalUIData.Instance.defenseColor;
		case SpiritModel.eType.Support:
			return GlobalUIData.Instance.utilityColor;
		case SpiritModel.eType.Espionage:
			return GlobalUIData.Instance.espionageColor;
		}
		return Color.magenta;
	}

	// Token: 0x17000AE7 RID: 2791
	// (get) Token: 0x060043DB RID: 17371 RVA: 0x00163190 File Offset: 0x00161390
	public override bool HasEvolution
	{
		get
		{
			return this.evolutionResult != null;
		}
	}

	// Token: 0x17000AE8 RID: 2792
	// (get) Token: 0x060043DC RID: 17372 RVA: 0x001631A0 File Offset: 0x001613A0
	public bool IsEquippable
	{
		get
		{
			return this.equippableInAutoAttack || ((this.equippableSlots.Count != 1 || this.equippableSlots[0] != eSlotNumber.None) && this.equippableSlots.Count > 0);
		}
	}

	// Token: 0x060043DD RID: 17373 RVA: 0x001631EC File Offset: 0x001613EC
	public bool EquippableInSlot(eSlotNumber slot)
	{
		return this.equippableSlots.Contains(slot);
	}

	// Token: 0x060043DE RID: 17374 RVA: 0x001631FC File Offset: 0x001613FC
	public void SetEquippableInSlot(eSlotNumber slot, bool setEquippable)
	{
		if (setEquippable)
		{
			if (!this.EquippableInSlot(slot))
			{
				this.equippableSlots.Add(slot);
			}
		}
		else if (this.EquippableInSlot(slot))
		{
			while (this.EquippableInSlot(slot))
			{
				this.equippableSlots.Remove(slot);
			}
		}
	}

	// Token: 0x060043DF RID: 17375 RVA: 0x00163258 File Offset: 0x00161458
	public string GetGestureIcon()
	{
		if (!this.IsEquippable)
		{
			return string.Empty;
		}
		if (this.equippableInAutoAttack)
		{
			return eSlotNumberExtensions.GetAutoAttackUISprite();
		}
		return ((eSlotNumber)this.GetDesiredSlot()).GetAssociatedUISprite();
	}

	// Token: 0x060043E0 RID: 17376 RVA: 0x00163294 File Offset: 0x00161494
	public string GetSlotName()
	{
		if (!this.IsEquippable)
		{
			return string.Empty;
		}
		if (this.equippableInAutoAttack)
		{
			return eSlotNumberExtensions.GetAutoAttackLocalizedString();
		}
		return ((eSlotNumber)this.GetDesiredSlot()).GetLocalizedLabelForSlot();
	}

	// Token: 0x060043E1 RID: 17377 RVA: 0x001632D0 File Offset: 0x001614D0
	public AutoAttackSetModel GetAutoAttackSet(eClass cls)
	{
		if (this.autoAttacks == null || !this.equippableInAutoAttack)
		{
			return null;
		}
		for (int i = 0; i < this.autoAttacks.Count; i++)
		{
			if (this.autoAttacks[i].classId == cls)
			{
				return this.autoAttacks[i];
			}
		}
		return null;
	}

	// Token: 0x060043E2 RID: 17378 RVA: 0x00163338 File Offset: 0x00161538
	public void SetAutoAttackSet(eClass cls, AutoAttackSetModel autoAttack)
	{
		if (autoAttack == this.GetAutoAttackSet(cls))
		{
			return;
		}
		this.autoAttacks.RemoveAll((AutoAttackSetModel aa) => aa.classId == cls);
		if (autoAttack != null)
		{
			this.autoAttacks.Add(autoAttack);
		}
	}

	// Token: 0x060043E3 RID: 17379 RVA: 0x0016339C File Offset: 0x0016159C
	public AbilityModel GetAbility(eClass cls)
	{
		if (this.abilities == null)
		{
			return null;
		}
		for (int i = 0; i < this.abilities.Count; i++)
		{
			if (this.abilities[i].classId == cls)
			{
				return this.abilities[i];
			}
		}
		return null;
	}

	// Token: 0x060043E4 RID: 17380 RVA: 0x001633F8 File Offset: 0x001615F8
	public AbilityModel GetAbility(eClass cls, eSlotNumber slot)
	{
		if (this.abilities == null)
		{
			return null;
		}
		for (int i = 0; i < this.abilities.Count; i++)
		{
			if (this.abilities[i].classId == cls && this.abilities[i].slotNumber == slot)
			{
				return this.abilities[i];
			}
		}
		return null;
	}

	// Token: 0x060043E5 RID: 17381 RVA: 0x0016346C File Offset: 0x0016166C
	public void SetAbility(eClass cls, eSlotNumber slot, AbilityModel ability)
	{
		if (ability == this.GetAbility(cls, slot))
		{
			return;
		}
		this.abilities.RemoveAll((AbilityModel a) => a.classId == cls && a.slotNumber == slot);
		if (ability != null)
		{
			this.abilities.Add(ability);
		}
	}

	// Token: 0x060043E6 RID: 17382 RVA: 0x001634DC File Offset: 0x001616DC
	public void RemoveAbilities(eSlotNumber slot)
	{
		this.abilities.RemoveAll((AbilityModel a) => a.slotNumber == slot);
	}

	// Token: 0x060043E7 RID: 17383 RVA: 0x00163510 File Offset: 0x00161710
	public override OrderedHashtable GetServerData()
	{
		OrderedHashtable serverData = base.GetServerData();
		serverData["curveId"] = ((!(this.xpCurve == null)) ? this.xpCurve.GetId() : 0);
		serverData["evolutionResult"] = ((!(this.evolutionResult == null)) ? this.evolutionResult.GetId() : 0);
		serverData["baseSpirit"] = ((!(this.baseSpirit == null)) ? this.baseSpirit.GetId() : 0);
		serverData["fallbackSpirit"] = ((!(this.fallbackSpirit == null)) ? this.fallbackSpirit.GetName() : string.Empty);
		serverData["element"] = (int)this.element;
		serverData["tier"] = this.tier;
		ArrayList arrayList = new ArrayList();
		foreach (SpiritModel spiritModel in this.evolutionIngredients)
		{
			if (spiritModel == null)
			{
				UnityEngine.Debug.LogError("The spirit has invalid spirit ingredient: " + this.internalName);
				break;
			}
			arrayList.Add(spiritModel.GetId());
		}
		serverData["evolutionIngredients"] = arrayList;
		ArrayList arrayList2 = new ArrayList();
		foreach (ItemModel itemModel in this.itemIngredients)
		{
			if (itemModel == null)
			{
				UnityEngine.Debug.LogError("The spirit has invalid item ingredient: " + this.internalName);
				break;
			}
			arrayList2.Add(itemModel.GetId());
		}
		serverData["itemIngredients"] = arrayList2;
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
		serverData["blueprintArmor"] = ((!(this.armorBlueprint != null)) ? Dot.EmptyArray : this.armorBlueprint.ToArray());
		serverData["blueprintWeapon"] = ((!(this.weaponBlueprint != null)) ? Dot.EmptyArray : this.weaponBlueprint.ToArray());
		return serverData;
	}

	// Token: 0x060043E8 RID: 17384 RVA: 0x0016388C File Offset: 0x00161A8C
	public override string ConvertCustomFieldToString(Type fieldType, object value)
	{
		if (fieldType != typeof(StatModifierModel))
		{
			return string.Empty;
		}
		StatModifierModel statModifierModel = (StatModifierModel)value;
		if (statModifierModel == null)
		{
			return string.Empty;
		}
		string text = statModifierModel.affectedStat.ToString() + "|" + statModifierModel.amountFormula.Formula;
		StatAttribute statAttribute = StatsComponent.GetStatAttribute(statModifierModel.affectedStat);
		if (statAttribute != null)
		{
			if (statAttribute.ParameterType == typeof(eElement))
			{
				text = text + "|" + (eElement)statModifierModel.parameter;
			}
			else if (statAttribute.ParameterType == typeof(SpiritModel.eType))
			{
				text = text + "|" + (SpiritModel.eType)statModifierModel.parameter;
			}
			else if (statAttribute.ParameterType == typeof(AbilityModel))
			{
				AbilityModel model = AbilityCatalog.Instance.GetModel(statModifierModel.parameter);
				if (model != null)
				{
					text = text + "|" + model;
				}
				else
				{
					text += "|";
				}
			}
			else if (statAttribute.ParameterType == typeof(eFaction))
			{
				text = text + "|" + (eFaction)statModifierModel.parameter;
			}
		}
		return text;
	}

	// Token: 0x060043E9 RID: 17385 RVA: 0x001639E0 File Offset: 0x00161BE0
	public string GetRarityLabel()
	{
		return string.Format("ID_UI_SPIRIT_RARITY_{0}", this.rarity);
	}

	// Token: 0x060043EA RID: 17386 RVA: 0x001639F8 File Offset: 0x00161BF8
	public void GetRarityGradientColors(out Color topColor, out Color bottomColor)
	{
		switch (this.rarity)
		{
		case 1:
			topColor = new Color(1f, 1f, 1f);
			bottomColor = new Color(0.6f, 0.6f, 0.6f);
			return;
		case 2:
			topColor = new Color(0.7490196f, 0.9372549f, 0.3647059f);
			bottomColor = new Color(0.26666668f, 0.65882355f, 0.0627451f);
			return;
		case 3:
			topColor = new Color(0.4f, 0.8f, 1f);
			bottomColor = new Color(0f, 0.6f, 1f);
			return;
		case 4:
			topColor = new Color(0.8f, 0.4f, 0.60784316f);
			bottomColor = new Color(0.6f, 0f, 1f);
			return;
		}
		topColor = new Color(1f, 0.8f, 0f);
		bottomColor = new Color(1f, 0.4f, 0.2f);
	}

	// Token: 0x040049D8 RID: 18904
	public const int MinRarity = 1;

	// Token: 0x040049D9 RID: 18905
	public const int MaxRarity = 7;

	// Token: 0x040049DA RID: 18906
	public static string[] AllowedVariables = new string[]
	{
		"Level",
		"Rarity"
	};

	// Token: 0x040049DB RID: 18907
	[ServerData]
	public string internalName = "New_Spirit";

	// Token: 0x040049DC RID: 18908
	[Localized(false)]
	public string displayName = "New Spirit";

	// Token: 0x040049DD RID: 18909
	[Localized(false)]
	public string description = string.Empty;

	// Token: 0x040049DE RID: 18910
	[ServerData]
	public SpiritModel.eGender gender;

	// Token: 0x040049DF RID: 18911
	[ServerData]
	public SpiritModel.eBackground background;

	// Token: 0x040049E0 RID: 18912
	[ServerData]
	public SpiritModel.eType spiritType;

	// Token: 0x040049E1 RID: 18913
	[ServerData]
	public eElement element;

	// Token: 0x040049E2 RID: 18914
	[ServerData]
	public bool unique;

	// Token: 0x040049E3 RID: 18915
	[ServerData]
	public int maxLevel;

	// Token: 0x040049E4 RID: 18916
	[ServerData]
	public int rarity;

	// Token: 0x040049E5 RID: 18917
	public bool alwaysSkipRevealSequence;

	// Token: 0x040049E6 RID: 18918
	[Parameter("Number Of Affixes", "Stats")]
	[ServerData]
	public int numberOfAffixes;

	// Token: 0x040049E7 RID: 18919
	[ServerData]
	public int cost;

	// Token: 0x040049E8 RID: 18920
	[ServerData]
	public SpiritModel fallbackSpirit;

	// Token: 0x040049E9 RID: 18921
	public SpiritModel.eSize size = SpiritModel.eSize.Medium;

	// Token: 0x040049EA RID: 18922
	[ServerData]
	public int powerConstant = 50;

	// Token: 0x040049EB RID: 18923
	[ServerData]
	public int sellConstant = 50;

	// Token: 0x040049EC RID: 18924
	public bool canDestroy = true;

	// Token: 0x040049ED RID: 18925
	public SpiritXPCurveModel xpCurve;

	// Token: 0x040049EE RID: 18926
	public int evolutionStage;

	// Token: 0x040049EF RID: 18927
	public int tier;

	// Token: 0x040049F0 RID: 18928
	public SpiritModel evolutionResult;

	// Token: 0x040049F1 RID: 18929
	public SpiritModel baseSpirit;

	// Token: 0x040049F2 RID: 18930
	[ServerData]
	public int evolutionResultLevel = 1;

	// Token: 0x040049F3 RID: 18931
	public int noInstanceUILevel = 1;

	// Token: 0x040049F4 RID: 18932
	[CSV(5)]
	public List<SpiritModel> evolutionIngredients;

	// Token: 0x040049F5 RID: 18933
	[CSV(20)]
	public List<ItemModel> itemIngredients;

	// Token: 0x040049F6 RID: 18934
	[CSV(5)]
	public List<StatModifierModel> statModifiers;

	// Token: 0x040049F7 RID: 18935
	public bool equippableInAutoAttack;

	// Token: 0x040049F8 RID: 18936
	[CSV(2)]
	public List<AutoAttackSetModel> autoAttacks;

	// Token: 0x040049F9 RID: 18937
	[CSV(1)]
	public List<eSlotNumber> equippableSlots;

	// Token: 0x040049FA RID: 18938
	[CSV(2)]
	public List<AbilityModel> abilities;

	// Token: 0x040049FB RID: 18939
	public ResourcesReference iconRef;

	// Token: 0x040049FC RID: 18940
	public BlueprintModel armorBlueprint;

	// Token: 0x040049FD RID: 18941
	public BlueprintModel weaponBlueprint;

	// Token: 0x040049FE RID: 18942
	private List<BlueprintModel> blueprints;

	// Token: 0x040049FF RID: 18943
	public ResourcesReference fullPortraitRef;

	// Token: 0x04004A00 RID: 18944
	public string overridePrefabPath;

	// Token: 0x04004A01 RID: 18945
	private ResourcesReference cachedPortraitRef;

	// Token: 0x04004A02 RID: 18946
	public ResourcesReference portraitImageRef;

	// Token: 0x04004A03 RID: 18947
	public string overridePortraitPath;

	// Token: 0x04004A04 RID: 18948
	public int id;

	// Token: 0x020008DB RID: 2267
	public enum eType
	{
		// Token: 0x04004A06 RID: 18950
		EvoMaterial,
		// Token: 0x04004A07 RID: 18951
		Offensive,
		// Token: 0x04004A08 RID: 18952
		Defensive,
		// Token: 0x04004A09 RID: 18953
		Balanced,
		// Token: 0x04004A0A RID: 18954
		Support,
		// Token: 0x04004A0B RID: 18955
		EnhanceMaterial,
		// Token: 0x04004A0C RID: 18956
		Hero,
		// Token: 0x04004A0D RID: 18957
		Espionage
	}

	// Token: 0x020008DC RID: 2268
	public enum eBackground
	{
		// Token: 0x04004A0F RID: 18959
		None,
		// Token: 0x04004A10 RID: 18960
		Imperial,
		// Token: 0x04004A11 RID: 18961
		Diplomatic,
		// Token: 0x04004A12 RID: 18962
		Criminal,
		// Token: 0x04004A13 RID: 18963
		Technical,
		// Token: 0x04004A14 RID: 18964
		Warfare
	}

	// Token: 0x020008DD RID: 2269
	public enum eGender
	{
		// Token: 0x04004A16 RID: 18966
		None,
		// Token: 0x04004A17 RID: 18967
		Male,
		// Token: 0x04004A18 RID: 18968
		Female
	}

	// Token: 0x020008DE RID: 2270
	public enum eSize
	{
		// Token: 0x04004A1A RID: 18970
		Small = 1,
		// Token: 0x04004A1B RID: 18971
		Medium,
		// Token: 0x04004A1C RID: 18972
		Large
	}
}
