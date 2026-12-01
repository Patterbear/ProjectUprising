using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005E7 RID: 1511
public class ZoneSocket : MonoBehaviour
{
	// Token: 0x06002FA5 RID: 12197 RVA: 0x00112560 File Offset: 0x00110760
	public ZoneModel RandomGenerateZone(eZoneSet zoneSet)
	{
		List<string> list = new List<string>(this.zones);
		List<ZoneModel> list2 = ZoneCatalog.Instance.LoadAndGetAllModels();
		for (int i = 0; i < list2.Count; i++)
		{
			if (list2[i] != null && !list.Contains(list2[i].zoneName) && this.HasTag(list2[i]) && list2[i].ZonePrefab != null && list2[i].zoneSet == zoneSet)
			{
				list.Add(list2[i].zoneName);
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		int index = UnityEngine.Random.Range(0, list.Count);
		return ZoneCatalog.Instance.GetModel(list[index]);
	}

	// Token: 0x06002FA6 RID: 12198 RVA: 0x00112644 File Offset: 0x00110844
	public bool HasTag(ZoneModel inZoneData)
	{
		if (inZoneData == null || this.tags == null || this.tags.Length <= 0)
		{
			return false;
		}
		for (int i = 0; i < this.tags.Length; i++)
		{
			if (!inZoneData.tags.Contains(this.tags[i]))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x040038A5 RID: 14501
	public string[] tags;

	// Token: 0x040038A6 RID: 14502
	public string[] zones;

	// Token: 0x040038A7 RID: 14503
	public bool snapGrid = true;

	// Token: 0x040038A8 RID: 14504
	public float width = 64f;

	// Token: 0x040038A9 RID: 14505
	public float depth = 64f;
}
