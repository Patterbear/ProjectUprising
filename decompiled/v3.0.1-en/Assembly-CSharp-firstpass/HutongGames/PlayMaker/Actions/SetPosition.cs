using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008AB RID: 2219
	[Tooltip("Sets the Position of a Game Object. To leave any axis unchanged, set variable to 'None'.")]
	[ActionCategory(ActionCategory.Transform)]
	public class SetPosition : FsmStateAction
	{
		// Token: 0x06003967 RID: 14695 RVA: 0x000F152C File Offset: 0x000EF72C
		public override void Reset()
		{
			this.gameObject = null;
			this.transformPosition = new FsmGameObject
			{
				UseVariable = true
			};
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
			this.space = Space.Self;
			this.everyFrame = false;
			this.lateUpdate = false;
		}

		// Token: 0x06003968 RID: 14696 RVA: 0x000F15AC File Offset: 0x000EF7AC
		public override void OnEnter()
		{
			if (!this.everyFrame && !this.lateUpdate)
			{
				this.DoSetPosition();
				base.Finish();
			}
		}

		// Token: 0x06003969 RID: 14697 RVA: 0x000F15DC File Offset: 0x000EF7DC
		public override void OnUpdate()
		{
			if (!this.lateUpdate)
			{
				this.DoSetPosition();
			}
		}

		// Token: 0x0600396A RID: 14698 RVA: 0x000F15F0 File Offset: 0x000EF7F0
		public override void OnLateUpdate()
		{
			if (this.lateUpdate)
			{
				this.DoSetPosition();
			}
			if (!this.everyFrame)
			{
				base.Finish();
			}
		}

		// Token: 0x0600396B RID: 14699 RVA: 0x000F1620 File Offset: 0x000EF820
		private void DoSetPosition()
		{
			GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
			if (ownerDefaultTarget == null)
			{
				return;
			}
			Vector3 vector;
			if (this.vector.IsNone)
			{
				vector = ((this.space != Space.World) ? ownerDefaultTarget.transform.localPosition : ownerDefaultTarget.transform.position);
			}
			else
			{
				vector = this.vector.Value;
			}
			if (!this.x.IsNone)
			{
				vector.x = this.x.Value;
			}
			if (!this.y.IsNone)
			{
				vector.y = this.y.Value;
			}
			if (!this.z.IsNone)
			{
				vector.z = this.z.Value;
			}
			if (!this.transformPosition.IsNone && this.transformPosition.Value)
			{
				if (this.space == Space.World || ownerDefaultTarget.transform.parent == null)
				{
					vector = this.transformPosition.Value.transform.position;
				}
				else
				{
					vector = ownerDefaultTarget.transform.parent.InverseTransformPoint(this.transformPosition.Value.transform.position);
				}
			}
			if (this.space == Space.World)
			{
				ownerDefaultTarget.transform.position = vector;
			}
			else
			{
				ownerDefaultTarget.transform.localPosition = vector;
			}
		}

		// Token: 0x040027D6 RID: 10198
		[RequiredField]
		[Tooltip("The GameObject to position.")]
		public FsmOwnerDefault gameObject;

		// Token: 0x040027D7 RID: 10199
		[Tooltip("Use a stored Vector3 position, and/or set individual axis below.")]
		[UIHint(UIHint.Variable)]
		public FsmVector3 vector;

		// Token: 0x040027D8 RID: 10200
		public FsmFloat x;

		// Token: 0x040027D9 RID: 10201
		public FsmFloat y;

		// Token: 0x040027DA RID: 10202
		public FsmFloat z;

		// Token: 0x040027DB RID: 10203
		[Tooltip("Move To a transform position.")]
		public FsmGameObject transformPosition;

		// Token: 0x040027DC RID: 10204
		[Tooltip("Use local or world space.")]
		public Space space;

		// Token: 0x040027DD RID: 10205
		[Tooltip("Repeat every frame.")]
		public bool everyFrame;

		// Token: 0x040027DE RID: 10206
		[Tooltip("Perform in LateUpdate. This is useful if you want to override the position of objects that are animated or otherwise positioned in Update.")]
		public bool lateUpdate;
	}
}
