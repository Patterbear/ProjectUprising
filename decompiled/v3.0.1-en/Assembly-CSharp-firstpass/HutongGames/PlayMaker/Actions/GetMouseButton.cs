using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007C3 RID: 1987
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Gets the pressed state of the specified Mouse Button and stores it in a Bool Variable. See Unity Input Manager doc.")]
	public class GetMouseButton : FsmStateAction
	{
		// Token: 0x06003594 RID: 13716 RVA: 0x000E5444 File Offset: 0x000E3644
		public override void Reset()
		{
			this.button = MouseButton.Left;
			this.storeResult = null;
		}

		// Token: 0x06003595 RID: 13717 RVA: 0x000E5454 File Offset: 0x000E3654
		public override void OnUpdate()
		{
			this.storeResult.Value = Input.GetMouseButton((int)this.button);
		}

		// Token: 0x0400240A RID: 9226
		[RequiredField]
		public MouseButton button;

		// Token: 0x0400240B RID: 9227
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;
	}
}
