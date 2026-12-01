using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008E7 RID: 2279
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Subtracts a Vector3 value from a Vector3 variable.")]
	public class Vector3Subtract : FsmStateAction
	{
		// Token: 0x06003A6C RID: 14956 RVA: 0x000F5964 File Offset: 0x000F3B64
		public override void Reset()
		{
			this.vector3Variable = null;
			this.subtractVector = new FsmVector3
			{
				UseVariable = true
			};
			this.everyFrame = false;
		}

		// Token: 0x06003A6D RID: 14957 RVA: 0x000F5994 File Offset: 0x000F3B94
		public override void OnEnter()
		{
			this.vector3Variable.Value = this.vector3Variable.Value - this.subtractVector.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A6E RID: 14958 RVA: 0x000F59D8 File Offset: 0x000F3BD8
		public override void OnUpdate()
		{
			this.vector3Variable.Value = this.vector3Variable.Value - this.subtractVector.Value;
		}

		// Token: 0x04002907 RID: 10503
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector3 vector3Variable;

		// Token: 0x04002908 RID: 10504
		[RequiredField]
		public FsmVector3 subtractVector;

		// Token: 0x04002909 RID: 10505
		public bool everyFrame;
	}
}
