using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000892 RID: 2194
	[Tooltip("Sets the global sound volume.")]
	[ActionCategory(ActionCategory.Audio)]
	public class SetGameVolume : FsmStateAction
	{
		// Token: 0x060038FF RID: 14591 RVA: 0x000F03D4 File Offset: 0x000EE5D4
		public override void Reset()
		{
			this.volume = 1f;
			this.everyFrame = false;
		}

		// Token: 0x06003900 RID: 14592 RVA: 0x000F03F0 File Offset: 0x000EE5F0
		public override void OnEnter()
		{
			AudioListener.volume = this.volume.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003901 RID: 14593 RVA: 0x000F0414 File Offset: 0x000EE614
		public override void OnUpdate()
		{
			AudioListener.volume = this.volume.Value;
		}

		// Token: 0x0400278C RID: 10124
		[RequiredField]
		[HasFloatSlider(0f, 1f)]
		public FsmFloat volume;

		// Token: 0x0400278D RID: 10125
		public bool everyFrame;
	}
}
