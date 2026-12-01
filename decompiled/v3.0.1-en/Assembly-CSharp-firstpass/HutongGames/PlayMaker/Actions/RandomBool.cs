using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000846 RID: 2118
	[Tooltip("Sets a Bool Variable to True or False randomly.")]
	[ActionCategory(ActionCategory.Math)]
	public class RandomBool : FsmStateAction
	{
		// Token: 0x060037AC RID: 14252 RVA: 0x000EBCA4 File Offset: 0x000E9EA4
		public override void Reset()
		{
			this.storeResult = null;
		}

		// Token: 0x060037AD RID: 14253 RVA: 0x000EBCB0 File Offset: 0x000E9EB0
		public override void OnEnter()
		{
			this.storeResult.Value = (UnityEngine.Random.Range(0, 100) < 50);
			base.Finish();
		}

		// Token: 0x04002636 RID: 9782
		[UIHint(UIHint.Variable)]
		public FsmBool storeResult;
	}
}
