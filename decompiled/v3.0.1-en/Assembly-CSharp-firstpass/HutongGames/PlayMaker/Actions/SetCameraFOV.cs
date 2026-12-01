using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000870 RID: 2160
	[ActionCategory(ActionCategory.Camera)]
	[Tooltip("Sets Field of View used by the Camera.")]
	public class SetCameraFOV : FsmStateAction
	{
		// Token: 0x06003867 RID: 14439 RVA: 0x000EE6D8 File Offset: 0x000EC8D8
		public override void Reset()
		{
			this.gameObject = null;
			this.fieldOfView = 50f;
			this.everyFrame = false;
		}

		// Token: 0x06003868 RID: 14440 RVA: 0x000EE6F8 File Offset: 0x000EC8F8
		public override void OnEnter()
		{
			this.DoSetCameraFOV();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003869 RID: 14441 RVA: 0x000EE714 File Offset: 0x000EC914
		public override void OnUpdate()
		{
			this.DoSetCameraFOV();
		}

		// Token: 0x0600386A RID: 14442 RVA: 0x000EE71C File Offset: 0x000EC91C
		private void DoSetCameraFOV()
		{
			GameObject gameObject = (this.gameObject.OwnerOption != OwnerDefaultOption.UseOwner) ? this.gameObject.GameObject.Value : base.Owner;
			if (gameObject == null)
			{
				return;
			}
			Camera component = gameObject.GetComponent<Camera>();
			if (component == null)
			{
				this.LogError("Missing Camera Component!");
				return;
			}
			component.fieldOfView = this.fieldOfView.Value;
		}

		// Token: 0x040026EC RID: 9964
		[CheckForComponent(typeof(Camera))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040026ED RID: 9965
		[RequiredField]
		public FsmFloat fieldOfView;

		// Token: 0x040026EE RID: 9966
		public bool everyFrame;
	}
}
