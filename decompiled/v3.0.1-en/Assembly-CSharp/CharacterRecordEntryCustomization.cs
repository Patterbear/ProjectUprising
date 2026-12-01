using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020005EC RID: 1516
public class CharacterRecordEntryCustomization : ICharacterRecordEntry
{
	// Token: 0x0600300E RID: 12302 RVA: 0x00113ED0 File Offset: 0x001120D0
	public CharacterRecordEntryCustomization(CharacterRecord record)
	{
		this._record = record;
	}

	// Token: 0x1400007A RID: 122
	// (add) Token: 0x0600300F RID: 12303 RVA: 0x00113EE0 File Offset: 0x001120E0
	// (remove) Token: 0x06003010 RID: 12304 RVA: 0x00113EFC File Offset: 0x001120FC
	public event CharacterRecordEntryCustomization.OnHideHelmChange onHideHelmChange;

	// Token: 0x1400007B RID: 123
	// (add) Token: 0x06003011 RID: 12305 RVA: 0x00113F18 File Offset: 0x00112118
	// (remove) Token: 0x06003012 RID: 12306 RVA: 0x00113F34 File Offset: 0x00112134
	public event CharacterRecordEntryCustomization.OnHideBackpackChange onHideBackpackChange;

	// Token: 0x1400007C RID: 124
	// (add) Token: 0x06003013 RID: 12307 RVA: 0x00113F50 File Offset: 0x00112150
	// (remove) Token: 0x06003014 RID: 12308 RVA: 0x00113F6C File Offset: 0x0011216C
	public event System.Action VanitySetChanged;

	// Token: 0x170006F2 RID: 1778
	// (get) Token: 0x06003015 RID: 12309 RVA: 0x00113F88 File Offset: 0x00112188
	public bool IsDirty
	{
		get
		{
			return JSON.Stringify(CharacterRecord.GetRecordHashtable(this)).GetHashCode() != this._lastHash;
		}
	}

	// Token: 0x06003016 RID: 12310 RVA: 0x00113FA8 File Offset: 0x001121A8
	public void Initialize()
	{
		this.skinDyeID = 150275595;
		this.hairDyeID = 897783824;
		this.armorDyeID = 0;
		this.hairID = 0;
		this.headID = 0;
		this.hideHelm = 0;
		this.hideBackpack = 0;
		this.faceID = 0;
		this.tattooID = 0;
		this.tattooDye = Color.white;
	}

	// Token: 0x06003017 RID: 12311 RVA: 0x00114008 File Offset: 0x00112208
	public bool IsGearLocked(GearInstance gear)
	{
		return this.lockedGearUIDs != null && this.lockedGearUIDs.Contains(gear.UID);
	}

	// Token: 0x06003018 RID: 12312 RVA: 0x0011402C File Offset: 0x0011222C
	public void ToggleLock(GearInstance gear)
	{
		if (this.IsGearLocked(gear))
		{
			this.UnlockGear(gear);
		}
		else
		{
			this.LockGear(gear);
		}
	}

	// Token: 0x06003019 RID: 12313 RVA: 0x00114050 File Offset: 0x00112250
	public void LockGear(GearInstance gear)
	{
		if (this.lockedGearUIDs == null)
		{
			this.lockedGearUIDs = new HashSet<int>();
		}
		this.lockedGearUIDs.Add(gear.UID);
	}

	// Token: 0x0600301A RID: 12314 RVA: 0x00114088 File Offset: 0x00112288
	public void UnlockGear(GearInstance gear)
	{
		if (this.lockedGearUIDs != null)
		{
			this.lockedGearUIDs.Remove(gear.UID);
		}
	}

	// Token: 0x0600301B RID: 12315 RVA: 0x001140A8 File Offset: 0x001122A8
	public void SetHideHelm(bool hide)
	{
		this.hideHelm = ((!hide) ? 0 : 1);
		if (this.onHideHelmChange != null)
		{
			this.onHideHelmChange(hide);
		}
	}

	// Token: 0x0600301C RID: 12316 RVA: 0x001140E0 File Offset: 0x001122E0
	public void SetHideBackpack(bool hide)
	{
		this.hideBackpack = ((!hide) ? 0 : 1);
		if (this.onHideBackpackChange != null)
		{
			this.onHideBackpackChange(hide);
		}
	}

