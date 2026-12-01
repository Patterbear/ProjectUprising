using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200076E RID: 1902
	[Tooltip("Begin a centered GUILayout block. The block is centered inside a parent GUILayout Area. So to place the block in the center of the screen, first use a GULayout Area the size of the whole screen (the default setting). NOTE: Block must end with a corresponding GUILayoutEndCentered.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutBeginCentered : FsmStateAction
	{
		// Token: 0x0600344B RID: 13387 RVA: 0x000E0C50 File Offset: 0x000DEE50
		public override void Reset()
		{
		}

		// Token: 0x0600344C RID: 13388 RVA: 0x000E0C54 File Offset: 0x000DEE54
		public override void OnGUI()
		{
			GUILayout.BeginVertical(new GUILayoutOption[0]);
			GUILayout.FlexibleSpace();
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			GUILayout.FlexibleSpace();
			GUILayout.BeginVertical(new GUILayoutOption[0]);
		}
	}
}
