using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000779 RID: 1913
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("Close a group started with GUILayout Begin ScrollView.")]
	public class GUILayoutEndScrollView : FsmStateAction
	{
		// Token: 0x0600346C RID: 13420 RVA: 0x000E12C8 File Offset: 0x000DF4C8
		public override void OnGUI()
		{
			GUILayout.EndScrollView();
		}
	}
}
