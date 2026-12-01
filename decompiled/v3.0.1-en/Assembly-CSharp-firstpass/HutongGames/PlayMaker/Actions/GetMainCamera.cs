using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007BF RID: 1983
	[Tooltip("Gets the camera tagged MainCamera from the scene")]
	[ActionCategory(ActionCategory.Camera)]
	public class GetMainCamera : FsmStateAction
	{
		// Token: 0x06003585 RID: 13701 RVA: 0x000E4FC8 File Offset: 0x000E31C8
		public override void Reset()
		{
			this.storeGameObject = null;
		}

		// Token: 0x06003586 RID: 13702 RVA: 0x000E4FD4 File Offset: 0x000E31D4
		public override void OnEnter()
		{
			this.storeGameObject.Value = ((!(Camera.main != null)) ? null : Camera.main.gameObject);
			base.Finish();
		}

		// Token: 0x040023FE RID: 9214
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmGameObject storeGameObject;
	}
}
