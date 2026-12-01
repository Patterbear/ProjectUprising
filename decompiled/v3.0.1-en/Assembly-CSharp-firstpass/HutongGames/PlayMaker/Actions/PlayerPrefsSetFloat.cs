using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200083D RID: 2109
	[Tooltip("Sets the value of the preference identified by key.")]
	[ActionCategory("PlayerPrefs")]
	public class PlayerPrefsSetFloat : FsmStateAction
	{
		// Token: 0x06003787 RID: 14215 RVA: 0x000EB530 File Offset: 0x000E9730
		public override void Reset()
		{
			this.keys = new FsmString[1];
			this.values = new FsmFloat[1];
		}

		// Token: 0x06003788 RID: 14216 RVA: 0x000EB54C File Offset: 0x000E974C
		public override void OnEnter()
		{
			for (int i = 0; i < this.keys.Length; i++)
			{
				if (!this.keys[i].IsNone || !this.keys[i].Value.Equals(string.Empty))
				{
					PlayerPrefs.SetFloat(this.keys[i].Value, (!this.values[i].IsNone) ? this.values[i].Value : 0f);
				}
			}
			base.Finish();
		}

		// Token: 0x0400260E RID: 9742
		[Tooltip("Case sensitive key.")]
		[CompoundArray("Count", "Key", "Value")]
		public FsmString[] keys;

		// Token: 0x0400260F RID: 9743
		public FsmFloat[] values;
	}
}
