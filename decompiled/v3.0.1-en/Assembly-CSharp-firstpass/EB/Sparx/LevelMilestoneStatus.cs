using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000551 RID: 1361
	public class LevelMilestoneStatus
	{
		// Token: 0x06002425 RID: 9253 RVA: 0x00095040 File Offset: 0x00093240
		public LevelMilestoneStatus(ArrayList data = null)
		{
			this.milestones = new List<LevelMilestone>();
			if (data != null)
			{
				for (int i = 0; i < data.Count; i++)
				{
					this.milestones.Add(new LevelMilestone((Hashtable)data[i]));
				}
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06002426 RID: 9254 RVA: 0x00095098 File Offset: 0x00093298
		// (set) Token: 0x06002427 RID: 9255 RVA: 0x000950A0 File Offset: 0x000932A0
		public List<LevelMilestone> milestones { get; private set; }
	}
}
