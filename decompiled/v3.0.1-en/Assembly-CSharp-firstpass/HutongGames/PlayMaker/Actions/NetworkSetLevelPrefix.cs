using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000827 RID: 2087
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Set the level prefix which will then be prefixed to all network ViewID numbers.\n\nThis prevents old network updates from straying into a new level from the previous level.\n\nThis can be set to any number and then incremented with each new level load. This doesn't add overhead to network traffic but just diminishes the pool of network ViewID numbers a little bit.")]
	public class NetworkSetLevelPrefix : FsmStateAction
	{
		// Token: 0x0600372F RID: 14127 RVA: 0x000EA3BC File Offset: 0x000E85BC
		public override void Reset()
		{
			this.levelPrefix = null;
		}

		// Token: 0x06003730 RID: 14128 RVA: 0x000EA3C8 File Offset: 0x000E85C8
		public override void OnEnter()
		{
			if (this.levelPrefix.IsNone)
			{
				this.LogError("Network LevelPrefix not set");
				return;
			}
			Network.SetLevelPrefix(this.levelPrefix.Value);
			base.Finish();
		}

		// Token: 0x040025C6 RID: 9670
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("The level prefix which will then be prefixed to all network ViewID numbers.")]
		public FsmInt levelPrefix;
	}
}
