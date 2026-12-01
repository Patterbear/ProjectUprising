using System;
using UnityEngine;

// Token: 0x02000571 RID: 1393
[Serializable]
public class EquipmentModel : BaseDataModel
{
	// Token: 0x17000632 RID: 1586
	// (get) Token: 0x06002CDB RID: 11483 RVA: 0x00104A08 File Offset: 0x00102C08
	public bool IsWeapon
	{
		get
		{
			return this.slot == Equipment.eSlot.Weapon;
		}
	}

	// Token: 0x17000633 RID: 1587
	// (get) Token: 0x06002CDC RID: 11484 RVA: 0x00104A14 File Offset: 0x00102C14
	public eWeaponVariety WeaponVariety
	{
		get
		{
			return (!this.IsWeapon) ? eWeaponVariety.None : this.weaponVariety;
		}
	}

	// Token: 0x17000634 RID: 1588
	// (get) Token: 0x06002CDD RID: 11485 RVA: 0x00104A30 File Offset: 0x00102C30
	public GameObject RightHandPrefab
	{
		get
		{
			if (this.rightHandPrefabRef == null)
			{
				return null;
			}
			return this.rightHandPrefabRef.Value as GameObject;
		}
	}

	// Token: 0x17000635 RID: 1589
	// (get) Token: 0x06002CDE RID: 11486 RVA: 0x00104A50 File Offset: 0x00102C50
	public GameObject LeftHandPrefab
	{
		get
		{
			if (this.leftHandPrefabRef == null)
			{
				return null;
			}
			return this.leftHandPrefabRef.Value as GameObject;
		}
	}

	// Token: 0x17000636 RID: 1590
	// (get) Token: 0x06002CDF RID: 11487 RVA: 0x00104A70 File Offset: 0x00102C70
	public GameObject FemalePrefab
	{
		get
		{
			if (this.femalePrefabRef == null)
			{
				return null;
			}
			return this.femalePrefabRef.Value as GameObject;
		}
	}

	// Token: 0x17000637 RID: 1591
	// (get) Token: 0x06002CE0 RID: 11488 RVA: 0x00104A90 File Offset: 0x00102C90
	public GameObject MalePrefab
	{
		get
		{
			if (this.malePrefabRef == null)
			{
				return null;
			}
			return this.malePrefabRef.Value as GameObject;
		}
	}

	// Token: 0x06002CE1 RID: 11489 RVA: 0x00104AB0 File Offset: 0x00102CB0
	public GlobalHolsteringData.HolsteredPosition GetHolsteredPosition(eGender gender)
	{
		if (gender == eGender.Male)
		{
			if (this.overrideMaleHolsteredPosition)
			{
				return this.maleHolsteredPositionOverride;
			}
		}
		else if (this.overrideFemaleHolsteredPosition)
		{
			return this.femaleHolsteredPositionOverride;
		}
		return GlobalHolsteringData.Instance.GetHolsteredPosition(this.weaponVariety, gender);
	}

	// Token: 0x06002CE2 RID: 11490 RVA: 0x00104B00 File Offset: 0x00102D00
	public override string GetName()
	{
		return this.equipmentName;
	}

