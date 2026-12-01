using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020006FF RID: 1791
	[ActionCategory(ActionCategory.AnimateVariables)]
	[Tooltip("Easing Animation - Vector3")]
	public class EaseVector3 : EaseFsmAction
	{
		// Token: 0x06003291 RID: 12945 RVA: 0x000DAC24 File Offset: 0x000D8E24
		public override void Reset()
		{
			base.Reset();
			this.vector3Variable = null;
			this.fromValue = null;
			this.toValue = null;
			this.finishInNextStep = false;
		}

		// Token: 0x06003292 RID: 12946 RVA: 0x000DAC54 File Offset: 0x000D8E54
		public override void OnEnter()
		{
			base.OnEnter();
			this.fromFloats = new float[3];
			this.fromFloats[0] = this.fromValue.Value.x;
			this.fromFloats[1] = this.fromValue.Value.y;
			this.fromFloats[2] = this.fromValue.Value.z;
			this.toFloats = new float[3];
			this.toFloats[0] = this.toValue.Value.x;
			this.toFloats[1] = this.toValue.Value.y;
			this.toFloats[2] = this.toValue.Value.z;
			this.resultFloats = new float[3];
			this.finishInNextStep = false;
		}

		// Token: 0x06003293 RID: 12947 RVA: 0x000DAD38 File Offset: 0x000D8F38
		public override void OnExit()
		{
			base.OnExit();
		}

		// Token: 0x06003294 RID: 12948 RVA: 0x000DAD40 File Offset: 0x000D8F40
		public override void OnUpdate()
		{
			base.OnUpdate();
			if (!this.vector3Variable.IsNone && this.isRunning)
			{
				this.vector3Variable.Value = new Vector3(this.resultFloats[0], this.resultFloats[1], this.resultFloats[2]);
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
				if (!this.vector3Variable.IsNone)
				{
					this.vector3Variable.Value = new Vector3((!this.reverse.IsNone) ? ((!this.reverse.Value) ? this.toValue.Value.x : this.fromValue.Value.x) : this.toValue.Value.x, (!this.reverse.IsNone) ? ((!this.reverse.Value) ? this.toValue.Value.y : this.fromValue.Value.y) : this.toValue.Value.y, (!this.reverse.IsNone) ? ((!this.reverse.Value) ? this.toValue.Value.z : this.fromValue.Value.z) : this.toValue.Value.z);
				}
				this.finishInNextStep = true;
			}
		}

		// Token: 0x040020B6 RID: 8374
		[RequiredField]
		public FsmVector3 fromValue;

		// Token: 0x040020B7 RID: 8375
		[RequiredField]
		public FsmVector3 toValue;

		// Token: 0x040020B8 RID: 8376
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector3Variable;

		// Token: 0x040020B9 RID: 8377
		private bool finishInNextStep;
	}
}
