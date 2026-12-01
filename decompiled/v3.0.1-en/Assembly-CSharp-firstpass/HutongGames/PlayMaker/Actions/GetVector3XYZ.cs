using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007E6 RID: 2022
	[ActionCategory(ActionCategory.Vector3)]
	[Tooltip("Get the XYZ channels of a Vector3 Variable and storew them in Float Variables.")]
	public class GetVector3XYZ : FsmStateAction
	{
		// Token: 0x06003626 RID: 13862 RVA: 0x000E6B18 File Offset: 0x000E4D18
		public override void Reset()
		{
			this.vector3Variable = null;
			this.storeX = null;
			this.storeY = null;
			this.storeZ = null;
			this.everyFrame = false;
		}

		// Token: 0x06003627 RID: 13863 RVA: 0x000E6B40 File Offset: 0x000E4D40
		public override void OnEnter()
		{
			this.DoGetVector3XYZ();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x06003628 RID: 13864 RVA: 0x000E6B5C File Offset: 0x000E4D5C
		public override void OnUpdate()
		{
			this.DoGetVector3XYZ();
		}

		// Token: 0x06003629 RID: 13865 RVA: 0x000E6B64 File Offset: 0x000E4D64
		private void DoGetVector3XYZ()
		{
			if (this.vector3Variable == null)
			{
				return;
			}
			if (this.storeX != null)
			{
				this.storeX.Value = this.vector3Variable.Value.x;
			}
			if (this.storeY != null)
			{
				this.storeY.Value = this.vector3Variable.Value.y;
			}
			if (this.storeZ != null)
			{
				this.storeZ.Value = this.vector3Variable.Value.z;
			}
		}

		// Token: 0x0400248A RID: 9354
		[RequiredField]
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector3Variable;

		// Token: 0x0400248B RID: 9355
		[UIHint(UIHint.Variable)]
		public FsmFloat storeX;

		// Token: 0x0400248C RID: 9356
		[UIHint(UIHint.Variable)]
		public FsmFloat storeY;

		// Token: 0x0400248D RID: 9357
		[UIHint(UIHint.Variable)]
		public FsmFloat storeZ;

		// Token: 0x0400248E RID: 9358
		public bool everyFrame;
	}
}
