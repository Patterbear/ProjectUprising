using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000888 RID: 2184
	[ActionCategory(ActionCategory.GUI)]
	[Tooltip("Sets the Tinting Color for all background elements rendered by the GUI. By default only effects GUI rendered by this FSM, check Apply Globally to effect all GUI controls.")]
	public class SetGUIBackgroundColor : FsmStateAction
	{
		// Token: 0x060038D9 RID: 14553 RVA: 0x000EFF68 File Offset: 0x000EE168
		public override void Reset()
		{
			this.backgroundColor = Color.white;
		}

		// Token: 0x060038DA RID: 14554 RVA: 0x000EFF7C File Offset: 0x000EE17C
		public override void OnGUI()
		{
			GUI.backgroundColor = this.backgroundColor.Value;
			if (this.applyGlobally.Value)
			{
				PlayMakerGUI.GUIBackgroundColor = GUI.backgroundColor;
			}
		}

		// Token: 0x04002775 RID: 10101
		[RequiredField]
		public FsmColor backgroundColor;

		// Token: 0x04002776 RID: 10102
		public FsmBool applyGlobally;
	}
}
