using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityPhysics2D
{
	// Token: 0x0200012B RID: 299
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=118")]
	[TaskCategory("Basic/Physics2D")]
	[TaskDescription("Casts a circle against all colliders in the scene. Returns success if a collider was hit.")]
	public class Circlecast : Action
	{
		// Token: 0x0600058C RID: 1420 RVA: 0x0001238C File Offset: 0x0001058C
		public override TaskStatus OnUpdate()
		{
			Vector2 vector = this.direction.Value;
			Vector2 origin;
			if (this.originGameObject.Value != null)
			{
				origin = this.originGameObject.Value.transform.position;
				if (this.space == Space.Self)
				{
					vector = this.originGameObject.Value.transform.TransformDirection(this.direction.Value);
				}
			}
			else
			{
				origin = this.originPosition.Value;
			}
			RaycastHit2D raycastHit2D = Physics2D.CircleCast(origin, this.radius.Value, vector, (this.distance.Value != -1f) ? this.distance.Value : float.PositiveInfinity, this.layerMask);
			if (raycastHit2D.collider != null)
			{
				this.storeHitObject.Value = raycastHit2D.collider.gameObject;
				this.storeHitPoint.Value = raycastHit2D.point;
				this.storeHitNormal.Value = raycastHit2D.normal;
				this.storeHitDistance.Value = raycastHit2D.distance;
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x000124C8 File Offset: 0x000106C8
		public override void OnReset()
		{
			this.originGameObject = null;
			this.originPosition = Vector2.zero;
			this.direction = Vector2.zero;
			this.radius = 0f;
			this.distance = -1f;
			this.layerMask = -1;
			this.space = Space.Self;
		}

		// Token: 0x04000421 RID: 1057
		[Tooltip("Starts the circlecast at the GameObject's position. If null the originPosition will be used.")]
		public SharedGameObject originGameObject;

		// Token: 0x04000422 RID: 1058
		[Tooltip("Starts the circlecast at the position. Only used if originGameObject is null.")]
		public SharedVector2 originPosition;

		// Token: 0x04000423 RID: 1059
		[Tooltip("The radius of the circlecast")]
		public SharedFloat radius;

		// Token: 0x04000424 RID: 1060
		[Tooltip("The direction of the circlecast")]
		public SharedVector2 direction;

		// Token: 0x04000425 RID: 1061
		[Tooltip("The length of the ray. Set to -1 for infinity.")]
		public SharedFloat distance = -1f;

		// Token: 0x04000426 RID: 1062
		[Tooltip("Selectively ignore colliders.")]
		public LayerMask layerMask = -1;

		// Token: 0x04000427 RID: 1063
		[Tooltip("Use world or local space. The direction is in world space if no GameObject is specified.")]
		public Space space = Space.Self;

		// Token: 0x04000428 RID: 1064
		[Tooltip("Stores the hit object of the circlecast.")]
		[SharedRequired]
		public SharedGameObject storeHitObject;

		// Token: 0x04000429 RID: 1065
		[Tooltip("Stores the hit point of the circlecast.")]
		[SharedRequired]
		public SharedVector2 storeHitPoint;

		// Token: 0x0400042A RID: 1066
		[Tooltip("Stores the hit normal of the circlecast.")]
		[SharedRequired]
		public SharedVector2 storeHitNormal;

		// Token: 0x0400042B RID: 1067
		[Tooltip("Stores the hit distance of the circlecast.")]
		[SharedRequired]
		public SharedFloat storeHitDistance;
	}
}
