using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000765 RID: 1893
	[Tooltip("GUI Box.")]
	[ActionCategory(ActionCategory.GUI)]
	public class GUIBox : GUIContentAction
	{
		// Token: 0x0600342F RID: 13359 RVA: 0x000E02C0 File Offset: 0x000DE4C0
		public override void OnGUI()
		{
			base.OnGUI();
			if (string.IsNullOrEmpty(this.style.Value))
			{
				GUI.Box(this.rect, this.content);
			}
			else
			{
				GUI.Box(this.rect, this.content, this.style.Value);
			}
		}
	}
}
