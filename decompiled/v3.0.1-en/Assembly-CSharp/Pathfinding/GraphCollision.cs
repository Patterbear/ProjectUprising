using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200005D RID: 93
	[Serializable]
	public class GraphCollision
	{
		// Token: 0x0600039A RID: 922 RVA: 0x000198E4 File Offset: 0x00017AE4
		public void Initialize(Matrix4x4 matrix, float scale)
		{
			this.up = matrix.MultiplyVector(Vector3.up);
			this.upheight = this.up * this.height;
			this.finalRadius = this.diameter * scale * 0.5f;
			this.finalRaycastRadius = this.thickRaycastDiameter * scale * 0.5f;
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00019944 File Offset: 0x00017B44
		public bool Check(Vector3 position)
		{
			if (!this.collisionCheck)
			{
				return true;
			}
			if (this.use2D)
			{
				ColliderType colliderType = this.type;
				if (colliderType == ColliderType.Sphere)
				{
					return Physics2D.OverlapCircle(position, this.finalRadius, this.mask) == null;
				}
				if (colliderType != ColliderType.Capsule)
				{
					return Physics2D.OverlapPoint(position, this.mask) == null;
				}
				throw new Exception("Capsule mode cannot be used with 2D since capsules don't exist in 2D");
			}
			else
			{
				position += this.up * this.collisionOffset;
				ColliderType colliderType = this.type;
				if (colliderType == ColliderType.Sphere)
				{
					return !Physics.CheckSphere(position, this.finalRadius, this.mask);
				}
				if (colliderType != ColliderType.Capsule)
				{
					switch (this.rayDirection)
					{
					case RayDirection.Up:
						return !Physics.Raycast(position, this.up, this.height, this.mask);
					case RayDirection.Both:
						return !Physics.Raycast(position, this.up, this.height, this.mask) && !Physics.Raycast(position + this.upheight, -this.up, this.height, this.mask);
					}
					return !Physics.Raycast(position + this.upheight, -this.up, this.height, this.mask);
				}
				return !Physics.CheckCapsule(position, position + this.upheight, this.finalRadius, this.mask);
			}
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00019B08 File Offset: 0x00017D08
		public Vector3 CheckHeight(Vector3 position)
		{
			RaycastHit raycastHit;
			bool flag;
			return this.CheckHeight(position, out raycastHit, out flag);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00019B20 File Offset: 0x00017D20
		public Vector3 CheckHeight(Vector3 position, out RaycastHit hit, out bool walkable)
		{
			walkable = true;
			if (!this.heightCheck || this.use2D)
			{
				hit = default(RaycastHit);
				return position;
			}
			if (this.thickRaycast)
			{
				Ray ray = new Ray(position + this.up * this.fromHeight, -this.up);
				if (Physics.SphereCast(ray, this.finalRaycastRadius, out hit, this.fromHeight + 0.005f, this.heightMask))
				{
					return AstarMath.NearestPoint(ray.origin, ray.origin + ray.direction, hit.point);
				}
				if (this.unwalkableWhenNoGround)
				{
					walkable = false;
				}
			}
			else
			{
				if (Physics.Raycast(position + this.up * this.fromHeight, -this.up, out hit, this.fromHeight + 0.005f, this.heightMask))
				{
					return hit.point;
				}
				if (this.unwalkableWhenNoGround)
				{
					walkable = false;
				}
			}
			return position;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00019C40 File Offset: 0x00017E40
		public Vector3 Raycast(Vector3 origin, out RaycastHit hit, out bool walkable)
		{
			walkable = true;
			if (!this.heightCheck || this.use2D)
			{
				hit = default(RaycastHit);
				return origin - this.up * this.fromHeight;
			}
			if (this.thickRaycast)
			{
				Ray ray = new Ray(origin, -this.up);
				if (Physics.SphereCast(ray, this.finalRaycastRadius, out hit, this.fromHeight + 0.005f, this.heightMask))
				{
					return AstarMath.NearestPoint(ray.origin, ray.origin + ray.direction, hit.point);
				}
				if (this.unwalkableWhenNoGround)
				{
					walkable = false;
				}
			}
			else
			{
				if (Physics.Raycast(origin, -this.up, out hit, this.fromHeight + 0.005f, this.heightMask))
				{
					return hit.point;
				}
				if (this.unwalkableWhenNoGround)
				{
					walkable = false;
				}
			}
			return origin - this.up * this.fromHeight;
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00019D60 File Offset: 0x00017F60
		public RaycastHit[] CheckHeightAll(Vector3 position)
		{
			if (!this.heightCheck || this.use2D)
			{
				return new RaycastHit[]
				{
					new RaycastHit
					{
						point = position,
						distance = 0f
					}
				};
			}
			if (this.thickRaycast)
			{
				Debug.LogWarning("Thick raycast cannot be used with CheckHeightAll. Disabling thick raycast...");
				this.thickRaycast = false;
			}
			List<RaycastHit> list = new List<RaycastHit>();
			bool flag = true;
			Vector3 vector = position + this.up * this.fromHeight;
			Vector3 vector2 = Vector3.zero;
			int num = 0;
			for (;;)
			{
				RaycastHit item;
				this.Raycast(vector, out item, out flag);
				if (item.transform == null)
				{
					break;
				}
				if (item.point != vector2 || list.Count == 0)
				{
					vector = item.point - this.up * 0.005f;
					vector2 = item.point;
					num = 0;
					list.Add(item);
				}
				else
				{
					vector -= this.up * 0.001f;
					num++;
					if (num > 10)
					{
						goto Block_5;
					}
				}
			}
			goto IL_166;
			Block_5:
			Debug.LogError(string.Concat(new object[]
			{
				"Infinite Loop when raycasting. Please report this error (arongranberg.com)\n",
				vector,
				" : ",
				vector2
			}));
			IL_166:
			return list.ToArray();
		}

		// Token: 0x040002BD RID: 701
		public const float RaycastErrorMargin = 0.005f;

		// Token: 0x040002BE RID: 702
		public ColliderType type = ColliderType.Capsule;

		// Token: 0x040002BF RID: 703
		public float diameter = 1f;

		// Token: 0x040002C0 RID: 704
		public float height = 2f;

		// Token: 0x040002C1 RID: 705
		public float collisionOffset;

		// Token: 0x040002C2 RID: 706
		public RayDirection rayDirection = RayDirection.Both;

		// Token: 0x040002C3 RID: 707
		public LayerMask mask;

		// Token: 0x040002C4 RID: 708
		public LayerMask heightMask = -1;

		// Token: 0x040002C5 RID: 709
		public float fromHeight = 100f;

		// Token: 0x040002C6 RID: 710
		public bool thickRaycast;

		// Token: 0x040002C7 RID: 711
		public float thickRaycastDiameter = 1f;

		// Token: 0x040002C8 RID: 712
		public Vector3 up;

		// Token: 0x040002C9 RID: 713
		private Vector3 upheight;

		// Token: 0x040002CA RID: 714
		private float finalRadius;

		// Token: 0x040002CB RID: 715
		private float finalRaycastRadius;

		// Token: 0x040002CC RID: 716
		public bool collisionCheck = true;

		// Token: 0x040002CD RID: 717
		public bool heightCheck = true;

		// Token: 0x040002CE RID: 718
		public bool unwalkableWhenNoGround = true;

		// Token: 0x040002CF RID: 719
		public bool use2D;
	}
}
