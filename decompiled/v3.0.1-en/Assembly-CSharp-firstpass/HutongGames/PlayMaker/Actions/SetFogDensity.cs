using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000878 RID: 2168
	[ActionCategory(ActionCategory.RenderSettings)]
	[Tooltip("Sets the density of the Fog in the scene.")]
	public class SetFogDensity : FsmStateAction
	{
		// Token: 0x0600388A RID: 14474 RVA: 0x000EECE4 File Offset: 0x000ECEE4
		public override void Reset()
		{
			this.fogDensity = 0.5f;
			this.everyFrame = false;
		}

		// Token: 0x0600388B RID: 14475 RVA: 0x000EED00 File Offset: 0x000ECF00
		public override void OnEnter()
		{
			this.DoSetFogDensity();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600388C RID: 14476 RVA: 0x000EED1C File Offset: 0x000ECF1C
		public override void OnUpdate()
		{
			this.DoSetFogDensity();
		}

		// Token: 0x0600388D RID: 14477 RVA: 0x000EED24 File Offset: 0x000ECF24
		private void DoSetFogDensity()
		{
			RenderSettings.fogDensity = this.fogDensity.Value;
		}

		// Token: 0x0400270D RID: 9997
		[RequiredField]
		public FsmFloat fogDensity;

		// Token: 0x0400270E RID: 9998
		public bool everyFrame;
	}
}
