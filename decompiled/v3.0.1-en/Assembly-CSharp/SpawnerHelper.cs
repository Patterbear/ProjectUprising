using System;
using UnityEngine;

// Token: 0x020005D8 RID: 1496
[ExecuteInEditMode]
public class SpawnerHelper : MonoBehaviour
{
	// Token: 0x04003852 RID: 14418
	public Color sphereColor = new Color(0f, 0.5f, 0f, 0.2f);

	// Token: 0x04003853 RID: 14419
	public Color linkColor = Color.red;

	// Token: 0x04003854 RID: 14420
	public Color waypointColor = Color.cyan;

	// Token: 0x04003855 RID: 14421
	public bool isDebugModeOn;

	// Token: 0x04003856 RID: 14422
	public bool showLocationOrEnemyLines = true;

	// Token: 0x04003857 RID: 14423
	public bool showLocationToWaypointLines = true;
}
