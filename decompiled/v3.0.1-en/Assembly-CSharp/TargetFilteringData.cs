using System;
using UnityEngine;

// Token: 0x020001CD RID: 461
[SerializeField]
public class TargetFilteringData
{
	// Token: 0x04000C9A RID: 3226
	[SerializeField]
	public bool targetSameClasses = true;

	// Token: 0x04000C9B RID: 3227
	[SerializeField]
	public bool useMyTargetClass = true;

	// Token: 0x04000C9C RID: 3228
	[SerializeField]
	public eMonsterClass targetClass = eMonsterClass.Unknown;

	// Token: 0x04000C9D RID: 3229
	[SerializeField]
	public AIUtils.eRangedFilter filterRanged;
}
