using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020005AA RID: 1450
	public class SkillTreeLayoutData
	{
		// Token: 0x06002809 RID: 10249 RVA: 0x000A3018 File Offset: 0x000A1218
		public SkillTreeLayoutData(Hashtable data = null)
		{
			if (data == null)
			{
				return;
			}
			this.gridDimensions = Vector2.zero;
			this.gridDimensions.x = (float)Dot.Integer("gridDimensions.x", data, 0);
			this.gridDimensions.y = (float)Dot.Integer("gridDimensions.y", data, 0);
			this.grid = new SkillTreeLayoutTile[(int)this.gridDimensions.x, (int)this.gridDimensions.y];
			ArrayList arrayList = Dot.Array("grid", data, Dot.EmptyArray);
			int num = 0;
			while ((float)num < this.gridDimensions.x)
			{
				ArrayList arrayList2 = (ArrayList)arrayList[num];
				int num2 = 0;
				while ((float)num2 < this.gridDimensions.y)
				{
					this.grid[num, num2] = new SkillTreeLayoutTile((Hashtable)arrayList2[num2]);
					num2++;
				}
				num++;
			}
		}

		// Token: 0x0400189C RID: 6300
		public Vector2 gridDimensions;

		// Token: 0x0400189D RID: 6301
		public SkillTreeLayoutTile[,] grid;
	}
}
