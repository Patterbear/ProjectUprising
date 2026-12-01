using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000781 RID: 1921
	[Tooltip("GUILayout Label.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutLabel : GUILayoutAction
	{
		// Token: 0x06003483 RID: 13443 RVA: 0x000E1784 File Offset: 0x000DF984
		public override void Reset()
		{
			base.Reset();
			this.text = string.Empty;
			this.image = null;
			this.tooltip = string.Empty;
			this.style = string.Empty;
		}

		// Token: 0x06003484 RID: 13444 RVA: 0x000E17C4 File Offset: 0x000DF9C4
		public override void OnGUI()
		{
			if (string.IsNullOrEmpty(this.style.Value))
			{
				GUILayout.Label(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), base.LayoutOptions);
			}
			else
			{
				GUILayout.Label(new GUIContent(this.text.Value, this.image.Value, this.tooltip.Value), this.style.Value, base.LayoutOptions);
			}
		}

		// Token: 0x040022B6 RID: 8886
		public FsmTexture image;

		// Token: 0x040022B7 RID: 8887
		public FsmString text;

		// Token: 0x040022B8 RID: 8888
		public FsmString tooltip;

		// Token: 0x040022B9 RID: 8889
		public FsmString style;
	}
}
