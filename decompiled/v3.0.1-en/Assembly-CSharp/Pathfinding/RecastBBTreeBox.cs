using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200007F RID: 127
	public class RecastBBTreeBox
	{
		// Token: 0x06000534 RID: 1332 RVA: 0x0002D990 File Offset: 0x0002BB90
		public RecastBBTreeBox(RecastBBTree tree, RecastMeshObj mesh)
		{
			this.mesh = mesh;
			Vector3 min = mesh.bounds.min;
			Vector3 max = mesh.bounds.max;
			this.rect = Rect.MinMaxRect(min.x, min.z, max.x, max.z);
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0002D9EC File Offset: 0x0002BBEC
		public bool Contains(Vector3 p)
		{
			return this.rect.Contains(p);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0002D9FC File Offset: 0x0002BBFC
		public void WriteChildren(int level)
		{
			for (int i = 0; i < level; i++)
			{
				Console.Write("  ");
			}
			if (this.mesh != null)
			{
				Console.WriteLine("Leaf ");
			}
			else
			{
				Console.WriteLine("Box ");
				this.c1.WriteChildren(level + 1);
				this.c2.WriteChildren(level + 1);
			}
		}

		// Token: 0x040003CC RID: 972
		public Rect rect;

		// Token: 0x040003CD RID: 973
		public RecastMeshObj mesh;

		// Token: 0x040003CE RID: 974
		public RecastBBTreeBox c1;

		// Token: 0x040003CF RID: 975
		public RecastBBTreeBox c2;
	}
}
