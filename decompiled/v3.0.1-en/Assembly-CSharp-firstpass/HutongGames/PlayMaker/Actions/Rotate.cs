using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000851 RID: 2129
	[ActionCategory(ActionCategory.Transform)]
	[Tooltip("Rotates a Game Object around each Axis. Use a Vector3 Variable and/or XYZ components. To leave any axis unchanged, set variable to 'None'.")]
	public class Rotate : FsmStateAction
	{
		// Token: 0x060037D3 RID: 14291 RVA: 0x000EC550 File Offset: 0x000EA750
		public override void Reset()
		{
			this.gameObject = null;
			this.vector = null;
			this.xAngle = new FsmFloat
			{
				UseVariable = true
			};
			this.yAngle = new FsmFloat
			{
				UseVariable = true
			};
			this.zAngle = new FsmFloat
			{
				UseVariable = true
			};
			this.space = Space.Self;
			this.perSecond = false;
			this.everyFrame = true;
			this.lateUpdate = false;
			this.fixedUpdate = false;
		}

		// Token: 0x060037D4 RID: 14292 RVA: 0x000EC5CC File Offset: 0x000EA7CC
		public override void Awake()
		{
			base.Fsm.HandleFixedUpdate = true;
		}

		// Token: 0x060037D5 RID: 14293 RVA: 0x000EC5DC File Offset: 0x000EA7DC
		public override void OnEnter()
		{
			if (!this.everyFrame && !this.lateUpdate && !this.fixedUpdate)
			{
				this.DoRotate();
				base.Finish();
			}
		}

		// Token: 0x060037D6 RID: 14294 RVA: 0x000EC60C File Offset: 0x000EA80C
		public override void OnUpdate()
		{
			if (!this.lateUpdate && !this.fixedUpdate)
			{
				this.DoRotate();
			}
		}

		// Token: 0x060037D7 RID: 14295 RVA: 0x000EC62C File Offset: 0x000EA82C
		public override void OnLateUpdate()
		{
			if (this.lateUpdate)
			{
				this.DoRotate();
			}
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060037D8 RID: 14296 RVA: 0x000EC65C File Offset: 0x000EA85C
		public override void OnFixedUpdate()
		{
			if (this.fixedUpdate)
			{
				this.DoRotate();
			}
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x060037D9 RID: 14297 RVA: 0x000EC68C File Offset: 0x000EA88C
		private void DoRotate()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Vector3 vector = (!this.vector.IsNone) ? this.vector.Value : new Vector3(this.xAngle.Value, this.yAngle.Value, this.zAngle.Value);
			if (!this.xAngle.IsNone)
			{
				vector.x = this.xAngle.Value;
			}
			if (!this.yAngle.IsNone)
			{
				vector.y = this.yAngle.Value;
			}
			if (!this.zAngle.IsNone)
			{
				vector.z = this.zAngle.Value;
			}
			if (!this.perSecond)
			{
				ownerDefaultTarget.transform.Rotate(vector, this.space);
			}
			else
			{
				ownerDefaultTarget.transform.Rotate(vector * Time.deltaTime, this.space);
			}
		}

		// Token: 0x04002661 RID: 9825
		[Tooltip("The game object to rotate.")]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002662 RID: 9826
		[UIHint(UIHint.Variable)]
		[Tooltip("A rotation vector. NOTE: You can override individual axis below.")]
		public FsmVector3 vector;

		// Token: 0x04002663 RID: 9827
		[Tooltip("Rotation around x axis.")]
		public FsmFloat xAngle;

		// Token: 0x04002664 RID: 9828
		[Tooltip("Rotation around y axis.")]
		public FsmFloat yAngle;

		// Token: 0x04002665 RID: 9829
		[Tooltip("Rotation around z axis.")]
		public FsmFloat zAngle;

		// Token: 0x04002666 RID: 9830
		[Tooltip("Rotate in local or world space.")]
		public Space space;

		// Token: 0x04002667 RID: 9831
		[Tooltip("Rotate over one second")]
		public bool perSecond;

		// Token: 0x04002668 RID: 9832
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x04002669 RID: 9833
		[Tooltip("Perform the rotation in LateUpdate. This is useful if you want to override the rotation of objects that are animated or otherwise rotated in Update.")]
		public bool lateUpdate;

		// Token: 0x0400266A RID: 9834
		[Tooltip("Perform the rotation in FixedUpdate. This is useful when working with rigid bodies and physics.")]
		public bool fixedUpdate;
	}
}
