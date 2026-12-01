using System;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x0200019C RID: 412
	public class BehaviorDodgeForward : BehaviorDodge
	{
		// Token: 0x06000F3D RID: 3901 RVA: 0x0008084C File Offset: 0x0007EA4C
		protected override Vector3 GetDodgeDirection()
		{
			return this.transform.forward;
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x0008085C File Offset: 0x0007EA5C
		protected override eCharacterStateCommand GetDodgeAnim()
		{
			return eCharacterStateCommand.DodgeForward;
		}
	}
}
