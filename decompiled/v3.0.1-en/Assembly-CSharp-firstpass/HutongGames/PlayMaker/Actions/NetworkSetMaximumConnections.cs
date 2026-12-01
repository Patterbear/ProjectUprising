using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000829 RID: 2089
	[Tooltip("Set the maximum amount of connections/players allowed.\n\nThis cannot be set higher than the connection count given in Launch Server.\n\nSetting it to 0 means no new connections can be made but the existing ones stay connected.\n\nSetting it to -1 means the maximum connections count is set to the same number of current open connections. In that case, if a players drops then the slot is still open for him.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkSetMaximumConnections : FsmStateAction
	{
		// Token: 0x06003735 RID: 14133 RVA: 0x000EA438 File Offset: 0x000E8638
		public override void Reset()
		{
			this.maximumConnections = 32;
		}

		// Token: 0x06003736 RID: 14134 RVA: 0x000EA448 File Offset: 0x000E8648
		public override void OnEnter()
		{
			if (this.maximumConnections.Value < -1)
			{
				this.LogWarning("Network Maximum connections can not be less than -1");
				this.maximumConnections.Value = -1;
			}
			Network.maxConnections = this.maximumConnections.Value;
			base.Finish();
		}

		// Token: 0x06003737 RID: 14135 RVA: 0x000EA494 File Offset: 0x000E8694
		public override string ErrorCheck()
		{
			if (this.maximumConnections.Value < -1)
			{
				return "Network Maximum connections can not be less than -1";
			}
			return string.Empty;
		}

		// Token: 0x040025C8 RID: 9672
		[Tooltip("The maximum amount of connections/players allowed.")]
		public FsmInt maximumConnections;
	}
}
