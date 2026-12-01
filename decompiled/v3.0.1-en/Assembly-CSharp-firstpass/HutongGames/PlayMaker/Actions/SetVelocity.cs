using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008BB RID: 2235
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Sets the Velocity of a Game Object. To leave any axis unchanged, set variable to 'None'. NOTE: Game object must have a rigidbody.")]
	public class SetVelocity : FsmStateAction
	{
		// Token: 0x060039B2 RID: 14770 RVA: 0x000F269C File Offset: 0x000F089C
		public override void Reset()
		{
			this.gameObject = null;
			this.vector = null;
			this.x = new FsmFloat
			{
				UseVariable = true
			};
			this.y = new FsmFloat
			{
				UseVariable = true
			};
			this.z = new FsmFloat
			{
				UseVariable = true
			};
			this.space = Space.Self;
			this.everyFrame = false;
		}

		// Token: 0x060039B3 RID: 14771 RVA: 0x000F2704 File Offset: 0x000F0904
		public override void Awake()
		{
			base.Fsm.HandleFixedUpdate = true;
		}

		// Token: 0x060039B4 RID: 14772 RVA: 0x000F2714 File Offset: 0x000F0914
		public override void OnEnter()
		{
			this.DoSetVelocity();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039B5 RID: 14773 RVA: 0x000F2730 File Offset: 0x000F0930
		public override void OnFixedUpdate()
		{
			this.DoSetVelocity();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039B6 RID: 14774 RVA: 0x000F274C File Offset: 0x000F094C
		private void DoSetVelocity()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null || ownerDefaultTarget.GetComponent<Rigidbody>() == null)
			{
				return;
			}
			Vector3 vector;
			if (this.vector.IsNone)
			{
				vector = ((this.space != Space.World) ? ownerDefaultTarget.transform.InverseTransformDirection(ownerDefaultTarget.GetComponent<Rigidbody>().velocity) : ownerDefaultTarget.GetComponent<Rigidbody>().velocity);
			}
			else
			{
				vector = this.vector.Value;
			}
			if (!this.x.IsNone)
			{
				vector.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				vector.y = this.y.Value;
			}
			if (!this.z.IsNone)
			{
				vector.z = this.z.Value;
			}
			ownerDefaultTarget.GetComponent<Rigidbody>().velocity = ((this.space != Space.World) ? ownerDefaultTarget.transform.TransformDirection(vector) : vector);
		}

		// Token: 0x04002820 RID: 10272
		[CheckForComponent(typeof(Rigidbody))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002821 RID: 10273
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector;

		// Token: 0x04002822 RID: 10274
		public FsmFloat x;

		// Token: 0x04002823 RID: 10275
		public FsmFloat y;

		// Token: 0x04002824 RID: 10276
		public FsmFloat z;

		// Token: 0x04002825 RID: 10277
		public Space space;

		// Token: 0x04002826 RID: 10278
		public bool everyFrame;
	}
}
