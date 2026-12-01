using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200088D RID: 2189
	[ActionCategory(ActionCategory.GUIElement)]
	[Tooltip("Sets the Text used by the GUIText Component attached to a Game Object.")]
	public class SetGUIText : FsmStateAction
	{
		// Token: 0x060038E9 RID: 14569 RVA: 0x000F0100 File Offset: 0x000EE300
		public override void Reset()
		{
			this.gameObject = null;
			this.text = string.Empty;
		}

		// Token: 0x060038EA RID: 14570 RVA: 0x000F011C File Offset: 0x000EE31C
		public override void OnEnter()
		{
			this.DoSetGUIText();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060038EB RID: 14571 RVA: 0x000F0138 File Offset: 0x000EE338
		public override void OnUpdate()
		{
			this.DoSetGUIText();
		}

		// Token: 0x060038EC RID: 14572 RVA: 0x000F0140 File Offset: 0x000EE340
		private void DoSetGUIText()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget != null && ownerDefaultTarget.GetComponent<GUIText>() != null)
			{
				ownerDefaultTarget.GetComponent<GUIText>().text = this.text.Value;
			}
		}

		// Token: 0x0400277E RID: 10110
		[CheckForComponent(typeof(GUIText))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400277F RID: 10111
		public FsmString text;

		// Token: 0x04002780 RID: 10112
		public bool everyFrame;
	}
}
