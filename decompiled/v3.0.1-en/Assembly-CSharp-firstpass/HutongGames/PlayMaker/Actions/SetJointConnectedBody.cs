using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000898 RID: 2200
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Connect a joint to a game object.")]
	public class SetJointConnectedBody : FsmStateAction
	{
		// Token: 0x06003919 RID: 14617 RVA: 0x000F06F4 File Offset: 0x000EE8F4
		public override void Reset()
		{
			this.joint = null;
			this.rigidBody = null;
		}

		// Token: 0x0600391A RID: 14618 RVA: 0x000F0704 File Offset: 0x000EE904
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.joint);
			if (ownerDefaultTarget != null)
			{
				Joint component = ownerDefaultTarget.GetComponent<Joint>();
				if (component != null)
				{
					component.connectedBody = ((!(this.rigidBody.Value == null)) ? this.rigidBody.Value.GetComponent<Rigidbody>() : null);
				}
			}
			base.Finish();
		}

		// Token: 0x0400279D RID: 10141
		[CheckForComponent(typeof(Joint))]
		[Tooltip("The joint to connect. Requires a Joint component.")]
		[RequiredField]
		public FsmOwnerDefault joint;

		// Token: 0x0400279E RID: 10142
		[CheckForComponent(typeof(Rigidbody))]
		[Tooltip("The game object to connect to the Joint. Set to none to connect the Joint to the world.")]
		public FsmGameObject rigidBody;
	}
}
