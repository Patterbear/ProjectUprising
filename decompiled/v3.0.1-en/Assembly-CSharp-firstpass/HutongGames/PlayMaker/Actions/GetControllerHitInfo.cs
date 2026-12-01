using System;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007A2 RID: 1954
	[Tooltip("Gets info on the last Character Controller collision and store in variables.")]
	[ActionCategory(ActionCategory.Character)]
	public class GetControllerHitInfo : FsmStateAction
	{
		// Token: 0x06003502 RID: 13570 RVA: 0x000E3504 File Offset: 0x000E1704
		public override void Reset()
		{
			this.gameObjectHit = null;
			this.contactPoint = null;
			this.contactNormal = null;
			this.moveDirection = null;
			this.moveLength = null;
			this.physicsMaterialName = null;
		}

		// Token: 0x06003503 RID: 13571 RVA: 0x000E353C File Offset: 0x000E173C
		private void StoreTriggerInfo()
		{
			if (base.Fsm.ControllerCollider == null)
			{
				return;
			}
			this.gameObjectHit.Value = base.Fsm.ControllerCollider.gameObject;
			this.contactPoint.Value = base.Fsm.ControllerCollider.point;
			this.contactNormal.Value = base.Fsm.ControllerCollider.normal;
			this.moveDirection.Value = base.Fsm.ControllerCollider.moveDirection;
			this.moveLength.Value = base.Fsm.ControllerCollider.moveLength;
			this.physicsMaterialName.Value = base.Fsm.ControllerCollider.collider.material.name;
		}

		// Token: 0x06003504 RID: 13572 RVA: 0x000E3608 File Offset: 0x000E1808
		public override void OnEnter()
		{
			this.StoreTriggerInfo();
			base.Finish();
		}

		// Token: 0x06003505 RID: 13573 RVA: 0x000E3618 File Offset: 0x000E1818
		public override string ErrorCheck()
		{
			return ActionHelpers.CheckOwnerPhysicsSetup(base.Owner);
		}

		// Token: 0x0400234A RID: 9034
		[UIHint(UIHint.Variable)]
		public FsmGameObject gameObjectHit;

		// Token: 0x0400234B RID: 9035
		[UIHint(UIHint.Variable)]
		public FsmVector3 contactPoint;

		// Token: 0x0400234C RID: 9036
		[UIHint(UIHint.Variable)]
		public FsmVector3 contactNormal;

		// Token: 0x0400234D RID: 9037
		[UIHint(UIHint.Variable)]
		public FsmVector3 moveDirection;

		// Token: 0x0400234E RID: 9038
		[UIHint(UIHint.Variable)]
		public FsmFloat moveLength;

		// Token: 0x0400234F RID: 9039
		[Tooltip("Useful for triggering different effects. Audio, particles...")]
		[UIHint(UIHint.Variable)]
		public FsmString physicsMaterialName;
	}
}
