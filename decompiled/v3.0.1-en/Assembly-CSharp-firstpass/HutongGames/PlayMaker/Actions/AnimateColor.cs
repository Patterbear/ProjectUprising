using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006EE RID: 1774
	[ActionCategory(ActionCategory.AnimateVariables)]
	[Tooltip("Animates the value of a Color Variable using an Animation Curve.")]
	public class AnimateColor : AnimateFsmAction
	{
		// Token: 0x0600322E RID: 12846 RVA: 0x000D6360 File Offset: 0x000D4560
		public override void Reset()
		{
			base.Reset();
			this.colorVariable = new FsmColor
			{
				UseVariable = true
			};
		}

		// Token: 0x0600322F RID: 12847 RVA: 0x000D6388 File Offset: 0x000D4588
		public override void OnEnter()
		{
			base.OnEnter();
			this.finishInNextStep = false;
			this.resultFloats = new float[4];
			this.fromFloats = new float[4];
			this.fromFloats[0] = ((!this.colorVariable.IsNone) ? this.colorVariable.Value.r : 0f);
			this.fromFloats[1] = ((!this.colorVariable.IsNone) ? this.colorVariable.Value.g : 0f);
			this.fromFloats[2] = ((!this.colorVariable.IsNone) ? this.colorVariable.Value.b : 0f);
			this.fromFloats[3] = ((!this.colorVariable.IsNone) ? this.colorVariable.Value.a : 0f);
			this.curves = new AnimationCurve[4];
			this.curves[0] = this.curveR.curve;
			this.curves[1] = this.curveG.curve;
			this.curves[2] = this.curveB.curve;
			this.curves[3] = this.curveA.curve;
			this.calculations = new AnimateFsmAction.Calculation[4];
			this.calculations[0] = this.calculationR;
			this.calculations[1] = this.calculationG;
			this.calculations[2] = this.calculationB;
			this.calculations[3] = this.calculationA;
			base.Init();
		}

		// Token: 0x06003230 RID: 12848 RVA: 0x000D6530 File Offset: 0x000D4730
		public override void OnUpdate()
		{
			base.OnUpdate();
			if (!this.colorVariable.IsNone && this.isRunning)
			{
				this.clr = new Color(this.resultFloats[0], this.resultFloats[1], this.resultFloats[2], this.resultFloats[3]);
				this.colorVariable.Value = this.clr;
			}
			if (this.finishInNextStep && !this.looping)
			{
				base.Finish();
				if (this.finishEvent != null)
				{
					base.Fsm.Event(this.finishEvent);
				}
			}
			if (this.finishAction && !this.finishInNextStep)
			{
				if (!this.colorVariable.IsNone)
				{
					this.clr = new Color(this.resultFloats[0], this.resultFloats[1], this.resultFloats[2], this.resultFloats[3]);
					this.colorVariable.Value = this.clr;
				}
				this.finishInNextStep = true;
			}
		}

		// Token: 0x04001FE9 RID: 8169
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmColor colorVariable;

		// Token: 0x04001FEA RID: 8170
		[RequiredField]
		public FsmAnimationCurve curveR;

		// Token: 0x04001FEB RID: 8171
		[Tooltip("Calculation lets you set a type of curve deformation that will be applied to colorVariable.r.")]
		public AnimateFsmAction.Calculation calculationR;

		// Token: 0x04001FEC RID: 8172
		[RequiredField]
		public FsmAnimationCurve curveG;

		// Token: 0x04001FED RID: 8173
		[Tooltip("Calculation lets you set a type of curve deformation that will be applied to colorVariable.g.")]
		public AnimateFsmAction.Calculation calculationG;

		// Token: 0x04001FEE RID: 8174
		[RequiredField]
		public FsmAnimationCurve curveB;

		// Token: 0x04001FEF RID: 8175
		[Tooltip("Calculation lets you set a type of curve deformation that will be applied to colorVariable.b.")]
		public AnimateFsmAction.Calculation calculationB;

		// Token: 0x04001FF0 RID: 8176
		[RequiredField]
		public FsmAnimationCurve curveA;

		// Token: 0x04001FF1 RID: 8177
		[Tooltip("Calculation lets you set a type of curve deformation that will be applied to colorVariable.a.")]
		public AnimateFsmAction.Calculation calculationA;

		// Token: 0x04001FF2 RID: 8178
		private bool finishInNextStep;

		// Token: 0x04001FF3 RID: 8179
		private Color clr;
	}
}
