using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007CC RID: 1996
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Gets the Position of a Game Object and stores it in a Vector3 Variable or each Axis in a Float Variable")]
	public class GetPosition : FsmStateAction
	{
		// Token: 0x060035B6 RID: 13750 RVA: 0x000E58A0 File Offset: 0x000E3AA0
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

		// Token: 0x060035B7 RID: 13751 RVA: 0x000E58D4 File Offset: 0x000E3AD4
		public override void OnEnter()
		{
			this.DoGetPosition();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035B8 RID: 13752 RVA: 0x000E58F0 File Offset: 0x000E3AF0
		public override void OnUpdate()
		{
			this.DoGetPosition();
		}

		// Token: 0x060035B9 RID: 13753 RVA: 0x000E58F8 File Offset: 0x000E3AF8
		private void DoGetPosition()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Vector3 value = (this.space != Space.World) ? ownerDefaultTarget.transform.localPosition : ownerDefaultTarget.transform.position;
			this.vector.Value = value;
			this.x.Value = value.x;
			this.y.Value = value.y;
			this.z.Value = value.z;
		}

		// Token: 0x04002422 RID: 9250
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002423 RID: 9251
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector;

		// Token: 0x04002424 RID: 9252
		[UIHint(UIHint.Variable)]
		public FsmFloat x;

		// Token: 0x04002425 RID: 9253
		[UIHint(UIHint.Variable)]
		public FsmFloat y;

		// Token: 0x04002426 RID: 9254
		[UIHint(UIHint.Variable)]
		public FsmFloat z;

		// Token: 0x04002427 RID: 9255
		public Space space;

		// Token: 0x04002428 RID: 9256
		public bool everyFrame;
	}
}
