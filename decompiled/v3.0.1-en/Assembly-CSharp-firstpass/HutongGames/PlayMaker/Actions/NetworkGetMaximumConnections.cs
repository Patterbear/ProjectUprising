using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000818 RID: 2072
	[Tooltip("Get the maximum amount of connections/players allowed.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkGetMaximumConnections : FsmStateAction
	{
		// Token: 0x060036F9 RID: 14073 RVA: 0x000E9770 File Offset: 0x000E7970
		public override void Reset()
		{
			this.result = null;
		}

		// Token: 0x060036FA RID: 14074 RVA: 0x000E977C File Offset: 0x000E797C
		public override void OnEnter()
		{
			this.result.Value = Network.maxConnections;
			base.Finish();
		}

		// Token: 0x04002584 RID: 9604
		[Tooltip("Get the maximum amount of connections/players allowed.")]
		[UIHint(UIHint.Variable)]
		public FsmInt result;
	}
}
