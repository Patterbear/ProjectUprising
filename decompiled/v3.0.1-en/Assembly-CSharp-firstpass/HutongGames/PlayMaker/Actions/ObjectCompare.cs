using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000831 RID: 2097
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Compare 2 Object Variables and send events based on the result.")]
	public class ObjectCompare : FsmStateAction
	{
		// Token: 0x06003754 RID: 14164 RVA: 0x000EA830 File Offset: 0x000E8A30
		public override void Reset()
		{
			this.objectVariable = null;
			this.compareTo = null;
			this.storeResult = null;
			this.equalEvent = null;
			this.notEqualEvent = null;
			this.everyFrame = false;
		}

		// Token: 0x06003755 RID: 14165 RVA: 0x000EA868 File Offset: 0x000E8A68
		public override void OnEnter()
		{
			this.DoObjectCompare();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003756 RID: 14166 RVA: 0x000EA884 File Offset: 0x000E8A84
		public override void OnUpdate()
		{
			this.DoObjectCompare();
		}

		// Token: 0x06003757 RID: 14167 RVA: 0x000EA88C File Offset: 0x000E8A8C
		private void DoObjectCompare()
		{
			bool flag = this.objectVariable.Value == this.compareTo.Value;
			this.storeResult.Value = flag;
			base.Fsm.Event((!flag) ? this.notEqualEvent : this.equalEvent);
		}

		// Token: 0x040025DE RID: 9694
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmObject objectVariable;

		// Token: 0x040025DF RID: 9695
		[RequiredField]
		public FsmObject compareTo;

		// Token: 0x040025E0 RID: 9696
		[Tooltip("Event to send if the 2 object values are equal.")]
		public FsmEvent equalEvent;

		// Token: 0x040025E1 RID: 9697
		[Tooltip("Event to send if the 2 object values are not equal.")]
		public FsmEvent notEqualEvent;

		// Token: 0x040025E2 RID: 9698
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in a variable.")]
		public FsmBool storeResult;

		// Token: 0x040025E3 RID: 9699
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
