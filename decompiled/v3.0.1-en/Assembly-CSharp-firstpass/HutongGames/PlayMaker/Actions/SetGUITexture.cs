using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200088E RID: 2190
	[Tooltip("Sets the Texture used by the GUITexture attached to a Game Object.")]
	[ActionCategory(ActionCategory.GUIElement)]
	public class SetGUITexture : FsmStateAction
	{
		// Token: 0x060038EE RID: 14574 RVA: 0x000F019C File Offset: 0x000EE39C
		public override void Reset()
		{
			this.gameObject = null;
			this.texture = null;
		}

		// Token: 0x060038EF RID: 14575 RVA: 0x000F01AC File Offset: 0x000EE3AC
		public override void OnEnter()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null && ownerDefaultTarget.GetComponent<GUITexture>() != null)
			{
				ownerDefaultTarget.GetComponent<GUITexture>().texture = this.texture.Value;
			}
			base.Finish();
		}

		// Token: 0x04002781 RID: 10113
		[CheckForComponent(typeof(GUITexture))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002782 RID: 10114
		public FsmTexture texture;
	}
}
