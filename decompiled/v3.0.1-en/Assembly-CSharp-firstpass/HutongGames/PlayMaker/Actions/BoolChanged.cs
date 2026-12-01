using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200070D RID: 1805
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Tests if the value of a Bool Variable has changed. Use this to send an event on change, or store a bool that can be used in other operations.")]
	public class BoolChanged : FsmStateAction
	{
		// Token: 0x060032C7 RID: 12999 RVA: 0x000DBA98 File Offset: 0x000D9C98
		public override void Reset()
		{
			this.boolVariable = null;
			this.changedEvent = null;
			this.storeResult = null;
		}

		// Token: 0x060032C8 RID: 13000 RVA: 0x000DBAB0 File Offset: 0x000D9CB0
		public override void OnEnter()
		{
			if (this.boolVariable.IsNone)
			{
				base.Finish();
				return;
			}
			this.previousValue = this.boolVariable.Value;
		}

		// Token: 0x060032C9 RID: 13001 RVA: 0x000DBAE8 File Offset: 0x000D9CE8
		public override void OnUpdate()
		{
			this.storeResult.Value = false;
			if (this.boolVariable.Value != this.previousValue)
			{
				this.storeResult.Value = true;
				base.Fsm.Event(this.changedEvent);
			}
		}

		// Token: 0x040020EA RID: 8426
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Bool variable to watch for changes.")]
		public FsmBool boolVariable;

		// Token: 0x040020EB RID: 8427
		[Tooltip("Event to send if the variable changes.")]
		public FsmEvent changedEvent;

		// Token: 0x040020EC RID: 8428
		[Tooltip("Set to True if changed.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x040020ED RID: 8429
		private bool previousValue;
	}
}
