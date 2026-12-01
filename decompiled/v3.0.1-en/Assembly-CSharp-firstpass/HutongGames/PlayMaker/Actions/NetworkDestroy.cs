using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000810 RID: 2064
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Destroy the object across the network.\n\nThe object is destroyed locally and remotely.\n\nOptionally remove any RPCs accociated with the object.")]
	public class NetworkDestroy : FsmStateAction
	{
		// Token: 0x060036DB RID: 14043 RVA: 0x000E9208 File Offset: 0x000E7408
		public override void Reset()
		{
			this.gameObject = null;
			this.removeRPCs = true;
		}

		// Token: 0x060036DC RID: 14044 RVA: 0x000E9220 File Offset: 0x000E7420
		public override void OnEnter()
		{
			this.DoDestroy();
			base.Finish();
		}

		// Token: 0x060036DD RID: 14045 RVA: 0x000E9230 File Offset: 0x000E7430
		private void DoDestroy()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null || ownerDefaultTarget.GetComponent<NetworkView>() == null)
			{
				return;
			}
			if (this.removeRPCs.Value)
			{
				Network.RemoveRPCs(ownerDefaultTarget.GetComponent<NetworkView>().owner);
			}
			Network.DestroyPlayerObjects(ownerDefaultTarget.GetComponent<NetworkView>().owner);
		}

		// Token: 0x04002566 RID: 9574
		[Tooltip("The Game Object to destroy.\nNOTE: The Game Object must have a NetworkView attached.")]
		[CheckForComponent(typeof(NetworkView))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002567 RID: 9575
		[Tooltip("Remove all RPC calls associated with the Game Object.")]
		public FsmBool removeRPCs;
	}
}
