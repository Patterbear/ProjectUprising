using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008B3 RID: 2227
	[ActionCategory(ActionCategory.Lights)]
	[Tooltip("Sets the strength of the shadows cast by a Light.")]
	public class SetShadowStrength : FsmStateAction
	{
		// Token: 0x0600398E RID: 14734 RVA: 0x000F1FCC File Offset: 0x000F01CC
		public override void Reset()
		{
			this.gameObject = null;
			this.shadowStrength = 0.8f;
			this.everyFrame = false;
		}

		// Token: 0x0600398F RID: 14735 RVA: 0x000F1FEC File Offset: 0x000F01EC
		public override void OnEnter()
		{
			this.DoSetShadowStrength();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003990 RID: 14736 RVA: 0x000F2008 File Offset: 0x000F0208
		public override void OnUpdate()
		{
			this.DoSetShadowStrength();
		}

		// Token: 0x06003991 RID: 14737 RVA: 0x000F2010 File Offset: 0x000F0210
		private void DoSetShadowStrength()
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
			component.shadowStrength = this.shadowStrength.Value;
		}

		// Token: 0x04002801 RID: 10241
		[RequiredField]
		[CheckForComponent(typeof(Light))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002802 RID: 10242
		public FsmFloat shadowStrength;

		// Token: 0x04002803 RID: 10243
		public bool everyFrame;
	}
}
