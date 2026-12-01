using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000729 RID: 1833
	[Tooltip("Converts a Material variable to an Object variable. Useful if you want to use Set Property (which only works on Object variables).")]
	[ActionCategory(ActionCategory.Convert)]
	public class ConvertMaterialToObject : FsmStateAction
	{
		// Token: 0x06003346 RID: 13126 RVA: 0x000DD61C File Offset: 0x000DB81C
		public override void Reset()
		{
			this.materialVariable = null;
			this.objectVariable = null;
			this.everyFrame = false;
		}

		// Token: 0x06003347 RID: 13127 RVA: 0x000DD634 File Offset: 0x000DB834
		public override void OnEnter()
		{
			this.DoConvertMaterialToObject();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003348 RID: 13128 RVA: 0x000DD650 File Offset: 0x000DB850
		public override void OnUpdate()
		{
			this.DoConvertMaterialToObject();
		}

		// Token: 0x06003349 RID: 13129 RVA: 0x000DD658 File Offset: 0x000DB858
		private void DoConvertMaterialToObject()
		{
			this.objectVariable.Value = this.materialVariable.Value;
		}

		// Token: 0x04002172 RID: 8562
		[UIHint(UIHint.Variable)]
		[RequiredField]
		[Tooltip("The Material variable to convert to an Object.")]
		public FsmMaterial materialVariable;

		// Token: 0x04002173 RID: 8563
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in an Object variable.")]
		[RequiredField]
		public FsmObject objectVariable;

		// Token: 0x04002174 RID: 8564
		[Tooltip("Repeat every frame. Useful if the Material variable is changing.")]
		public bool everyFrame;
	}
}
