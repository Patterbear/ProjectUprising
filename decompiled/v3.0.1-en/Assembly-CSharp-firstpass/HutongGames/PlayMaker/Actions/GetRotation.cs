using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007D4 RID: 2004
	[Tooltip("Gets the Rotation of a Game Object and stores it in a Vector3 Variable or each Axis in a Float Variable")]
	[ActionCategory(ActionCategory.Transform)]
	public class GetRotation : FsmStateAction
	{
		// Token: 0x060035D9 RID: 13785 RVA: 0x000E5E14 File Offset: 0x000E4014
		public override void Reset()
		{
			this.gameObject = null;
			this.quaternion = null;
			this.vector = null;
			this.xAngle = null;
			this.yAngle = null;
			this.zAngle = null;
			this.space = Space.World;
			this.everyFrame = false;
		}

		// Token: 0x060035DA RID: 13786 RVA: 0x000E5E5C File Offset: 0x000E405C
		public override void OnEnter()
		{
			this.DoGetRotation();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035DB RID: 13787 RVA: 0x000E5E78 File Offset: 0x000E4078
		public override void OnUpdate()
		{
			this.DoGetRotation();
		}

		// Token: 0x060035DC RID: 13788 RVA: 0x000E5E80 File Offset: 0x000E4080
		private void DoGetRotation()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (this.space == Space.World)
			{
				this.quaternion.Value = ownerDefaultTarget.transform.rotation;
				Vector3 eulerAngles = ownerDefaultTarget.transform.eulerAngles;
				this.vector.Value = eulerAngles;
				this.xAngle.Value = eulerAngles.x;
				this.yAngle.Value = eulerAngles.y;
				this.zAngle.Value = eulerAngles.z;
			}
			else
			{
				Vector3 localEulerAngles = ownerDefaultTarget.transform.localEulerAngles;
				this.quaternion.Value = Quaternion.Euler(localEulerAngles);
				this.vector.Value = localEulerAngles;
				this.xAngle.Value = localEulerAngles.x;
				this.yAngle.Value = localEulerAngles.y;
				this.zAngle.Value = localEulerAngles.z;
			}
		}

		// Token: 0x0400243E RID: 9278
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400243F RID: 9279
		[UIHint(UIHint.Variable)]
		public FsmQuaternion quaternion;

		// Token: 0x04002440 RID: 9280
		[UIHint(UIHint.Variable)]
		[Title("Euler Angles")]
		public FsmVector3 vector;

		// Token: 0x04002441 RID: 9281
		[UIHint(UIHint.Variable)]
		public FsmFloat xAngle;

		// Token: 0x04002442 RID: 9282
		[UIHint(UIHint.Variable)]
		public FsmFloat yAngle;

		// Token: 0x04002443 RID: 9283
		[UIHint(UIHint.Variable)]
		public FsmFloat zAngle;

		// Token: 0x04002444 RID: 9284
		public Space space;

		// Token: 0x04002445 RID: 9285
		public bool everyFrame;
	}
}
