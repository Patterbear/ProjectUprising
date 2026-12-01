using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000743 RID: 1859
	[ActionCategory(ActionCategory.GUI)]
	[Tooltip("Fills the screen with a Color. NOTE: Uses OnGUI so you need a PlayMakerGUI component in the scene.")]
	public class DrawFullscreenColor : FsmStateAction
	{
		// Token: 0x060033A0 RID: 13216 RVA: 0x000DE4A0 File Offset: 0x000DC6A0
		public override void Reset()
		{
			this.color = Color.white;
		}

		// Token: 0x060033A1 RID: 13217 RVA: 0x000DE4B4 File Offset: 0x000DC6B4
		public override void OnGUI()
		{
			Color color = GUI.color;
			GUI.color = this.color.Value;
			GUI.DrawTexture(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), ActionHelpers.WhiteTexture);
			GUI.color = color;
		}

		// Token: 0x040021B9 RID: 8633
		[Tooltip("Color. NOTE: Uses OnGUI so you need a PlayMakerGUI component in the scene.")]
		[RequiredField]
		public FsmColor color;
	}
}
