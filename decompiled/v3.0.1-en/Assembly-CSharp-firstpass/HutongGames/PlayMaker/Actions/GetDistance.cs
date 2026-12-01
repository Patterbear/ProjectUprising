using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007A6 RID: 1958
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Measures the Distance betweens 2 Game Objects and stores the result in a Float Variable.")]
	public class GetDistance : FsmStateAction
	{
		// Token: 0x06003511 RID: 13585 RVA: 0x000E38A0 File Offset: 0x000E1AA0
		public override void Reset()
		{
			this.gameObject = null;
			this.target = null;
			this.storeResult = null;
			this.everyFrame = true;
		}

		// Token: 0x06003512 RID: 13586 RVA: 0x000E38C0 File Offset: 0x000E1AC0
		public override void OnEnter()
		{
			this.DoGetDistance();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003513 RID: 13587 RVA: 0x000E38DC File Offset: 0x000E1ADC
		public override void OnUpdate()
		{
			this.DoGetDistance();
		}

		// Token: 0x06003514 RID: 13588 RVA: 0x000E38E4 File Offset: 0x000E1AE4
		private void DoGetDistance()
		{
			GameObject gameObject = (this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner;
			if (gameObject == null || this.target.Value == null || this.storeResult == null)
			{
				return;
			}
			this.storeResult.Value = Vector3.Distance(gameObject.transform.position, this.target.Value.transform.position);
		}

		// Token: 0x04002360 RID: 9056
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002361 RID: 9057
		[RequiredField]
		public FsmGameObject target;

		// Token: 0x04002362 RID: 9058
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeResult;

		// Token: 0x04002363 RID: 9059
		public bool everyFrame;
	}
}
