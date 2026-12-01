using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200075B RID: 1883
	[Tooltip("Sends Events based on the sign of a Float.")]
	[ActionCategory(ActionCategory.Logic)]
	public class FloatSignTest : FsmStateAction
	{
		// Token: 0x06003404 RID: 13316 RVA: 0x000DFA34 File Offset: 0x000DDC34
		public override void Reset()
		{
			this.floatValue = 0f;
			this.isPositive = null;
			this.isNegative = null;
			this.everyFrame = false;
		}

		// Token: 0x06003405 RID: 13317 RVA: 0x000DFA5C File Offset: 0x000DDC5C
		public override void OnEnter()
		{
			this.DoSignTest();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003406 RID: 13318 RVA: 0x000DFA78 File Offset: 0x000DDC78
		public override void OnUpdate()
		{
			this.DoSignTest();
		}

		// Token: 0x06003407 RID: 13319 RVA: 0x000DFA80 File Offset: 0x000DDC80
		private void DoSignTest()
		{
			if (this.floatValue == null)
			{
				return;
			}
			base.Fsm.Event((this.floatValue.Value >= 0f) ? this.isPositive : this.isNegative);
		}

		// Token: 0x06003408 RID: 13320 RVA: 0x000DFAC0 File Offset: 0x000DDCC0
		public override string ErrorCheck()
		{
			if (FsmEvent.IsNullOrEmpty(this.isPositive) && FsmEvent.IsNullOrEmpty(this.isNegative))
			{
				return "Action sends no events!";
			}
			return string.Empty;
		}

		// Token: 0x04002226 RID: 8742
		[Tooltip("The float variable to test.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat floatValue;

		// Token: 0x04002227 RID: 8743
		[Tooltip("Event to send if the float variable is positive.")]
		public FsmEvent isPositive;

		// Token: 0x04002228 RID: 8744
		[Tooltip("Event to send if the float variable is negative.")]
		public FsmEvent isNegative;

		// Token: 0x04002229 RID: 8745
		[Tooltip("Repeat every frame. Useful if the variable is changing and you're waiting for a particular result.")]
		public bool everyFrame;
	}
}
