using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000838 RID: 2104
	[Tooltip("Removes key and its corresponding value from the preferences.")]
	[ActionCategory("PlayerPrefs")]
	public class PlayerPrefsDeleteKey : FsmStateAction
	{
		// Token: 0x06003778 RID: 14200 RVA: 0x000EB1D0 File Offset: 0x000E93D0
		public override void Reset()
		{
			this.key = string.Empty;
		}

		// Token: 0x06003779 RID: 14201 RVA: 0x000EB1E4 File Offset: 0x000E93E4
		public override void OnEnter()
		{
			if (!this.key.IsNone && !this.key.Value.Equals(string.Empty))
			{
				PlayerPrefs.DeleteKey(this.key.Value);
			}
			base.Finish();
		}

		// Token: 0x04002603 RID: 9731
		public FsmString key;
	}
}
