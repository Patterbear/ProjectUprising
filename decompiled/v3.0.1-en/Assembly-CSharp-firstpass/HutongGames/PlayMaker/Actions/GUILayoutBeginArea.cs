using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200076C RID: 1900
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("Begin a GUILayout block of GUI controls in a fixed screen area. NOTE: Block must end with a corresponding GUILayoutEndArea.")]
	public class GUILayoutBeginArea : FsmStateAction
	{
		// Token: 0x06003444 RID: 13380 RVA: 0x000E0868 File Offset: 0x000DEA68
		public override void Reset()
		{
			this.screenRect = null;
			this.left = 0f;
			this.top = 0f;
			this.width = 1f;
			this.height = 1f;
			this.normalized = true;
			this.style = string.Empty;
		}

		// Token: 0x06003445 RID: 13381 RVA: 0x000E08D8 File Offset: 0x000DEAD8
		public override void OnGUI()
		{
			this.rect = (this.screenRect.IsNone ? default(Rect) : this.screenRect.Value);
			if (!this.left.IsNone)
			{
				this.rect.x = this.left.Value;
			}
			if (!this.top.IsNone)
			{
				this.rect.y = this.top.Value;
			}
			if (!this.width.IsNone)
			{
				this.rect.width = this.width.Value;
			}
			if (!this.height.IsNone)
			{
				this.rect.height = this.height.Value;
			}
			if (this.normalized.Value)
			{
				this.rect.x = this.rect.x * (float)Screen.width;
				this.rect.width = this.rect.width * (float)Screen.width;
				this.rect.y = this.rect.y * (float)Screen.height;
				this.rect.height = this.rect.height * (float)Screen.height;
			}
			GUILayout.BeginArea(this.rect, GUIContent.none, this.style.Value);
		}

		// Token: 0x04002272 RID: 8818
		[UIHint(UIHint.Variable)]
		public FsmRect screenRect;

		// Token: 0x04002273 RID: 8819
		public FsmFloat left;

		// Token: 0x04002274 RID: 8820
		public FsmFloat top;

		// Token: 0x04002275 RID: 8821
		public FsmFloat width;

		// Token: 0x04002276 RID: 8822
		public FsmFloat height;

		// Token: 0x04002277 RID: 8823
		public FsmBool normalized;

		// Token: 0x04002278 RID: 8824
		public FsmString style;

		// Token: 0x04002279 RID: 8825
		private Rect rect;
	}
}
