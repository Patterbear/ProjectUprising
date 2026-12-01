using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000832 RID: 2098
	[Tooltip("Multiplies a Float by Time.deltaTime to use in frame-rate independent operations. E.g., 10 becomes 10 units per second.")]
	[ActionCategory(ActionCategory.Time)]
	public class PerSecond : FsmStateAction
	{
		// Token: 0x06003759 RID: 14169 RVA: 0x000EA8EC File Offset: 0x000E8AEC
		public override void Reset()
		{
			this.floatValue = null;
			this.storeResult = null;
			this.everyFrame = false;
		}

		// Token: 0x0600375A RID: 14170 RVA: 0x000EA904 File Offset: 0x000E8B04
		public override void OnEnter()
		{
			this.DoPerSecond();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600375B RID: 14171 RVA: 0x000EA920 File Offset: 0x000E8B20
		public override void OnUpdate()
		{
			this.DoPerSecond();
		}

		// Token: 0x0600375C RID: 14172 RVA: 0x000EA928 File Offset: 0x000E8B28
		private void DoPerSecond()
		{
			if (this.storeResult == null)
			{
				return;
			}
			this.storeResult.Value = this.floatValue.Value * Time.deltaTime;
		}

		// Token: 0x040025E4 RID: 9700
		[RequiredField]
		public FsmFloat floatValue;

		// Token: 0x040025E5 RID: 9701
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmFloat storeResult;

		// Token: 0x040025E6 RID: 9702
		public bool everyFrame;
	}
}
