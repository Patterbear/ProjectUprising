using System;
using UnityEngine;

// Token: 0x02000424 RID: 1060
public class FastTravelEvent : GameEvent
{
	// Token: 0x060021FB RID: 8699 RVA: 0x000D1174 File Offset: 0x000CF374
	public FastTravelEvent(int regionID, int waypointID, Vector3 location)
	{
		this.regionID = regionID;
		this.waypointID = waypointID;
		this.location = location;
	}

	// Token: 0x040019A5 RID: 6565
	public int regionID;

	// Token: 0x040019A6 RID: 6566
	public int waypointID;

	// Token: 0x040019A7 RID: 6567
	public Vector3 location;
}
