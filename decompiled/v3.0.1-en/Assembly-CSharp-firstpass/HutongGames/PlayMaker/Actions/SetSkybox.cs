using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008B4 RID: 2228
	[ActionCategory(ActionCategory.RenderSettings)]
	[Tooltip("Sets the global Skybox.")]
	public class SetSkybox : FsmStateAction
	{
		// Token: 0x06003993 RID: 14739 RVA: 0x000F2074 File Offset: 0x000F0274
		public override void Reset()
		{
			this.skybox = null;
		}

		// Token: 0x06003994 RID: 14740 RVA: 0x000F2080 File Offset: 0x000F0280
		public override void OnEnter()
		{
			RenderSettings.skybox = this.skybox.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003995 RID: 14741 RVA: 0x000F20A4 File Offset: 0x000F02A4
		public override void OnUpdate()
		{
			RenderSettings.skybox = this.skybox.Value;
		}

		// Token: 0x04002804 RID: 10244
		public FsmMaterial skybox;

		// Token: 0x04002805 RID: 10245
		[Tooltip("Repeat every frame. Useful if the Skybox is changing.")]
		public bool everyFrame;
	}
}
