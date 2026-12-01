using System;
using UnityEngine;

namespace Pathfinding.Voxels
{
	// Token: 0x02000088 RID: 136
	public struct ExtraMesh
	{
		// Token: 0x0600056E RID: 1390 RVA: 0x00031E7C File Offset: 0x0003007C
		public ExtraMesh(Vector3[] v, int[] t, Bounds b)
		{
			this.matrix = Matrix4x4.identity;
			this.vertices = v;
			this.triangles = t;
			this.bounds = b;
			this.original = null;
			this.area = 0;
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00031EB8 File Offset: 0x000300B8
		public ExtraMesh(Vector3[] v, int[] t, Bounds b, Matrix4x4 matrix)
		{
			this.matrix = matrix;
			this.vertices = v;
			this.triangles = t;
			this.bounds = b;
			this.original = null;
			this.area = 0;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00031EE8 File Offset: 0x000300E8
		public void RecalculateBounds()
		{
			Bounds bounds = new Bounds(this.matrix.MultiplyPoint3x4(this.vertices[0]), Vector3.zero);
			for (int i = 1; i < this.vertices.Length; i++)
			{
				bounds.Encapsulate(this.matrix.MultiplyPoint3x4(this.vertices[i]));
			}
			this.bounds = bounds;
		}

		// Token: 0x0400040F RID: 1039
		public MeshFilter original;

		// Token: 0x04000410 RID: 1040
		public int area;

		// Token: 0x04000411 RID: 1041
		public Vector3[] vertices;

		// Token: 0x04000412 RID: 1042
		public int[] triangles;

		// Token: 0x04000413 RID: 1043
		public Bounds bounds;

		// Token: 0x04000414 RID: 1044
		public Matrix4x4 matrix;
	}
}
