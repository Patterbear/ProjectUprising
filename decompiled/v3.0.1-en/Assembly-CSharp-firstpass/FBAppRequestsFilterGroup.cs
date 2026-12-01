using System;
using System.Collections.Generic;

// Token: 0x02000322 RID: 802
public sealed class FBAppRequestsFilterGroup : Dictionary<string, object>
{
	// Token: 0x060012B8 RID: 4792 RVA: 0x0004DFA8 File Offset: 0x0004C1A8
	public FBAppRequestsFilterGroup(string name, List<string> user_ids)
	{
		this["name"] = name;
		this["user_ids"] = user_ids;
	}
}
