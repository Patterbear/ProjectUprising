using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200059F RID: 1439
	public interface ISaveLoadInterface
	{
		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x060027D7 RID: 10199
		string Key { get; }

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x060027D8 RID: 10200
		bool PostLoadSaveRequired { get; }

		// Token: 0x060027D9 RID: 10201
		IEnumerator Save(Id userId, Hashtable data);

		// Token: 0x060027DA RID: 10202
		IEnumerator Load(Id userId, Hashtable data);

		// Token: 0x060027DB RID: 10203
		IEnumerator PostLoad(Id userId);
	}
}
