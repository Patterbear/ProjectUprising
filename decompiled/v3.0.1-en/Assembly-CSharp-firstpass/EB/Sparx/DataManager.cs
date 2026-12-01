using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200051A RID: 1306
	public class DataManager : Manager
	{
		// Token: 0x06002222 RID: 8738 RVA: 0x0008B554 File Offset: 0x00089754
		public override void Initialize(Config config)
		{
			this._api = new DataAPI(base.Hub.ApiEndPoint);
			this._data = new Dictionary<Id, Data>();
		}

		// Token: 0x06002223 RID: 8739 RVA: 0x0008B578 File Offset: 0x00089778
		public void Reset()
		{
			this._data.Clear();
		}

		// Token: 0x06002224 RID: 8740 RVA: 0x0008B588 File Offset: 0x00089788
		public Data GetData(Id userId)
		{
			Data data;
			if (!this._data.TryGetValue(userId, out data))
			{
				data = new Data(userId);
				this._data.Add(userId, data);
			}
			return data;
		}

		// Token: 0x06002225 RID: 8741 RVA: 0x0008B5C0 File Offset: 0x000897C0
		public void Load(Id userId, string key, Action<string, Data> callback, bool ignoreLoginData)
		{
			if (userId == Id.Offline)
			{
				callback(null, this.GetData(userId));
				return;
			}
			Data data = this.GetData(userId);
			if (userId == base.Hub.LoginManager.LocalUserId && !ignoreLoginData)
			{
				Hashtable hashtable = Dot.Object("ds", base.Hub.LoginManager.LoginData, null);
				if (hashtable != null)
				{
					data.StoreResult(hashtable, true);
					callback(null, data);
					return;
				}
			}
			this._api.Load(userId, key, delegate(string error, Hashtable result)
			{
				if (!string.IsNullOrEmpty(error))
				{
					callback(error, data);
					return;
				}
				bool full = string.IsNullOrEmpty(key);
				data.StoreResult(result, full);
				callback(null, data);
			});
		}

		// Token: 0x06002226 RID: 8742 RVA: 0x0008B694 File Offset: 0x00089894
		public void Save(Id userId, Hashtable obj, Action<string> callback)
		{
			Data data = this.GetData(userId);
			Hashtable hashtable = data.Delta(obj);
			if (hashtable.Count == 0)
			{
				Debug.Log("Nothing to save", new object[0]);
				callback(null);
				return;
			}
			data.StoreResult(obj, false);
			if (base.Hub.State != HubState.Idle && userId != Id.Offline)
			{
				this._api.Save(userId, hashtable, callback);
			}
			else
			{
				callback(string.Empty);
			}
		}

		// Token: 0x0400159C RID: 5532
		private DataAPI _api;

		// Token: 0x0400159D RID: 5533
		private Dictionary<Id, Data> _data;
	}
}
