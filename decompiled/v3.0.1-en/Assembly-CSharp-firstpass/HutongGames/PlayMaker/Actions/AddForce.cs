using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006E9 RID: 1769
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Adds a force to a Game Object. Use Vector3 variable and/or Float variables for each axis.")]
	public class AddForce : FsmStateAction
	{
		// Token: 0x06003215 RID: 12821 RVA: 0x000D5BD4 File Offset: 0x000D3DD4
		public override void Reset()
		{
			this.gameObject = null;
			this.atPosition = new FsmVector3
			{
				UseVariable = true
			};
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
			this.space = Space.World;
			this.forceMode = ForceMode.Force;
			this.everyFrame = false;
		}

		// Token: 0x06003216 RID: 12822 RVA: 0x000D5C54 File Offset: 0x000D3E54
		public override void Awake()
		{
			base.Fsm.HandleFixedUpdate = true;
		}

		// Token: 0x06003217 RID: 12823 RVA: 0x000D5C64 File Offset: 0x000D3E64
		public override void OnEnter()
		{
			this.DoAddForce();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003218 RID: 12824 RVA: 0x000D5C80 File Offset: 0x000D3E80
		public override void OnFixedUpdate()
		{
			this.DoAddForce();
		}

		// Token: 0x06003219 RID: 12825 RVA: 0x000D5C88 File Offset: 0x000D3E88
		private void DoAddForce()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget.GetComponent<Rigidbody>() == null)
			{
				this.LogWarning("Missing rigid body: " + ownerDefaultTarget.name);
				return;
			}
			Vector3 force = (!this.vector.IsNone) ? this.vector.Value : new Vector3(this.x.Value, this.y.Value, this.z.Value);
			if (!this.x.IsNone)
			{
				force.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				force.y = this.y.Value;
			}
			if (!this.z.IsNone)
			{
				force.z = this.z.Value;
			}
			if (this.space == Space.World)
			{
				if (!this.atPosition.IsNone)
				{
					ownerDefaultTarget.GetComponent<Rigidbody>().AddForceAtPosition(force, this.atPosition.Value, this.forceMode);
				}
				else
				{
					ownerDefaultTarget.GetComponent<Rigidbody>().AddForce(force, this.forceMode);
				}
			}
			else
			{
				ownerDefaultTarget.GetComponent<Rigidbody>().AddRelativeForce(force, this.forceMode);
			}
		}

		// Token: 0x04001FC8 RID: 8136
		[Tooltip("The GameObject to apply the force to.")]
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04001FC9 RID: 8137
		[Tooltip("Optionally apply the force at a position on the object. This will also add some torque. The position is often returned from MousePick or GetCollisionInfo actions.")]
		[UIHint(UIHint.Variable)]
		public FsmVector3 atPosition;

		// Token: 0x04001FCA RID: 8138
		[UIHint(UIHint.Variable)]
		[Tooltip("A Vector3 force to add. Optionally override any axis with the X, Y, Z parameters.")]
		public FsmVector3 vector;

		// Token: 0x04001FCB RID: 8139
		[Tooltip("Force along the X axis. To leave unchanged, set to 'None'.")]
		public FsmFloat x;

		// Token: 0x04001FCC RID: 8140
		[Tooltip("Force along the Y axis. To leave unchanged, set to 'None'.")]
		public FsmFloat y;

		// Token: 0x04001FCD RID: 8141
		[Tooltip("Force along the Z axis. To leave unchanged, set to 'None'.")]
		public FsmFloat z;

		// Token: 0x04001FCE RID: 8142
		[Tooltip("Apply the force in world or local space.")]
		public Space space;

		// Token: 0x04001FCF RID: 8143
		[Tooltip("The type of force to apply. See Unity Physics docs.")]
		public ForceMode forceMode;

		// Token: 0x04001FD0 RID: 8144
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
