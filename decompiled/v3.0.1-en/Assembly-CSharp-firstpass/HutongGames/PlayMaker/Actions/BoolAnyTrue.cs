using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200070C RID: 1804
	[Tooltip("Tests if any of the given Bool Variables are True.")]
	[ActionCategory(ActionCategory.Logic)]
	public class BoolAnyTrue : FsmStateAction
	{
		// Token: 0x060032C2 RID: 12994 RVA: 0x000DB9DC File Offset: 0x000D9BDC
		public override void Reset()
		{
			this.boolVariables = null;
			this.sendEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060032C3 RID: 12995 RVA: 0x000DB9FC File Offset: 0x000D9BFC
		public override void OnEnter()
		{
			this.DoAnyTrue();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060032C4 RID: 12996 RVA: 0x000DBA18 File Offset: 0x000D9C18
		public override void OnUpdate()
		{
			this.DoAnyTrue();
		}

		// Token: 0x060032C5 RID: 12997 RVA: 0x000DBA20 File Offset: 0x000D9C20
		private void DoAnyTrue()
		{
			if (this.boolVariables.Length == 0)
			{
				return;
			}
			this.storeResult.Value = false;
			for (int i = 0; i < this.boolVariables.Length; i++)
			{
				if (this.boolVariables[i].Value)
				{
					base.Fsm.Event(this.sendEvent);
					this.storeResult.Value = true;
					return;
				}
			}
		}

		// Token: 0x040020E6 RID: 8422
		[Tooltip("The Bool variables to check.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmBool[] boolVariables;

		// Token: 0x040020E7 RID: 8423
		[Tooltip("Event to send if any of the Bool variables are True.")]
		public FsmEvent sendEvent;

		// Token: 0x040020E8 RID: 8424
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in a Bool variable.")]
		public FsmBool storeResult;

		// Token: 0x040020E9 RID: 8425
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
