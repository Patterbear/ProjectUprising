using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200088B RID: 2187
	[Tooltip("Sets the sorting depth of subsequent GUI elements.")]
	[ActionCategory(ActionCategory.GUI)]
	public class SetGUIDepth : FsmStateAction
	{
		// Token: 0x060038E2 RID: 14562 RVA: 0x000F0064 File Offset: 0x000EE264
		public override void Reset()
		{
			this.depth = 0;
		}

		// Token: 0x060038E3 RID: 14563 RVA: 0x000F0074 File Offset: 0x000EE274
		public override void Awake()
		{
			base.Fsm.HandleOnGUI = true;
		}

		// Token: 0x060038E4 RID: 14564 RVA: 0x000F0084 File Offset: 0x000EE284
		public override void OnGUI()
		{
			GUI.depth = this.depth.Value;
		}

		// Token: 0x0400277B RID: 10107
		[RequiredField]
		public FsmInt depth;
	}
}
