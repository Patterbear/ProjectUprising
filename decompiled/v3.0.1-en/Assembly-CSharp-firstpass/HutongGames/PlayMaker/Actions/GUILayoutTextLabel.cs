using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000786 RID: 1926
	[Tooltip("GUILayout Label for simple text.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutTextLabel : GUILayoutAction
	{
		// Token: 0x06003492 RID: 13458 RVA: 0x000E1B44 File Offset: 0x000DFD44
		public override void Reset()
		{
			base.Reset();
			this.text = string.Empty;
			this.style = string.Empty;
		}

		// Token: 0x06003493 RID: 13459 RVA: 0x000E1B78 File Offset: 0x000DFD78
		public override void OnGUI()
		{
			if (string.IsNullOrEmpty(this.style.Value))
			{
				GUILayout.Label(new GUIContent(this.text.Value), base.LayoutOptions);
			}
			else
			{
				GUILayout.Label(new GUIContent(this.text.Value), this.style.Value, base.LayoutOptions);
			}
		}

		// Token: 0x040022CA RID: 8906
		[Tooltip("Text to display.")]
		public FsmString text;

		// Token: 0x040022CB RID: 8907
		[Tooltip("Optional GUIStyle in the active GUISkin.")]
		public FsmString style;
	}
}
