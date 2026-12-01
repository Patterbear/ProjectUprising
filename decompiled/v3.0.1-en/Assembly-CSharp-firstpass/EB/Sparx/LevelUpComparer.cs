using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200054D RID: 1357
	public class LevelUpComparer : IComparer<LevelUpNode>
	{
		// Token: 0x06002410 RID: 9232 RVA: 0x00094D2C File Offset: 0x00092F2C
		public int Compare(LevelUpNode a, LevelUpNode b)
		{
			if (a.NewLevel > b.NewLevel)
			{
				return 1;
			}
			if (a.NewLevel < b.NewLevel)
			{
				return -1;
			}
			return 0;
		}
	}
}
