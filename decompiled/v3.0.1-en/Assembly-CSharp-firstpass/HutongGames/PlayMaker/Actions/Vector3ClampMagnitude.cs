using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008DB RID: 2267
	[Tooltip("Clamps the Magnitude of Vector3 Variable.")]
	[ActionCategory(ActionCategory.Vector3)]
	public class Vector3ClampMagnitude : FsmStateAction
	{
		// Token: 0x06003A3E RID: 14910 RVA: 0x000F4E08 File Offset: 0x000F3008
		public override void Reset()
		{
			this.vector3Variable = null;
			this.maxLength = null;
			this.everyFrame = false;
		}

		// Token: 0x06003A3F RID: 14911 RVA: 0x000F4E20 File Offset: 0x000F3020
		public override void OnEnter()
		{
			this.DoVector3ClampMagnitude();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A40 RID: 14912 RVA: 0x000F4E3C File Offset: 0x000F303C
		public override void OnUpdate()
		{
			this.DoVector3ClampMagnitude();
		}

		// Token: 0x06003A41 RID: 14913 RVA: 0x000F4E44 File Offset: 0x000F3044
		private void DoVector3ClampMagnitude()
		{
			this.vector3Variable.Value = Vector3.ClampMagnitude(this.vector3Variable.Value, this.maxLength.Value);
		}

		// Token: 0x040028D0 RID: 10448
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector3 vector3Variable;

		// Token: 0x040028D1 RID: 10449
		[RequiredField]
		public FsmFloat maxLength;

		// Token: 0x040028D2 RID: 10450
		public bool everyFrame;
	}
}
