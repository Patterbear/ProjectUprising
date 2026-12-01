using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200078A RID: 1930
	[Tooltip("Gets the Tooltip of the control the mouse is currently over and store it in a String Variable.")]
	[ActionCategory(ActionCategory.GUI)]
	public class GUITooltip : FsmStateAction
	{
		// Token: 0x060034A1 RID: 13473 RVA: 0x000E2094 File Offset: 0x000E0294
		public override void Reset()
		{
			this.storeTooltip = null;
		}

		// Token: 0x060034A2 RID: 13474 RVA: 0x000E20A0 File Offset: 0x000E02A0
		public override void OnGUI()
		{
			this.storeTooltip.Value = GUI.tooltip;
		}

		// Token: 0x040022DE RID: 8926
		[UIHint(UIHint.Variable)]
		public FsmString storeTooltip;
	}
}
