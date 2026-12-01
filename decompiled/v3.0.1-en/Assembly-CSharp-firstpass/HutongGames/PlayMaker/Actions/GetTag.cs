using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007DE RID: 2014
	[Tooltip("Gets a Game Object's Tag and stores it in a String Variable.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class GetTag : FsmStateAction
	{
		// Token: 0x06003606 RID: 13830 RVA: 0x000E64BC File Offset: 0x000E46BC
		public override void Reset()
		{
			this.gameObject = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x06003607 RID: 13831 RVA: 0x000E64D4 File Offset: 0x000E46D4
		public override void OnEnter()
		{
			this.DoGetTag();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003608 RID: 13832 RVA: 0x000E64F0 File Offset: 0x000E46F0
		public override void OnUpdate()
		{
			this.DoGetTag();
		}

		// Token: 0x06003609 RID: 13833 RVA: 0x000E64F8 File Offset: 0x000E46F8
		private void DoGetTag()
		{
			if (this.gameObject.Value == null)
			{
				return;
			}
			this.storeResult.Value = this.gameObject.Value.tag;
		}

		// Token: 0x04002465 RID: 9317
		[RequiredField]
		public FsmGameObject gameObject;

		// Token: 0x04002466 RID: 9318
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString storeResult;

		// Token: 0x04002467 RID: 9319
		public bool everyFrame;
	}
}
