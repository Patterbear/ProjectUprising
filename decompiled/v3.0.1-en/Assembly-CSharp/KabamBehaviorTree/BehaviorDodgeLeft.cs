using System;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x0200019D RID: 413
	public class BehaviorDodgeLeft : BehaviorDodge
	{
		// Token: 0x06000F40 RID: 3904 RVA: 0x00080868 File Offset: 0x0007EA68
		protected override Vector3 GetDodgeDirection()
		{
			return -this.transform.right;
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x0008087C File Offset: 0x0007EA7C
		protected override eCharacterStateCommand GetDodgeAnim()
		{
			return eCharacterStateCommand.DodgeLeft;
		}
	}
}
