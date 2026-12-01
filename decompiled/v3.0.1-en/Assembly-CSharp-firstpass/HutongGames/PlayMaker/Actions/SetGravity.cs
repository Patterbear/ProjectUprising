using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000893 RID: 2195
	[Tooltip("Sets the gravity vector, or individual axis.")]
	[ActionCategory(ActionCategory.Physics)]
	public class SetGravity : FsmStateAction
	{
		// Token: 0x06003903 RID: 14595 RVA: 0x000F0430 File Offset: 0x000EE630
		public override void Reset()
		{
			this.vector = null;
			this.x = new FsmFloat
			{
				UseVariable = true
			};
			this.y = new FsmFloat
			{
				UseVariable = true
			};
			this.z = new FsmFloat
			{
				UseVariable = true
			};
			this.everyFrame = false;
		}

		// Token: 0x06003904 RID: 14596 RVA: 0x000F0488 File Offset: 0x000EE688
		public override void OnEnter()
		{
			this.DoSetGravity();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003905 RID: 14597 RVA: 0x000F04A4 File Offset: 0x000EE6A4
		public override void OnUpdate()
		{
			this.DoSetGravity();
		}

		// Token: 0x06003906 RID: 14598 RVA: 0x000F04AC File Offset: 0x000EE6AC
		private void DoSetGravity()
		{
			Vector3 value = this.vector.Value;
			if (!this.x.IsNone)
			{
				value.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				value.y = this.y.Value;
			}
			if (!this.z.IsNone)
			{
				value.z = this.z.Value;
			}
			Physics.gravity = value;
		}

		// Token: 0x0400278E RID: 10126
		public FsmVector3 vector;

		// Token: 0x0400278F RID: 10127
		public FsmFloat x;

		// Token: 0x04002790 RID: 10128
		public FsmFloat y;

		// Token: 0x04002791 RID: 10129
		public FsmFloat z;

		// Token: 0x04002792 RID: 10130
		public bool everyFrame;
	}
}
