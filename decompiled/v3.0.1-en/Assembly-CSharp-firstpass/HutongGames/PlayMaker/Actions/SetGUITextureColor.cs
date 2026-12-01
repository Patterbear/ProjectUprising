using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000890 RID: 2192
	[ActionCategory(ActionCategory.GUIElement)]
	[Tooltip("Sets the Color of the GUITexture attached to a Game Object.")]
	public class SetGUITextureColor : FsmStateAction
	{
		// Token: 0x060038F6 RID: 14582 RVA: 0x000F02D0 File Offset: 0x000EE4D0
		public override void Reset()
		{
			this.gameObject = null;
			this.color = Color.white;
			this.everyFrame = false;
		}

		// Token: 0x060038F7 RID: 14583 RVA: 0x000F02F0 File Offset: 0x000EE4F0
		public override void OnEnter()
		{
			this.DoSetGUITextureColor();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060038F8 RID: 14584 RVA: 0x000F030C File Offset: 0x000EE50C
		public override void OnUpdate()
		{
			this.DoSetGUITextureColor();
		}

		// Token: 0x060038F9 RID: 14585 RVA: 0x000F0314 File Offset: 0x000EE514
		private void DoSetGUITextureColor()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null && ownerDefaultTarget.GetComponent<GUITexture>() != null)
			{
				ownerDefaultTarget.GetComponent<GUITexture>().color = this.color.Value;
			}
		}

		// Token: 0x04002786 RID: 10118
		[CheckForComponent(typeof(GUITexture))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002787 RID: 10119
		[RequiredField]
		public FsmColor color;

		// Token: 0x04002788 RID: 10120
		public bool everyFrame;
	}
}
