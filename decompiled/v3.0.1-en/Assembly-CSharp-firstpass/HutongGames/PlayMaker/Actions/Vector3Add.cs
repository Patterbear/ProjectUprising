using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008D9 RID: 2265
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Adds a value to Vector3 Variable.")]
	public class Vector3Add : FsmStateAction
	{
		// Token: 0x06003A34 RID: 14900 RVA: 0x000F4C30 File Offset: 0x000F2E30
		public override void Reset()
		{
			this.vector3Variable = null;
			this.addVector = new FsmVector3
			{
				UseVariable = true
			};
			this.everyFrame = false;
			this.perSecond = false;
		}

		// Token: 0x06003A35 RID: 14901 RVA: 0x000F4C68 File Offset: 0x000F2E68
		public override void OnEnter()
		{
			this.DoVector3Add();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A36 RID: 14902 RVA: 0x000F4C84 File Offset: 0x000F2E84
		public override void OnUpdate()
		{
			this.DoVector3Add();
		}

		// Token: 0x06003A37 RID: 14903 RVA: 0x000F4C8C File Offset: 0x000F2E8C
		private void DoVector3Add()
		{
			if (this.perSecond)
			{
				this.vector3Variable.Value = this.vector3Variable.Value + this.addVector.Value * Time.deltaTime;
			}
			else
			{
				this.vector3Variable.Value = this.vector3Variable.Value + this.addVector.Value;
			}
		}

		// Token: 0x040028C6 RID: 10438
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector3 vector3Variable;

		// Token: 0x040028C7 RID: 10439
		[RequiredField]
		public FsmVector3 addVector;

		// Token: 0x040028C8 RID: 10440
		public bool everyFrame;

		// Token: 0x040028C9 RID: 10441
		public bool perSecond;
	}
}
