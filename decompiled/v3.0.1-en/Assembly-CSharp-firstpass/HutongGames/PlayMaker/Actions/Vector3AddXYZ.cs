using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008DA RID: 2266
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Adds a XYZ values to Vector3 Variable.")]
	public class Vector3AddXYZ : FsmStateAction
	{
		// Token: 0x06003A39 RID: 14905 RVA: 0x000F4D08 File Offset: 0x000F2F08
		public override void Reset()
		{
			this.vector3Variable = null;
			this.addX = 0f;
			this.addY = 0f;
			this.addZ = 0f;
			this.everyFrame = false;
			this.perSecond = false;
		}

		// Token: 0x06003A3A RID: 14906 RVA: 0x000F4D5C File Offset: 0x000F2F5C
		public override void OnEnter()
		{
			this.DoVector3AddXYZ();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003A3B RID: 14907 RVA: 0x000F4D78 File Offset: 0x000F2F78
		public override void OnUpdate()
		{
			this.DoVector3AddXYZ();
		}

		// Token: 0x06003A3C RID: 14908 RVA: 0x000F4D80 File Offset: 0x000F2F80
		private void DoVector3AddXYZ()
		{
			Vector3 vector = new Vector3(this.addX.Value, this.addY.Value, this.addZ.Value);
			if (this.perSecond)
			{
				this.vector3Variable.Value += vector * Time.deltaTime;
			}
			else
			{
				this.vector3Variable.Value += vector;
			}
		}

		// Token: 0x040028CA RID: 10442
		[UIHint(UIHint.Variable)]
		[RequiredField]
		public FsmVector3 vector3Variable;

		// Token: 0x040028CB RID: 10443
		public FsmFloat addX;

		// Token: 0x040028CC RID: 10444
		public FsmFloat addY;

		// Token: 0x040028CD RID: 10445
		public FsmFloat addZ;

		// Token: 0x040028CE RID: 10446
		public bool everyFrame;

		// Token: 0x040028CF RID: 10447
		public bool perSecond;
	}
}
