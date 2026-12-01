using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000804 RID: 2052
	[Tooltip("Moves a Game Object towards a Target. Optionally sends an event when successful. The Target can be specified as a Game Object or a world Position. If you specify both, then the Position is used as a local offset from the Object's Position.")]
	[ActionCategory(ActionCategory.Transform)]
	public class MoveTowards : FsmStateAction
	{
		// Token: 0x060036AD RID: 13997 RVA: 0x000E880C File Offset: 0x000E6A0C
		public override void Reset()
		{
			this.gameObject = null;
			this.targetObject = null;
			this.maxSpeed = 10f;
			this.finishDistance = 1f;
			this.finishEvent = null;
		}

		// Token: 0x060036AE RID: 13998 RVA: 0x000E8844 File Offset: 0x000E6A44
		public override void OnUpdate()
		{
			this.DoMoveTowards();
		}

		// Token: 0x060036AF RID: 13999 RVA: 0x000E884C File Offset: 0x000E6A4C
		private void DoMoveTowards()
		{
			if (!this.UpdateTargetPos())
			{
				return;
			}
			this.go.transform.position = Vector3.MoveTowards(this.go.transform.position, this.targetPos, this.maxSpeed.Value * Time.deltaTime);
			float magnitude = (this.go.transform.position - this.targetPos).magnitude;
			if (magnitude < this.finishDistance.Value)
			{
				base.Fsm.Event(this.finishEvent);
				base.Finish();
			}
		}

		// Token: 0x060036B0 RID: 14000 RVA: 0x000E88F0 File Offset: 0x000E6AF0
		public bool UpdateTargetPos()
		{
			this.go = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (this.go == null)
			{
				return false;
			}
			this.goTarget = this.targetObject.Value;
			if (this.goTarget == null && this.targetPosition.IsNone)
			{
				return false;
			}
			if (this.goTarget != null)
			{
				this.targetPos = (this.targetPosition.IsNone ? this.goTarget.transform.position : this.goTarget.transform.TransformPoint(this.targetPosition.Value));
			}
			else
			{
				this.targetPos = this.targetPosition.Value;
			}
			this.targetPosWithVertical = this.targetPos;
			if (this.ignoreVertical.Value)
			{
				this.targetPos.y = this.go.transform.position.y;
			}
			return true;
		}

		// Token: 0x060036B1 RID: 14001 RVA: 0x000E8A08 File Offset: 0x000E6C08
		public Vector3 GetTargetPos()
		{
			return this.targetPos;
		}

		// Token: 0x060036B2 RID: 14002 RVA: 0x000E8A10 File Offset: 0x000E6C10
		public Vector3 GetTargetPosWithVertical()
		{
			return this.targetPosWithVertical;
		}

		// Token: 0x04002529 RID: 9513
		[Tooltip("The GameObject to Move")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x0400252A RID: 9514
		[Tooltip("A target GameObject to move towards. Or use a world Target Position below.")]
		public FsmGameObject targetObject;

		// Token: 0x0400252B RID: 9515
		[Tooltip("A world position if no Target Object. Otherwise used as a local offset from the Target Object.")]
		public FsmVector3 targetPosition;

		// Token: 0x0400252C RID: 9516
		[Tooltip("Ignore any height difference in the target.")]
		public FsmBool ignoreVertical;

		// Token: 0x0400252D RID: 9517
		[Tooltip("The maximum movement speed. HINT: You can make this a variable to change it over time.")]
		[HasFloatSlider(0f, 20f)]
		public FsmFloat maxSpeed;

		// Token: 0x0400252E RID: 9518
		[Tooltip("Distance at which the move is considered finished, and the Finish Event is sent.")]
		[HasFloatSlider(0f, 5f)]
		public FsmFloat finishDistance;

		// Token: 0x0400252F RID: 9519
		[Tooltip("Event to send when the Finish Distance is reached.")]
		public FsmEvent finishEvent;

		// Token: 0x04002530 RID: 9520
		private GameObject go;

		// Token: 0x04002531 RID: 9521
		private GameObject goTarget;

		// Token: 0x04002532 RID: 9522
		private Vector3 targetPos;

		// Token: 0x04002533 RID: 9523
		private Vector3 targetPosWithVertical;
	}
}
