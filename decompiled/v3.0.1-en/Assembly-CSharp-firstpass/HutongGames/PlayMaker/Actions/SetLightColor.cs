using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200089A RID: 2202
	[ActionCategory(ActionCategory.Lights)]
	[Tooltip("Sets the Color of a Light.")]
	public class SetLightColor : FsmStateAction
	{
		// Token: 0x06003920 RID: 14624 RVA: 0x000F07E4 File Offset: 0x000EE9E4
		public override void Reset()
		{
			this.gameObject = null;
			this.lightColor = Color.white;
			this.everyFrame = false;
		}

		// Token: 0x06003921 RID: 14625 RVA: 0x000F0804 File Offset: 0x000EEA04
		public override void OnEnter()
		{
			this.DoSetLightColor();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003922 RID: 14626 RVA: 0x000F0820 File Offset: 0x000EEA20
		public override void OnUpdate()
		{
			this.DoSetLightColor();
		}

		// Token: 0x06003923 RID: 14627 RVA: 0x000F0828 File Offset: 0x000EEA28
		private void DoSetLightColor()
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
			component.color = this.lightColor.Value;
		}

		// Token: 0x040027A1 RID: 10145
		[CheckForComponent(typeof(Light))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040027A2 RID: 10146
		[RequiredField]
		public FsmColor lightColor;

		// Token: 0x040027A3 RID: 10147
		public bool everyFrame;
	}
}
