using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008E2 RID: 2274
	[Tooltip("Normalizes a Vector3 Variable.")]
	[ActionCategory(ActionCategory.Vector3)]
	public class Vector3Normalize : FsmStateAction
	{
		// Token: 0x06003A5C RID: 14940 RVA: 0x000F5540 File Offset: 0x000F3740
		public override void Reset()
		{
			this.vector3Variable = null;
			this.everyFrame = false;
		}

		// Token: 0x06003A5D RID: 14941 RVA: 0x000F5550 File Offset: 0x000F3750
		public override void OnEnter()
		{
			this.vector3Variable.Value = this.vector3Variable.Value.normalized;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A5E RID: 14942 RVA: 0x000F558C File Offset: 0x000F378C
		public override void OnUpdate()
		{
			this.vector3Variable.Value = this.vector3Variable.Value.normalized;
		}

		// Token: 0x040028EC RID: 10476
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector3Variable;

		// Token: 0x040028ED RID: 10477
		public bool everyFrame;
	}
}
