using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006FE RID: 1790
	[Tooltip("Easing Animation - Rect.")]
	[ActionCategory("AnimateVariables")]
	public class EaseRect : EaseFsmAction
	{
		// Token: 0x0600328C RID: 12940 RVA: 0x000DA86C File Offset: 0x000D8A6C
		public override void Reset()
		{
			base.Reset();
			this.rectVariable = null;
			this.fromValue = null;
			this.toValue = null;
			this.finishInNextStep = false;
		}

		// Token: 0x0600328D RID: 12941 RVA: 0x000DA89C File Offset: 0x000D8A9C
		public override void OnEnter()
		{
			base.OnEnter();
			this.fromFloats = new float[4];
			this.fromFloats[0] = this.fromValue.Value.x;
			this.fromFloats[1] = this.fromValue.Value.y;
			this.fromFloats[2] = this.fromValue.Value.width;
			this.fromFloats[3] = this.fromValue.Value.height;
			this.toFloats = new float[4];
			this.toFloats[0] = this.toValue.Value.x;
			this.toFloats[1] = this.toValue.Value.y;
			this.toFloats[2] = this.toValue.Value.width;
			this.toFloats[3] = this.toValue.Value.height;
			this.resultFloats = new float[4];
			this.finishInNextStep = false;
		}

		// Token: 0x0600328E RID: 12942 RVA: 0x000DA9B8 File Offset: 0x000D8BB8
		public override void OnExit()
		{
			base.OnExit();
		}

		// Token: 0x0600328F RID: 12943 RVA: 0x000DA9C0 File Offset: 0x000D8BC0
		public override void OnUpdate()
		{
			base.OnUpdate();
			if (!this.rectVariable.IsNone && this.isRunning)
			{
				this.rectVariable.Value = new Rect(this.resultFloats[0], this.resultFloats[1], this.resultFloats[2], this.resultFloats[3]);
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
				if (!this.rectVariable.IsNone)
				{
					this.rectVariable.Value = new Rect((!this.reverse.IsNone) ? ((!this.reverse.Value) ? this.toValue.Value.x : this.fromValue.Value.x) : this.toValue.Value.x, (!this.reverse.IsNone) ? ((!this.reverse.Value) ? this.toValue.Value.y : this.fromValue.Value.y) : this.toValue.Value.y, (!this.reverse.IsNone) ? ((!this.reverse.Value) ? this.toValue.Value.width : this.fromValue.Value.width) : this.toValue.Value.width, (!this.reverse.IsNone) ? ((!this.reverse.Value) ? this.toValue.Value.height : this.fromValue.Value.height) : this.toValue.Value.height);
				}
				this.finishInNextStep = true;
			}
		}

		// Token: 0x040020B2 RID: 8370
		[RequiredField]
		public FsmRect fromValue;

		// Token: 0x040020B3 RID: 8371
		[RequiredField]
		public FsmRect toValue;

		// Token: 0x040020B4 RID: 8372
		[UIHint(UIHint.Variable)]
		public FsmRect rectVariable;

		// Token: 0x040020B5 RID: 8373
		private bool finishInNextStep;
	}
}
