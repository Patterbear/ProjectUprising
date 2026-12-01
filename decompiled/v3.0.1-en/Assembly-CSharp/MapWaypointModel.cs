using System;
using UnityEngine;

// Token: 0x020008D1 RID: 2257
[Serializable]
public class MapWaypointModel : ScriptableObject
{
	// Token: 0x06004351 RID: 17233 RVA: 0x00160C08 File Offset: 0x0015EE08
	public override string ToString()
	{
		return string.Concat(new object[]
		{
			"Waypoint ",
			this.displayName,
			" (",
			this.waypointID,
			") at ",
			this.position
		});
	}

	// Token: 0x040049AC RID: 18860
	public int waypointID;

	// Token: 0x040049AD RID: 18861
	public Vector3 position;

	// Token: 0x040049AE RID: 18862
	public string displayName;
}
