using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000764 RID: 1892
	[Tooltip("GUI base action - don't use!")]
	public abstract class GUIAction : FsmStateAction
	{
		// Token: 0x0600342C RID: 13356 RVA: 0x000E0114 File Offset: 0x000DE314
		public override void Reset()
		{
			this.screenRect = null;
			this.left = 0f;
			this.top = 0f;
			this.width = 1f;
			this.height = 1f;
			this.normalized = true;
		}

		// Token: 0x0600342D RID: 13357 RVA: 0x000E0174 File Offset: 0x000DE374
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
		}

		// Token: 0x04002252 RID: 8786
		[UIHint(UIHint.Variable)]
		public FsmRect screenRect;

		// Token: 0x04002253 RID: 8787
		public FsmFloat left;

		// Token: 0x04002254 RID: 8788
		public FsmFloat top;

		// Token: 0x04002255 RID: 8789
		public FsmFloat width;

		// Token: 0x04002256 RID: 8790
		public FsmFloat height;

		// Token: 0x04002257 RID: 8791
		[RequiredField]
		public FsmBool normalized;

		// Token: 0x04002258 RID: 8792
		internal Rect rect;
	}
}
