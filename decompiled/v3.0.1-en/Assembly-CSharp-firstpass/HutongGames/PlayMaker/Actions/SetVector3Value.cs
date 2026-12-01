using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008B9 RID: 2233
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Sets the value of a Vector3 Variable.")]
	public class SetVector3Value : FsmStateAction
	{
		// Token: 0x060039A9 RID: 14761 RVA: 0x000F24F8 File Offset: 0x000F06F8
		public override void Reset()
		{
			this.vector3Variable = null;
			this.vector3Value = null;
			this.everyFrame = false;
		}

		// Token: 0x060039AA RID: 14762 RVA: 0x000F2510 File Offset: 0x000F0710
		public override void OnEnter()
		{
			this.vector3Variable.Value = this.vector3Value.Value;
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039AB RID: 14763 RVA: 0x000F253C File Offset: 0x000F073C
		public override void OnUpdate()
		{
			this.vector3Variable.Value = this.vector3Value.Value;
		}

		// Token: 0x04002817 RID: 10263
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector3Variable;

		// Token: 0x04002818 RID: 10264
		[RequiredField]
		public FsmVector3 vector3Value;

		// Token: 0x04002819 RID: 10265
		public bool everyFrame;
	}
}
