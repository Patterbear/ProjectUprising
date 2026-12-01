using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200089D RID: 2205
	[ActionCategory(ActionCategory.Lights)]
	[Tooltip("Sets the Intensity of a Light.")]
	public class SetLightIntensity : FsmStateAction
	{
		// Token: 0x0600392D RID: 14637 RVA: 0x000F0990 File Offset: 0x000EEB90
		public override void Reset()
		{
			this.gameObject = null;
			this.lightIntensity = 1f;
			this.everyFrame = false;
		}

		// Token: 0x0600392E RID: 14638 RVA: 0x000F09B0 File Offset: 0x000EEBB0
		public override void OnEnter()
		{
			this.DoSetLightIntensity();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600392F RID: 14639 RVA: 0x000F09CC File Offset: 0x000EEBCC
		public override void OnUpdate()
		{
			this.DoSetLightIntensity();
		}

		// Token: 0x06003930 RID: 14640 RVA: 0x000F09D4 File Offset: 0x000EEBD4
		private void DoSetLightIntensity()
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
			component.intensity = this.lightIntensity.Value;
		}

		// Token: 0x040027A8 RID: 10152
		[RequiredField]
		[CheckForComponent(typeof(Light))]
		public FsmOwnerDefault gameObject;

		// Token: 0x040027A9 RID: 10153
		public FsmFloat lightIntensity;

		// Token: 0x040027AA RID: 10154
		public bool everyFrame;
	}
}
