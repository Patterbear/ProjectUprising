using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008A1 RID: 2209
	[Tooltip("Sets the main camera.")]
	[ActionCategory(ActionCategory.Camera)]
	public class SetMainCamera : FsmStateAction
	{
		// Token: 0x06003940 RID: 14656 RVA: 0x000F0C08 File Offset: 0x000EEE08
		public override void Reset()
		{
			this.gameObject = null;
		}

		// Token: 0x06003941 RID: 14657 RVA: 0x000F0C14 File Offset: 0x000EEE14
		public override void OnEnter()
		{
			if (this.gameObject.Value != null)
			{
				if (Camera.main != null)
				{
					Camera.main.gameObject.tag = "Untagged";
				}
				this.gameObject.Value.tag = "MainCamera";
			}
			base.Finish();
		}

		// Token: 0x040027B3 RID: 10163
		[CheckForComponent(typeof(Camera))]
		[RequiredField]
		[Tooltip("The GameObject to set as the main camera (should have a Camera component).")]
		public FsmGameObject gameObject;
	}
}
