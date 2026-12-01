using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200086F RID: 2159
	[Tooltip("Sets the Culling Mask used by the Camera.")]
	[ActionCategory(ActionCategory.Camera)]
	public class SetCameraCullingMask : FsmStateAction
	{
		// Token: 0x06003862 RID: 14434 RVA: 0x000EE610 File Offset: 0x000EC810
		public override void Reset()
		{
			this.gameObject = null;
			this.cullingMask = new FsmInt[0];
			this.invertMask = false;
			this.everyFrame = false;
		}

		// Token: 0x06003863 RID: 14435 RVA: 0x000EE644 File Offset: 0x000EC844
		public override void OnEnter()
		{
			this.DoSetCameraCullingMask();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003864 RID: 14436 RVA: 0x000EE660 File Offset: 0x000EC860
		public override void OnUpdate()
		{
			this.DoSetCameraCullingMask();
		}

		// Token: 0x06003865 RID: 14437 RVA: 0x000EE668 File Offset: 0x000EC868
		private void DoSetCameraCullingMask()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Camera component = ownerDefaultTarget.GetComponent<Camera>();
			if (component == null)
			{
				this.LogError("Missing Camera Component!");
				return;
			}
			component.cullingMask = ActionHelpers.LayerArrayToLayerMask(this.cullingMask, this.invertMask.Value);
		}

		// Token: 0x040026E8 RID: 9960
		[RequiredField]
		[CheckForComponent(typeof(Camera))]
		public FsmOwnerDefault gameObject;

		// Token: 0x040026E9 RID: 9961
		[Tooltip("Cull these layers.")]
		[UIHint(UIHint.Layer)]
		public FsmInt[] cullingMask;

		// Token: 0x040026EA RID: 9962
		[Tooltip("Invert the mask, so you cull all layers except those defined above.")]
		public FsmBool invertMask;

		// Token: 0x040026EB RID: 9963
		public bool everyFrame;
	}
}
