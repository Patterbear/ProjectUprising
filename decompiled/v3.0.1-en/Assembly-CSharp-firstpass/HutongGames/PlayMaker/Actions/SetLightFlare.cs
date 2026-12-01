using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200089C RID: 2204
	[ActionCategory(ActionCategory.Lights)]
	[Tooltip("Sets the Flare effect used by a Light.")]
	public class SetLightFlare : FsmStateAction
	{
		// Token: 0x06003929 RID: 14633 RVA: 0x000F0910 File Offset: 0x000EEB10
		public override void Reset()
		{
			this.gameObject = null;
			this.lightFlare = null;
		}

		// Token: 0x0600392A RID: 14634 RVA: 0x000F0920 File Offset: 0x000EEB20
		public override void OnEnter()
		{
			this.DoSetLightRange();
			base.Finish();
		}

		// Token: 0x0600392B RID: 14635 RVA: 0x000F0930 File Offset: 0x000EEB30
		private void DoSetLightRange()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Light component = ownerDefaultTarget.GetComponent<Light>();
			if (component == null)
			{
				this.LogError("Missing Light Component!");
				return;
			}
			component.flare = this.lightFlare;
		}

		// Token: 0x040027A6 RID: 10150
		[CheckForComponent(typeof(Light))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040027A7 RID: 10151
		public Flare lightFlare;
	}
}
