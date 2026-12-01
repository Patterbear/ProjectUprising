using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000749 RID: 1865
	[Tooltip("Enables/Disables Fog in the scene.")]
	[ActionCategory(ActionCategory.RenderSettings)]
	public class EnableFog : FsmStateAction
	{
		// Token: 0x060033B9 RID: 13241 RVA: 0x000DEBE8 File Offset: 0x000DCDE8
		public override void Reset()
		{
			this.enableFog = true;
			this.everyFrame = false;
		}

		// Token: 0x060033BA RID: 13242 RVA: 0x000DEC00 File Offset: 0x000DCE00
		public override void OnEnter()
		{
			RenderSettings.fog = this.enableFog.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060033BB RID: 13243 RVA: 0x000DEC24 File Offset: 0x000DCE24
		public override void OnUpdate()
		{
			RenderSettings.fog = this.enableFog.Value;
		}

		// Token: 0x040021D6 RID: 8662
		[Tooltip("Set to True to enable, False to disable.")]
		public FsmBool enableFog;

		// Token: 0x040021D7 RID: 8663
		[Tooltip("Repeat every frame. Useful if the Enable Fog setting is changing.")]
		public bool everyFrame;
	}
}
