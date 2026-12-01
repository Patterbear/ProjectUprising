using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020008C7 RID: 2247
	public class TitleManager : AutoRefreshingManager
	{
		// Token: 0x0600432E RID: 17198 RVA: 0x0016042C File Offset: 0x0015E62C
		public TitleManager() : base("title", TitleAPI.TitleAPIVersion)
		{
			this._titleCatalog = new List<TitleData>();
		}

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x0600432F RID: 17199 RVA: 0x0016044C File Offset: 0x0015E64C
		public List<TitleData> TitleCatalog
		{
			get
			{
				return this._titleCatalog;
			}
		}

		// Token: 0x06004330 RID: 17200 RVA: 0x00160454 File Offset: 0x0015E654
		public override void OnData(Hashtable data, Action<bool> callback)
		{
			this._titleCatalog.Clear();
			if (data != null)
			{
				foreach (object obj in data)
				{
					Hashtable data2 = ((DictionaryEntry)obj).Value as Hashtable;
					TitleData item = new TitleData(data2);
					this._titleCatalog.Add(item);
				}
			}
			callback(true);
		}

		// Token: 0x06004331 RID: 17201 RVA: 0x001604F4 File Offset: 0x0015E6F4
		public TitleData FindTitle(string id)
		{
			if (this._titleCatalog != null)
			{
				return this._titleCatalog.Find((TitleData title) => string.Equals(title.Id, id));
			}
			Debug.LogError("Title [" + id + "] doesn't exist in database.", new object[0]);
			return null;
		}

		// Token: 0x06004332 RID: 17202 RVA: 0x00160554 File Offset: 0x0015E754
		public TitleData FindTitleByInternalName(string internalName)
		{
			if (this._titleCatalog != null)
			{
				return this._titleCatalog.Find((TitleData title) => string.Equals(title.InternalName, internalName));
			}
			Debug.LogError("Title internal name [" + internalName + "] doesn't exist in database.", new object[0]);
			return null;
		}

		// Token: 0x0400498E RID: 18830
		private List<TitleData> _titleCatalog;
	}
}
