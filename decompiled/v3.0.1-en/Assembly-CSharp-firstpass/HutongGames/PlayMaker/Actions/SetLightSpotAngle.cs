using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200089F RID: 2207
	[ActionCategory(ActionCategory.Lights)]
	[Tooltip("Sets the Spot Angle of a Light.")]
	public class SetLightSpotAngle : FsmStateAction
	{
		// Token: 0x06003937 RID: 14647 RVA: 0x000F0AE0 File Offset: 0x000EECE0
		public override void Reset()
		{
			this.gameObject = null;
			this.lightSpotAngle = 20f;
			this.everyFrame = false;
		}

		// Token: 0x06003938 RID: 14648 RVA: 0x000F0B00 File Offset: 0x000EED00
		public override void OnEnter()
		{
			this.DoSetLightRange();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003939 RID: 14649 RVA: 0x000F0B1C File Offset: 0x000EED1C
		public override void OnUpdate()
		{
			this.DoSetLightRange();
		}

		// Token: 0x0600393A RID: 14650 RVA: 0x000F0B24 File Offset: 0x000EED24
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
			component.spotAngle = this.lightSpotAngle.Value;
		}

		// Token: 0x040027AE RID: 10158
		[CheckForComponent(typeof(Light))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040027AF RID: 10159
		public FsmFloat lightSpotAngle;

		// Token: 0x040027B0 RID: 10160
		public bool everyFrame;
	}
}
