using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200078D RID: 1933
	[Tooltip("Compares 2 Game Objects and sends Events based on the result.")]
	[ActionCategory(ActionCategory.Logic)]
	public class GameObjectCompare : FsmStateAction
	{
		// Token: 0x060034AB RID: 13483 RVA: 0x000E229C File Offset: 0x000E049C
		public override void Reset()
		{
			this.gameObjectVariable = null;
			this.compareTo = null;
			this.equalEvent = null;
			this.notEqualEvent = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060034AC RID: 13484 RVA: 0x000E22D4 File Offset: 0x000E04D4
		public override void OnEnter()
		{
			this.DoGameObjectCompare();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060034AD RID: 13485 RVA: 0x000E22F0 File Offset: 0x000E04F0
		public override void OnUpdate()
		{
			this.DoGameObjectCompare();
		}

		// Token: 0x060034AE RID: 13486 RVA: 0x000E22F8 File Offset: 0x000E04F8
		private void DoGameObjectCompare()
		{
			bool flag = base.Fsm.GetOwnerDefaultTarget(this.gameObjectVariable) == this.compareTo.Value;
			this.storeResult.Value = flag;
			if (flag && this.equalEvent != null)
			{
				base.Fsm.Event(this.equalEvent);
			}
			else if (!flag && this.notEqualEvent != null)
			{
				base.Fsm.Event(this.notEqualEvent);
			}
		}

		// Token: 0x040022E8 RID: 8936
		[Tooltip("A Game Object variable to compare.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Title("Game Object")]
		public FsmOwnerDefault gameObjectVariable;

		// Token: 0x040022E9 RID: 8937
		[Tooltip("Compare the variable with this Game Object")]
		[RequiredField]
		public FsmGameObject compareTo;

		// Token: 0x040022EA RID: 8938
		[Tooltip("Send this event if Game Objects are equal")]
		public FsmEvent equalEvent;

		// Token: 0x040022EB RID: 8939
		[Tooltip("Send this event if Game Objects are not equal")]
		public FsmEvent notEqualEvent;

		// Token: 0x040022EC RID: 8940
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result of the check in a Bool Variable. (True if equal, false if not equal).")]
		public FsmBool storeResult;

		// Token: 0x040022ED RID: 8941
		[Tooltip("Repeat every frame. Useful if you're waiting for a true or false result.")]
		public bool everyFrame;
	}
}
