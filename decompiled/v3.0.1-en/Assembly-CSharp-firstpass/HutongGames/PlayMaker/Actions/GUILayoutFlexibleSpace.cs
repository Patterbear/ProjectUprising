using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200077B RID: 1915
	[Tooltip("Inserts a flexible space element.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutFlexibleSpace : FsmStateAction
	{
		// Token: 0x06003471 RID: 13425 RVA: 0x000E12EC File Offset: 0x000DF4EC
		public override void Reset()
		{
		}

		// Token: 0x06003472 RID: 13426 RVA: 0x000E12F0 File Offset: 0x000DF4F0
		public override void OnGUI()
		{
			GUILayout.FlexibleSpace();
		}
	}
}
