using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008CF RID: 2255
	[ActionCategory(ActionCategory.Device)]
	[Tooltip("Sends events when an object is touched. Optionally filter by a fingerID. NOTE: Uses the MainCamera!")]
	public class TouchObjectEvent : FsmStateAction
	{
		// Token: 0x06003A0A RID: 14858 RVA: 0x000F41D8 File Offset: 0x000F23D8
		public override void Reset()
		{
			this.gameObject = null;
			this.pickDistance = 100f;
			this.fingerId = new FsmInt
			{
				UseVariable = true
			};
			this.touchBegan = null;
			this.touchMoved = null;
			this.touchStationary = null;
			this.touchEnded = null;
			this.touchCanceled = null;
			this.storeFingerId = null;
			this.storeHitPoint = null;
			this.storeHitNormal = null;
		}

		// Token: 0x06003A0B RID: 14859 RVA: 0x000F4248 File Offset: 0x000F2448
		public override void OnUpdate()
		{
			if (Camera.main == null)
			{
				this.LogError("No MainCamera defined!");
				base.Finish();
				return;
			}
			if (Input.touchCount > 0)
			{
				GameObject ownerDefaultTarget = base.Fsm.GetOwnerDefaultTarget(this.gameObject);
				if (ownerDefaultTarget == null)
				{
					return;
				}
				foreach (Touch touch in Input.touches)
				{
					if (this.fingerId.IsNone || touch.fingerId == this.fingerId.Value)
					{
						Vector2 position = touch.position;
						RaycastHit raycastHitInfo;
						Physics.Raycast(Camera.main.ScreenPointToRay(position), out raycastHitInfo, this.pickDistance.Value);
						base.Fsm.RaycastHitInfo = raycastHitInfo;
						if (raycastHitInfo.transform != null && raycastHitInfo.transform.gameObject == ownerDefaultTarget)
						{
							this.storeFingerId.Value = touch.fingerId;
							this.storeHitPoint.Value = raycastHitInfo.point;
							this.storeHitNormal.Value = raycastHitInfo.normal;
							switch (touch.phase)
							{
							case TouchPhase.Began:
								base.Fsm.Event(this.touchBegan);
								return;
							case TouchPhase.Moved:
								base.Fsm.Event(this.touchMoved);
								return;
							case TouchPhase.Stationary:
								base.Fsm.Event(this.touchStationary);
								return;
							case TouchPhase.Ended:
								base.Fsm.Event(this.touchEnded);
								return;
							case TouchPhase.Canceled:
								base.Fsm.Event(this.touchCanceled);
								return;
							}
						}
					}
				}
			}
		}

		// Token: 0x04002897 RID: 10391
		[Tooltip("The Game Object to detect touches on.")]
		[CheckForComponent(typeof(Collider))]
		[RequiredField]
		public FsmOwnerDefault gameObject;

		// Token: 0x04002898 RID: 10392
		[Tooltip("How far from the camera is the Game Object pickable.")]
		[RequiredField]
		public FsmFloat pickDistance;

		// Token: 0x04002899 RID: 10393
		[Tooltip("Only detect touches that match this fingerID, or set to None.")]
		public FsmInt fingerId;

		// Token: 0x0400289A RID: 10394
		[ActionSection("Events")]
		[Tooltip("Event to send on touch began.")]
		public FsmEvent touchBegan;

		// Token: 0x0400289B RID: 10395
		[Tooltip("Event to send on touch moved.")]
		public FsmEvent touchMoved;

		// Token: 0x0400289C RID: 10396
		[Tooltip("Event to send on stationary touch.")]
		public FsmEvent touchStationary;

		// Token: 0x0400289D RID: 10397
		[Tooltip("Event to send on touch ended.")]
		public FsmEvent touchEnded;

		// Token: 0x0400289E RID: 10398
		[Tooltip("Event to send on touch cancel.")]
		public FsmEvent touchCanceled;

		// Token: 0x0400289F RID: 10399
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the fingerId of the touch.")]
		[ActionSection("Store Results")]
		public FsmInt storeFingerId;

		// Token: 0x040028A0 RID: 10400
		[Tooltip("Store the world position where the object was touched.")]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeHitPoint;

		// Token: 0x040028A1 RID: 10401
		[Tooltip("Store the surface normal vector where the object was touched.")]
		[UIHint(UIHint.Variable)]
		public FsmVector3 storeHitNormal;
	}
}
