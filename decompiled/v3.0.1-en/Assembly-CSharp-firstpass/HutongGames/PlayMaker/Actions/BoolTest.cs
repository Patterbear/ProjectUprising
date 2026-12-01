using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000712 RID: 1810
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Sends Events based on the value of a Boolean Variable.")]
	public class BoolTest : FsmStateAction
	{
		// Token: 0x060032D8 RID: 13016 RVA: 0x000DBD3C File Offset: 0x000D9F3C
		public override void Reset()
		{
			this.boolVariable = null;
			this.isTrue = null;
			this.isFalse = null;
			this.everyFrame = false;
		}

		// Token: 0x060032D9 RID: 13017 RVA: 0x000DBD5C File Offset: 0x000D9F5C
		public override void OnEnter()
		{
			base.Fsm.Event((!this.boolVariable.Value) ? this.isFalse : this.isTrue);
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060032DA RID: 13018 RVA: 0x000DBDA8 File Offset: 0x000D9FA8
		public override void OnUpdate()
		{
			base.Fsm.Event((!this.boolVariable.Value) ? this.isFalse : this.isTrue);
		}

		// Token: 0x040020FD RID: 8445
		[UIHint(UIHint.Variable)]
		[Tooltip("The Bool variable to test.")]
		[RequiredField]
		public FsmBool boolVariable;

		// Token: 0x040020FE RID: 8446
		[Tooltip("Event to send if the Bool variable is True.")]
		public FsmEvent isTrue;

		// Token: 0x040020FF RID: 8447
		[Tooltip("Event to send if the Bool variable is False.")]
		public FsmEvent isFalse;

		// Token: 0x04002100 RID: 8448
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
