using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200083C RID: 2108
	[ActionCategory("PlayerPrefs")]
	[Tooltip("Returns true if key exists in the preferences.")]
	public class PlayerPrefsHasKey : FsmStateAction
	{
		// Token: 0x06003784 RID: 14212 RVA: 0x000EB490 File Offset: 0x000E9690
		public override void Reset()
		{
			this.key = string.Empty;
		}

		// Token: 0x06003785 RID: 14213 RVA: 0x000EB4A4 File Offset: 0x000E96A4
		public override void OnEnter()
		{
			base.Finish();
			if (!this.key.IsNone && !this.key.Value.Equals(string.Empty))
			{
				this.variable.Value = PlayerPrefs.HasKey(this.key.Value);
			}
			base.Fsm.Event((!this.variable.Value) ? this.falseEvent : this.trueEvent);
		}

		// Token: 0x0400260A RID: 9738
		[RequiredField]
		public FsmString key;

		// Token: 0x0400260B RID: 9739
		[Title("Store Result")]
		[UIHint(UIHint.Variable)]
		public FsmBool variable;

		// Token: 0x0400260C RID: 9740
		[Tooltip("Event to send if key exists.")]
		public FsmEvent trueEvent;

		// Token: 0x0400260D RID: 9741
		[Tooltip("Event to send if key does not exist.")]
		public FsmEvent falseEvent;
	}
}
