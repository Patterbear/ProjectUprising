using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000837 RID: 2103
	[Tooltip("Removes all keys and values from the preferences. Use with caution.")]
	[ActionCategory("PlayerPrefs")]
	public class PlayerPrefsDeleteAll : FsmStateAction
	{
		// Token: 0x06003775 RID: 14197 RVA: 0x000EB1B4 File Offset: 0x000E93B4
		public override void Reset()
		{
		}

		// Token: 0x06003776 RID: 14198 RVA: 0x000EB1B8 File Offset: 0x000E93B8
		public override void OnEnter()
		{
			PlayerPrefs.DeleteAll();
			base.Finish();
		}
	}
}
