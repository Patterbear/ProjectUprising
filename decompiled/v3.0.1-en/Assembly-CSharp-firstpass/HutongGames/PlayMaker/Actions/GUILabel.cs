using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200076A RID: 1898
	[Tooltip("GUI Label.")]
	[ActionCategory(ActionCategory.GUI)]
	public class GUILabel : GUIContentAction
	{
		// Token: 0x0600343F RID: 13375 RVA: 0x000E0788 File Offset: 0x000DE988
		public override void OnGUI()
		{
			base.OnGUI();
			if (string.IsNullOrEmpty(this.style.Value))
			{
				GUI.Label(this.rect, this.content);
			}
			else
			{
				GUI.Label(this.rect, this.content, this.style.Value);
			}
		}
	}
}
