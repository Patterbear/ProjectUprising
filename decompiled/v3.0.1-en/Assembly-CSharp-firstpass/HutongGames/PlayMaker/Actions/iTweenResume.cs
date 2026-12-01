using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008FA RID: 2298
	[Tooltip("Resume an iTween action.")]
	[ActionCategory("iTween")]
	public class iTweenResume : FsmStateAction
	{
		// Token: 0x06003AC5 RID: 15045 RVA: 0x000F8FA4 File Offset: 0x000F71A4
		public override void Reset()
		{
			this.iTweenType = iTweenFSMType.all;
			this.includeChildren = false;
			this.inScene = false;
		}

		// Token: 0x06003AC6 RID: 15046 RVA: 0x000F8FBC File Offset: 0x000F71BC
		public override void OnEnter()
		{
			base.OnEnter();
			this.DoiTween();
			base.Finish();
		}

		// Token: 0x06003AC7 RID: 15047 RVA: 0x000F8FD0 File Offset: 0x000F71D0
		private void DoiTween()
		{
			if (this.iTweenType == iTweenFSMType.all)
			{
				iTween.Resume();
			}
			else if (this.inScene)
			{
				iTween.Resume(Enum.GetName(typeof(iTweenFSMType), this.iTweenType));
			}
			else
			{
				GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
				if (ownerDefaultTarget == null)
				{
					return;
				}
				iTween.Resume(ownerDefaultTarget, Enum.GetName(typeof(iTweenFSMType), this.iTweenType), this.includeChildren);
			}
		}

		// Token: 0x040029AB RID: 10667
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040029AC RID: 10668
		public iTweenFSMType iTweenType;

		// Token: 0x040029AD RID: 10669
		public bool includeChildren;

		// Token: 0x040029AE RID: 10670
		public bool inScene;
	}
}
