using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000780 RID: 1920
	[Tooltip("GUILayout Label for an Int Variable.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutIntLabel : GUILayoutAction
	{
		// Token: 0x06003480 RID: 13440 RVA: 0x000E16B4 File Offset: 0x000DF8B4
		public override void Reset()
		{
			base.Reset();
			this.prefix = string.Empty;
			this.style = string.Empty;
			this.intVariable = null;
		}

		// Token: 0x06003481 RID: 13441 RVA: 0x000E16E4 File Offset: 0x000DF8E4
		public override void OnGUI()
		{
			if (string.IsNullOrEmpty(this.style.Value))
			{
				GUILayout.Label(new GUIContent(this.prefix.Value + this.intVariable.Value), base.LayoutOptions);
			}
			else
			{
				GUILayout.Label(new GUIContent(this.prefix.Value + this.intVariable.Value), this.style.Value, base.LayoutOptions);
			}
		}

		// Token: 0x040022B3 RID: 8883
		[Tooltip("Text to put before the int variable.")]
		public FsmString prefix;

		// Token: 0x040022B4 RID: 8884
		[RequiredField]
		[Tooltip("Int variable to display.")]
		[UIHint(UIHint.Variable)]
		public FsmInt intVariable;

		// Token: 0x040022B5 RID: 8885
		[Tooltip("Optional GUIStyle in the active GUISKin.")]
		public FsmString style;
	}
}
