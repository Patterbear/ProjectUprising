using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008BA RID: 2234
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Sets the XYZ channels of a Vector3 Variable. To leave any channel unchanged, set variable to 'None'.")]
	public class SetVector3XYZ : FsmStateAction
	{
		// Token: 0x060039AD RID: 14765 RVA: 0x000F255C File Offset: 0x000F075C
		public override void Reset()
		{
			this.vector3Variable = null;
			this.vector3Value = null;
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

		// Token: 0x060039AE RID: 14766 RVA: 0x000F25BC File Offset: 0x000F07BC
		public override void OnEnter()
		{
			this.DoSetVector3XYZ();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060039AF RID: 14767 RVA: 0x000F25D8 File Offset: 0x000F07D8
		public override void OnUpdate()
		{
			this.DoSetVector3XYZ();
		}

		// Token: 0x060039B0 RID: 14768 RVA: 0x000F25E0 File Offset: 0x000F07E0
		private void DoSetVector3XYZ()
		{
			if (this.vector3Variable == null)
			{
				return;
			}
			Vector3 value = this.vector3Variable.Value;
			if (!this.vector3Value.IsNone)
			{
				value = this.vector3Value.Value;
			}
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
			this.vector3Variable.Value = value;
		}

		// Token: 0x0400281A RID: 10266
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector3Variable;

		// Token: 0x0400281B RID: 10267
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector3Value;

		// Token: 0x0400281C RID: 10268
		public FsmFloat x;

		// Token: 0x0400281D RID: 10269
		public FsmFloat y;

		// Token: 0x0400281E RID: 10270
		public FsmFloat z;

		// Token: 0x0400281F RID: 10271
		public bool everyFrame;
	}
}
