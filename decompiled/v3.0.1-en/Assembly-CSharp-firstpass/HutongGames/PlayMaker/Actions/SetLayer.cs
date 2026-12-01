using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000899 RID: 2201
	[ActionCategory(ActionCategory.GameObject)]
	[Tooltip("Sets a Game Object's Layer.")]
	public class SetLayer : FsmStateAction
	{
		// Token: 0x0600391C RID: 14620 RVA: 0x000F0784 File Offset: 0x000EE984
		public override void Reset()
		{
			this.gameObject = null;
			this.layer = 0;
		}

		// Token: 0x0600391D RID: 14621 RVA: 0x000F0794 File Offset: 0x000EE994
		public override void OnEnter()
		{
			this.DoSetLayer();
			base.Finish();
		}

		// Token: 0x0600391E RID: 14622 RVA: 0x000F07A4 File Offset: 0x000EE9A4
		private void DoSetLayer()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			ownerDefaultTarget.layer = this.layer;
		}

		// Token: 0x0400279F RID: 10143
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040027A0 RID: 10144
		[UIHint(UIHint.Layer)]
		public int layer;
	}
}
