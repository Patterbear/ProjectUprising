using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008A9 RID: 2217
	[ActionCategory(ActionCategory.UnityObject)]
	[Tooltip("Sets the value of an Object Variable.")]
	public class SetObjectValue : FsmStateAction
	{
		// Token: 0x06003960 RID: 14688 RVA: 0x000F13F8 File Offset: 0x000EF5F8
		public override void Reset()
		{
			this.objectVariable = null;
			this.objectValue = null;
			this.everyFrame = false;
		}

		// Token: 0x06003961 RID: 14689 RVA: 0x000F1410 File Offset: 0x000EF610
		public override void OnEnter()
		{
			this.objectVariable.Value = this.objectValue.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003962 RID: 14690 RVA: 0x000F143C File Offset: 0x000EF63C
		public override void OnUpdate()
		{
			this.objectVariable.Value = this.objectValue.Value;
		}

		// Token: 0x040027CF RID: 10191
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmObject objectVariable;

		// Token: 0x040027D0 RID: 10192
		[RequiredField]
		public FsmObject objectValue;

		// Token: 0x040027D1 RID: 10193
		public bool everyFrame;
	}
}
