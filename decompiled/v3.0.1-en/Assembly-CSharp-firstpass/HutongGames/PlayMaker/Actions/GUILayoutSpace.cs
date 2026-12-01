using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000784 RID: 1924
	[ActionCategory(ActionCategory.GUILayout)]
	[Tooltip("Inserts a space in the current layout group.")]
	public class GUILayoutSpace : FsmStateAction
	{
		// Token: 0x0600348C RID: 13452 RVA: 0x000E1A58 File Offset: 0x000DFC58
		public override void Reset()
		{
			this.space = 10f;
		}

		// Token: 0x0600348D RID: 13453 RVA: 0x000E1A6C File Offset: 0x000DFC6C
		public override void OnGUI()
		{
			GUILayout.Space(this.space.Value);
		}

		// Token: 0x040022C5 RID: 8901
		public FsmFloat space;
	}
}
