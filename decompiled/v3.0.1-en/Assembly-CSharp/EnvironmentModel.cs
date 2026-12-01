using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005B4 RID: 1460
[Serializable]
public class EnvironmentModel : BaseDataModel
{
	// Token: 0x06002EC9 RID: 11977 RVA: 0x0010DFF0 File Offset: 0x0010C1F0
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x06002ECA RID: 11978 RVA: 0x0010DFF8 File Offset: 0x0010C1F8
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x06002ECB RID: 11979 RVA: 0x0010E018 File Offset: 0x0010C218
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002ECC RID: 11980 RVA: 0x0010E020 File Offset: 0x0010C220
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x06002ECD RID: 11981 RVA: 0x0010E03C File Offset: 0x0010C23C
	public override OrderedHashtable GetServerData()
	{
		OrderedHashtable serverData = base.GetServerData();
		ArrayList arrayList = new ArrayList();
		foreach (LightingProfileModel lightingProfileModel in this.lightingProfiles)
		{
			if (lightingProfileModel == null)
			{
				Debug.LogWarning("lightingModel is null for " + this.GetName() + " environment model");
			}
			else
			{
				arrayList.Add(lightingProfileModel.LightingProfileType);
			}
		}
		serverData["allowedProfiles"] = arrayList;
		return serverData;
	}

	// Token: 0x06002ECE RID: 11982 RVA: 0x0010E0EC File Offset: 0x0010C2EC
	public LightingProfileModel GetLightingModel(string lightingProfileName)
	{
		foreach (LightingProfileModel lightingProfileModel in this.lightingProfiles)
		{
			if (lightingProfileModel.LightingProfileType.ToString() == lightingProfileName)
			{
				return lightingProfileModel;
			}
		}
		return null;
	}

	// Token: 0x04003783 RID: 14211
	public int id;

	// Token: 0x04003784 RID: 14212
	[ServerData]
	public string internalName = "unset";

	// Token: 0x04003785 RID: 14213
	public eZoneSet EnvironmentType;

	// Token: 0x04003786 RID: 14214
	public float lightmapResolution = 4f;

	// Token: 0x04003787 RID: 14215
	public int lightmapPadding = 2;

	// Token: 0x04003788 RID: 14216
	public float lightmapindirectResolution = 4f;

	// Token: 0x04003789 RID: 14217
	public List<LightingProfileModel> lightingProfiles = new List<LightingProfileModel>();

	// Token: 0x0400378A RID: 14218
	public bool disableSetDressing;
}
