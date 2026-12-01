using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200088A RID: 2186
	[Tooltip("Sets the Tinting Color for all text rendered by the GUI. By default only effects GUI rendered by this FSM, check Apply Globally to effect all GUI controls.")]
	[ActionCategory(ActionCategory.GUI)]
	public class SetGUIContentColor : FsmStateAction
	{
		// Token: 0x060038DF RID: 14559 RVA: 0x000F0010 File Offset: 0x000EE210
		public override void Reset()
		{
			this.contentColor = Color.white;
		}

		// Token: 0x060038E0 RID: 14560 RVA: 0x000F0024 File Offset: 0x000EE224
		public override void OnGUI()
		{
			GUI.contentColor = this.contentColor.Value;
			if (this.applyGlobally.Value)
			{
				PlayMakerGUI.GUIContentColor = GUI.contentColor;
			}
		}

		// Token: 0x04002779 RID: 10105
		[RequiredField]
		public FsmColor contentColor;

		// Token: 0x0400277A RID: 10106
		public FsmBool applyGlobally;
	}
}
