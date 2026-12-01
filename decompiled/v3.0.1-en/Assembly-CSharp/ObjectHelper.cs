using System;
using UnityEngine;

// Token: 0x020005CE RID: 1486
public class ObjectHelper : MonoBehaviour
{
	// Token: 0x06002F28 RID: 12072 RVA: 0x00110860 File Offset: 0x0010EA60
	private void Awake()
	{
		base.enabled = false;
	}

	// Token: 0x04003830 RID: 14384
	public bool raiseDuringLightmapping;

	// Token: 0x04003831 RID: 14385
	public float raiseHeight;

	// Token: 0x04003832 RID: 14386
	public bool useGridSnapping = true;

	// Token: 0x04003833 RID: 14387
	public bool useRotationSnapping = true;

	// Token: 0x04003834 RID: 14388
	public float snapUnitsX = 1f;

	// Token: 0x04003835 RID: 14389
	public float snapUnitsY = 1f;

	// Token: 0x04003836 RID: 14390
	public float snapUnitsZ = 1f;

	// Token: 0x04003837 RID: 14391
	public float snapYRotationDegrees = 90f;
}
