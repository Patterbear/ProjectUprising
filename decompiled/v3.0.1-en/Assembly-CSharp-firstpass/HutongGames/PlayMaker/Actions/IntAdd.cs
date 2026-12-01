using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007EE RID: 2030
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Adds a value to an Integer Variable.")]
	public class IntAdd : FsmStateAction
	{
		// Token: 0x0600364A RID: 13898 RVA: 0x000E70FC File Offset: 0x000E52FC
		public override void Reset()
		{
			this.intVariable = null;
			this.add = null;
			this.everyFrame = false;
		}

		// Token: 0x0600364B RID: 13899 RVA: 0x000E7114 File Offset: 0x000E5314
		public override void OnEnter()
		{
			this.intVariable.Value += this.add.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600364C RID: 13900 RVA: 0x000E7150 File Offset: 0x000E5350
		public override void OnUpdate()
		{
			this.intVariable.Value += this.add.Value;
		}

		// Token: 0x040024A8 RID: 9384
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt intVariable;

		// Token: 0x040024A9 RID: 9385
		[RequiredField]
		public FsmInt add;

		// Token: 0x040024AA RID: 9386
		public bool everyFrame;
	}
}
