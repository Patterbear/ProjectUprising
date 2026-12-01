using System;
using UnityEngine;

// Token: 0x020001F8 RID: 504
public class AnimationStringValueAttribute : Attribute
{
	// Token: 0x0600114B RID: 4427 RVA: 0x00087FE8 File Offset: 0x000861E8
	public AnimationStringValueAttribute(string stringValue)
	{
		this.StringValue = stringValue;
		this.HashValue = Animator.StringToHash(stringValue);
	}

	// Token: 0x1700026C RID: 620
	// (get) Token: 0x0600114C RID: 4428 RVA: 0x00088004 File Offset: 0x00086204
	// (set) Token: 0x0600114D RID: 4429 RVA: 0x0008800C File Offset: 0x0008620C
	public string StringValue { get; set; }

	// Token: 0x1700026D RID: 621
	// (get) Token: 0x0600114E RID: 4430 RVA: 0x00088018 File Offset: 0x00086218
	// (set) Token: 0x0600114F RID: 4431 RVA: 0x00088020 File Offset: 0x00086220
	public int HashValue { get; set; }
}
