using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000755 RID: 1877
	[Tooltip("Sends Events based on the comparison of 2 Floats.")]
	[ActionCategory(ActionCategory.Logic)]
	public class FloatCompare : FsmStateAction
	{
		// Token: 0x060033ED RID: 13293 RVA: 0x000DF51C File Offset: 0x000DD71C
		public override void Reset()
		{
			this.float1 = 0f;
			this.float2 = 0f;
			this.tolerance = 0f;
			this.equal = null;
			this.lessThan = null;
			this.greaterThan = null;
			this.everyFrame = false;
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x000DF578 File Offset: 0x000DD778
		public override void OnEnter()
		{
			this.DoCompare();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x000DF594 File Offset: 0x000DD794
		public override void OnUpdate()
		{
			this.DoCompare();
		}

		// Token: 0x060033F0 RID: 13296 RVA: 0x000DF59C File Offset: 0x000DD79C
		private void DoCompare()
		{
			if (Mathf.Abs(this.float1.Value - this.float2.Value) <= this.tolerance.Value)
			{
				base.Fsm.Event(this.equal);
				return;
			}
			if (this.float1.Value < this.float2.Value)
			{
				base.Fsm.Event(this.lessThan);
				return;
			}
			if (this.float1.Value > this.float2.Value)
			{
				base.Fsm.Event(this.greaterThan);
			}
		}

		// Token: 0x060033F1 RID: 13297 RVA: 0x000DF640 File Offset: 0x000DD840
		public override string ErrorCheck()
		{
			if (FsmEvent.IsNullOrEmpty(this.equal) && FsmEvent.IsNullOrEmpty(this.lessThan) && FsmEvent.IsNullOrEmpty(this.greaterThan))
			{
				return "Action sends no events!";
			}
			return string.Empty;
		}

		// Token: 0x04002204 RID: 8708
		[Tooltip("The first float variable.")]
		[RequiredField]
		public FsmFloat float1;

		// Token: 0x04002205 RID: 8709
		[Tooltip("The second float variable.")]
		[RequiredField]
		public FsmFloat float2;

		// Token: 0x04002206 RID: 8710
		[RequiredField]
		[Tooltip("Tolerance for the Equal test (almost equal).")]
		public FsmFloat tolerance;

		// Token: 0x04002207 RID: 8711
		[Tooltip("Event sent if Float 1 equals Float 2 (within Tolerance)")]
		public FsmEvent equal;

		// Token: 0x04002208 RID: 8712
		[Tooltip("Event sent if Float 1 is less than Float 2")]
		public FsmEvent lessThan;

		// Token: 0x04002209 RID: 8713
		[Tooltip("Event sent if Float 1 is greater than Float 2")]
		public FsmEvent greaterThan;

		// Token: 0x0400220A RID: 8714
		[Tooltip("Repeat every frame. Useful if the variables are changing and you're waiting for a particular result.")]
		public bool everyFrame;
	}
}
