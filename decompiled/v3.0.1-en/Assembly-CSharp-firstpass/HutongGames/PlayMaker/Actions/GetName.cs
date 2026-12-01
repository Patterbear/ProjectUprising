using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007C8 RID: 1992
	[Tooltip("Gets the name of a Game Object and stores it in a String Variable.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class GetName : FsmStateAction
	{
		// Token: 0x060035A7 RID: 13735 RVA: 0x000E560C File Offset: 0x000E380C
		public override void Reset()
		{
			this.gameObject = new FsmGameObject
			{
				UseVariable = true
			};
			this.storeName = null;
			this.everyFrame = false;
		}

		// Token: 0x060035A8 RID: 13736 RVA: 0x000E563C File Offset: 0x000E383C
		public override void OnEnter()
		{
			this.DoGetGameObjectName();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035A9 RID: 13737 RVA: 0x000E5658 File Offset: 0x000E3858
		public override void OnUpdate()
		{
			this.DoGetGameObjectName();
		}

		// Token: 0x060035AA RID: 13738 RVA: 0x000E5660 File Offset: 0x000E3860
		private void DoGetGameObjectName()
		{
			GameObject value = this.gameObject.Value;
			this.storeName.Value = ((!(value != null)) ? string.Empty : value.name);
		}

		// Token: 0x04002416 RID: 9238
		[RequiredField]
		public FsmGameObject gameObject;

		// Token: 0x04002417 RID: 9239
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmString storeName;

		// Token: 0x04002418 RID: 9240
		public bool everyFrame;
	}
}
