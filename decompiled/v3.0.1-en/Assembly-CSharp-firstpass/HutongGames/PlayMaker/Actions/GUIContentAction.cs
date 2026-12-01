using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000767 RID: 1895
	[Tooltip("GUI base action - don't use!")]
	public abstract class GUIContentAction : GUIAction
	{
		// Token: 0x06003434 RID: 13364 RVA: 0x000E03CC File Offset: 0x000DE5CC
		public override void Reset()
		{
			base.Reset();
			this.image = null;
			this.text = string.Empty;
			this.tooltip = string.Empty;
			this.style = string.Empty;
		}

		// Token: 0x06003435 RID: 13365 RVA: 0x000E040C File Offset: 0x000DE60C
		public override void OnGUI()
		{
			base.OnGUI();
			this.content = new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value);
		}

		// Token: 0x0400225B RID: 8795
		public FsmTexture image;

		// Token: 0x0400225C RID: 8796
		public FsmString text;

		// Token: 0x0400225D RID: 8797
		public FsmString tooltip;

		// Token: 0x0400225E RID: 8798
		public FsmString style;

		// Token: 0x0400225F RID: 8799
		internal GUIContent content;
	}
}
