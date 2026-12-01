using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000908 RID: 2312
	[Tooltip("Stop an iTween action.")]
	[ActionCategory("iTween")]
	public class iTweenStop : FsmStateAction
	{
		// Token: 0x06003B0C RID: 15116 RVA: 0x000FB700 File Offset: 0x000F9900
		public override void Reset()
		{
			this.id = new FsmString
			{
				UseVariable = true
			};
			this.iTweenType = iTweenFSMType.all;
			this.includeChildren = false;
			this.inScene = false;
		}

		// Token: 0x06003B0D RID: 15117 RVA: 0x000FB738 File Offset: 0x000F9938
		public override void OnEnter()
		{
			base.OnEnter();
			this.DoiTween();
			base.Finish();
		}

		// Token: 0x06003B0E RID: 15118 RVA: 0x000FB74C File Offset: 0x000F994C
		private void DoiTween()
		{
			if (this.id.IsNone)
			{
				if (this.iTweenType == iTweenFSMType.all)
				{
					iTween.Stop();
				}
				else if (this.inScene)
				{
					iTween.Stop(Enum.GetName(typeof(iTweenFSMType), this.iTweenType));
				}
				else
				{
					GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
					if (ownerDefaultTarget == null)
					{
						return;
					}
					iTween.Stop(ownerDefaultTarget, Enum.GetName(typeof(iTweenFSMType), this.iTweenType), this.includeChildren);
				}
			}
			else
			{
				iTween.StopByName(this.id.Value);
			}
		}

		// Token: 0x04002A19 RID: 10777
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002A1A RID: 10778
		public FsmString id;

		// Token: 0x04002A1B RID: 10779
		public iTweenFSMType iTweenType;

		// Token: 0x04002A1C RID: 10780
		public bool includeChildren;

		// Token: 0x04002A1D RID: 10781
		public bool inScene;
	}
}
