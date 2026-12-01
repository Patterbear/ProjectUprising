using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000856 RID: 2134
	[ActionCategory(ActionCategory.Time)]
	[Tooltip("Scales time: 1 = normal, 0.5 = half speed, 2 = double speed.")]
	public class ScaleTime : FsmStateAction
	{
		// Token: 0x060037FA RID: 14330 RVA: 0x000ECDA4 File Offset: 0x000EAFA4
		public override void Reset()
		{
			this.timeScale = 1f;
			this.adjustFixedDeltaTime = true;
			this.everyFrame = false;
		}

		// Token: 0x060037FB RID: 14331 RVA: 0x000ECDCC File Offset: 0x000EAFCC
		public override void OnEnter()
		{
			this.DoTimeScale();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060037FC RID: 14332 RVA: 0x000ECDE8 File Offset: 0x000EAFE8
		public override void OnUpdate()
		{
			this.DoTimeScale();
		}

		// Token: 0x060037FD RID: 14333 RVA: 0x000ECDF0 File Offset: 0x000EAFF0
		private void DoTimeScale()
		{
			Time.timeScale = this.timeScale.Value;
			Time.fixedDeltaTime = 0.02f * Time.timeScale;
		}

		// Token: 0x04002680 RID: 9856
		[HasFloatSlider(0f, 4f)]
		[RequiredField]
		[Tooltip("Scales time: 1 = normal, 0.5 = half speed, 2 = double speed.")]
		public FsmFloat timeScale;

		// Token: 0x04002681 RID: 9857
		[Tooltip("Adjust the fixed physics time step to match the time scale.")]
		public FsmBool adjustFixedDeltaTime;

		// Token: 0x04002682 RID: 9858
		[Tooltip("Repeat every frame. Useful when animating the value.")]
		public bool everyFrame;
	}
}
