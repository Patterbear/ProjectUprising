using System;
using UnityEngine;

// Token: 0x020005BA RID: 1466
public class GenericSomething : MonoBehaviour
{
	// Token: 0x06002EE0 RID: 12000 RVA: 0x0010E3BC File Offset: 0x0010C5BC
	public void DoSomething()
	{
		DebugSystem.Log("DoSomething called", LogType.Log);
		this.DoSomethingPrivate(this.someVal);
	}

	// Token: 0x06002EE1 RID: 12001 RVA: 0x0010E3D8 File Offset: 0x0010C5D8
	private void DoSomethingPrivate(int val)
	{
		if (val == 0)
		{
			DebugSystem.Log("val was zero", LogType.Log);
			return;
		}
		if (val != 1)
		{
			throw new ArgumentException();
		}
		DebugSystem.Log("val was one", LogType.Log);
	}

	// Token: 0x04003797 RID: 14231
	[HideInInspector]
	public GenericSomething.eBitmaskVar aBitMask;

	// Token: 0x04003798 RID: 14232
	private int someVal = 1;

	// Token: 0x020005BB RID: 1467
	public enum eBitmaskVar
	{
		// Token: 0x0400379A RID: 14234
		Val1 = 1,
		// Token: 0x0400379B RID: 14235
		Val2,
		// Token: 0x0400379C RID: 14236
		Val3 = 4
	}

	// Token: 0x020005BC RID: 1468
	public enum eEnumConsts
	{
		// Token: 0x0400379E RID: 14238
		ConstVal1 = 100,
		// Token: 0x0400379F RID: 14239
		ConstVal2 = 200,
		// Token: 0x040037A0 RID: 14240
		ConstVal3 = 300
	}
}
