using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200089E RID: 2206
	[ActionCategory(ActionCategory.Lights)]
	[Tooltip("Sets the Range of a Light.")]
	public class SetLightRange : FsmStateAction
	{
		// Token: 0x06003932 RID: 14642 RVA: 0x000F0A38 File Offset: 0x000EEC38
		public override void Reset()
		{
			this.gameObject = null;
			this.lightRange = 20f;
			this.everyFrame = false;
		}

		// Token: 0x06003933 RID: 14643 RVA: 0x000F0A58 File Offset: 0x000EEC58
		public override void OnEnter()
		{
			this.DoSetLightRange();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003934 RID: 14644 RVA: 0x000F0A74 File Offset: 0x000EEC74
		public override void OnUpdate()
		{
			this.DoSetLightRange();
		}

		// Token: 0x06003935 RID: 14645 RVA: 0x000F0A7C File Offset: 0x000EEC7C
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
			component.range = this.lightRange.Value;
		}

		// Token: 0x040027AB RID: 10155
		[CheckForComponent(typeof(Light))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040027AC RID: 10156
		public FsmFloat lightRange;

		// Token: 0x040027AD RID: 10157
		public bool everyFrame;
	}
}
