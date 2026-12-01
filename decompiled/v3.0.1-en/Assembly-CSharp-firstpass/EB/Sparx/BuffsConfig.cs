using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200050C RID: 1292
	public class BuffsConfig
	{
		// Token: 0x06002186 RID: 8582 RVA: 0x00088950 File Offset: 0x00086B50
		public BuffsConfig(Hashtable data = null)
		{
			this.groups = new Dictionary<string, BuffGroup>();
			if (data != null)
			{
				Hashtable hashtable = Dot.Object("groupings", data, null);
				if (hashtable != null)
				{
					foreach (object obj in hashtable)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						BuffGroup value = new BuffGroup(dictionaryEntry.Value as Hashtable);
						this.groups[dictionaryEntry.Key.ToString()] = value;
					}
				}
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06002187 RID: 8583 RVA: 0x00088A0C File Offset: 0x00086C0C
		// (set) Token: 0x06002188 RID: 8584 RVA: 0x00088A14 File Offset: 0x00086C14
		public Dictionary<string, BuffGroup> groups { get; private set; }
	}
}
