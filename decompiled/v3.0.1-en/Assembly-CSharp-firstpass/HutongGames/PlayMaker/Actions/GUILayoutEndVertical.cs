using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200077A RID: 1914
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("Close a group started with BeginVertical.")]
	public class GUILayoutEndVertical : FsmStateAction
	{
		// Token: 0x0600346E RID: 13422 RVA: 0x000E12D8 File Offset: 0x000DF4D8
		public override void Reset()
		{
		}

		// Token: 0x0600346F RID: 13423 RVA: 0x000E12DC File Offset: 0x000DF4DC
		public override void OnGUI()
		{
			GUILayout.EndVertical();
		}
	}
}
