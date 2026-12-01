using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200084D RID: 2125
	[ActionCategory(ActionCategory.GUI)]
	[Tooltip("Resets the GUI matrix. Useful if you've rotated or scaled the GUI and now want to reset it.")]
	public class ResetGUIMatrix : FsmStateAction
	{
		// Token: 0x060037C8 RID: 14280 RVA: 0x000EC434 File Offset: 0x000EA634
		public override void OnGUI()
		{
			Matrix4x4 identity = Matrix4x4.identity;
			GUI.matrix = identity;
			PlayMakerGUI.GUIMatrix = identity;
		}
	}
}
