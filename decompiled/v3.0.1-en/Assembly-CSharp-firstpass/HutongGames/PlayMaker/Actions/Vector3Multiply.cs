using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008E1 RID: 2273
	[Tooltip("Multiplies a Vector3 variable by a Float.")]
	[ActionCategory(ActionCategory.Vector3)]
	public class Vector3Multiply : FsmStateAction
	{
		// Token: 0x06003A58 RID: 14936 RVA: 0x000F54A0 File Offset: 0x000F36A0
		public override void Reset()
		{
			this.vector3Variable = null;
			this.multiplyBy = 1f;
			this.everyFrame = false;
		}

		// Token: 0x06003A59 RID: 14937 RVA: 0x000F54C0 File Offset: 0x000F36C0
		public override void OnEnter()
		{
			this.vector3Variable.Value = this.vector3Variable.Value * this.multiplyBy.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A5A RID: 14938 RVA: 0x000F5504 File Offset: 0x000F3704
		public override void OnUpdate()
		{
			this.vector3Variable.Value = this.vector3Variable.Value * this.multiplyBy.Value;
		}

		// Token: 0x040028E9 RID: 10473
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector3Variable;

		// Token: 0x040028EA RID: 10474
		[RequiredField]
		public FsmFloat multiplyBy;

		// Token: 0x040028EB RID: 10475
		public bool everyFrame;
	}
}
