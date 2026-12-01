using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020007E4 RID: 2020
	public class FusionCatalogAPI : SparxAPI
	{
		// Token: 0x06003A53 RID: 14931 RVA: 0x00147EA4 File Offset: 0x001460A4
		public FusionCatalogAPI(EndPoint endpoint)
		{
			this._endpoint = endpoint;
		}

		// Token: 0x06003A54 RID: 14932 RVA: 0x00147EC0 File Offset: 0x001460C0
		public void FetchData(IFusionCatalogReader catalogReader, Action<string, string> callback)
		{
			this.parsers[catalogReader.CatalogName] = new Request.ParseJSONDelegate(catalogReader.ParseJSON);
			Request request = this._endpoint.Get("/fusionserverdata", this.parsers);
			Hashtable hashtable = new Hashtable();
			hashtable[catalogReader.CatalogName] = ((!PlayerPrefs.HasKey(catalogReader.CatalogName)) ? "0" : PlayerPrefs.GetString(catalogReader.CatalogName));
			request.AddData("hashes", hashtable);
			this._endpoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					callback(null, res.text);
				}
				else
				{
					callback(res.localizedError, null);
				}
			});
		}

		// Token: 0x040043CF RID: 17359
		private EndPoint _endpoint;

		// Token: 0x040043D0 RID: 17360
		private Dictionary<string, Request.ParseJSONDelegate> parsers = new Dictionary<string, Request.ParseJSONDelegate>();
	}
}
