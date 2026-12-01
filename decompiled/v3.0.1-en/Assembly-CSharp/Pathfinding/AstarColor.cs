using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000048 RID: 72
	[Serializable]
	public class AstarColor
	{
		// Token: 0x06000344 RID: 836 RVA: 0x00018618 File Offset: 0x00016818
		public AstarColor()
		{
			this._NodeConnection = new Color(1f, 1f, 1f, 0.9f);
			this._UnwalkableNode = new Color(1f, 0f, 0f, 0.5f);
			this._BoundsHandles = new Color(0.29f, 0.454f, 0.741f, 0.9f);
			this._ConnectionLowLerp = new Color(0f, 1f, 0f, 0.5f);
			this._ConnectionHighLerp = new Color(1f, 0f, 0f, 0.5f);
			this._MeshEdgeColor = new Color(0f, 0f, 0f, 0.5f);
			this._MeshColor = new Color(0.125f, 0.686f, 0f, 0.19f);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x000187E4 File Offset: 0x000169E4
		public static Color GetAreaColor(uint area)
		{
			if (AstarColor.AreaColors == null || (ulong)area >= (ulong)((long)AstarColor.AreaColors.Length))
			{
				return AstarMath.IntToColor((int)area, 1f);
			}
			return AstarColor.AreaColors[(int)area];
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0001881C File Offset: 0x00016A1C
		public void OnEnable()
		{
			AstarColor.NodeConnection = this._NodeConnection;
			AstarColor.UnwalkableNode = this._UnwalkableNode;
			AstarColor.BoundsHandles = this._BoundsHandles;
			AstarColor.ConnectionLowLerp = this._ConnectionLowLerp;
			AstarColor.ConnectionHighLerp = this._ConnectionHighLerp;
			AstarColor.MeshEdgeColor = this._MeshEdgeColor;
			AstarColor.MeshColor = this._MeshColor;
			AstarColor.AreaColors = this._AreaColors;
		}

		// Token: 0x04000242 RID: 578
		public Color _NodeConnection;

		// Token: 0x04000243 RID: 579
		public Color _UnwalkableNode;

		// Token: 0x04000244 RID: 580
		public Color _BoundsHandles;

		// Token: 0x04000245 RID: 581
		public Color _ConnectionLowLerp;

		// Token: 0x04000246 RID: 582
		public Color _ConnectionHighLerp;

		// Token: 0x04000247 RID: 583
		public Color _MeshEdgeColor;

		// Token: 0x04000248 RID: 584
		public Color _MeshColor;

		// Token: 0x04000249 RID: 585
		public Color[] _AreaColors;

		// Token: 0x0400024A RID: 586
		public static Color NodeConnection = new Color(1f, 1f, 1f, 0.9f);

		// Token: 0x0400024B RID: 587
		public static Color UnwalkableNode = new Color(1f, 0f, 0f, 0.5f);

		// Token: 0x0400024C RID: 588
		public static Color BoundsHandles = new Color(0.29f, 0.454f, 0.741f, 0.9f);

		// Token: 0x0400024D RID: 589
		public static Color ConnectionLowLerp = new Color(0f, 1f, 0f, 0.5f);

		// Token: 0x0400024E RID: 590
		public static Color ConnectionHighLerp = new Color(1f, 0f, 0f, 0.5f);

		// Token: 0x0400024F RID: 591
		public static Color MeshEdgeColor = new Color(0f, 0f, 0f, 0.5f);

		// Token: 0x04000250 RID: 592
		public static Color MeshColor = new Color(0f, 0f, 0f, 0.5f);

		// Token: 0x04000251 RID: 593
		private static Color[] AreaColors;
	}
}
