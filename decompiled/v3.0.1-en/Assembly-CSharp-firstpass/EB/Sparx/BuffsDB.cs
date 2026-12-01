using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000511 RID: 1297
	public class BuffsDB
	{
		// Token: 0x060021AC RID: 8620 RVA: 0x00089014 File Offset: 0x00087214
		public BuffsDB(Hashtable data = null)
		{
			this.globalBuffs = new BuffsDict();
			this.userBuffs = new BuffsDict();
			if (data != null)
			{
				Hashtable hashtable = Dot.Object("globalBuffs", data, null);
				if (hashtable != null)
				{
					foreach (object obj in hashtable)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						Buff buff = new Buff(dictionaryEntry.Value as Hashtable, Buff.Scope.Global, dictionaryEntry.Key.ToString());
						buff.id = dictionaryEntry.Key.ToString();
						this.userBuffs[buff.id] = buff;
					}
				}
				Hashtable hashtable2 = Dot.Object("userBuffs", data, null);
				if (hashtable2 != null)
				{
					foreach (object obj2 in hashtable2)
					{
						DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
						Buff buff2 = new Buff(dictionaryEntry2.Value as Hashtable, Buff.Scope.User, dictionaryEntry2.Key.ToString());
						buff2.id = dictionaryEntry2.Key.ToString();
						this.userBuffs[buff2.id] = buff2;
					}
				}
			}
		}

		// Token: 0x060021AD RID: 8621 RVA: 0x000891AC File Offset: 0x000873AC
		public Buff GetBuffDetails(string id)
		{
			Buff buff = null;
			this.globalBuffs.TryGetValue(id, out buff);
			if (buff != null)
			{
				return buff;
			}
			this.userBuffs.TryGetValue(id, out buff);
			return buff;
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x060021AE RID: 8622 RVA: 0x000891E4 File Offset: 0x000873E4
		// (set) Token: 0x060021AF RID: 8623 RVA: 0x000891EC File Offset: 0x000873EC
		public BuffsDict globalBuffs { get; private set; }

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x060021B0 RID: 8624 RVA: 0x000891F8 File Offset: 0x000873F8
		// (set) Token: 0x060021B1 RID: 8625 RVA: 0x00089200 File Offset: 0x00087400
		public BuffsDict userBuffs { get; private set; }
	}
}
