using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007F7 RID: 2039
	[ActionCategory(ActionCategory.ScriptControl)]
	[Tooltip("Invokes a Method in a Behaviour attached to a Game Object. See Unity InvokeMethod docs.")]
	public class InvokeMethod : FsmStateAction
	{
		// Token: 0x06003671 RID: 13937 RVA: 0x000E7720 File Offset: 0x000E5920
		public override void Reset()
		{
			this.gameObject = null;
			this.behaviour = null;
			this.methodName = string.Empty;
			this.delay = null;
			this.repeating = false;
			this.repeatDelay = 1f;
			this.cancelOnExit = false;
		}

		// Token: 0x06003672 RID: 13938 RVA: 0x000E777C File Offset: 0x000E597C
		public override void OnEnter()
		{
			this.DoInvokeMethod(base.Fsm.GetOwnerDefaultTarget(this.gameObject));
			base.Finish();
		}

		// Token: 0x06003673 RID: 13939 RVA: 0x000E779C File Offset: 0x000E599C
		private void DoInvokeMethod(GameObject go)
		{
			if (go == null)
			{
				return;
			}
			this.component = (go.GetComponent(this.behaviour.Value) as MonoBehaviour);
			if (this.component == null)
			{
				this.LogWarning("InvokeMethod: " + go.name + " missing behaviour: " + this.behaviour.Value);
				return;
			}
			if (this.repeating.Value)
			{
				this.component.InvokeRepeating(this.methodName.Value, this.delay.Value, this.repeatDelay.Value);
			}
			else
			{
				this.component.Invoke(this.methodName.Value, this.delay.Value);
			}
		}

		// Token: 0x06003674 RID: 13940 RVA: 0x000E786C File Offset: 0x000E5A6C
		public override void OnExit()
		{
			if (this.component == null)
			{
				return;
			}
			if (this.cancelOnExit.Value)
			{
				this.component.CancelInvoke(this.methodName.Value);
			}
		}

		// Token: 0x040024D1 RID: 9425
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024D2 RID: 9426
		[RequiredField]
		[UIHint(UIHint.Script)]
		public FsmString behaviour;

		// Token: 0x040024D3 RID: 9427
		[RequiredField]
		[UIHint(UIHint.Method)]
		public FsmString methodName;

		// Token: 0x040024D4 RID: 9428
		[HasFloatSlider(0f, 10f)]
		public FsmFloat delay;

		// Token: 0x040024D5 RID: 9429
		public FsmBool repeating;

		// Token: 0x040024D6 RID: 9430
		[HasFloatSlider(0f, 10f)]
		public FsmFloat repeatDelay;

		// Token: 0x040024D7 RID: 9431
		public FsmBool cancelOnExit;

		// Token: 0x040024D8 RID: 9432
		private MonoBehaviour component;
	}
}
