using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000887 RID: 2183
	[Tooltip("Sets the global Alpha for the GUI. Useful for fading GUI up/down. By default only effects GUI rendered by this FSM, check Apply Globally to effect all GUI controls.")]
	[ActionCategory(ActionCategory.GUI)]
	public class SetGUIAlpha : FsmStateAction
	{
		// Token: 0x060038D6 RID: 14550 RVA: 0x000EFEE8 File Offset: 0x000EE0E8
		public override void Reset()
		{
			this.alpha = 1f;
		}

		// Token: 0x060038D7 RID: 14551 RVA: 0x000EFEFC File Offset: 0x000EE0FC
		public override void OnGUI()
		{
			GUI.color = new Color(GUI.color.r, GUI.color.g, GUI.color.b, this.alpha.Value);
			if (this.applyGlobally.Value)
			{
				PlayMakerGUI.GUIColor = GUI.color;
			}
		}

		// Token: 0x04002773 RID: 10099
		[RequiredField]
		public FsmFloat alpha;

		// Token: 0x04002774 RID: 10100
		public FsmBool applyGlobally;
	}
}
