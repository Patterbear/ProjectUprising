using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E7 RID: 2023
	[Tooltip("Get Vector3 Length.")]
	[ActionCategory(ActionCategory.Vector3)]
	public class GetVectorLength : FsmStateAction
	{
		// Token: 0x0600362B RID: 13867 RVA: 0x000E6C00 File Offset: 0x000E4E00
		public override void Reset()
		{
			this.vector3 = null;
			this.storeLength = null;
		}

		// Token: 0x0600362C RID: 13868 RVA: 0x000E6C10 File Offset: 0x000E4E10
		public override void OnEnter()
		{
			this.DoVectorLength();
			base.Finish();
		}

		// Token: 0x0600362D RID: 13869 RVA: 0x000E6C20 File Offset: 0x000E4E20
		private void DoVectorLength()
		{
			if (this.vector3 == null)
			{
				return;
			}
			if (this.storeLength == null)
			{
				return;
			}
			this.storeLength.Value = this.vector3.Value.magnitude;
		}

		// Token: 0x0400248F RID: 9359
		public FsmVector3 vector3;

		// Token: 0x04002490 RID: 9360
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmFloat storeLength;
	}
}
