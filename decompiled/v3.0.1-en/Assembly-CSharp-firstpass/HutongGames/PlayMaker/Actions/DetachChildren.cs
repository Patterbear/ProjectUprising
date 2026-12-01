using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200073C RID: 1852
	[Tooltip("Unparents all children from the Game Object.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class DetachChildren : FsmStateAction
	{
		// Token: 0x06003388 RID: 13192 RVA: 0x000DE1C0 File Offset: 0x000DC3C0
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x06003389 RID: 13193 RVA: 0x000DE1CC File Offset: 0x000DC3CC
		public override void OnEnter()
		{
			DetachChildren.DoDetachChildren(base.Fsm.GetOwnerDefaultTarget(this.gameObject));
			base.Finish();
		}

		// Token: 0x0600338A RID: 13194 RVA: 0x000DE1EC File Offset: 0x000DC3EC
		private static void DoDetachChildren(GameObject go)
		{
			if (go != null)
			{
				go.transform.DetachChildren();
			}
		}

		// Token: 0x040021A9 RID: 8617
		[RequiredField]
		[Tooltip("GameObject to unparent children from.")]
		public FsmOwnerDefault gameObject;
	}
}
