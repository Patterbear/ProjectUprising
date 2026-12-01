using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000897 RID: 2199
	[Tooltip("Controls whether physics affects the Game Object.")]
	[ActionCategory(ActionCategory.Physics)]
	public class SetIsKinematic : FsmStateAction
	{
		// Token: 0x06003915 RID: 14613 RVA: 0x000F0670 File Offset: 0x000EE870
		public override void Reset()
		{
			this.gameObject = null;
			this.isKinematic = false;
		}

		// Token: 0x06003916 RID: 14614 RVA: 0x000F0688 File Offset: 0x000EE888
		public override void OnEnter()
		{
			this.DoSetIsKinematic();
			base.Finish();
		}

		// Token: 0x06003917 RID: 14615 RVA: 0x000F0698 File Offset: 0x000EE898
		private void DoSetIsKinematic()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			if (ownerDefaultTarget.GetComponent<Rigidbody>() == null)
			{
				return;
			}
			ownerDefaultTarget.GetComponent<Rigidbody>().isKinematic = this.isKinematic.Value;
		}

		// Token: 0x0400279B RID: 10139
		[RequiredField]
		[CheckForComponent(typeof(Rigidbody))]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400279C RID: 10140
		[RequiredField]
		public FsmBool isKinematic;
	}
}
