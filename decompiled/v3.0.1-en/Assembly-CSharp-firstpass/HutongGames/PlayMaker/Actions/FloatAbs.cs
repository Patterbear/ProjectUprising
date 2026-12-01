using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000751 RID: 1873
	[Tooltip("Sets a Float variable to its absolute value.")]
	[ActionCategory(ActionCategory.Math)]
	public class FloatAbs : FsmStateAction
	{
		// Token: 0x060033DA RID: 13274 RVA: 0x000DF2D0 File Offset: 0x000DD4D0
		public override void Reset()
		{
			this.floatVariable = null;
			this.everyFrame = false;
		}

		// Token: 0x060033DB RID: 13275 RVA: 0x000DF2E0 File Offset: 0x000DD4E0
		public override void OnEnter()
		{
			this.DoFloatAbs();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033DC RID: 13276 RVA: 0x000DF2FC File Offset: 0x000DD4FC
		public override void OnUpdate()
		{
			this.DoFloatAbs();
		}

		// Token: 0x060033DD RID: 13277 RVA: 0x000DF304 File Offset: 0x000DD504
		private void DoFloatAbs()
		{
			this.floatVariable.Value = Mathf.Abs(this.floatVariable.Value);
		}

		// Token: 0x040021F6 RID: 8694
		[UIHint(UIHint.Variable)]
		[Tooltip("The Float variable.")]
		[RequiredField]
		public FsmFloat floatVariable;

		// Token: 0x040021F7 RID: 8695
		[Tooltip("Repeat every frame. Useful if the Float variable is changing.")]
		public bool everyFrame;
	}
}
