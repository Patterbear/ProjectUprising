using System;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityPhysics
{
	// Token: 0x0200012A RID: 298
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=117")]
	[TaskCategory("Basic/Physics")]
	[TaskDescription("Casts a sphere against all colliders in the scene. Returns success if a collider was hit.")]
	public class SphereCast : Action
	{
		// Token: 0x06000589 RID: 1417 RVA: 0x000121D4 File Offset: 0x000103D4
		public override TaskStatus OnUpdate()
		{
			Vector3 vector = this.direction.Value;
			Vector3 origin;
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
			RaycastHit raycastHit;
			if (Physics.SphereCast(origin, this.radius.Value, vector, out raycastHit, (this.distance.Value != -1f) ? this.distance.Value : float.PositiveInfinity, this.layerMask))
			{
				this.storeHitObject = raycastHit.collider.gameObject;
				this.storeHitPoint = raycastHit.point;
				this.storeHitNormal = raycastHit.normal;
				this.storeHitDistance = raycastHit.distance;
				return TaskStatus.Success;
			}
			return TaskStatus.Failure;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x000122F8 File Offset: 0x000104F8
		public override void OnReset()
		{
			this.originGameObject = null;
			this.originPosition = Vector3.zero;
			this.radius = 0f;
			this.direction = Vector3.zero;
			this.distance = -1f;
			this.layerMask = -1;
			this.space = Space.Self;
		}

		// Token: 0x04000416 RID: 1046
		[Tooltip("Starts the spherecast at the GameObject's position. If null the originPosition will be used")]
		public SharedGameObject originGameObject;

		// Token: 0x04000417 RID: 1047
		[Tooltip("Starts the sherecast at the position. Only used if originGameObject is null")]
		public SharedVector3 originPosition;

		// Token: 0x04000418 RID: 1048
		[Tooltip("The radius of the spherecast")]
		public SharedFloat radius;

		// Token: 0x04000419 RID: 1049
		[Tooltip("The direction of the spherecast")]
		public SharedVector3 direction;

		// Token: 0x0400041A RID: 1050
		[Tooltip("The length of the spherecast. Set to -1 for infinity")]
		public SharedFloat distance = -1f;

		// Token: 0x0400041B RID: 1051
		[Tooltip("Selectively ignore colliders")]
		public LayerMask layerMask = -1;

		// Token: 0x0400041C RID: 1052
		[Tooltip("Use world or local space. The direction is in world space if no GameObject is specified")]
		public Space space = Space.Self;

		// Token: 0x0400041D RID: 1053
		[Tooltip("Stores the hit object of the spherecast")]
		[SharedRequired]
		public SharedGameObject storeHitObject;

		// Token: 0x0400041E RID: 1054
		[Tooltip("Stores the hit point of the spherecast")]
		[SharedRequired]
		public SharedVector3 storeHitPoint;

		// Token: 0x0400041F RID: 1055
		[SharedRequired]
		[Tooltip("Stores the hit normal of the spherecast")]
		public SharedVector3 storeHitNormal;

		// Token: 0x04000420 RID: 1056
		[SharedRequired]
		[Tooltip("Stores the hit distance of the spherecast")]
		public SharedFloat storeHitDistance;
	}
}
