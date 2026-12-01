using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000891 RID: 2193
	[Tooltip("Sets the value of a Game Object Variable.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class SetGameObject : FsmStateAction
	{
		// Token: 0x060038FB RID: 14587 RVA: 0x000F0370 File Offset: 0x000EE570
		public override void Reset()
		{
			this.variable = null;
			this.gameObject = null;
			this.everyFrame = false;
		}

		// Token: 0x060038FC RID: 14588 RVA: 0x000F0388 File Offset: 0x000EE588
		public override void OnEnter()
		{
			this.variable.Value = this.gameObject.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060038FD RID: 14589 RVA: 0x000F03B4 File Offset: 0x000EE5B4
		public override void OnUpdate()
		{
			this.variable.Value = this.gameObject.Value;
		}

		// Token: 0x04002789 RID: 10121
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmGameObject variable;

		// Token: 0x0400278A RID: 10122
		public FsmGameObject gameObject;

		// Token: 0x0400278B RID: 10123
		public bool everyFrame;
	}
}
