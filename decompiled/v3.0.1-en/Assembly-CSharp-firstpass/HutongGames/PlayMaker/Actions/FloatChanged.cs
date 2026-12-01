using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000753 RID: 1875
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Tests if the value of a Float variable changed. Use this to send an event on change, or store a bool that can be used in other operations.")]
	public class FloatChanged : FsmStateAction
	{
		// Token: 0x060033E4 RID: 13284 RVA: 0x000DF3D8 File Offset: 0x000DD5D8
		public override void Reset()
		{
			this.floatVariable = null;
			this.changedEvent = null;
			this.storeResult = null;
		}

		// Token: 0x060033E5 RID: 13285 RVA: 0x000DF3F0 File Offset: 0x000DD5F0
		public override void OnEnter()
		{
			if (this.floatVariable.IsNone)
			{
				base.Finish();
				return;
			}
			this.previousValue = this.floatVariable.Value;
		}

		// Token: 0x060033E6 RID: 13286 RVA: 0x000DF428 File Offset: 0x000DD628
		public override void OnUpdate()
		{
			this.storeResult.Value = false;
			if (this.floatVariable.Value != this.previousValue)
			{
				this.previousValue = this.floatVariable.Value;
				this.storeResult.Value = true;
				base.Fsm.Event(this.changedEvent);
			}
		}

		// Token: 0x040021FC RID: 8700
		[Tooltip("The Float variable to watch for a change.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;

		// Token: 0x040021FD RID: 8701
		[Tooltip("Event to send if the float variable changes.")]
		public FsmEvent changedEvent;

		// Token: 0x040021FE RID: 8702
		[Tooltip("Set to True if the float variable changes.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x040021FF RID: 8703
		private float previousValue;
	}
}