	// Token: 0x06002CE3 RID: 11491 RVA: 0x00104B08 File Offset: 0x00102D08
	public override void SetName(string newName)
	{
		if (this.equipmentName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.equipmentName = newName;
	}

	// Token: 0x06002CE4 RID: 11492 RVA: 0x00104B28 File Offset: 0x00102D28
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002CE5 RID: 11493 RVA: 0x00104B30 File Offset: 0x00102D30
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x06002CE6 RID: 11494 RVA: 0x00104B4C File Offset: 0x00102D4C
	public GameObject GetPrefabForGender(eGender gender)
	{
		if (gender == eGender.Female)
		{
			return this.FemalePrefab;
		}
		if (gender == eGender.Male)
		{
			return this.MalePrefab;
		}
		return null;
	}

	// Token: 0x06002CE7 RID: 11495 RVA: 0x00104B6C File Offset: 0x00102D6C
	public string GetIconPathForGender(eGender gender)
	{
		if (gender == eGender.Female)
		{
			return this.iconFemaleRef.fileName;
		}
		if (gender == eGender.Male)
		{
			return this.iconMaleRef.fileName;
		}
		return null;
	}

	// Token: 0x06002CE8 RID: 11496 RVA: 0x00104BA0 File Offset: 0x00102DA0
	public string GetIconNameForGender(eGender gender)
	{
		if (gender == eGender.Female)
		{
			return this.iconNameFemale;
		}
		if (gender == eGender.Male)
		{
			return this.iconNameMale;
		}
		return null;
	}

	// Token: 0x17000638 RID: 1592
	// (get) Token: 0x06002CE9 RID: 11497 RVA: 0x00104BC0 File Offset: 0x00102DC0
	// (set) Token: 0x06002CEA RID: 11498 RVA: 0x00104BC8 File Offset: 0x00102DC8
	public bool ShowHairWithHelmet
	{
		get
		{
			return this._showHairWithHelmet;
		}
		set
		{
			this._showHairWithHelmet = value;
		}
	}

	// Token: 0x17000639 RID: 1593
	// (get) Token: 0x06002CEB RID: 11499 RVA: 0x00104BD4 File Offset: 0x00102DD4
	// (set) Token: 0x06002CEC RID: 11500 RVA: 0x00104BDC File Offset: 0x00102DDC
	public bool HideOnCharacter
	{
		get
		{
			return this._hideOnCharacter;
		}
		set
		{
			this._hideOnCharacter = value;
		}
	}

	// Token: 0x040035A0 RID: 13728
	public string equipmentName = "New Equipment";

	// Token: 0x040035A1 RID: 13729
	public int id;

	// Token: 0x040035A2 RID: 13730
	public eClass availableClass;

	// Token: 0x040035A3 RID: 13731
	public Equipment.eSlot slot;

	// Token: 0x040035A4 RID: 13732
	public eWeaponVariety weaponVariety;

	// Token: 0x040035A5 RID: 13733
	public string iconNameMale;

	// Token: 0x040035A6 RID: 13734
	public string iconNameFemale;

	// Token: 0x040035A7 RID: 13735
	public ResourcesReference iconMaleRef;

	// Token: 0x040035A8 RID: 13736
	public ResourcesReference iconFemaleRef;

	// Token: 0x040035A9 RID: 13737
	public bool noGenderedIcons;

	// Token: 0x040035AA RID: 13738
	public ResourcesReference maleDiffuseTextureRef;

	// Token: 0x040035AB RID: 13739
	public ResourcesReference malePauldronTextureRef;

	// Token: 0x040035AC RID: 13740
	public ResourcesReference malePauldronDyeMaskRef;

	// Token: 0x040035AD RID: 13741
	public ResourcesReference maleFaceTextureRef;

	// Token: 0x040035AE RID: 13742
	public ResourcesReference maleTattooRef;

	// Token: 0x040035AF RID: 13743
	public ResourcesReference maleDyeMaskRef;

	// Token: 0x040035B0 RID: 13744
	public ResourcesReference maleEquipmentDyeRef;

	// Token: 0x040035B1 RID: 13745
	public ResourcesReference femaleDiffuseTextureRef;

	// Token: 0x040035B2 RID: 13746
	public ResourcesReference femalePauldronTextureRef;

	// Token: 0x040035B3 RID: 13747
	public ResourcesReference femalePauldronDyeMaskRef;

	// Token: 0x040035B4 RID: 13748
	public ResourcesReference femaleFaceTextureRef;

	// Token: 0x040035B5 RID: 13749
	public ResourcesReference femaleTattooRef;

	// Token: 0x040035B6 RID: 13750
	public ResourcesReference femaleDyeMaskRef;

	// Token: 0x040035B7 RID: 13751
	public ResourcesReference femaleEquipmentDyeRef;

	// Token: 0x040035B8 RID: 13752
	public ResourcesReference rightWeaponDiffuseTextureRef;

	// Token: 0x040035B9 RID: 13753
	public ResourcesReference rightWeaponShaderRef;

	// Token: 0x040035BA RID: 13754
	public ResourcesReference leftWeaponDiffuseTextureRef;

	// Token: 0x040035BB RID: 13755
	public ResourcesReference leftWeaponShaderRef;

	// Token: 0x040035BC RID: 13756
	public ResourcesReference maleShaderRef;

	// Token: 0x040035BD RID: 13757
	public ResourcesReference femaleShaderRef;

	// Token: 0x040035BE RID: 13758
	public ResourcesReference rightHandPrefabRef;

	// Token: 0x040035BF RID: 13759
	public ResourcesReference leftHandPrefabRef;

	// Token: 0x040035C0 RID: 13760
	public ResourcesReference femalePrefabRef;

	// Token: 0x040035C1 RID: 13761
	public ResourcesReference malePrefabRef;

	// Token: 0x040035C2 RID: 13762
	public bool isHair;

	// Token: 0x040035C3 RID: 13763
	public bool isHologram;

	// Token: 0x040035C4 RID: 13764
	public bool overrideFemaleHolsteredPosition;

	// Token: 0x040035C5 RID: 13765
	public GlobalHolsteringData.HolsteredPosition femaleHolsteredPositionOverride;

	// Token: 0x040035C6 RID: 13766
	public bool overrideMaleHolsteredPosition;

	// Token: 0x040035C7 RID: 13767
	public GlobalHolsteringData.HolsteredPosition maleHolsteredPositionOverride;

	// Token: 0x040035C8 RID: 13768
	[SerializeField]
	private bool _showHairWithHelmet;

	// Token: 0x040035C9 RID: 13769
	[SerializeField]
	private bool _hideOnCharacter;
}
