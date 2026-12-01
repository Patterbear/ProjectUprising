using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005E6 RID: 1510
[TestWith("ZoneModelTester")]
[Serializable]
public class ZoneModel : BaseDataModel
{
	// Token: 0x170006D8 RID: 1752
	// (get) Token: 0x06002F9D RID: 12189 RVA: 0x00112490 File Offset: 0x00110690
	public GameObject ZonePrefab
	{
		get
		{
			if (this.zonePrefabRef == null)
			{
				return null;
			}
			return this.zonePrefabRef.Value as GameObject;
		}
	}

	// Token: 0x06002F9E RID: 12190 RVA: 0x001124B0 File Offset: 0x001106B0
	public void RefreshName()
	{
		if (this.zonePrefabRef != null)
		{
			this.zoneName = this.zonePrefabRef.NameWithoutPathAndExtension;
		}
	}

	// Token: 0x06002F9F RID: 12191 RVA: 0x001124D0 File Offset: 0x001106D0
	public override string GetName()
	{
		return this.zoneName;
	}

	// Token: 0x06002FA0 RID: 12192 RVA: 0x001124D8 File Offset: 0x001106D8
	public override void SetName(string newName)
	{
		if (this.zoneName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.zoneName = newName;
	}

	// Token: 0x06002FA1 RID: 12193 RVA: 0x001124F8 File Offset: 0x001106F8
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002FA2 RID: 12194 RVA: 0x00112500 File Offset: 0x00110700
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x06002FA3 RID: 12195 RVA: 0x0011251C File Offset: 0x0011071C
	public override OrderedHashtable GetServerData()
	{
		return new OrderedHashtable(this.serverData);
	}

	// Token: 0x0400389D RID: 14493
	[ServerData]
	public string zoneName = "New Zone";

	// Token: 0x0400389E RID: 14494
	public bool isEnabled = true;

	// Token: 0x0400389F RID: 14495
	public ResourcesReference zonePrefabRef;

	// Token: 0x040038A0 RID: 14496
	public List<string> tags;

	// Token: 0x040038A1 RID: 14497
	public eZoneSet zoneSet;

	// Token: 0x040038A2 RID: 14498
	public int id;

	// Token: 0x040038A3 RID: 14499
	[HideInInspector]
	public string serverData;

	// Token: 0x040038A4 RID: 14500
	[HideInInspector]
	public int prefabHashValue;
}
