using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000848 RID: 2120
	[ActionCategory(ActionCategory.Math)]
	[Tooltip("Sets a Float Variable to a random value between Min/Max.")]
	public class RandomFloat : FsmStateAction
	{
		// Token: 0x060037B4 RID: 14260 RVA: 0x000EBE24 File Offset: 0x000EA024
		public override void Reset()
		{
			this.min = 0f;
			this.max = 1f;
			this.storeResult = null;
		}

		// Token: 0x060037B5 RID: 14261 RVA: 0x000EBE50 File Offset: 0x000EA050
		public override void OnEnter()
		{
			this.storeResult.Value = UnityEngine.Random.Range(this.min.Value, this.max.Value);
			base.Finish();
		}

		// Token: 0x0400263C RID: 9788
		[RequiredField]
		public FsmFloat min;

		// Token: 0x0400263D RID: 9789
		[RequiredField]
		public FsmFloat max;

		// Token: 0x0400263E RID: 9790
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat storeResult;
	}
}
