using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007A0 RID: 1952
	[ActionCategory(ActionCategory.UnityObject)]
	[Tooltip("Gets a Component attached to a GameObject and stores it in an Object variable. NOTE: Set the Object variable's Object Type to get a component of that type. E.g., set Object Type to UnityEngine.AudioListener to get the AudioListener component on the camera.")]
	public class GetComponent : FsmStateAction
	{
		// Token: 0x060034FA RID: 13562 RVA: 0x000E3340 File Offset: 0x000E1540
		public override void Reset()
		{
			this.gameObject = null;
			this.storeComponent = null;
			this.everyFrame = false;
		}

		// Token: 0x060034FB RID: 13563 RVA: 0x000E3358 File Offset: 0x000E1558
		public override void OnEnter()
		{
			this.DoGetComponent();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060034FC RID: 13564 RVA: 0x000E3374 File Offset: 0x000E1574
		public override void OnUpdate()
		{
			this.DoGetComponent();
		}

		// Token: 0x060034FD RID: 13565 RVA: 0x000E337C File Offset: 0x000E157C
		private void DoGetComponent()
		{
			if (this.storeComponent == null)
			{
				return;
			}
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			this.storeComponent.Value = ownerDefaultTarget.GetComponent(this.storeComponent.ObjectType);
		}

		// Token: 0x0400233F RID: 9023
		[Tooltip("The GameObject that owns the component.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002340 RID: 9024
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the component in an Object variable.\nNOTE: Set theObject variable's Object Type to get a component of that type. E.g., set Object Type to UnityEngine.AudioListener to get the AudioListener component on the camera.")]
		public FsmObject storeComponent;

		// Token: 0x04002341 RID: 9025
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
