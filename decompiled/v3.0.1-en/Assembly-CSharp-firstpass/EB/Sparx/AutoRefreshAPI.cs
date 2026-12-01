using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000471 RID: 1137
	public class AutoRefreshAPI
	{
		// Token: 0x06001B6E RID: 7022 RVA: 0x0007602C File Offset: 0x0007422C
		public AutoRefreshAPI(EndPoint endpoint)
		{
			this.EndPoint = endpoint;
		}

		// Token: 0x06001B6F RID: 7023 RVA: 0x0007603C File Offset: 0x0007423C
		public void Refresh(string name, int api, string checkHash, Action<string, string, int, Hashtable> cb)
		{
			string path = "/autorefresh/" + name + "/refresh";
			Request request = this.EndPoint.Get(path);
			request.AddData("api", api);
			request.AddData("hash", checkHash);
			this.EndPoint.Service(request, delegate(Response response)
			{
				if (response.sucessful)
				{
					AutoRefreshAPI.OnRefreshData(name, response.hashtable, delegate(string err, string updatedCheck, int nextRefresh, Hashtable data)
					{
						cb(err, updatedCheck, nextRefresh, data);
					});
				}
				else
				{
					cb(response.localizedError, string.Empty, AutoRefreshingUpdate.kNoRefreshTime, Dot.EmptyObject);
				}
			});
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x000760B8 File Offset: 0x000742B8
		public void GroupRefresh(List<AutoRefreshingManager> managers, Action<string, Dictionary<string, AutoRefreshingUpdate>> cb)
		{
			if (managers.Count > 0)
			{
				string path = "/autorefresh/grouprefresh";
				Request request = this.EndPoint.Get(path);
				ArrayList arrayList = new ArrayList();
				foreach (AutoRefreshingManager autoRefreshingManager in managers)
				{
					Hashtable hashtable = new Hashtable();
					hashtable["name"] = autoRefreshingManager.Name;
					hashtable["api"] = autoRefreshingManager.Version;
					hashtable["hash"] = autoRefreshingManager.CheckHash;
					arrayList.Add(hashtable);
				}
				request.AddData("groups", arrayList);
				this.EndPoint.Service(request, delegate(Response response)
				{
					Dictionary<string, AutoRefreshingUpdate> dictionary = new Dictionary<string, AutoRefreshingUpdate>();
					if (response.hashtable != null)
					{
						List<AutoRefreshingUpdate> list = Dot.List<AutoRefreshingUpdate>("updates", response.hashtable, null, false);
						if (list != null)
						{
							foreach (AutoRefreshingUpdate autoRefreshingUpdate in list)
							{
								dictionary[autoRefreshingUpdate.Name] = autoRefreshingUpdate;
							}
						}
					}
					if (response.sucessful)
					{
						cb(null, dictionary);
					}
					else
					{
						cb(response.localizedError, dictionary);
					}
				});
			}
			else
			{
				cb("nomanagers", null);
			}
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x000761D0 File Offset: 0x000743D0
		public static void OnRefreshData(string name, Hashtable data, Action<string, string, int, Hashtable> cb)
		{
			string text = Dot.String("check", data, null);
			if (string.IsNullOrEmpty(text))
			{
				cb("nocheck", string.Empty, AutoRefreshingUpdate.kNoRefreshTime, Dot.EmptyObject);
				return;
			}
			int num = Dot.Integer("refresh", data, AutoRefreshingUpdate.kNoRefreshTime);
			if (num == AutoRefreshingUpdate.kNoRefreshTime)
			{
				cb("norefresh", string.Empty, AutoRefreshingUpdate.kNoRefreshTime, Dot.EmptyObject);
				return;
			}
			Hashtable obj = Dot.Object(name, data, null);
			cb(null, text, num, obj);
		}

		// Token: 0x040012A3 RID: 4771
		private EndPoint EndPoint;
	}
}
