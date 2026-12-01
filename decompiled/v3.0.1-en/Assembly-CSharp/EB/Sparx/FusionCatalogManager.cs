using System;

namespace EB.Sparx
{
	// Token: 0x020008A4 RID: 2212
	public class FusionCatalogManager : SubSystem
	{
		// Token: 0x06004176 RID: 16758 RVA: 0x00159380 File Offset: 0x00157580
		public void FetchData(IFusionCatalogReader catalogReader, Action<string> callback)
		{
			this._api.FetchData(catalogReader, delegate(string err, string resultText)
			{
				if (err == null)
				{
					if (catalogReader.UsingCachedData)
					{
						if (!catalogReader.Load())
						{
							Debug.LogError(string.Format("[{0}] failed to load catalog from disk, clearing version info and reloading the latest from the server", catalogReader.CatalogName), new object[0]);
							catalogReader.DumpCachedData();
							this.FetchData(catalogReader, callback);
						}
						else
						{
							catalogReader.IsLoaded = true;
							callback(null);
						}
					}
					else
					{
						catalogReader.Save();
						catalogReader.IsLoaded = true;
						callback(null);
					}
				}
				else
				{
					callback(err);
				}
			});
		}

		// Token: 0x06004177 RID: 16759 RVA: 0x001593C8 File Offset: 0x001575C8
		public override void Initialize(Config config)
		{
			this._api = new FusionCatalogAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06004178 RID: 16760 RVA: 0x001593E0 File Offset: 0x001575E0
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004179 RID: 16761 RVA: 0x001593E4 File Offset: 0x001575E4
		public override void Connect()
		{
			base.State = SubSystemState.Connected;
		}

		// Token: 0x0600417A RID: 16762 RVA: 0x001593F0 File Offset: 0x001575F0
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x040048A3 RID: 18595
		private FusionCatalogAPI _api;
	}
}
