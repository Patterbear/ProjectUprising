using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200089B RID: 2203
	[ActionCategory(ActionCategory.Lights)]
	[Tooltip("Sets the Texture projected by a Light.")]
	public class SetLightCookie : FsmStateAction
	{
		// Token: 0x06003925 RID: 14629 RVA: 0x000F088C File Offset: 0x000EEA8C
		public override void Reset()
		{
			this.gameObject = null;
			this.lightCookie = null;
		}

		// Token: 0x06003926 RID: 14630 RVA: 0x000F089C File Offset: 0x000EEA9C
		public override void OnEnter()
		{
			this.DoSetLightRange();
			base.Finish();
		}

		// Token: 0x06003927 RID: 14631 RVA: 0x000F08AC File Offset: 0x000EEAAC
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
			component.cookie = this.lightCookie.Value;
		}

		// Token: 0x040027A4 RID: 10148
		[RequiredField]
		[CheckForComponent(typeof(Light))]
		public FsmOwnerDefault gameObject;

		// Token: 0x040027A5 RID: 10149
		public FsmTexture lightCookie;
	}
}
