using System;
using UnityEngine;

// Token: 0x020002D9 RID: 729
[Serializable]
public class SpeedRotationOverrideData : RotationOverrideData
{
	// Token: 0x06001853 RID: 6227 RVA: 0x000A8D0C File Offset: 0x000A6F0C
	public SpeedRotationOverrideData(float speedDegreesPerSecond)
	{
		this.rotationSpeedDegreesPerSecond = speedDegreesPerSecond;
	}

	// Token: 0x06001854 RID: 6228 RVA: 0x000A8D28 File Offset: 0x000A6F28
	public SpeedRotationOverrideData()
	{
	}

	// Token: 0x06001855 RID: 6229 RVA: 0x000A8D3C File Offset: 0x000A6F3C
	public float GetSpeedDegreesPerFrame()
	{
		return this.rotationSpeedDegreesPerSecond * Time.deltaTime;
	}

	// Token: 0x0400138F RID: 5007
	public float rotationSpeedDegreesPerSecond = 90f;
}
