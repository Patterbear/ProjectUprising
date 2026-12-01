using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007D1 RID: 2001
	[Tooltip("Gets info on the last Raycast and store in variables.")]
	[ActionCategory(ActionCategory.Physics)]
	public class GetRaycastHitInfo : FsmStateAction
	{
		// Token: 0x060035CB RID: 13771 RVA: 0x000E5BA8 File Offset: 0x000E3DA8
		public override void Reset()
		{
			this.gameObjectHit = null;
			this.point = null;
			this.normal = null;
			this.distance = null;
			this.everyFrame = false;
		}

		// Token: 0x060035CC RID: 13772 RVA: 0x000E5BD0 File Offset: 0x000E3DD0
		private void StoreRaycastInfo()
		{
			if (base.Fsm.RaycastHitInfo.collider != null)
			{
				this.gameObjectHit.Value = base.Fsm.RaycastHitInfo.collider.gameObject;
				this.point.Value = base.Fsm.RaycastHitInfo.point;
				this.normal.Value = base.Fsm.RaycastHitInfo.normal;
				this.distance.Value = base.Fsm.RaycastHitInfo.distance;
			}
		}

		// Token: 0x060035CD RID: 13773 RVA: 0x000E5C7C File Offset: 0x000E3E7C
		public override void OnEnter()
		{
			this.StoreRaycastInfo();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060035CE RID: 13774 RVA: 0x000E5C98 File Offset: 0x000E3E98
		public override void OnUpdate()
		{
			this.StoreRaycastInfo();
		}

		// Token: 0x04002431 RID: 9265
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the GameObject hit by the last Raycast and store it in a variable.")]
		public FsmGameObject gameObjectHit;

		// Token: 0x04002432 RID: 9266
		[Tooltip("Get the world position of the ray hit point and store it in a variable.")]
		[UIHint(UIHint.Variable)]
		[Title("Hit Point")]
		public FsmVector3 point;

		// Token: 0x04002433 RID: 9267
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the normal at the hit point and store it in a variable.")]
		public FsmVector3 normal;

		// Token: 0x04002434 RID: 9268
		[UIHint(UIHint.Variable)]
		[Tooltip("Get the distance along the ray to the hit point and store it in a variable.")]
		public FsmFloat distance;

		// Token: 0x04002435 RID: 9269
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;
	}
}
