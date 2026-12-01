using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008DF RID: 2271
	[Tooltip("Linearly interpolates between 2 vectors.")]
	[ActionCategory(ActionCategory.Vector3)]
	public class Vector3Lerp : FsmStateAction
	{
		// Token: 0x06003A4F RID: 14927 RVA: 0x000F5260 File Offset: 0x000F3460
		public override void Reset()
		{
			this.fromVector = new FsmVector3
			{
				UseVariable = true
			};
			this.toVector = new FsmVector3
			{
				UseVariable = true
			};
			this.storeResult = null;
			this.everyFrame = true;
		}

		// Token: 0x06003A50 RID: 14928 RVA: 0x000F52A4 File Offset: 0x000F34A4
		public override void OnEnter()
		{
			this.DoVector3Lerp();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A51 RID: 14929 RVA: 0x000F52C0 File Offset: 0x000F34C0
		public override void OnUpdate()
		{
			this.DoVector3Lerp();
		}

		// Token: 0x06003A52 RID: 14930 RVA: 0x000F52C8 File Offset: 0x000F34C8
		private void DoVector3Lerp()
		{
			this.storeResult.Value = Vector3.Lerp(this.fromVector.Value, this.toVector.Value, this.amount.Value);
		}

		// Token: 0x040028E1 RID: 10465
		[RequiredField]
		[Tooltip("First Vector.")]
		public FsmVector3 fromVector;

		// Token: 0x040028E2 RID: 10466
		[RequiredField]
		[Tooltip("Second Vector.")]
		public FsmVector3 toVector;

		// Token: 0x040028E3 RID: 10467
		[Tooltip("Interpolate between From Vector and ToVector by this amount. Value is clamped to 0-1 range. 0 = From Vector; 1 = To Vector; 0.5 = half way between.")]
		[RequiredField]
		public FsmFloat amount;

		// Token: 0x040028E4 RID: 10468
		[Tooltip("Store the result in this vector variable.")]
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeResult;

		// Token: 0x040028E5 RID: 10469
		[Tooltip("Repeat every frame. Useful if any of the values are changing.")]
		public bool everyFrame;
	}
}
