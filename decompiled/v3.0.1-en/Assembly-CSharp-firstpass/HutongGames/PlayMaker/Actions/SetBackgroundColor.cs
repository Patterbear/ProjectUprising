using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200086D RID: 2157
	[Tooltip("Sets the Background Color used by the Camera.")]
	[ActionCategory(ActionCategory.Camera)]
	public class SetBackgroundColor : FsmStateAction
	{
		// Token: 0x06003859 RID: 14425 RVA: 0x000EE4E8 File Offset: 0x000EC6E8
		public override void Reset()
		{
			this.gameObject = null;
			this.backgroundColor = Color.black;
			this.everyFrame = false;
		}

		// Token: 0x0600385A RID: 14426 RVA: 0x000EE508 File Offset: 0x000EC708
		public override void OnEnter()
		{
			this.DoSetBackgroundColor();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600385B RID: 14427 RVA: 0x000EE524 File Offset: 0x000EC724
		public override void OnUpdate()
		{
			this.DoSetBackgroundColor();
		}

		// Token: 0x0600385C RID: 14428 RVA: 0x000EE52C File Offset: 0x000EC72C
		private void DoSetBackgroundColor()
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
			component.backgroundColor = this.backgroundColor.Value;
		}

		// Token: 0x040026E2 RID: 9954
		[CheckForComponent(typeof(Camera))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040026E3 RID: 9955
		[RequiredField]
		public FsmColor backgroundColor;

		// Token: 0x040026E4 RID: 9956
		public bool everyFrame;
	}
}
