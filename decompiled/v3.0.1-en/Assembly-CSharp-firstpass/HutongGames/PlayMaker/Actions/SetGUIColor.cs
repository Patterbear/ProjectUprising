using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000889 RID: 2185
	[Tooltip("Sets the Tinting Color for the GUI. By default only effects GUI rendered by this FSM, check Apply Globally to effect all GUI controls.")]
	[ActionCategory(ActionCategory.GUI)]
	public class SetGUIColor : FsmStateAction
	{
		// Token: 0x060038DC RID: 14556 RVA: 0x000EFFBC File Offset: 0x000EE1BC
		public override void Reset()
		{
			this.color = Color.white;
		}

		// Token: 0x060038DD RID: 14557 RVA: 0x000EFFD0 File Offset: 0x000EE1D0
		public override void OnGUI()
		{
			GUI.color = this.color.Value;
			if (this.applyGlobally.Value)
			{
				PlayMakerGUI.GUIColor = GUI.color;
			}
		}

		// Token: 0x04002777 RID: 10103
		[RequiredField]
		public FsmColor color;

		// Token: 0x04002778 RID: 10104
		public FsmBool applyGlobally;
	}
}
