using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000772 RID: 1906
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("GUILayout Box.")]
	public class GUILayoutBox : GUILayoutAction
	{
		// Token: 0x06003457 RID: 13399 RVA: 0x000E0EC0 File Offset: 0x000DF0C0
		public override void Reset()
		{
			base.Reset();
			this.text = string.Empty;
			this.image = null;
			this.tooltip = string.Empty;
			this.style = string.Empty;
		}

		// Token: 0x06003458 RID: 13400 RVA: 0x000E0F00 File Offset: 0x000DF100
		public override void OnGUI()
		{
			if (string.IsNullOrEmpty(this.style.Value))
			{
				GUILayout.Box(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), base.LayoutOptions);
			}
			else
			{
				GUILayout.Box(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), this.style.Value, base.LayoutOptions);
			}
		}

		// Token: 0x04002290 RID: 8848
		[Tooltip("Image to display in the Box.")]
		public FsmTexture image;

		// Token: 0x04002291 RID: 8849
		[Tooltip("Text to display in the Box.")]
		public FsmString text;

		// Token: 0x04002292 RID: 8850
		[Tooltip("Optional Tooltip string.")]
		public FsmString tooltip;

		// Token: 0x04002293 RID: 8851
		[Tooltip("Optional GUIStyle in the active GUISkin.")]
		public FsmString style;
	}
}
