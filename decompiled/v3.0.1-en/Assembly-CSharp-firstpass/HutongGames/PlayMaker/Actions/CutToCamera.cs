using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200072E RID: 1838
	[ActionCategory(ActionCategory.Camera)]
	[Tooltip("Activates a Camera in the scene.")]
	public class CutToCamera : FsmStateAction
	{
		// Token: 0x0600335D RID: 13149 RVA: 0x000DDA60 File Offset: 0x000DBC60
		public override void Reset()
		{
			this.camera = null;
			this.makeMainCamera = true;
			this.cutBackOnExit = false;
		}

		// Token: 0x0600335E RID: 13150 RVA: 0x000DDA78 File Offset: 0x000DBC78
		public override void OnEnter()
		{
			if (this.camera == null)
			{
				this.LogError("Missing camera!");
				return;
			}
			this.oldCamera = Camera.main;
			CutToCamera.SwitchCamera(Camera.main, this.camera);
			if (this.makeMainCamera)
			{
				this.camera.tag = "MainCamera";
			}
			base.Finish();
		}

		// Token: 0x0600335F RID: 13151 RVA: 0x000DDAE0 File Offset: 0x000DBCE0
		public override void OnExit()
		{
			if (this.cutBackOnExit)
			{
				CutToCamera.SwitchCamera(this.camera, this.oldCamera);
			}
		}

		// Token: 0x06003360 RID: 13152 RVA: 0x000DDB00 File Offset: 0x000DBD00
		private static void SwitchCamera(Camera camera1, Camera camera2)
		{
			if (camera1 != null)
			{
				camera1.enabled = false;
			}
			if (camera2 != null)
			{
				camera2.enabled = true;
			}
		}

		// Token: 0x04002184 RID: 8580
		[RequiredField]
		public Camera camera;

		// Token: 0x04002185 RID: 8581
		public bool makeMainCamera;

		// Token: 0x04002186 RID: 8582
		public bool cutBackOnExit;

		// Token: 0x04002187 RID: 8583
		private Camera oldCamera;
	}
}
