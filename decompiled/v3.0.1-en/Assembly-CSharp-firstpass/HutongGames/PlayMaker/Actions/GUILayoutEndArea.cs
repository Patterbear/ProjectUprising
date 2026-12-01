using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000776 RID: 1910
	[Tooltip("Close a GUILayout group started with BeginArea.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutEndArea : FsmStateAction
	{
		// Token: 0x06003463 RID: 13411 RVA: 0x000E1278 File Offset: 0x000DF478
		public override void Reset()
		{
		}

		// Token: 0x06003464 RID: 13412 RVA: 0x000E127C File Offset: 0x000DF47C
		public override void OnGUI()
		{
			GUILayout.EndArea();
		}
	}
}
