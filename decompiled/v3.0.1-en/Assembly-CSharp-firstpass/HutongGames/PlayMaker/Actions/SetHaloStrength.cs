using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000894 RID: 2196
	[Tooltip("Sets the size of light halos.")]
	[ActionCategory(ActionCategory.RenderSettings)]
	public class SetHaloStrength : FsmStateAction
	{
		// Token: 0x06003908 RID: 14600 RVA: 0x000F053C File Offset: 0x000EE73C
		public override void Reset()
		{
			this.haloStrength = 0.5f;
			this.everyFrame = false;
		}

		// Token: 0x06003909 RID: 14601 RVA: 0x000F0558 File Offset: 0x000EE758
		public override void OnEnter()
		{
			this.DoSetHaloStrength();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600390A RID: 14602 RVA: 0x000F0574 File Offset: 0x000EE774
		public override void OnUpdate()
		{
			this.DoSetHaloStrength();
		}

		// Token: 0x0600390B RID: 14603 RVA: 0x000F057C File Offset: 0x000EE77C
		private void DoSetHaloStrength()
		{
			RenderSettings.haloStrength = this.haloStrength.Value;
		}

		// Token: 0x04002793 RID: 10131
		[RequiredField]
		public FsmFloat haloStrength;

		// Token: 0x04002794 RID: 10132
		public bool everyFrame;
	}
}
