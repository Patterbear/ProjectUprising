using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200082C RID: 2092
	[ActionCategory(ActionCategory.Network)]
	[Tooltip("Test if the Network View is controlled by a GameObject.")]
	public class NetworkViewIsMine : FsmStateAction
	{
		// Token: 0x06003740 RID: 14144 RVA: 0x000EA52C File Offset: 0x000E872C
		private void _getNetworkView()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this._networkView = ownerDefaultTarget.GetComponent<NetworkView>();
		}

		// Token: 0x06003741 RID: 14145 RVA: 0x000EA564 File Offset: 0x000E8764
		public override void Reset()
		{
			this.gameObject = null;
			this.isMine = null;
			this.isMineEvent = null;
			this.isNotMineEvent = null;
		}

		// Token: 0x06003742 RID: 14146 RVA: 0x000EA584 File Offset: 0x000E8784
		public override void OnEnter()
		{
			this._getNetworkView();
			this.checkIsMine();
			base.Finish();
		}

		// Token: 0x06003743 RID: 14147 RVA: 0x000EA598 File Offset: 0x000E8798
		private void checkIsMine()
		{
			if (this._networkView == null)
			{
				return;
			}
			bool flag = this._networkView.isMine;
			this.isMine.Value = flag;
			if (flag)
			{
				if (this.isMineEvent != null)
				{
					base.Fsm.Event(this.isMineEvent);
				}
			}
			else if (this.isNotMineEvent != null)
			{
				base.Fsm.Event(this.isNotMineEvent);
			}
		}

		// Token: 0x040025CB RID: 9675
		[RequiredField]
		[CheckForComponent(typeof(NetworkView))]
		[Tooltip("The Game Object with the NetworkView attached.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040025CC RID: 9676
		[UIHint(UIHint.Variable)]
		[Tooltip("True if the network view is controlled by this object.")]
		public FsmBool isMine;

		// Token: 0x040025CD RID: 9677
		[Tooltip("Send this event if the network view controlled by this object.")]
		public FsmEvent isMineEvent;

		// Token: 0x040025CE RID: 9678
		[Tooltip("Send this event if the network view is NOT controlled by this object.")]
		public FsmEvent isNotMineEvent;

		// Token: 0x040025CF RID: 9679
		private NetworkView _networkView;
	}
}
