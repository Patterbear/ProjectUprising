using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007DD RID: 2013
	[Tooltip("Gets system date and time info and stores it in a string variable. An optional format string gives you a lot of control over the formatting (see online docs for format syntax).")]
	[ActionCategory(ActionCategory.Time)]
	public class GetSystemDateTime : FsmStateAction
	{
		// Token: 0x06003602 RID: 13826 RVA: 0x000E6424 File Offset: 0x000E4624
		public override void Reset()
		{
			this.storeString = null;
			this.format = "MM/dd/yyyy HH:mm";
		}

		// Token: 0x06003603 RID: 13827 RVA: 0x000E6440 File Offset: 0x000E4640
		public override void OnEnter()
		{
			this.storeString.Value = DateTime.Now.ToString(this.format.Value);
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003604 RID: 13828 RVA: 0x000E6484 File Offset: 0x000E4684
		public override void OnUpdate()
		{
			this.storeString.Value = DateTime.Now.ToString(this.format.Value);
		}

		// Token: 0x04002462 RID: 9314
		[Tooltip("Store System DateTime as a string.")]
		[UIHint(UIHint.Variable)]
		public FsmString storeString;

		// Token: 0x04002463 RID: 9315
		[Tooltip("Optional format string. E.g., MM/dd/yyyy HH:mm")]
		public FsmString format;

		// Token: 0x04002464 RID: 9316
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
