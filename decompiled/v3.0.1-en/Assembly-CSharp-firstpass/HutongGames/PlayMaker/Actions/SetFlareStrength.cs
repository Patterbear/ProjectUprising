using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000875 RID: 2165
	[ActionCategory(ActionCategory.RenderSettings)]
	[Tooltip("Sets the intensity of all Flares in the scene.")]
	public class SetFlareStrength : FsmStateAction
	{
		// Token: 0x0600387C RID: 14460 RVA: 0x000EEBC8 File Offset: 0x000ECDC8
		public override void Reset()
		{
			this.flareStrength = 0.2f;
			this.everyFrame = false;
		}

		// Token: 0x0600387D RID: 14461 RVA: 0x000EEBE4 File Offset: 0x000ECDE4
		public override void OnEnter()
		{
			this.DoSetFlareStrength();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600387E RID: 14462 RVA: 0x000EEC00 File Offset: 0x000ECE00
		public override void OnUpdate()
		{
			this.DoSetFlareStrength();
		}

		// Token: 0x0600387F RID: 14463 RVA: 0x000EEC08 File Offset: 0x000ECE08
		private void DoSetFlareStrength()
		{
			RenderSettings.flareStrength = this.flareStrength.Value;
		}

		// Token: 0x04002706 RID: 9990
		[RequiredField]
		public FsmFloat flareStrength;

		// Token: 0x04002707 RID: 9991
		public bool everyFrame;
	}
}
