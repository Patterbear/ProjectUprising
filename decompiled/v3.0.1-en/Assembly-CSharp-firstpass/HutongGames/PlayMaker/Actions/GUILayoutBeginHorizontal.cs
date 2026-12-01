using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200076F RID: 1903
	[Tooltip("GUILayout BeginHorizontal.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutBeginHorizontal : GUILayoutAction
	{
		// Token: 0x0600344E RID: 13390 RVA: 0x000E0C8C File Offset: 0x000DEE8C
		public override void Reset()
		{
			base.Reset();
			this.text = string.Empty;
			this.image = null;
			this.tooltip = string.Empty;
			this.style = string.Empty;
		}

		// Token: 0x0600344F RID: 13391 RVA: 0x000E0CCC File Offset: 0x000DEECC
		public override void OnGUI()
		{
			GUILayout.BeginHorizontal(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), this.style.Value, base.LayoutOptions);
		}

		// Token: 0x04002281 RID: 8833
		public FsmTexture image;

		// Token: 0x04002282 RID: 8834
		public FsmString text;

		// Token: 0x04002283 RID: 8835
		public FsmString tooltip;

		// Token: 0x04002284 RID: 8836
		public FsmString style;
	}
}
