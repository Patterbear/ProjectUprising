using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020004C4 RID: 1220
	public class RedeemerAPI
	{
		// Token: 0x06001EC3 RID: 7875 RVA: 0x00080D7C File Offset: 0x0007EF7C
		public RedeemerAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x00080D94 File Offset: 0x0007EF94
		public void Refresh(string checkHash, Action<string, List<ServerRedeemerTranslation>, string, int> cb)
		{
			Request request = this._api.Get("/redeemer/refresh");
			request.AddData("api", this.RedeemerAPIVersion);
			request.AddData("hash", checkHash);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					this.OnRedeemerData(result.hashtable, delegate(List<ServerRedeemerTranslation> translations, string updatedCheckHash, int nextRefresh)
					{
						cb(null, translations, updatedCheckHash, nextRefresh);
					});
				}
				else
				{
					cb(result.localizedError, new List<ServerRedeemerTranslation>(), checkHash, Time.Now);
				}
			});
		}

		// Token: 0x06001EC5 RID: 7877 RVA: 0x00080E10 File Offset: 0x0007F010
		public void OnRedeemerData(Hashtable data, Action<List<ServerRedeemerTranslation>, string, int> cb)
		{
			List<ServerRedeemerTranslation> list = null;
			string text = Dot.String("check", data, string.Empty);
			int obj = Dot.Integer("nextrefresh", data, -1);
			if (!string.IsNullOrEmpty(text))
			{
				list = Dot.List<ServerRedeemerTranslation>("translators", data, null, false);
			}
			if (list == null)
			{
				list = new List<ServerRedeemerTranslation>();
			}
			cb(list, text, obj);
		}

		// Token: 0x06001EC6 RID: 7878 RVA: 0x00080E6C File Offset: 0x0007F06C
		public void DebugAddRedeemers(RedeemerItem item, Action<string> cb)
		{
			Request request = this._api.Post("/redeemers/unittest-redeem-single");
			request.AddData("api", this.RedeemerAPIVersion);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					cb(null);
					return;
				}
				cb(result.localizedError);
			});
		}

		// Token: 0x04001418 RID: 5144
		private readonly int RedeemerAPIVersion = 6;

		// Token: 0x04001419 RID: 5145
		private EndPoint _api;
	}
}
