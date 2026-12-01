using System;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x0200019E RID: 414
	public class BehaviorDodgeRight : BehaviorDodge
	{
		// Token: 0x06000F43 RID: 3907 RVA: 0x00080888 File Offset: 0x0007EA88
		protected override Vector3 GetDodgeDirection()
		{
			return this.transform.right;
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x00080898 File Offset: 0x0007EA98
		protected override eCharacterStateCommand GetDodgeAnim()
		{
			return eCharacterStateCommand.DodgeRight;
		}
	}
}
