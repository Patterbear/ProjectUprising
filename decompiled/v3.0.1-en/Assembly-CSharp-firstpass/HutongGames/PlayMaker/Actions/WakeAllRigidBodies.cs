using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008E9 RID: 2281
	[Tooltip("Rigid bodies start sleeping when they come to rest. This action wakes up all rigid bodies in the scene. E.g., if you Set Gravity and want objects at rest to respond.")]
	[ActionCategory(ActionCategory.Physics)]
	public class WakeAllRigidBodies : FsmStateAction
	{
		// Token: 0x06003A74 RID: 14964 RVA: 0x000F5B08 File Offset: 0x000F3D08
		public override void Reset()
		{
			this.everyFrame = false;
		}

		// Token: 0x06003A75 RID: 14965 RVA: 0x000F5B14 File Offset: 0x000F3D14
		public override void OnEnter()
		{
			this.bodies = (UnityEngine.Object.FindObjectsOfType(typeof(Rigidbody)) as Rigidbody[]);
			this.DoWakeAll();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A76 RID: 14966 RVA: 0x000F5B48 File Offset: 0x000F3D48
		public override void OnUpdate()
		{
			this.DoWakeAll();
		}

		// Token: 0x06003A77 RID: 14967 RVA: 0x000F5B50 File Offset: 0x000F3D50
		private void DoWakeAll()
		{
			this.bodies = (UnityEngine.Object.FindObjectsOfType(typeof(Rigidbody)) as Rigidbody[]);
			if (this.bodies != null)
			{
				foreach (Rigidbody rigidbody in this.bodies)
				{
					rigidbody.WakeUp();
				}
			}
		}

		// Token: 0x0400290F RID: 10511
		public bool everyFrame;

		// Token: 0x04002910 RID: 10512
		private Rigidbody[] bodies;
	}
}
