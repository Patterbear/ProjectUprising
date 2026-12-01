using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006FB RID: 1787
	[Tooltip("Easing Animation - Float")]
	[ActionCategory(ActionCategory.AnimateVariables)]
	public class EaseFloat : EaseFsmAction
	{
		// Token: 0x06003262 RID: 12898 RVA: 0x000D96C0 File Offset: 0x000D78C0
		public override void Reset()
		{
			base.Reset();
			this.floatVariable = null;
			this.fromValue = null;
			this.toValue = null;
			this.finishInNextStep = false;
		}

		// Token: 0x06003263 RID: 12899 RVA: 0x000D96F0 File Offset: 0x000D78F0
		public override void OnEnter()
		{
			base.OnEnter();
			this.fromFloats = new float[1];
			this.fromFloats[0] = this.fromValue.Value;
			this.toFloats = new float[1];
			this.toFloats[0] = this.toValue.Value;
			this.resultFloats = new float[1];
			this.finishInNextStep = false;
		}

		// Token: 0x06003264 RID: 12900 RVA: 0x000D9754 File Offset: 0x000D7954
		public override void OnExit()
		{
			base.OnExit();
		}

		// Token: 0x06003265 RID: 12901 RVA: 0x000D975C File Offset: 0x000D795C
		public override void OnUpdate()
		{
			base.OnUpdate();
			if (!this.floatVariable.IsNone && this.isRunning)
			{
				this.floatVariable.Value = this.resultFloats[0];
			}
			if (this.finishInNextStep)
			{
				base.Finish();
				if (this.finishEvent != null)
				{
					base.Fsm.Event(this.finishEvent);
				}
			}
			if (this.finishAction && !this.finishInNextStep)
			{
				if (!this.floatVariable.IsNone)
				{
					this.floatVariable.Value = ((!this.reverse.IsNone) ? ((!this.reverse.Value) ? this.toValue.Value : this.fromValue.Value) : this.toValue.Value);
				}
				this.finishInNextStep = true;
			}
		}

		// Token: 0x0400207B RID: 8315
		[RequiredField]
		public FsmFloat fromValue;

		// Token: 0x0400207C RID: 8316
		[RequiredField]
		public FsmFloat toValue;

		// Token: 0x0400207D RID: 8317
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;

		// Token: 0x0400207E RID: 8318
		private bool finishInNextStep;
	}
}
