using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000828 RID: 2088
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Set the log level for network messages. Default is Off.\n\nOff: Only report errors, otherwise silent.\n\nInformational: Report informational messages like connectivity events.\n\nFull: Full debug level logging down to each individual message being reported.")]
	public class NetworkSetLogLevel : FsmStateAction
	{
		// Token: 0x06003732 RID: 14130 RVA: 0x000EA410 File Offset: 0x000E8610
		public override void Reset()
		{
			this.logLevel = NetworkLogLevel.Off;
		}

		// Token: 0x06003733 RID: 14131 RVA: 0x000EA41C File Offset: 0x000E861C
		public override void OnEnter()
		{
			Network.logLevel = this.logLevel;
			base.Finish();
		}

		// Token: 0x040025C7 RID: 9671
		[Tooltip("The log level")]
		public NetworkLogLevel logLevel;
	}
}
