using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200059E RID: 1438
	public class ResourcesManager : SubSystem, Updatable
	{
		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x060027C3 RID: 10179 RVA: 0x000A1D3C File Offset: 0x0009FF3C
		public ResourcesStatus Status
		{
			get
			{
				return this._status;
			}
		}

		// Token: 0x060027C4 RID: 10180 RVA: 0x000A1D44 File Offset: 0x0009FF44
		public ResourcesType GetResource(string typeName)
		{
			return this._status.GetResource(typeName);
		}

		// Token: 0x060027C5 RID: 10181 RVA: 0x000A1D54 File Offset: 0x0009FF54
		public List<Buff> GetBuffs()
		{
			return this.GetBuffs(base.Hub.LoginManager.LocalUserId);
		}

		// Token: 0x060027C6 RID: 10182 RVA: 0x000A1D78 File Offset: 0x0009FF78
		public List<Buff> GetBuffs(Id uid)
		{
			return Hub.Instance.BuffsManager.FindBuffs(uid, "res", null, null);
		}

		// Token: 0x060027C7 RID: 10183 RVA: 0x000A1D9C File Offset: 0x0009FF9C
		public List<Buff> GetBuffsForResource(string typeName)
		{
			return this.GetBuffsForResource(base.Hub.LoginManager.LocalUserId, typeName);
		}

		// Token: 0x060027C8 RID: 10184 RVA: 0x000A1DC0 File Offset: 0x0009FFC0
		public List<Buff> GetBuffsForResource(Id uid, string typeName)
		{
			return Hub.Instance.BuffsManager.FindBuffs(uid, "res", "resType", typeName, null);
		}

		// Token: 0x060027C9 RID: 10185 RVA: 0x000A1DEC File Offset: 0x0009FFEC
		public void Fetch()
		{
			this._api.FetchStatus(new Action<string, Hashtable>(this.OnFetch));
		}

		// Token: 0x060027CA RID: 10186 RVA: 0x000A1E08 File Offset: 0x000A0008
		public long GetAmount(string typeName)
		{
			return this._status.GetAmount(typeName);
		}

		// Token: 0x060027CB RID: 10187 RVA: 0x000A1E18 File Offset: 0x000A0018
		public void DebugAddResource(string typeName, long amount, Action<long> cb)
		{
			this._api.DebugAddResource(typeName, amount, delegate(string err, Hashtable data)
			{
				if (string.IsNullOrEmpty(err) && data != null)
				{
					Hashtable hashtable = Dot.Object("res", data, null);
					if (hashtable != null)
					{
						this.OnResourceData(hashtable);
					}
				}
				if (cb != null)
				{
					cb(this.GetAmount(typeName));
				}
			});
		}

		// Token: 0x060027CC RID: 10188 RVA: 0x000A1E60 File Offset: 0x000A0060
		private void OnFetch(string err, Hashtable data)
		{
			if (string.IsNullOrEmpty(err))
			{
				Hashtable hashtable = Dot.Object("res", data, null);
				if (hashtable != null)
				{
					this.OnResourceData(hashtable);
				}
			}
			else
			{
				Debug.LogError("Error Fetching Resouces: {0}", new object[]
				{
					err
				});
			}
		}

		// Token: 0x060027CD RID: 10189 RVA: 0x000A1EAC File Offset: 0x000A00AC
		private void OnResourceData(Hashtable data)
		{
			this._status = new ResourcesStatus(data);
			if (this.OnResourceChange != null)
			{
				this.OnResourceChange(this._status);
			}
		}

		// Token: 0x060027CE RID: 10190 RVA: 0x000A1EE4 File Offset: 0x000A00E4
		public static void PrintHashTable(string title, Hashtable data)
		{
			Debug.Log(string.Concat(new object[]
			{
				"******[ResourcesManager] ",
				title,
				" data.Count=",
				data.Count
			}), new object[0]);
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				Debug.Log("      Entry: " + dictionaryEntry.Key.ToString() + " : " + dictionaryEntry.Value.ToString(), new object[0]);
			}
		}

		// Token: 0x060027CF RID: 10191 RVA: 0x000A1FB4 File Offset: 0x000A01B4
		public static void UpdateResource(ResourcesStatus status, object update)
		{
			string text = Dot.String("resource", update, string.Empty);
			long num = Dot.Long("balance", update, -1L);
			long num2 = Dot.Long("max", update, -1L);
			int nextAmount = Dot.Integer("nextGrowthAmount", update, -1);
			int num3 = Dot.Integer("nextGrowthTime", update, -1);
			int nextFullGrowthTime = Dot.Integer("nextFullGrowthTime", update, -1);
			int growthInterval = Dot.Integer("growthInterval", update, -1);
			int num4 = Dot.Integer("version", update, 0);
			Hashtable hashtable = Dot.Object("threshold", update, null);
			if (string.IsNullOrEmpty(text))
			{
				Debug.LogError("Invalid resource name ({0})", new object[]
				{
					text
				});
				return;
			}
			foreach (ResourcesType resourcesType in status.Types)
			{
				if (resourcesType.Name == text)
				{
					if (resourcesType.ResVersion > num4)
					{
						break;
					}
					if (num >= 0L)
					{
						resourcesType.Internal_SetAmount(num);
					}
					if (num2 >= 0L)
					{
						resourcesType.Internal_SetMax(num2);
					}
					if (num3 >= 0)
					{
						resourcesType.Internal_SetGrowth(nextAmount, num3, nextFullGrowthTime, growthInterval);
					}
					resourcesType.ResVersion = num4;
					if (hashtable != null)
					{
						int value = Dot.Integer("value", hashtable, -1);
						int index = Dot.Integer("index", hashtable, -1);
						resourcesType.HandleThreshold(index, value);
					}
					break;
				}
			}
		}

		// Token: 0x060027D0 RID: 10192 RVA: 0x000A2150 File Offset: 0x000A0350
		private void OnUpdate(object update)
		{
			ResourcesManager.UpdateResource(this._status, update);
		}

		// Token: 0x060027D1 RID: 10193 RVA: 0x000A2160 File Offset: 0x000A0360
		public override void Initialize(Config config)
		{
			this._api = new ResourcesAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x060027D2 RID: 10194 RVA: 0x000A2178 File Offset: 0x000A0378
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060027D3 RID: 10195 RVA: 0x000A217C File Offset: 0x000A037C
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("res", base.Hub.LoginManager.LoginData, null);
			if (hashtable != null)
			{
				this.OnFetch(null, base.Hub.LoginManager.LoginData);
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x060027D4 RID: 10196 RVA: 0x000A21CC File Offset: 0x000A03CC
		public void Update()
		{
			if (base.State == SubSystemState.Connected && this._status != null)
			{
				bool flag = this._status.Update();
				if (flag && this.OnResourceChange != null)
				{
					this.OnResourceChange(this._status);
				}
			}
		}

		// Token: 0x060027D5 RID: 10197 RVA: 0x000A2220 File Offset: 0x000A0420
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x060027D6 RID: 10198 RVA: 0x000A2224 File Offset: 0x000A0424
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (ResourcesManager.<>f__switch$map26 == null)
				{
					ResourcesManager.<>f__switch$map26 = new Dictionary<string, int>(2)
					{
						{
							"update",
							0
						},
						{
							"sync",
							1
						}
					};
				}
				int num;
				if (ResourcesManager.<>f__switch$map26.TryGetValue(text, out num))
				{
					if (num != 0)
					{
						if (num == 1)
						{
							this._api.FetchStatus(new Action<string, Hashtable>(this.OnFetch));
						}
					}
					else
					{
						ArrayList arrayList = payload as ArrayList;
						if (arrayList != null)
						{
							foreach (object update in arrayList)
							{
								this.OnUpdate(update);
							}
						}
						else
						{
							this.OnUpdate(payload);
						}
						if (this.OnResourceChange != null)
						{
							this.OnResourceChange(this._status);
						}
					}
				}
			}
		}

		// Token: 0x0400185B RID: 6235
		private ResourcesAPI _api;

		// Token: 0x0400185C RID: 6236
		private ResourcesStatus _status = new ResourcesStatus(null);

		// Token: 0x0400185D RID: 6237
		public ResourcesManager.ResourceChangeDel OnResourceChange;

		// Token: 0x0400185E RID: 6238
		public ResourcesManager.ResourceThresholdDel OnResourceThreshold;

		// Token: 0x0200092F RID: 2351
		// (Invoke) Token: 0x06003C8D RID: 15501
		public delegate void ResourceChangeDel(ResourcesStatus status);

		// Token: 0x02000930 RID: 2352
		// (Invoke) Token: 0x06003C91 RID: 15505
		public delegate void ResourceThresholdDel(string resource, int index, int value);
	}
}
