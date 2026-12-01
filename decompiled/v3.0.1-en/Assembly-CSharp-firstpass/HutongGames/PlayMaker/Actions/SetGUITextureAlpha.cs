using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200088F RID: 2191
	[ActionCategory(ActionCategory.GUIElement)]
	[Tooltip("Sets the Alpha of the GUITexture attached to a Game Object. Useful for fading GUI elements in/out.")]
	public class SetGUITextureAlpha : FsmStateAction
	{
		// Token: 0x060038F1 RID: 14577 RVA: 0x000F020C File Offset: 0x000EE40C
		public override void Reset()
		{
			this.gameObject = null;
			this.alpha = 1f;
			this.everyFrame = false;
		}

		// Token: 0x060038F2 RID: 14578 RVA: 0x000F022C File Offset: 0x000EE42C
		public override void OnEnter()
		{
			this.DoGUITextureAlpha();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060038F3 RID: 14579 RVA: 0x000F0248 File Offset: 0x000EE448
		public override void OnUpdate()
		{
			this.DoGUITextureAlpha();
		}

		// Token: 0x060038F4 RID: 14580 RVA: 0x000F0250 File Offset: 0x000EE450
		private void DoGUITextureAlpha()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null && ownerDefaultTarget.GetComponent<GUITexture>() != null)
			{
				Color color = ownerDefaultTarget.GetComponent<GUITexture>().color;
				ownerDefaultTarget.GetComponent<GUITexture>().color = new Color(color.r, color.g, color.b, this.alpha.Value);
			}
		}

		// Token: 0x04002783 RID: 10115
		[RequiredField]
		[CheckForComponent(typeof(GUITexture))]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002784 RID: 10116
		[RequiredField]
		public FsmFloat alpha;

		// Token: 0x04002785 RID: 10117
		public bool everyFrame;
	}
}
