using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006F3 RID: 1779
	[ActionCategory(ActionCategory.AnimateVariables)]
	[Tooltip("Animates the value of a Vector3 Variable using an Animation Curve.")]
	public class AnimateVector3 : AnimateFsmAction
	{
		// Token: 0x06003240 RID: 12864 RVA: 0x000D75F8 File Offset: 0x000D57F8
		public override void Reset()
		{
			base.Reset();
			this.vectorVariable = new FsmVector3
			{
				UseVariable = true
			};
		}

		// Token: 0x06003241 RID: 12865 RVA: 0x000D7620 File Offset: 0x000D5820
		public override void OnEnter()
		{
			base.OnEnter();
			this.finishInNextStep = false;
			this.resultFloats = new float[3];
			this.fromFloats = new float[3];
			this.fromFloats[0] = ((!this.vectorVariable.IsNone) ? this.vectorVariable.Value.x : 0f);
			this.fromFloats[1] = ((!this.vectorVariable.IsNone) ? this.vectorVariable.Value.y : 0f);
			this.fromFloats[2] = ((!this.vectorVariable.IsNone) ? this.vectorVariable.Value.z : 0f);
			this.curves = new AnimationCurve[3];
			this.curves[0] = this.curveX.curve;
			this.curves[1] = this.curveY.curve;
			this.curves[2] = this.curveZ.curve;
			this.calculations = new AnimateFsmAction.Calculation[3];
			this.calculations[0] = this.calculationX;
			this.calculations[1] = this.calculationY;
			this.calculations[2] = this.calculationZ;
			base.Init();
		}

		// Token: 0x06003242 RID: 12866 RVA: 0x000D7774 File Offset: 0x000D5974
		public override void OnUpdate()
		{
			base.OnUpdate();
			if (!this.vectorVariable.IsNone && this.isRunning)
			{
				this.vct = new Vector3(this.resultFloats[0], this.resultFloats[1], this.resultFloats[2]);
				this.vectorVariable.Value = this.vct;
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
				if (!this.vectorVariable.IsNone)
				{
					this.vct = new Vector3(this.resultFloats[0], this.resultFloats[1], this.resultFloats[2]);
					this.vectorVariable.Value = this.vct;
				}
				this.finishInNextStep = true;
			}
		}

		// Token: 0x04002023 RID: 8227
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector3 vectorVariable;

		// Token: 0x04002024 RID: 8228
		[RequiredField]
		public FsmAnimationCurve curveX;

		// Token: 0x04002025 RID: 8229
		[Tooltip("Calculation lets you set a type of curve deformation that will be applied to vectorVariable.x.")]
		public AnimateFsmAction.Calculation calculationX;

		// Token: 0x04002026 RID: 8230
		[RequiredField]
		public FsmAnimationCurve curveY;

		// Token: 0x04002027 RID: 8231
		[Tooltip("Calculation lets you set a type of curve deformation that will be applied to vectorVariable.y.")]
		public AnimateFsmAction.Calculation calculationY;

		// Token: 0x04002028 RID: 8232
		[RequiredField]
		public FsmAnimationCurve curveZ;

		// Token: 0x04002029 RID: 8233
		[Tooltip("Calculation lets you set a type of curve deformation that will be applied to vectorVariable.z.")]
		public AnimateFsmAction.Calculation calculationZ;

		// Token: 0x0400202A RID: 8234
		private bool finishInNextStep;

		// Token: 0x0400202B RID: 8235
		private Vector3 vct;
	}
}
