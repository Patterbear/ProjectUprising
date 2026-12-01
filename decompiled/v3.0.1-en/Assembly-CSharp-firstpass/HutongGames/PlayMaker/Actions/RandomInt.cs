using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000849 RID: 2121
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Sets an Integer Variable to a random value between Min/Max.")]
	public class RandomInt : FsmStateAction
	{
		// Token: 0x060037B7 RID: 14263 RVA: 0x000EBE94 File Offset: 0x000EA094
		public override void Reset()
		{
			this.min = 0;
			this.max = 100;
			this.storeResult = null;
			this.inclusiveMax = false;
		}

		// Token: 0x060037B8 RID: 14264 RVA: 0x000EBEC0 File Offset: 0x000EA0C0
		public override void OnEnter()
		{
			this.storeResult.Value = ((!this.inclusiveMax) ? UnityEngine.Random.Range(this.min.Value, this.max.Value) : UnityEngine.Random.Range(this.min.Value, this.max.Value + 1));
			base.Finish();
		}

		// Token: 0x0400263F RID: 9791
		[RequiredField]
		public FsmInt min;

		// Token: 0x04002640 RID: 9792
		[RequiredField]
		public FsmInt max;

		// Token: 0x04002641 RID: 9793
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmInt storeResult;

		// Token: 0x04002642 RID: 9794
		[Tooltip("Should the Max value be included in the possible results?")]
		public bool inclusiveMax;
	}
}
