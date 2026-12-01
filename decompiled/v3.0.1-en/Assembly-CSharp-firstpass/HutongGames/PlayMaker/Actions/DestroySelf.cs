using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200073B RID: 1851
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Destroys the Owner of the Fsm! Useful for spawned Prefabs that need to kill themselves, e.g., a projectile that explodes on impact.")]
	public class DestroySelf : FsmStateAction
	{
		// Token: 0x06003385 RID: 13189 RVA: 0x000DE158 File Offset: 0x000DC358
		public override void Reset()
		{
			this.detachChildren = false;
		}

		// Token: 0x06003386 RID: 13190 RVA: 0x000DE168 File Offset: 0x000DC368
		public override void OnEnter()
		{
			if (base.Owner != null)
			{
				if (this.detachChildren.Value)
				{
					base.Owner.transform.DetachChildren();
				}
				UnityEngine.Object.Destroy(base.Owner);
			}
			base.Finish();
		}

		// Token: 0x040021A8 RID: 8616
		[Tooltip("Detach children before destroying the Owner.")]
		public FsmBool detachChildren;
	}
}
