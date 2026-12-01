using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000519 RID: 1305
	public class Data
	{
		// Token: 0x06002213 RID: 8723 RVA: 0x0008B2E0 File Offset: 0x000894E0
		public Data(Id id)
		{
			this.userId = id;
			this.data = new Hashtable();
			this.fragments = new Hashtable();
			this.fullFetch = false;
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06002214 RID: 8724 RVA: 0x0008B318 File Offset: 0x00089518
		// (set) Token: 0x06002215 RID: 8725 RVA: 0x0008B320 File Offset: 0x00089520
		public Id userId { get; private set; }

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06002216 RID: 8726 RVA: 0x0008B32C File Offset: 0x0008952C
		// (set) Token: 0x06002217 RID: 8727 RVA: 0x0008B334 File Offset: 0x00089534
		public Hashtable data { get; private set; }

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06002218 RID: 8728 RVA: 0x0008B340 File Offset: 0x00089540
		// (set) Token: 0x06002219 RID: 8729 RVA: 0x0008B348 File Offset: 0x00089548
		public Hashtable fragments { get; private set; }

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x0600221A RID: 8730 RVA: 0x0008B354 File Offset: 0x00089554
		// (set) Token: 0x0600221B RID: 8731 RVA: 0x0008B35C File Offset: 0x0008955C
		public bool fullFetch { get; private set; }

		// Token: 0x0600221C RID: 8732 RVA: 0x0008B368 File Offset: 0x00089568
		public void Load(string key)
		{
			object json = SecurePrefs.GetJSON(key);
			if (json != null && json is Hashtable)
			{
				this.StoreResult((Hashtable)json, true);
			}
		}

		// Token: 0x0600221D RID: 8733 RVA: 0x0008B39C File Offset: 0x0008959C
		public void Save(string key)
		{
			SecurePrefs.SetJSON(key, this.fragments);
		}

		// Token: 0x0600221E RID: 8734 RVA: 0x0008B3AC File Offset: 0x000895AC
		public void StoreResult(Hashtable obj, bool full)
		{
			if (obj == null)
			{
				return;
			}
			if (full)
			{
				this.fullFetch = true;
			}
			foreach (object obj2 in obj)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
				string key = dictionaryEntry.Key.ToString();
				this.data[key] = dictionaryEntry.Value;
				this.fragments[key] = new JSON.Fragment(JSON.Stringify(dictionaryEntry.Value));
			}
		}

		// Token: 0x0600221F RID: 8735 RVA: 0x0008B460 File Offset: 0x00089660
		public Hashtable Delta(Hashtable obj)
		{
			Hashtable hashtable = new Hashtable();
			foreach (object obj2 in obj)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
				object obj3 = this.fragments[dictionaryEntry.Key];
				JSON.Fragment fragment = new JSON.Fragment(JSON.Stringify(dictionaryEntry.Value));
				if (obj3 == null || !this.Equal(obj3, fragment))
				{
					hashtable.Add(dictionaryEntry.Key, fragment);
				}
				else
				{
					Debug.Log("skipping save for key: " + dictionaryEntry.Key, new object[0]);
				}
			}
			return hashtable;
		}

		// Token: 0x06002220 RID: 8736 RVA: 0x0008B538 File Offset: 0x00089738
		private bool Equal(object o1, object o2)
		{
			return JSON.Stringify(o1) == JSON.Stringify(o2);
		}
	}
}
