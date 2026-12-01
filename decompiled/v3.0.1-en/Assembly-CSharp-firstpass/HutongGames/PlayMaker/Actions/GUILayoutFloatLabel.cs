using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200077D RID: 1917
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("GUILayout Label for a Float Variable.")]
	public class GUILayoutFloatLabel : GUILayoutAction
	{
		// Token: 0x06003477 RID: 13431 RVA: 0x000E1408 File Offset: 0x000DF608
		public override void Reset()
		{
			base.Reset();
			this.prefix = string.Empty;
			this.style = string.Empty;
			this.floatVariable = null;
		}

		// Token: 0x06003478 RID: 13432 RVA: 0x000E1438 File Offset: 0x000DF638
		public override void OnGUI()
		{
			if (string.IsNullOrEmpty(this.style.Value))
			{
				GUILayout.Label(new GUIContent(this.prefix.Value + this.floatVariable.Value), base.LayoutOptions);
			}
			else
			{
				GUILayout.Label(new GUIContent(this.prefix.Value + this.floatVariable.Value), this.style.Value, base.LayoutOptions);
			}
		}

		// Token: 0x040022A9 RID: 8873
		[Tooltip("Text to put before the float variable.")]
		public FsmString prefix;

		// Token: 0x040022AA RID: 8874
		[RequiredField]
		[Tooltip("Float variable to display.")]
		[UIHint(UIHint.Variable)]
		public FsmFloat floatVariable;

		// Token: 0x040022AB RID: 8875
		[Tooltip("Optional GUIStyle in the active GUISKin.")]
		public FsmString style;
	}
}
