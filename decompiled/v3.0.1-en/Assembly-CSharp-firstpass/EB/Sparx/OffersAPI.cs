using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004B6 RID: 1206
	public class OffersAPI
	{
		// Token: 0x06001E59 RID: 7769 RVA: 0x0007F874 File Offset: 0x0007DA74
		public OffersAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001E5B RID: 7771 RVA: 0x0007F88C File Offset: 0x0007DA8C
		private void AddData(Request request)
		{
			request.AddData("api", OffersAPI.OffersAPIVersion);
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x0007F8A4 File Offset: 0x0007DAA4
		private Request Get(string path)
		{
			Request request = this._api.Get(path);
			this.AddData(request);
			return request;
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x0007F8C8 File Offset: 0x0007DAC8
		private Request Post(string path)
		{
			Request request = this._api.Post(path);
			this.AddData(request);
			return request;
		}

		// Token: 0x06001E5E RID: 7774 RVA: 0x0007F8EC File Offset: 0x0007DAEC
		public void GetLoginData(Action<string, Hashtable> callback)
		{
			Request request = this.Get("/offers/getLoginData");
			this._api.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.hashtable);
				}
				else
				{
					callback(res.localizedError, null);
				}
			});
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x0007F92C File Offset: 0x0007DB2C
		public void AcceptOffer(Offer offer, bool translateNSF, Action<string, Hashtable> callback)
		{
			Request request = this.Post("/offers/accept");
			request.AddData("item_name", offer.OfferName);
			if (offer.OfferType == "Gamestore")
			{
				List<GameStorePricing> gamestorePricing = offer.GamestorePricing;
				if (gamestorePricing != null && gamestorePricing.Count > 0)
				{
					Hashtable item = gamestorePricing[0].toHashTable();
					request.AddData("pricing", new List<Hashtable>
					{
						item
					});
				}
			}
			this._api.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.hashtable);
				}
				else if (res.error != null && res.error.ToString() == "nsf")
				{
					string obj = "nsf";
					if (translateNSF)
					{
						RedeemerItem item2 = new RedeemerItem(res.hashtable);
						obj = Hub.Instance.RedeemerManager.GetNSFErrorMessage(item2);
					}
					callback(obj, res.hashtable);
				}
				else
				{
					callback(res.localizedError, null);
				}
			});
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x0007F9DC File Offset: 0x0007DBDC
		public void DeclineOffer(string offerName, Action<string, Hashtable> callback)
		{
			Request request = this.Post("/offers/decline");
			request.AddData("item_name", offerName);
			this._api.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.hashtable);
				}
				else
				{
					callback(res.localizedError, null);
				}
			});
		}

		// Token: 0x040013F4 RID: 5108
		public static readonly int OffersAPIVersion = 1;

		// Token: 0x040013F5 RID: 5109
		private EndPoint _api;
	}
}
