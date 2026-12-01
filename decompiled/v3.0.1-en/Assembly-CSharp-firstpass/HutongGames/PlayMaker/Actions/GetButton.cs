using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000798 RID: 1944
	[ActionCategory(ActionCategory.Input)]
	[Tooltip("Gets the pressed state of the specified Button and stores it in a Bool Variable. See Unity Input Manager docs.")]
	public class GetButton : FsmStateAction
	{
		// Token: 0x060034D9 RID: 13529 RVA: 0x000E2CA4 File Offset: 0x000E0EA4
		public override void Reset()
		{
			this.buttonName = "Fire1";
			this.storeResult = null;
			this.everyFrame = true;
		}

		// Token: 0x060034DA RID: 13530 RVA: 0x000E2CC4 File Offset: 0x000E0EC4
		public override void OnEnter()
		{
			this.DoGetButton();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060034DB RID: 13531 RVA: 0x000E2CE0 File Offset: 0x000E0EE0
		public override void OnUpdate()
		{
			this.DoGetButton();
		}

		// Token: 0x060034DC RID: 13532 RVA: 0x000E2CE8 File Offset: 0x000E0EE8
		private void DoGetButton()
		{
			this.storeResult.Value = Input.GetButton(this.buttonName.Value);
		}

		// Token: 0x04002321 RID: 8993
		[RequiredField]
		[Tooltip("The name of the button. Set in the Unity Input Manager.")]
		public FsmString buttonName;

		// Token: 0x04002322 RID: 8994
		[Tooltip("Store the result in a bool variable.")]
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmBool storeResult;

		// Token: 0x04002323 RID: 8995
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