	// Token: 0x0600301D RID: 12317 RVA: 0x00114118 File Offset: 0x00112318
	public bool GetHelmHidden()
	{
		return this.hideHelm > 0;
	}

	// Token: 0x0600301E RID: 12318 RVA: 0x00114124 File Offset: 0x00112324
	public bool GetHideBackpack()
	{
		return this.hideBackpack > 0;
	}

	// Token: 0x0600301F RID: 12319 RVA: 0x00114130 File Offset: 0x00112330
	public void SetShowVanity(bool show)
	{
		int currentItemSet = this._record.EquipmentRecord.currentItemSet;
		if (this.useVanityGearInGearSet[currentItemSet] != show)
		{
			this.useVanityGearInGearSet[currentItemSet] = show;
			this.SendVanityUsedTelemetryEvent();
			this.SendVanityChangedEvent();
		}
	}

	// Token: 0x06003020 RID: 12320 RVA: 0x00114174 File Offset: 0x00112374
	public void SendVanityChangedEvent()
	{
		if (this.VanitySetChanged != null)
		{
			this.VanitySetChanged();
		}
	}

	// Token: 0x06003021 RID: 12321 RVA: 0x0011418C File Offset: 0x0011238C
	public void SetVanitySet(ArmorySetModel model)
	{
		if (model != null && model.type != ArmorySetModel.eArmorySetType.Armor)
		{
			model = null;
		}
		if (this.vanitySet != model)
		{
			if (this.vanitySet == null)
			{
				this.useVanityGear = true;
				this.SendVanityUsedTelemetryEvent();
			}
			this.vanitySet = model;
			Leaderboards.ReportCustomAppearance();
			this.SendVanitySelectedTelemetryEvent();
			this.SendVanityChangedEvent();
		}
		else if (this.vanitySet != null)
		{
			this.vanitySet = null;
			this.SendVanityChangedEvent();
		}
	}

	// Token: 0x06003022 RID: 12322 RVA: 0x00114220 File Offset: 0x00112420
	public bool GetShowVanity()
	{
		if (this.useVanityGearInGearSet == null)
		{
			return this.useVanityGear;
		}
		return this.useVanityGearInGearSet[this._record.EquipmentRecord.currentItemSet];
	}

	// Token: 0x06003023 RID: 12323 RVA: 0x0011424C File Offset: 0x0011244C
	public void PrepareData()
	{
	}

	// Token: 0x06003024 RID: 12324 RVA: 0x00114250 File Offset: 0x00112450
	public void SaveUniqueData(Hashtable record)
	{
		float[] c = new float[]
		{
			this.tattooDye.r,
			this.tattooDye.g,
			this.tattooDye.b,
			this.tattooDye.a
		};
		record["tattooDye"] = new ArrayList(c);
		record["vanity"] = ((!(this.vanitySet != null)) ? 0 : this.vanitySet.GetId());
		if (this.lockedGearUIDs != null)
		{
			ArrayList arrayList = new ArrayList();
			foreach (int num in this.lockedGearUIDs)
			{
				arrayList.Add(num);
			}
			record["lockedGear"] = arrayList;
		}
		if (this.useVanityGearInGearSet == null)
		{
			this.useVanityGearInGearSet = new bool[this._record.EquipmentRecord.NumItemSets];
		}
		record["useVanityGearInGearSet"] = new ArrayList(this.useVanityGearInGearSet);
	}

