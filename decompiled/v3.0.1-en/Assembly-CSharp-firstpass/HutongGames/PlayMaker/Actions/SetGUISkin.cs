using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200088C RID: 2188
	[Tooltip("Sets the GUISkin used by GUI elements.")]
	[ActionCategory(ActionCategory.GUI)]
	public class SetGUISkin : FsmStateAction
	{
		// Token: 0x060038E6 RID: 14566 RVA: 0x000F00A0 File Offset: 0x000EE2A0
		public override void Reset()
		{
			this.skin = null;
			this.applyGlobally = true;
		}

		// Token: 0x060038E7 RID: 14567 RVA: 0x000F00B8 File Offset: 0x000EE2B8
		public override void OnGUI()
		{
			if (this.skin != null)
			{
				GUI.skin = this.skin;
			}
			if (this.applyGlobally.Value)
			{
				PlayMakerGUI.GUISkin = this.skin;
				base.Finish();
			}
		}

		// Token: 0x0400277C RID: 10108
		[RequiredField]
		public GUISkin skin;

		// Token: 0x0400277D RID: 10109
		public FsmBool applyGlobally;
	}
}
