using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000877 RID: 2167
	[ActionCategory(ActionCategory.RenderSettings)]
	[Tooltip("Sets the color of the Fog in the scene.")]
	public class SetFogColor : FsmStateAction
	{
		// Token: 0x06003885 RID: 14469 RVA: 0x000EEC88 File Offset: 0x000ECE88
		public override void Reset()
		{
			this.fogColor = Color.white;
			this.everyFrame = false;
		}

		// Token: 0x06003886 RID: 14470 RVA: 0x000EECA4 File Offset: 0x000ECEA4
		public override void OnEnter()
		{
			this.DoSetFogColor();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003887 RID: 14471 RVA: 0x000EECC0 File Offset: 0x000ECEC0
		public override void OnUpdate()
		{
			this.DoSetFogColor();
		}

		// Token: 0x06003888 RID: 14472 RVA: 0x000EECC8 File Offset: 0x000ECEC8
		private void DoSetFogColor()
		{
			RenderSettings.fogColor = this.fogColor.Value;
		}

		// Token: 0x0400270B RID: 9995
		[RequiredField]
		public FsmColor fogColor;

		// Token: 0x0400270C RID: 9996
		public bool everyFrame;
	}
}
