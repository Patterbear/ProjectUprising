using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000777 RID: 1911
	[Tooltip("End a centered GUILayout block started with GUILayoutBeginCentered.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutEndCentered : FsmStateAction
	{
		// Token: 0x06003466 RID: 13414 RVA: 0x000E128C File Offset: 0x000DF48C
		public override void Reset()
		{
		}

		// Token: 0x06003467 RID: 13415 RVA: 0x000E1290 File Offset: 0x000DF490
		public override void OnGUI()
		{
			GUILayout.EndVertical();
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			GUILayout.FlexibleSpace();
			GUILayout.EndVertical();
		}
	}
}
