using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008DE RID: 2270
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Reverses the direction of a Vector3 Variable. Same as multiplying by -1.")]
	public class Vector3Invert : FsmStateAction
	{
		// Token: 0x06003A4B RID: 14923 RVA: 0x000F51E4 File Offset: 0x000F33E4
		public override void Reset()
		{
			this.vector3Variable = null;
			this.everyFrame = false;
		}

		// Token: 0x06003A4C RID: 14924 RVA: 0x000F51F4 File Offset: 0x000F33F4
		public override void OnEnter()
		{
			this.vector3Variable.Value = this.vector3Variable.Value * -1f;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A4D RID: 14925 RVA: 0x000F5228 File Offset: 0x000F3428
		public override void OnUpdate()
		{
			this.vector3Variable.Value = this.vector3Variable.Value * -1f;
		}

		// Token: 0x040028DF RID: 10463
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector3 vector3Variable;

		// Token: 0x040028E0 RID: 10464
		public bool everyFrame;
	}
}
