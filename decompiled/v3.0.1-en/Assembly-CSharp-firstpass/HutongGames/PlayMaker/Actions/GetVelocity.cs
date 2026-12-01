using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E8 RID: 2024
	[Tooltip("Gets the Velocity of a Game Object and stores it in a Vector3 Variable or each Axis in a Float Variable. NOTE: The Game Object must have a Rigid Body.")]
	[ActionCategory(ActionCategory.Physics)]
	public class GetVelocity : FsmStateAction
	{
		// Token: 0x0600362F RID: 13871 RVA: 0x000E6C6C File Offset: 0x000E4E6C
		public override void Reset()
		{
			this.gameObject = null;
			this.vector = null;
			this.x = null;
			this.y = null;
			this.z = null;
			this.space = Space.World;
			this.everyFrame = false;
		}

		// Token: 0x06003630 RID: 13872 RVA: 0x000E6CA0 File Offset: 0x000E4EA0
		public override void OnEnter()
		{
			this.DoGetVelocity();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003631 RID: 13873 RVA: 0x000E6CBC File Offset: 0x000E4EBC
		public override void OnUpdate()
		{
			this.DoGetVelocity();
		}

		// Token: 0x06003632 RID: 13874 RVA: 0x000E6CC4 File Offset: 0x000E4EC4
		private void DoGetVelocity()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget.GetComponent<Rigidbody>() == null)
			{
				return;
			}
			Vector3 vector = ownerDefaultTarget.GetComponent<Rigidbody>().velocity;
			if (this.space == Space.Self)
			{
				vector = ownerDefaultTarget.transform.InverseTransformDirection(vector);
			}
			this.vector.Value = vector;
			this.x.Value = vector.x;
			this.y.Value = vector.y;
			this.z.Value = vector.z;
		}

		// Token: 0x04002491 RID: 9361
		[CheckForComponent(typeof(Rigidbody))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002492 RID: 9362
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector;

		// Token: 0x04002493 RID: 9363
		[UIHint(UIHint.Variable)]
		public FsmFloat x;

		// Token: 0x04002494 RID: 9364
		[UIHint(UIHint.Variable)]
		public FsmFloat y;

		// Token: 0x04002495 RID: 9365
		[UIHint(UIHint.Variable)]
		public FsmFloat z;

		// Token: 0x04002496 RID: 9366
		public Space space;

		// Token: 0x04002497 RID: 9367
		public bool everyFrame;
	}
}
