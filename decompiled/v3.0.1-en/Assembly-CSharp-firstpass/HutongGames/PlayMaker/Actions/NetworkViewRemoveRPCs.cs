using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200082D RID: 2093
	[Tooltip("Remove the RPC function calls accociated with a Game Object.\n\nNOTE: The Game Object must have a NetworkView component attached.")]
	[ActionCategory(ActionCategory.Network)]
	public class NetworkViewRemoveRPCs : FsmStateAction
	{
		// Token: 0x06003745 RID: 14149 RVA: 0x000EA61C File Offset: 0x000E881C
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x06003746 RID: 14150 RVA: 0x000EA628 File Offset: 0x000E8828
		public override void OnEnter()
		{
			this.DoRemoveRPCsFromViewID();
			base.Finish();
		}

		// Token: 0x06003747 RID: 14151 RVA: 0x000EA638 File Offset: 0x000E8838
		private void DoRemoveRPCsFromViewID()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null || ownerDefaultTarget.GetComponent<NetworkView>() == null)
			{
				return;
			}
			Network.RemoveRPCs(ownerDefaultTarget.GetComponent<NetworkView>().viewID);
		}

		// Token: 0x040025D0 RID: 9680
		[RequiredField]
		[Tooltip("Remove the RPC function calls accociated with this Game Object.\n\nNOTE: The GameObject must have a NetworkView component attached.")]
		[CheckForComponent(typeof(NetworkView))]
		public FsmOwnerDefault gameObject;
	}
}
