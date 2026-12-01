using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020007FD RID: 2045
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Rotates a Game Object so its forward vector points at a Target. The Target can be specified as a GameObject or a world Position. If you specify both, then Position specifies a local offset from the target object's Position.")]
	public class LookAt : FsmStateAction
	{
		// Token: 0x06003689 RID: 13961 RVA: 0x000E7CCC File Offset: 0x000E5ECC
		public override void Reset()
		{
			this.gameObject = null;
			this.targetObject = null;
			this.targetPosition = new FsmVector3
			{
				UseVariable = true
			};
			this.upVector = new FsmVector3
			{
				UseVariable = true
			};
			this.keepVertical = true;
			this.debug = false;
			this.debugLineColor = Color.yellow;
			this.everyFrame = true;
		}

		// Token: 0x0600368A RID: 13962 RVA: 0x000E7D40 File Offset: 0x000E5F40
		public override void OnEnter()
		{
			this.DoLookAt();
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600368B RID: 13963 RVA: 0x000E7D5C File Offset: 0x000E5F5C
		public override void OnLateUpdate()
		{
			this.DoLookAt();
		}

		// Token: 0x0600368C RID: 13964 RVA: 0x000E7D64 File Offset: 0x000E5F64
		private void DoLookAt()
		{
			if (!this.UpdateLookAtPosition())
			{
				return;
			}
			this.go.transform.LookAt(this.lookAtPos, (!this.upVector.IsNone) ? this.upVector.Value : Vector3.up);
			if (this.debug.Value)
			{
				Debug.DrawLine(this.go.transform.position, this.lookAtPos, this.debugLineColor.Value);
			}
		}

		// Token: 0x0600368D RID: 13965 RVA: 0x000E7DF0 File Offset: 0x000E5FF0
		public bool UpdateLookAtPosition()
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
				this.lookAtPos = (this.targetPosition.IsNone ? this.goTarget.transform.position : this.goTarget.transform.TransformPoint(this.targetPosition.Value));
			}
			else
			{
				this.lookAtPos = this.targetPosition.Value;
			}
			this.lookAtPosWithVertical = this.lookAtPos;
			if (this.keepVertical.Value)
			{
				this.lookAtPos.y = this.go.transform.position.y;
			}
			return true;
		}

		// Token: 0x0600368E RID: 13966 RVA: 0x000E7F08 File Offset: 0x000E6108
		public Vector3 GetLookAtPosition()
		{
			return this.lookAtPos;
		}

		// Token: 0x0600368F RID: 13967 RVA: 0x000E7F10 File Offset: 0x000E6110
		public Vector3 GetLookAtPositionWithVertical()
		{
			return this.lookAtPosWithVertical;
		}

		// Token: 0x040024ED RID: 9453
		[Tooltip("The GameObject to rotate.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x040024EE RID: 9454
		[Tooltip("The GameObject to Look At.")]
		public FsmGameObject targetObject;

		// Token: 0x040024EF RID: 9455
		[Tooltip("World position to look at, or local offset from Target Object if specified.")]
		public FsmVector3 targetPosition;

		// Token: 0x040024F0 RID: 9456
		[Tooltip("Rotate the GameObject to point its up direction vector in the direction hinted at by the Up Vector. See Unity Look At docs for more details.")]
		public FsmVector3 upVector;

		// Token: 0x040024F1 RID: 9457
		[Tooltip("Don't rotate vertically.")]
		public FsmBool keepVertical;

		// Token: 0x040024F2 RID: 9458
		[Tooltip("Draw a debug line from the GameObject to the Target.")]
		[Title("Draw Debug Line")]
		public FsmBool debug;

		// Token: 0x040024F3 RID: 9459
		[Tooltip("Color to use for the debug line.")]
		public FsmColor debugLineColor;

		// Token: 0x040024F4 RID: 9460
		[Tooltip("Repeat every frame.")]
		public bool everyFrame = true;

		// Token: 0x040024F5 RID: 9461
		private GameObject go;

		// Token: 0x040024F6 RID: 9462
		private GameObject goTarget;

		// Token: 0x040024F7 RID: 9463
		private Vector3 lookAtPos;

		// Token: 0x040024F8 RID: 9464
		private Vector3 lookAtPosWithVertical;
	}
}
