using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200049E RID: 1182
	public class GameStoreAPI
	{
		// Token: 0x06001D8C RID: 7564 RVA: 0x0007CD4C File Offset: 0x0007AF4C
		public GameStoreAPI(EndPoint endpoint)
		{
			this._endpoint = endpoint;
		}

		// Token: 0x06001D8E RID: 7566 RVA: 0x0007CD64 File Offset: 0x0007AF64
		public void BuyItems(GameStoreBuyOrder[] buyOrders, bool autoUseItems, bool translateNSF, Action<string, Hashtable> cb)
		{
			Request request = this._endpoint.Post("/gamestore/buy");
			request.AddData("api", GameStoreAPI.GameStoreAPIVersion);
			request.AddData("nonce", Nonce.Generate());
			ArrayList arrayList = new ArrayList();
			foreach (GameStoreBuyOrder gameStoreBuyOrder in buyOrders)
			{
				arrayList.Add(gameStoreBuyOrder.toHashTable());
			}
			request.AddData("items", arrayList);
			if (autoUseItems)
			{
				request.AddData("auto_use", true);
			}
			this._endpoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else if (result.error != null && result.error.ToString() == "nsf")
				{
					string obj = "nsf";
					if (translateNSF)
					{
						RedeemerItem item = new RedeemerItem(result.hashtable);
						obj = Hub.Instance.RedeemerManager.GetNSFErrorMessage(item);
					}
					cb(obj, result.hashtable);
				}
				else
				{
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001D8F RID: 7567 RVA: 0x0007CE30 File Offset: 0x0007B030
		public void GiftItems(GameStoreBuyOrder[] buyOrders, List<Id> giftToIds, bool translateNSF, Action<string, Hashtable> cb)
		{
			Request request = this._endpoint.Post("/gamestore/gift");
			request.AddData("api", GameStoreAPI.GameStoreAPIVersion);
			request.AddData("nonce", Nonce.Generate());
			ArrayList arrayList = new ArrayList();
			foreach (GameStoreBuyOrder gameStoreBuyOrder in buyOrders)
			{
				arrayList.Add(gameStoreBuyOrder.toHashTable());
			}
			request.AddData("items", arrayList);
			request.AddData("giftTo", giftToIds);
			this._endpoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else if (result.error != null && result.error.ToString() == "nsf")
				{
					string obj = "nsf";
					if (translateNSF)
					{
						RedeemerItem item = new RedeemerItem(result.hashtable);
						obj = Hub.Instance.RedeemerManager.GetNSFErrorMessage(item);
					}
					cb(obj, result.hashtable);
				}
				else if (result.error != null && result.error.ToString() == "badgift")
				{
					cb(result.localizedError, result.hashtable);
				}
				else
				{
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001D90 RID: 7568 RVA: 0x0007CEF0 File Offset: 0x0007B0F0
		public void SellItems(GameStoreSellOrder[] sellOrders, Action<string, Hashtable> cb)
		{
			Request request = this._endpoint.Post("/gamestore/sell");
			request.AddData("api", GameStoreAPI.GameStoreAPIVersion);
			request.AddData("nonce", Nonce.Generate());
			ArrayList arrayList = new ArrayList();
			foreach (GameStoreSellOrder gameStoreSellOrder in sellOrders)
			{
				arrayList.Add(gameStoreSellOrder.toHashTable());
			}
			request.AddData("items", arrayList);
			this._endpoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else if (result.error != null && result.error.ToString() == "nsf")
				{
					RedeemerItem item = new RedeemerItem(result.hashtable);
					string nsferrorMessage = Hub.Instance.RedeemerManager.GetNSFErrorMessage(item);
					cb(nsferrorMessage, null);
				}
				else
				{
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x0007CF9C File Offset: 0x0007B19C
		public void UseItems(GameStoreUseOrder[] items, Hashtable context, Action<string, Hashtable> cb)
		{
			Request request = this._endpoint.Post("/gamestore/use");
			request.AddData("api", GameStoreAPI.GameStoreAPIVersion);
			request.AddData("nonce", Nonce.Generate());
			ArrayList arrayList = new ArrayList();
			foreach (GameStoreUseOrder gameStoreUseOrder in items)
			{
				arrayList.Add(gameStoreUseOrder.toHashTable());
			}
			request.AddData("items", arrayList);
			if (context != null)
			{
				request.AddData("context", context);
			}
			this._endpoint.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null, result.hashtable);
				}
				else if (result.error != null && result.error.ToString() == "nsf")
				{
					RedeemerItem item = new RedeemerItem(result.hashtable);
					string nsferrorMessage = Hub.Instance.RedeemerManager.GetNSFErrorMessage(item);
					cb(nsferrorMessage, null);
				}
				else
				{
					cb(result.localizedError, null);
				}
			});
		}

		// Token: 0x04001397 RID: 5015
		public static readonly int GameStoreAPIVersion = 5;

		// Token: 0x04001398 RID: 5016
		private EndPoint _endpoint;
	}
}
