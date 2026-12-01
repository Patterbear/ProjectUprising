using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008A0 RID: 2208
	[Tooltip("Set Spot, Directional, or Point Light type.")]
	[ActionCategory(ActionCategory.Lights)]
	public class SetLightType : FsmStateAction
	{
		// Token: 0x0600393C RID: 14652 RVA: 0x000F0B88 File Offset: 0x000EED88
		public override void Reset()
		{
			this.gameObject = null;
			this.lightType = LightType.Point;
		}

		// Token: 0x0600393D RID: 14653 RVA: 0x000F0B98 File Offset: 0x000EED98
		public override void OnEnter()
		{
			this.DoSetLightType();
			base.Finish();
		}

		// Token: 0x0600393E RID: 14654 RVA: 0x000F0BA8 File Offset: 0x000EEDA8
		private void DoSetLightType()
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
			component.type = this.lightType;
		}

		// Token: 0x040027B1 RID: 10161
		[CheckForComponent(typeof(Light))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040027B2 RID: 10162
		public LightType lightType;
	}
}