	// Token: 0x06003025 RID: 12325 RVA: 0x00114398 File Offset: 0x00112598
	public void LoadUniqueData(Hashtable record)
	{
		this.tattooDye = Color.white;
		ArrayList arrayList = Dot.Array("tattooDye", record, null);
		if (arrayList != null && arrayList.Count == 4)
		{
			this.tattooDye.r = Convert.ToSingle(arrayList[0]);
			this.tattooDye.g = Convert.ToSingle(arrayList[1]);
			this.tattooDye.b = Convert.ToSingle(arrayList[2]);
			this.tattooDye.a = Convert.ToSingle(arrayList[3]);
		}
		int id = Dot.Integer("vanity", record, 0);
		this.vanitySet = ArmorySetCatalog.Instance.GetModel(id);
		if (this.vanitySet != null && this.vanitySet.type != ArmorySetModel.eArmorySetType.Armor)
		{
			this.vanitySet = null;
		}
		ArrayList arrayList2 = Dot.Array("lockedGear", record, null);
		if (arrayList2 != null)
		{
			if (this.lockedGearUIDs != null)
			{
				this.lockedGearUIDs.Clear();
			}
			foreach (object value in arrayList2)
			{
				if (this.lockedGearUIDs == null)
				{
					this.lockedGearUIDs = new HashSet<int>();
				}
				this.lockedGearUIDs.Add(Convert.ToInt32(value));
			}
		}
		ArrayList arrayList3 = Dot.Array("useVanityGearInGearSet", record, null);
		if (this.useVanityGearInGearSet == null)
		{
			this.useVanityGearInGearSet = new bool[this._record.EquipmentRecord.NumItemSets];
		}
		if (arrayList3 != null)
		{
			for (int i = 0; i < arrayList3.Count; i++)
			{
				this.useVanityGearInGearSet[i] = Convert.ToBoolean(arrayList3[i]);
			}
		}
		else
		{
			this.useVanityGear = Dot.Bool("useVanityGear", record, false);
			for (int j = 0; j < this.useVanityGearInGearSet.Length; j++)
			{
				this.useVanityGearInGearSet[j] = this.useVanityGear;
			}
		}
		this._lastHash = JSON.Stringify(CharacterRecord.GetRecordHashtable(this)).GetHashCode();
		Leaderboards.ReportCustomAppearance();
	}

	// Token: 0x06003026 RID: 12326 RVA: 0x001145E8 File Offset: 0x001127E8
	private void SendVanitySelectedTelemetryEvent()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["setName"] = ((!(this.vanitySet == null)) ? this.vanitySet.internalName : "none");
		hashtable["setId"] = ((!(this.vanitySet == null)) ? this.vanitySet.id : -1);
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.ARMORY_SELECT_APPEARANCE, 1, hashtable, false);
	}

	// Token: 0x06003027 RID: 12327 RVA: 0x00114668 File Offset: 0x00112868
	private void SendVanityUsedTelemetryEvent()
	{
		FusionTelemetry.PostEvent(FusionTelemetry.eTelemetryEvents.ARMORY_USE_APPEARANCE, 1, new Hashtable
		{
			{
				"use",
				this.useVanityGear
			}
		}, false);
	}

	// Token: 0x040038D4 RID: 14548
	public int skinDyeID;

	// Token: 0x040038D5 RID: 14549
	public int hairDyeID;

	// Token: 0x040038D6 RID: 14550
	public int armorDyeID;

	// Token: 0x040038D7 RID: 14551
	public int hairID;

	// Token: 0x040038D8 RID: 14552
	public int headID;

	// Token: 0x040038D9 RID: 14553
	public int faceID;

	// Token: 0x040038DA RID: 14554
	public int hideHelm;

	// Token: 0x040038DB RID: 14555
	public int hideBackpack;

	// Token: 0x040038DC RID: 14556
	public ArmorySetModel vanitySet;

	// Token: 0x040038DD RID: 14557
	private bool useVanityGear;

	// Token: 0x040038DE RID: 14558
	private bool[] useVanityGearInGearSet;

	// Token: 0x040038DF RID: 14559
	public int tattooID;

	// Token: 0x040038E0 RID: 14560
	public Color tattooDye;

	// Token: 0x040038E1 RID: 14561
	public HashSet<int> lockedGearUIDs;

	// Token: 0x040038E2 RID: 14562
	private int _lastHash;

	// Token: 0x040038E3 RID: 14563
	private CharacterRecord _record;

	// Token: 0x02000B8A RID: 2954
	// (Invoke) Token: 0x06005964 RID: 22884
	public delegate void OnHideHelmChange(bool hide);

	// Token: 0x02000B8B RID: 2955
	// (Invoke) Token: 0x06005968 RID: 22888
	public delegate void OnHideBackpackChange(bool hide);
}
