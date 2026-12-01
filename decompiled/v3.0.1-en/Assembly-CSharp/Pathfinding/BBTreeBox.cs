using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200007A RID: 122
	public class BBTreeBox
	{
		// Token: 0x06000517 RID: 1303 RVA: 0x0002C760 File Offset: 0x0002A960
		public BBTreeBox(BBTree tree, MeshNode node)
		{
			this.node = node;
			Vector3 vector = (Vector3)node.GetVertex(0);
			Vector2 vector2 = new Vector2(vector.x, vector.z);
			Vector2 vector3 = vector2;
			for (int i = 1; i < node.GetVertexCount(); i++)
			{
				Vector3 vector4 = (Vector3)node.GetVertex(i);
				vector2.x = Mathf.Min(vector2.x, vector4.x);
				vector2.y = Mathf.Min(vector2.y, vector4.z);
				vector3.x = Mathf.Max(vector3.x, vector4.x);
				vector3.y = Mathf.Max(vector3.y, vector4.z);
			}
			this.rect = Rect.MinMaxRect(vector2.x, vector2.y, vector3.x, vector3.y);
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0002C854 File Offset: 0x0002AA54
		public bool Contains(Vector3 p)
		{
			return this.rect.Contains(p);
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0002C864 File Offset: 0x0002AA64
		public void WriteChildren(int level)
		{
			for (int i = 0; i < level; i++)
			{
				Console.Write("  ");
			}
			if (this.node != null)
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

		// Token: 0x040003B9 RID: 953
		public Rect rect;

		// Token: 0x040003BA RID: 954
		public MeshNode node;

		// Token: 0x040003BB RID: 955
		public BBTreeBox c1;

		// Token: 0x040003BC RID: 956
		public BBTreeBox c2;
	}
}
