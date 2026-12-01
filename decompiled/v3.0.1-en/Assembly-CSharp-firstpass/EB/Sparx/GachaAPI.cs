using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000492 RID: 1170
	public class GachaAPI
	{
		// Token: 0x06001D16 RID: 7446 RVA: 0x0007B4BC File Offset: 0x000796BC
		public GachaAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001D18 RID: 7448 RVA: 0x0007B4D4 File Offset: 0x000796D4
		public void PickFromBox(string group, string version, string set, string box, string payment, int spins, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/gacha/pick");
			request.AddData("group", group);
			request.AddData("api", GachaAPI.GachaAPIVersion);
			request.AddData("version", version);
			request.AddData("set", set);
			request.AddData("box", box);
			request.AddData("payment", payment);
			request.AddData("spins", spins);
			request.AddData("nonce", Nonce.Generate());
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					Debug.Log("PickFromBox Error: {0}", new object[]
					{
						result.localizedError
					});
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001D19 RID: 7449 RVA: 0x0007B590 File Offset: 0x00079790
		public void ClaimFreeBox(string group, string version, string set, string box, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/gacha/claimfree");
			request.AddData("group", group);
			request.AddData("api", GachaAPI.GachaAPIVersion);
			request.AddData("version", version);
			request.AddData("set", set);
			request.AddData("box", box);
			request.AddData("nonce", Nonce.Generate());
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					Debug.Log("ClaimFreeBox Error: {0}", new object[]
					{
						result.localizedError
					});
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001D1A RID: 7450 RVA: 0x0007B62C File Offset: 0x0007982C
		public void OnGachaData(Hashtable data, Action<List<GachaGroup>, List<GachaCategory>, List<GachaTokenCount>, List<GachaFragmentCount>, int> cb)
		{
			List<GachaGroup> obj = Dot.IndexedList<GachaGroup>("groups", data, null, false);
			List<GachaCategory> list = new List<GachaCategory>();
			Hashtable hashtable = Dot.Object("categories", data, Dot.EmptyObject);
			foreach (object key in hashtable.Keys)
			{
				Hashtable data2 = hashtable[key] as Hashtable;
				list.Add(new GachaCategory(data2));
			}
			List<GachaTokenCount> obj2 = Dot.List<GachaTokenCount>("tokens", data, null, false);
			List<GachaFragmentCount> obj3 = Dot.List<GachaFragmentCount>("fragments", data, null, false);
			int obj4 = Dot.Integer("maxspins", data, 1);
			cb(obj, list, obj2, obj3, obj4);
		}

		// Token: 0x04001367 RID: 4967
		public static readonly int GachaAPIVersion = 8;

		// Token: 0x04001368 RID: 4968
		private EndPoint _api;
	}
}
