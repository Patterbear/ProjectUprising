using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200070F RID: 1807
	[ActionCategory(ActionCategory.Logic)]
	[Tooltip("Tests if all the Bool Variables are False.\nSend an event or store the result.")]
	public class BoolNoneTrue : FsmStateAction
	{
		// Token: 0x060032CE RID: 13006 RVA: 0x000DBB74 File Offset: 0x000D9D74
		public override void Reset()
		{
			this.boolVariables = null;
			this.sendEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060032CF RID: 13007 RVA: 0x000DBB94 File Offset: 0x000D9D94
		public override void OnEnter()
		{
			this.DoNoneTrue();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060032D0 RID: 13008 RVA: 0x000DBBB0 File Offset: 0x000D9DB0
		public override void OnUpdate()
		{
			this.DoNoneTrue();
		}

		// Token: 0x060032D1 RID: 13009 RVA: 0x000DBBB8 File Offset: 0x000D9DB8
		private void DoNoneTrue()
		{
			if (this.boolVariables.Length == 0)
			{
				return;
			}
			bool flag = true;
			for (int i = 0; i < this.boolVariables.Length; i++)
			{
				if (this.boolVariables[i].Value)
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

		// Token: 0x040020EF RID: 8431
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The Bool variables to check.")]
		public FsmBool[] boolVariables;

		// Token: 0x040020F0 RID: 8432
		[Tooltip("Event to send if none of the Bool variables are True.")]
		public FsmEvent sendEvent;

		// Token: 0x040020F1 RID: 8433
		[Tooltip("Store the result in a Bool variable.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x040020F2 RID: 8434
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;
	}
}
