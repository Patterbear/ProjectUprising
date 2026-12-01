using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200070B RID: 1803
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Tests if all the given Bool Variables are True.")]
	public class BoolAllTrue : FsmStateAction
	{
		// Token: 0x060032BD RID: 12989 RVA: 0x000DB91C File Offset: 0x000D9B1C
		public override void Reset()
		{
			this.boolVariables = null;
			this.sendEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060032BE RID: 12990 RVA: 0x000DB93C File Offset: 0x000D9B3C
		public override void OnEnter()
		{
			this.DoAllTrue();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060032BF RID: 12991 RVA: 0x000DB958 File Offset: 0x000D9B58
		public override void OnUpdate()
		{
			this.DoAllTrue();
		}

		// Token: 0x060032C0 RID: 12992 RVA: 0x000DB960 File Offset: 0x000D9B60
		private void DoAllTrue()
		{
			if (this.boolVariables.Length == 0)
			{
				return;
			}
			bool flag = true;
			for (int i = 0; i < this.boolVariables.Length; i++)
			{
				if (!this.boolVariables[i].Value)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				base.Fsm.Event(this.sendEvent);
			}
			this.storeResult.Value = flag;
		}

		// Token: 0x040020E2 RID: 8418
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Bool variables to check.")]
		public FsmBool[] boolVariables;

		// Token: 0x040020E3 RID: 8419
		[Tooltip("Event to send if all the Bool variables are True.")]
		public FsmEvent sendEvent;

		// Token: 0x040020E4 RID: 8420
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in a Bool variable.")]
		public FsmBool storeResult;

		// Token: 0x040020E5 RID: 8421
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
