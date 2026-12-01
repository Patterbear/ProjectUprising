using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000865 RID: 2149
	[Tooltip("Sets the Ambient Light Color for the scene.")]
	[ActionCategory(ActionCategory.RenderSettings)]
	public class SetAmbientLight : FsmStateAction
	{
		// Token: 0x06003835 RID: 14389 RVA: 0x000EDDE0 File Offset: 0x000EBFE0
		public override void Reset()
		{
			this.ambientColor = Color.gray;
			this.everyFrame = false;
		}

		// Token: 0x06003836 RID: 14390 RVA: 0x000EDDFC File Offset: 0x000EBFFC
		public override void OnEnter()
		{
			this.DoSetAmbientColor();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003837 RID: 14391 RVA: 0x000EDE18 File Offset: 0x000EC018
		public override void OnUpdate()
		{
			this.DoSetAmbientColor();
		}

		// Token: 0x06003838 RID: 14392 RVA: 0x000EDE20 File Offset: 0x000EC020
		private void DoSetAmbientColor()
		{
			RenderSettings.ambientLight = this.ambientColor.Value;
		}

		// Token: 0x040026C9 RID: 9929
		[RequiredField]
		public FsmColor ambientColor;

		// Token: 0x040026CA RID: 9930
		public bool everyFrame;
	}
}
