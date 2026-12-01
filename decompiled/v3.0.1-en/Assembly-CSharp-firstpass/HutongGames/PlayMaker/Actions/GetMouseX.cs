using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007C6 RID: 1990
	[Tooltip("Gets the X Position of the mouse and stores it in a Float Variable.")]
	[ActionCategory(ActionCategory.Input)]
	public class GetMouseX : FsmStateAction
	{
		// Token: 0x0600359D RID: 13725 RVA: 0x000E552C File Offset: 0x000E372C
		public override void Reset()
		{
			this.storeResult = null;
			this.normalize = true;
		}

		// Token: 0x0600359E RID: 13726 RVA: 0x000E553C File Offset: 0x000E373C
		public override void OnEnter()
		{
			this.DoGetMouseX();
		}

		// Token: 0x0600359F RID: 13727 RVA: 0x000E5544 File Offset: 0x000E3744
		public override void OnUpdate()
		{
			this.DoGetMouseX();
		}

		// Token: 0x060035A0 RID: 13728 RVA: 0x000E554C File Offset: 0x000E374C
		private void DoGetMouseX()
		{
			if (this.storeResult != null)
			{
				float num = Input.mousePosition.x;
				if (this.normalize)
				{
					num /= (float)Screen.width;
				}
				this.storeResult.Value = num;
			}
		}

		// Token: 0x04002412 RID: 9234
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeResult;

		// Token: 0x04002413 RID: 9235
		public bool normalize;
	}
}
