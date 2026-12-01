using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000778 RID: 1912
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("Close a group started with BeginHorizontal.")]
	public class GUILayoutEndHorizontal : FsmStateAction
	{
		// Token: 0x06003469 RID: 13417 RVA: 0x000E12B4 File Offset: 0x000DF4B4
		public override void Reset()
		{
		}

		// Token: 0x0600346A RID: 13418 RVA: 0x000E12B8 File Offset: 0x000DF4B8
		public override void OnGUI()
		{
			GUILayout.EndHorizontal();
		}
	}
}
