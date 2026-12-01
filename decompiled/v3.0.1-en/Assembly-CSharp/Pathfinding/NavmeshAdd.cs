using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x020000AE RID: 174
	public class NavmeshAdd : MonoBehaviour
	{
		// Token: 0x06000668 RID: 1640 RVA: 0x0003D3B4 File Offset: 0x0003B5B4
		private static void Add(NavmeshAdd obj)
		{
			NavmeshAdd.allCuts.Add(obj);
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x0003D3C4 File Offset: 0x0003B5C4
		private static void Remove(NavmeshAdd obj)
		{
			NavmeshAdd.allCuts.Remove(obj);
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x0003D3D4 File Offset: 0x0003B5D4
		public static List<NavmeshAdd> GetAllInRange(Bounds b)
		{
			List<NavmeshAdd> list = ListPool<NavmeshAdd>.Claim();
			for (int i = 0; i < NavmeshAdd.allCuts.Count; i++)
			{
				if (NavmeshAdd.allCuts[i].enabled && NavmeshAdd.Intersects(b, NavmeshAdd.allCuts[i].GetBounds()))
				{
					list.Add(NavmeshAdd.allCuts[i]);
				}
			}
			return list;
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x0003D444 File Offset: 0x0003B644
		private static bool Intersects(Bounds b1, Bounds b2)
		{
			Vector3 min = b1.min;
			Vector3 max = b1.max;
			Vector3 min2 = b2.min;
			Vector3 max2 = b2.max;
			return min.x <= max2.x && max.x >= min2.x && min.z <= max2.z && max.z >= min2.z;
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0003D4C0 File Offset: 0x0003B6C0
		public static List<NavmeshAdd> GetAll()
		{
			return NavmeshAdd.allCuts;
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0003D4C8 File Offset: 0x0003B6C8
		public void Awake()
		{
			NavmeshAdd.Add(this);
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0003D4D0 File Offset: 0x0003B6D0
		public void OnEnable()
		{
			this.tr = base.transform;
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0003D4E0 File Offset: 0x0003B6E0
		public void OnDestroy()
		{
			NavmeshAdd.Remove(this);
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x0003D4E8 File Offset: 0x0003B6E8
		public Vector3 Center
		{
			get
			{
				return this.tr.position + ((!this.useRotation) ? this.center : this.tr.TransformPoint(this.center));
			}
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0003D524 File Offset: 0x0003B724
		[ContextMenu("Rebuild Mesh")]
		public void RebuildMesh()
		{
			if (this.type == NavmeshAdd.MeshType.CustomMesh)
			{
				if (this.mesh == null)
				{
					this.verts = null;
					this.tris = null;
				}
				else
				{
					this.verts = this.mesh.vertices;
					this.tris = this.mesh.triangles;
				}
			}
			else
			{
				if (this.verts == null || this.verts.Length != 4 || this.tris == null || this.tris.Length != 6)
				{
					this.verts = new Vector3[4];
					this.tris = new int[6];
				}
				this.tris[0] = 0;
				this.tris[1] = 1;
				this.tris[2] = 2;
				this.tris[3] = 0;
				this.tris[4] = 2;
				this.tris[5] = 3;
				this.verts[0] = new Vector3(-this.rectangleSize.x * 0.5f, 0f, -this.rectangleSize.y * 0.5f);
				this.verts[1] = new Vector3(this.rectangleSize.x * 0.5f, 0f, -this.rectangleSize.y * 0.5f);
				this.verts[2] = new Vector3(this.rectangleSize.x * 0.5f, 0f, this.rectangleSize.y * 0.5f);
				this.verts[3] = new Vector3(-this.rectangleSize.x * 0.5f, 0f, this.rectangleSize.y * 0.5f);
			}
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0003D700 File Offset: 0x0003B900
		public Bounds GetBounds()
		{
			NavmeshAdd.MeshType meshType = this.type;
			if (meshType != NavmeshAdd.MeshType.Rectangle)
			{
				if (meshType == NavmeshAdd.MeshType.CustomMesh)
				{
					if (!(this.mesh == null))
					{
						Bounds bounds = this.mesh.bounds;
						if (this.useRotation)
						{
							Matrix4x4 matrix4x = Matrix4x4.TRS(this.tr.position, this.tr.rotation, Vector3.one * this.meshScale);
							this.bounds = new Bounds(matrix4x.MultiplyPoint3x4(this.center + bounds.center), Vector3.zero);
							Vector3 max = bounds.max;
							Vector3 min = bounds.min;
							this.bounds.Encapsulate(matrix4x.MultiplyPoint3x4(this.center + new Vector3(max.x, min.y, max.z)));
							this.bounds.Encapsulate(matrix4x.MultiplyPoint3x4(this.center + new Vector3(min.x, min.y, max.z)));
							this.bounds.Encapsulate(matrix4x.MultiplyPoint3x4(this.center + new Vector3(min.x, max.y, min.z)));
							this.bounds.Encapsulate(matrix4x.MultiplyPoint3x4(this.center + new Vector3(max.x, max.y, min.z)));
						}
						else
						{
							Vector3 size = bounds.size * this.meshScale;
							this.bounds = new Bounds(base.transform.position + this.center + bounds.center * this.meshScale, size);
						}
					}
				}
			}
			else if (this.useRotation)
			{
				Matrix4x4 matrix4x2 = Matrix4x4.TRS(this.tr.position, this.tr.rotation, Vector3.one);
				this.bounds = new Bounds(matrix4x2.MultiplyPoint3x4(this.center + new Vector3(-this.rectangleSize.x, 0f, -this.rectangleSize.y) * 0.5f), Vector3.zero);
				this.bounds.Encapsulate(matrix4x2.MultiplyPoint3x4(this.center + new Vector3(this.rectangleSize.x, 0f, -this.rectangleSize.y) * 0.5f));
				this.bounds.Encapsulate(matrix4x2.MultiplyPoint3x4(this.center + new Vector3(this.rectangleSize.x, 0f, this.rectangleSize.y) * 0.5f));
				this.bounds.Encapsulate(matrix4x2.MultiplyPoint3x4(this.center + new Vector3(-this.rectangleSize.x, 0f, this.rectangleSize.y) * 0.5f));
			}
			else
			{
				this.bounds = new Bounds(this.tr.position + this.center, new Vector3(this.rectangleSize.x, 0f, this.rectangleSize.y));
			}
			return this.bounds;
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0003DA94 File Offset: 0x0003BC94
		public void GetMesh(Int3 offset, ref Int3[] vbuffer, out int[] tbuffer)
		{
			if (this.verts == null)
			{
				this.RebuildMesh();
			}
			if (this.verts == null)
			{
				tbuffer = new int[0];
				return;
			}
			if (vbuffer == null || vbuffer.Length < this.verts.Length)
			{
				vbuffer = new Int3[this.verts.Length];
			}
			tbuffer = this.tris;
			if (this.useRotation)
			{
				Matrix4x4 matrix4x = Matrix4x4.TRS(this.tr.position + this.center, this.tr.rotation, this.tr.localScale * this.meshScale);
				for (int i = 0; i < this.verts.Length; i++)
				{
					vbuffer[i] = offset + (Int3)matrix4x.MultiplyPoint3x4(this.verts[i]);
				}
			}
			else
			{
				Vector3 a = this.tr.position + this.center;
				for (int j = 0; j < this.verts.Length; j++)
				{
					vbuffer[j] = offset + (Int3)(a + this.verts[j] * this.meshScale);
				}
			}
		}

		// Token: 0x040004F8 RID: 1272
		private static List<NavmeshAdd> allCuts = new List<NavmeshAdd>();

		// Token: 0x040004F9 RID: 1273
		public NavmeshAdd.MeshType type;

		// Token: 0x040004FA RID: 1274
		public Mesh mesh;

		// Token: 0x040004FB RID: 1275
		private Vector3[] verts;

		// Token: 0x040004FC RID: 1276
		private int[] tris;

		// Token: 0x040004FD RID: 1277
		public Vector2 rectangleSize = new Vector2(1f, 1f);

		// Token: 0x040004FE RID: 1278
		public float meshScale = 1f;

		// Token: 0x040004FF RID: 1279
		public Vector3 center;

		// Token: 0x04000500 RID: 1280
		private Bounds bounds;

		// Token: 0x04000501 RID: 1281
		public bool useRotation;

		// Token: 0x04000502 RID: 1282
		protected Transform tr;

		// Token: 0x04000503 RID: 1283
		public static readonly Color GizmoColor = new Color(0.36862746f, 0.9372549f, 0.14509805f);

		// Token: 0x020000AF RID: 175
		public enum MeshType
		{
			// Token: 0x04000505 RID: 1285
			Rectangle,
			// Token: 0x04000506 RID: 1286
			CustomMesh
		}
	}
}
