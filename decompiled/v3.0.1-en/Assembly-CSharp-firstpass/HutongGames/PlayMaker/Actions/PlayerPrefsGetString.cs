using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200083B RID: 2107
	[Tooltip("Returns the value corresponding to key in the preference file if it exists.")]
	[ActionCategory("PlayerPrefs")]
	public class PlayerPrefsGetString : FsmStateAction
	{
		// Token: 0x06003781 RID: 14209 RVA: 0x000EB3C8 File Offset: 0x000E95C8
		public override void Reset()
		{
			this.keys = new FsmString[1];
			this.variables = new FsmString[1];
		}

		// Token: 0x06003782 RID: 14210 RVA: 0x000EB3E4 File Offset: 0x000E95E4
		public override void OnEnter()
		{
			for (int i = 0; i < this.keys.Length; i++)
			{
				if (!this.keys[i].IsNone || !this.keys[i].Value.Equals(string.Empty))
				{
					this.variables[i].Value = PlayerPrefs.GetString(this.keys[i].Value, (!this.variables[i].IsNone) ? this.variables[i].Value : string.Empty);
				}
			}
			base.Finish();
		}

		// Token: 0x04002608 RID: 9736
		[Tooltip("Case sensitive key.")]
		[CompoundArray("Count", "Key", "Variable")]
		public FsmString[] keys;

		// Token: 0x04002609 RID: 9737
		[UIHint(UIHint.Variable)]
		public FsmString[] variables;
	}
}
