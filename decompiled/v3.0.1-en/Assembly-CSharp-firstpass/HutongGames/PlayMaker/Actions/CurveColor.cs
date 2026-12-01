using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006F4 RID: 1780
	[Tooltip("Animates the value of a Color Variable FROM-TO with assistance of Deformation Curves.")]
	[ActionCategory(ActionCategory.AnimateVariables)]
	public class CurveColor : CurveFsmAction
	{
		// Token: 0x06003244 RID: 12868 RVA: 0x000D7878 File Offset: 0x000D5A78
		public override void Reset()
		{
			base.Reset();
			this.colorVariable = new FsmColor
			{
				UseVariable = true
			};
			this.toValue = new FsmColor
			{
				UseVariable = true
			};
			this.fromValue = new FsmColor
			{
				UseVariable = true
			};
		}

		// Token: 0x06003245 RID: 12869 RVA: 0x000D78C8 File Offset: 0x000D5AC8
		public override void OnEnter()
		{
			base.OnEnter();
			this.finishInNextStep = false;
			this.resultFloats = new float[4];
			this.fromFloats = new float[4];
			this.fromFloats[0] = ((!this.fromValue.IsNone) ? this.fromValue.Value.r : 0f);
			this.fromFloats[1] = ((!this.fromValue.IsNone) ? this.fromValue.Value.g : 0f);
			this.fromFloats[2] = ((!this.fromValue.IsNone) ? this.fromValue.Value.b : 0f);
			this.fromFloats[3] = ((!this.fromValue.IsNone) ? this.fromValue.Value.a : 0f);
			this.toFloats = new float[4];
			this.toFloats[0] = ((!this.toValue.IsNone) ? this.toValue.Value.r : 0f);
			this.toFloats[1] = ((!this.toValue.IsNone) ? this.toValue.Value.g : 0f);
			this.toFloats[2] = ((!this.toValue.IsNone) ? this.toValue.Value.b : 0f);
			this.toFloats[3] = ((!this.toValue.IsNone) ? this.toValue.Value.a : 0f);
			this.curves = new AnimationCurve[4];
			this.curves[0] = this.curveR.curve;
			this.curves[1] = this.curveG.curve;
			this.curves[2] = this.curveB.curve;
			this.curves[3] = this.curveA.curve;
			this.calculations = new CurveFsmAction.Calculation[4];
			this.calculations[0] = this.calculationR;
			this.calculations[1] = this.calculationG;
			this.calculations[2] = this.calculationB;
			this.calculations[2] = this.calculationA;
			base.Init();
		}

		// Token: 0x06003246 RID: 12870 RVA: 0x000D7B54 File Offset: 0x000D5D54
		public override void OnExit()
		{
		}

		// Token: 0x06003247 RID: 12871 RVA: 0x000D7B58 File Offset: 0x000D5D58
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

		// Token: 0x0400202C RID: 8236
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmColor colorVariable;

		// Token: 0x0400202D RID: 8237
		[RequiredField]
		public FsmColor fromValue;

		// Token: 0x0400202E RID: 8238
		[RequiredField]
		public FsmColor toValue;

		// Token: 0x0400202F RID: 8239
		[RequiredField]
		public FsmAnimationCurve curveR;

		// Token: 0x04002030 RID: 8240
		[Tooltip("Calculation lets you set a type of curve deformation that will be applied to otherwise linear move between fromValue.Red and toValue.Rec.")]
		public CurveFsmAction.Calculation calculationR;

		// Token: 0x04002031 RID: 8241
		[RequiredField]
		public FsmAnimationCurve curveG;

		// Token: 0x04002032 RID: 8242
		[Tooltip("Calculation lets you set a type of curve deformation that will be applied to otherwise linear move between fromValue.Green and toValue.Green.")]
		public CurveFsmAction.Calculation calculationG;

		// Token: 0x04002033 RID: 8243
		[RequiredField]
		public FsmAnimationCurve curveB;

		// Token: 0x04002034 RID: 8244
		[Tooltip("Calculation lets you set a type of curve deformation that will be applied to otherwise linear move between fromValue.Blue and toValue.Blue.")]
		public CurveFsmAction.Calculation calculationB;

		// Token: 0x04002035 RID: 8245
		[RequiredField]
		public FsmAnimationCurve curveA;

		// Token: 0x04002036 RID: 8246
		[Tooltip("Calculation lets you set a type of curve deformation that will be applied to otherwise linear move between fromValue.Alpha and toValue.Alpha.")]
		public CurveFsmAction.Calculation calculationA;

		// Token: 0x04002037 RID: 8247
		private Color clr;

		// Token: 0x04002038 RID: 8248
		private bool finishInNextStep;
	}
}
