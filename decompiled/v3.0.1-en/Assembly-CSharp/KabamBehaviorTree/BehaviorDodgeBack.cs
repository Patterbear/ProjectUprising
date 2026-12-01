using System;
using UnityEngine;

namespace KabamBehaviorTree
{
	// Token: 0x0200019B RID: 411
	public class BehaviorDodgeBack : BehaviorDodge
	{
		// Token: 0x06000F3A RID: 3898 RVA: 0x0008082C File Offset: 0x0007EA2C
		protected override Vector3 GetDodgeDirection()
		{
			return -this.transform.forward;
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x00080840 File Offset: 0x0007EA40
		protected override eCharacterStateCommand GetDodgeAnim()
		{
			return eCharacterStateCommand.DodgeBack;
		}
	}
}
