using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000791 RID: 1937
	[Tooltip("Tests if a GameObject Variable has a null value. E.g., If the FindGameObject action failed to find an object.")]
	[ActionCategory(ActionCategory.Logic)]
	public class GameObjectIsNull : FsmStateAction
	{
		// Token: 0x060034BE RID: 13502 RVA: 0x000E25D8 File Offset: 0x000E07D8
		public override void Reset()
		{
			this.gameObject = null;
			this.isNull = null;
			this.isNotNull = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x060034BF RID: 13503 RVA: 0x000E2600 File Offset: 0x000E0800
		public override void OnEnter()
		{
			this.DoIsGameObjectNull();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060034C0 RID: 13504 RVA: 0x000E261C File Offset: 0x000E081C
		public override void OnUpdate()
		{
			this.DoIsGameObjectNull();
		}

		// Token: 0x060034C1 RID: 13505 RVA: 0x000E2624 File Offset: 0x000E0824
		private void DoIsGameObjectNull()
		{
			bool flag = this.gameObject.Value == null;
			if (this.storeResult != null)
			{
				this.storeResult.Value = flag;
			}
			base.Fsm.Event((!flag) ? this.isNotNull : this.isNull);
		}

		// Token: 0x040022FE RID: 8958
		[Tooltip("The GameObject variable to test.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmGameObject gameObject;

		// Token: 0x040022FF RID: 8959
		[Tooltip("Event to send if the GamObject is null.")]
		public FsmEvent isNull;

		// Token: 0x04002300 RID: 8960
		[Tooltip("Event to send if the GamObject is NOT null.")]
		public FsmEvent isNotNull;

		// Token: 0x04002301 RID: 8961
		[Tooltip("Store the result in a bool variable.")]
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;

		// Token: 0x04002302 RID: 8962
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
