using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000714 RID: 1812
	[Tooltip("Builds a String from other Strings.")]
	[ActionCategory(ActionCategory.String)]
	public class BuildString : FsmStateAction
	{
		// Token: 0x060032DF RID: 13023 RVA: 0x000DBEC4 File Offset: 0x000DA0C4
		public override void Reset()
		{
			this.stringParts = new FsmString[3];
			this.separator = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060032E0 RID: 13024 RVA: 0x000DBEE8 File Offset: 0x000DA0E8
		public override void OnEnter()
		{
			this.DoBuildString();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060032E1 RID: 13025 RVA: 0x000DBF04 File Offset: 0x000DA104
		public override void OnUpdate()
		{
			this.DoBuildString();
		}

		// Token: 0x060032E2 RID: 13026 RVA: 0x000DBF0C File Offset: 0x000DA10C
		private void DoBuildString()
		{
			if (this.storeResult == null)
			{
				return;
			}
			this.result = string.Empty;
			foreach (FsmString arg in this.stringParts)
			{
				this.result += arg;
				this.result += this.separator.Value;
			}
			this.storeResult.Value = this.result;
		}

		// Token: 0x04002105 RID: 8453
		[RequiredField]
		[Tooltip("Array of Strings to combine.")]
		public FsmString[] stringParts;

		// Token: 0x04002106 RID: 8454
		[Tooltip("Separator to insert between each String. E.g. space character.")]
		public FsmString separator;

		// Token: 0x04002107 RID: 8455
		[Tooltip("Store the final String in a variable.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmString storeResult;

		// Token: 0x04002108 RID: 8456
		[Tooltip("Repeat every frame while the state is active.")]
		public bool everyFrame;

		// Token: 0x04002109 RID: 8457
		private string result;
	}
}
