using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006EC RID: 1772
	[ActionCategory(ActionCategory.Physics)]
	[Tooltip("Adds torque (rotational force) to a Game Object.")]
	public class AddTorque : FsmStateAction
	{
		// Token: 0x06003224 RID: 12836 RVA: 0x000D5FC4 File Offset: 0x000D41C4
		public override void Reset()
		{
			this.gameObject = null;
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

		// Token: 0x06003225 RID: 12837 RVA: 0x000D602C File Offset: 0x000D422C
		public override void Awake()
		{
			base.Fsm.HandleFixedUpdate = true;
		}

		// Token: 0x06003226 RID: 12838 RVA: 0x000D603C File Offset: 0x000D423C
		public override void OnEnter()
		{
			this.DoAddTorque();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003227 RID: 12839 RVA: 0x000D6058 File Offset: 0x000D4258
		public override void OnFixedUpdate()
		{
			this.DoAddTorque();
		}

		// Token: 0x06003228 RID: 12840 RVA: 0x000D6060 File Offset: 0x000D4260
		private void DoAddTorque()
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
			Vector3 torque = (!this.vector.IsNone) ? this.vector.Value : new Vector3(this.x.Value, this.y.Value, this.z.Value);
			if (!this.x.IsNone)
			{
				torque.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				torque.y = this.y.Value;
			}
			if (!this.z.IsNone)
			{
				torque.z = this.z.Value;
			}
			if (this.space == Space.World)
			{
				ownerDefaultTarget.GetComponent<Rigidbody>().AddTorque(torque, this.forceMode);
			}
			else
			{
				ownerDefaultTarget.GetComponent<Rigidbody>().AddRelativeTorque(torque, this.forceMode);
			}
		}

		// Token: 0x04001FD9 RID: 8153
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody))]
		[Tooltip("The GameObject to add torque to.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04001FDA RID: 8154
		[UIHint(UIHint.Variable)]
		[Tooltip("A Vector3 torque. Optionally override any axis with the X, Y, Z parameters.")]
		public FsmVector3 vector;

		// Token: 0x04001FDB RID: 8155
		[Tooltip("Torque around the X axis. To leave unchanged, set to 'None'.")]
		public FsmFloat x;

		// Token: 0x04001FDC RID: 8156
		[Tooltip("Torque around the Y axis. To leave unchanged, set to 'None'.")]
		public FsmFloat y;

		// Token: 0x04001FDD RID: 8157
		[Tooltip("Torque around the Z axis. To leave unchanged, set to 'None'.")]
		public FsmFloat z;

		// Token: 0x04001FDE RID: 8158
		[Tooltip("Apply the force in world or local space.")]
		public Space space;

		// Token: 0x04001FDF RID: 8159
		[Tooltip("The type of force to apply. See Unity Physics docs.")]
		public ForceMode forceMode;

		// Token: 0x04001FE0 RID: 8160
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
