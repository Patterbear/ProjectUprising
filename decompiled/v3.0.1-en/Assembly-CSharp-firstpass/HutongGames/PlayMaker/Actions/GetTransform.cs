using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E4 RID: 2020
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Gets a Game Object's Transform and stores it in an Object Variable.")]
	public class GetTransform : FsmStateAction
	{
		// Token: 0x0600361D RID: 13853 RVA: 0x000E69F8 File Offset: 0x000E4BF8
		public override void Reset()
		{
			this.gameObject = new FsmGameObject
			{
				UseVariable = true
			};
			this.storeTransform = null;
			this.everyFrame = false;
		}

		// Token: 0x0600361E RID: 13854 RVA: 0x000E6A28 File Offset: 0x000E4C28
		public override void OnEnter()
		{
			this.DoGetGameObjectName();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600361F RID: 13855 RVA: 0x000E6A44 File Offset: 0x000E4C44
		public override void OnUpdate()
		{
			this.DoGetGameObjectName();
		}

		// Token: 0x06003620 RID: 13856 RVA: 0x000E6A4C File Offset: 0x000E4C4C
		private void DoGetGameObjectName()
		{
			GameObject value = this.gameObject.Value;
			this.storeTransform.Value = ((!(value != null)) ? null : value.transform);
		}

		// Token: 0x04002485 RID: 9349
		[RequiredField]
		public FsmGameObject gameObject;

		// Token: 0x04002486 RID: 9350
		[RequiredField]
		[ObjectType(typeof(Transform))]
		[UIHint(UIHint.Variable)]
		public FsmObject storeTransform;

		// Token: 0x04002487 RID: 9351
		public bool everyFrame;
	}
}
