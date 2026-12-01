using System;
using System.Collections.Generic;

// Token: 0x020001CA RID: 458
public class AISharedKnowledge
{
	// Token: 0x17000235 RID: 565
	// (get) Token: 0x06000FE8 RID: 4072 RVA: 0x00082E10 File Offset: 0x00081010
	public static AISharedKnowledge Instance
	{
		get
		{
			if (AISharedKnowledge._instance == null)
			{
				AISharedKnowledge._instance = new AISharedKnowledge();
			}
			return AISharedKnowledge._instance;
		}
	}

	// Token: 0x04000C91 RID: 3217
	private static AISharedKnowledge _instance;

	// Token: 0x04000C92 RID: 3218
	private Dictionary<PlayerController, RangedSlotSystem> _playerRangedSlots;
}
