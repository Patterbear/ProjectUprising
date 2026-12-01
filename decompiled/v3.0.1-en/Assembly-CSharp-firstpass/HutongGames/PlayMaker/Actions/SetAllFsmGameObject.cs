using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000864 RID: 2148
	[Tooltip("Set the value of a Game Object Variable in another All FSM. Accept null reference")]
	[ActionCategory(ActionCategory.StateMachine)]
	public class SetAllFsmGameObject : FsmStateAction
	{
		// Token: 0x06003831 RID: 14385 RVA: 0x000EDDBC File Offset: 0x000EBFBC
		public override void Reset()
		{
		}

		// Token: 0x06003832 RID: 14386 RVA: 0x000EDDC0 File Offset: 0x000EBFC0
		public override void OnEnter()
		{
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003833 RID: 14387 RVA: 0x000EDDD4 File Offset: 0x000EBFD4
		private void DoSetFsmGameObject()
		{
		}

		// Token: 0x040026C7 RID: 9927
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040026C8 RID: 9928
		public bool everyFrame;
	}
}
