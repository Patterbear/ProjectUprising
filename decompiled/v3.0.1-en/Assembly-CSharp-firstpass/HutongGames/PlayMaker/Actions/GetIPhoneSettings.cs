using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007B8 RID: 1976
	[Tooltip("Get various iPhone settings.")]
	[ActionCategory(ActionCategory.Device)]
	public class GetIPhoneSettings : FsmStateAction
	{
		// Token: 0x0600356B RID: 13675 RVA: 0x000E4D38 File Offset: 0x000E2F38
		public override void Reset()
		{
			this.getScreenCanDarken = null;
			this.getUniqueIdentifier = null;
			this.getName = null;
			this.getModel = null;
			this.getSystemName = null;
			this.getGeneration = null;
		}

		// Token: 0x0600356C RID: 13676 RVA: 0x000E4D70 File Offset: 0x000E2F70
		public override void OnEnter()
		{
			base.Finish();
		}

		// Token: 0x040023E4 RID: 9188
		[Tooltip("Allows device to fall into 'sleep' state with screen being dim if no touches occurred. Default value is true.")]
		[UIHint(UIHint.Variable)]
		public FsmBool getScreenCanDarken;

		// Token: 0x040023E5 RID: 9189
		[UIHint(UIHint.Variable)]
		[Tooltip("A unique device identifier string. It is guaranteed to be unique for every device (Read Only).")]
		public FsmString getUniqueIdentifier;

		// Token: 0x040023E6 RID: 9190
		[UIHint(UIHint.Variable)]
		[Tooltip("The user defined name of the device (Read Only).")]
		public FsmString getName;

		// Token: 0x040023E7 RID: 9191
		[UIHint(UIHint.Variable)]
		[Tooltip("The model of the device (Read Only).")]
		public FsmString getModel;

		// Token: 0x040023E8 RID: 9192
		[UIHint(UIHint.Variable)]
		[Tooltip("The name of the operating system running on the device (Read Only).")]
		public FsmString getSystemName;

		// Token: 0x040023E9 RID: 9193
		[UIHint(UIHint.Variable)]
		[Tooltip("The generation of the device (Read Only).")]
		public FsmString getGeneration;
	}
}
