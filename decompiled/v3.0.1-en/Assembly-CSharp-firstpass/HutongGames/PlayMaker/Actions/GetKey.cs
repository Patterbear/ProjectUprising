using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B9 RID: 1977
	[Tooltip("Gets the pressed state of a Key.")]
	[ActionCategory(ActionCategory.Input)]
	public class GetKey : FsmStateAction
	{
		// Token: 0x0600356E RID: 13678 RVA: 0x000E4D80 File Offset: 0x000E2F80
		public override void Reset()
		{
			this.key = KeyCode.None;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x0600356F RID: 13679 RVA: 0x000E4D98 File Offset: 0x000E2F98
		public override void OnEnter()
		{
			this.DoGetKey();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003570 RID: 13680 RVA: 0x000E4DB4 File Offset: 0x000E2FB4
		public override void OnUpdate()
		{
			this.DoGetKey();
		}

		// Token: 0x06003571 RID: 13681 RVA: 0x000E4DBC File Offset: 0x000E2FBC
		private void DoGetKey()
		{
			this.storeResult.Value = Input.GetKey(this.key);
		}

		// Token: 0x040023EA RID: 9194
		[RequiredField]
		[Tooltip("The key to test.")]
		public KeyCode key;

		// Token: 0x040023EB RID: 9195
		[RequiredField]
		[Tooltip("Store if the key is down (True) or up (False).")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x040023EC RID: 9196
		[Tooltip("Repeat every frame. Useful if you're waiting for a key press/release.")]
		public bool everyFrame;
	}
}
