using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000771 RID: 1905
	[Tooltip("Begins a vertical control group. The group must be closed with GUILayoutEndVertical action.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutBeginVertical : GUILayoutAction
	{
		// Token: 0x06003454 RID: 13396 RVA: 0x000E0E28 File Offset: 0x000DF028
		public override void Reset()
		{
			base.Reset();
			this.text = string.Empty;
			this.image = null;
			this.tooltip = string.Empty;
			this.style = string.Empty;
		}

		// Token: 0x06003455 RID: 13397 RVA: 0x000E0E68 File Offset: 0x000DF068
		public override void OnGUI()
		{
			GUILayout.BeginVertical(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), this.style.Value, base.LayoutOptions);
		}

		// Token: 0x0400228C RID: 8844
		public FsmTexture image;

		// Token: 0x0400228D RID: 8845
		public FsmString text;

		// Token: 0x0400228E RID: 8846
		public FsmString tooltip;

		// Token: 0x0400228F RID: 8847
		public FsmString style;
	}
}
