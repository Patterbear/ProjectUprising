using System;
using System.Collections.Generic;

// Token: 0x020005DE RID: 1502
public class WaypointCatalog : ModelCatalog<WaypointModel>
{
	// Token: 0x06002F77 RID: 12151 RVA: 0x001118E4 File Offset: 0x0010FAE4
	public WaypointCatalog()
	{
		this._models = base.LoadAndGetAllModels();
	}

	// Token: 0x170006D1 RID: 1745
	// (get) Token: 0x06002F78 RID: 12152 RVA: 0x001118F8 File Offset: 0x0010FAF8
	public static WaypointCatalog Instance
	{
		get
		{
			if (WaypointCatalog.sInstance == null)
			{
				WaypointCatalog.sInstance = new WaypointCatalog();
			}
			return WaypointCatalog.sInstance;
		}
	}

	// Token: 0x06002F79 RID: 12153 RVA: 0x00111914 File Offset: 0x0010FB14
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Waypoints";
	}

	// Token: 0x06002F7A RID: 12154 RVA: 0x00111928 File Offset: 0x0010FB28
	public override List<WaypointModel> LoadAndGetAllModels()
	{
		return this._models;
	}

	// Token: 0x0400386C RID: 14444
	private List<WaypointModel> _models;

	// Token: 0x0400386D RID: 14445
	private static WaypointCatalog sInstance;
}
