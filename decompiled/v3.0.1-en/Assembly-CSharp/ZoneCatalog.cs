using System;
using System.Collections.Generic;

// Token: 0x020005E2 RID: 1506
public class ZoneCatalog : ModelCatalog<ZoneModel>
{
	// Token: 0x170006D3 RID: 1747
	// (get) Token: 0x06002F87 RID: 12167 RVA: 0x00111A94 File Offset: 0x0010FC94
	public static ZoneCatalog Instance
	{
		get
		{
			if (ZoneCatalog.sInstance == null)
			{
				ZoneCatalog.sInstance = new ZoneCatalog();
			}
			return ZoneCatalog.sInstance;
		}
	}

	// Token: 0x06002F88 RID: 12168 RVA: 0x00111AB0 File Offset: 0x0010FCB0
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + ZoneHelper.ZonesRootName;
	}

	// Token: 0x06002F89 RID: 12169 RVA: 0x00111AC4 File Offset: 0x0010FCC4
	public List<ZoneModel> GetZonesMatchingTags(List<string> tags)
	{
		List<ZoneModel> list = new List<ZoneModel>();
		foreach (ZoneModel zoneModel in this.LoadAndGetAllModels())
		{
			bool flag = true;
			foreach (string item in tags)
			{
				if (!zoneModel.tags.Contains(item))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				list.Add(zoneModel);
			}
		}
		return list;
	}

	// Token: 0x04003877 RID: 14455
	private static ZoneCatalog sInstance;
}
