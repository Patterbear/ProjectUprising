using System;
using UnityEngine;

namespace Pathfinding.RVO
{
	// Token: 0x020000C6 RID: 198
	[AddComponentMenu("Pathfinding/Local Avoidance/Square Obstacle")]
	public class RVOSquareObstacle : RVOObstacle
	{
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x0004400C File Offset: 0x0004220C
		protected override bool StaticObstacle
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x00044010 File Offset: 0x00042210
		protected override bool ExecuteInEditor
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x00044014 File Offset: 0x00042214
		protected override bool LocalCoordinates
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00044018 File Offset: 0x00042218
		protected override bool AreGizmosDirty()
		{
			return false;
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x0004401C File Offset: 0x0004221C
		protected override void CreateObstacles()
		{
			this.size.x = Mathf.Abs(this.size.x);
			this.size.y = Mathf.Abs(this.size.y);
			this.height = Mathf.Abs(this.height);
			Vector3[] array = new Vector3[]
			{
				new Vector3(1f, 0f, -1f),
				new Vector3(1f, 0f, 1f),
				new Vector3(-1f, 0f, 1f),
				new Vector3(-1f, 0f, -1f)
			};
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Scale(new Vector3(this.size.x, 0f, this.size.y));
			}
			base.AddObstacle(array, this.height);
		}

		// Token: 0x040005AD RID: 1453
		public float height = 1f;

		// Token: 0x040005AE RID: 1454
		public Vector2 size = Vector3.one;
	}
}
