using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000854 RID: 2132
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Gets the value of a curve at a given time and stores it in a Float Variable. NOTE: This can be used for more than just animation! It's a general way to transform an input number into an output number using a curve (e.g., linear input -> bell curve).")]
	public class SampleCurve : FsmStateAction
	{
		// Token: 0x060037F1 RID: 14321 RVA: 0x000ECB90 File Offset: 0x000EAD90
		public override void Reset()
		{
			this.curve = null;
			this.sampleAt = null;
			this.storeValue = null;
			this.everyFrame = false;
		}

		// Token: 0x060037F2 RID: 14322 RVA: 0x000ECBB0 File Offset: 0x000EADB0
		public override void OnEnter()
		{
			this.DoSampleCurve();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060037F3 RID: 14323 RVA: 0x000ECBCC File Offset: 0x000EADCC
		public override void OnUpdate()
		{
			this.DoSampleCurve();
		}

		// Token: 0x060037F4 RID: 14324 RVA: 0x000ECBD4 File Offset: 0x000EADD4
		private void DoSampleCurve()
		{
			if (this.curve == null || this.curve.curve == null || this.storeValue == null)
			{
				return;
			}
			this.storeValue.Value = this.curve.curve.Evaluate(this.sampleAt.Value);
		}

		// Token: 0x04002675 RID: 9845
		[RequiredField]
		public FsmAnimationCurve curve;

		// Token: 0x04002676 RID: 9846
		[RequiredField]
		public FsmFloat sampleAt;

		// Token: 0x04002677 RID: 9847
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat storeValue;

		// Token: 0x04002678 RID: 9848
		public bool everyFrame;
	}
}
