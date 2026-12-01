using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008F6 RID: 2294
	[Tooltip("Pause an iTween action.")]
	[ActionCategory("iTween")]
	public class iTweenPause : FsmStateAction
	{
		// Token: 0x06003AB2 RID: 15026 RVA: 0x000F8714 File Offset: 0x000F6914
		public override void Reset()
		{
			this.iTweenType = iTweenFSMType.all;
			this.includeChildren = false;
			this.inScene = false;
		}

		// Token: 0x06003AB3 RID: 15027 RVA: 0x000F872C File Offset: 0x000F692C
		public override void OnEnter()
		{
			base.OnEnter();
			this.DoiTween();
			base.Finish();
		}

		// Token: 0x06003AB4 RID: 15028 RVA: 0x000F8740 File Offset: 0x000F6940
		private void DoiTween()
		{
			if (this.iTweenType == iTweenFSMType.all)
			{
				iTween.Pause();
			}
			else if (this.inScene)
			{
				iTween.Pause(Enum.GetName(typeof(iTweenFSMType), this.iTweenType));
			}
			else
			{
				GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
				if (ownerDefaultTarget == null)
				{
					return;
				}
				iTween.Pause(ownerDefaultTarget, Enum.GetName(typeof(iTweenFSMType), this.iTweenType), this.includeChildren);
			}
		}

		// Token: 0x04002992 RID: 10642
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002993 RID: 10643
		public iTweenFSMType iTweenType;

		// Token: 0x04002994 RID: 10644
		public bool includeChildren;

		// Token: 0x04002995 RID: 10645
		public bool inScene;
	}
}
