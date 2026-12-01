using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007C7 RID: 1991
	[Tooltip("Gets the Y Position of the mouse and stores it in a Float Variable.")]
	[ActionCategory(ActionCategory.Input)]
	public class GetMouseY : FsmStateAction
	{
		// Token: 0x060035A2 RID: 13730 RVA: 0x000E559C File Offset: 0x000E379C
		public override void Reset()
		{
			this.storeResult = null;
			this.normalize = true;
		}

		// Token: 0x060035A3 RID: 13731 RVA: 0x000E55AC File Offset: 0x000E37AC
		public override void OnEnter()
		{
			this.DoGetMouseY();
		}

		// Token: 0x060035A4 RID: 13732 RVA: 0x000E55B4 File Offset: 0x000E37B4
		public override void OnUpdate()
		{
			this.DoGetMouseY();
		}

		// Token: 0x060035A5 RID: 13733 RVA: 0x000E55BC File Offset: 0x000E37BC
		private void DoGetMouseY()
		{
			if (this.storeResult != null)
			{
				float num = Input.mousePosition.y;
				if (this.normalize)
				{
					num /= (float)Screen.height;
				}
				this.storeResult.Value = num;
			}
		}

		// Token: 0x04002414 RID: 9236
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat storeResult;

		// Token: 0x04002415 RID: 9237
		public bool normalize;
	}
}
