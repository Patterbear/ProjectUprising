using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000562 RID: 1378
	public class MOTDManager : AutoRefreshingManager
	{
		// Token: 0x060024F4 RID: 9460 RVA: 0x00097F84 File Offset: 0x00096184
		public MOTDManager() : base("motd", MOTDAPI.MOTDAPIVersion)
		{
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x060024F5 RID: 9461 RVA: 0x00097FA4 File Offset: 0x000961A4
		public bool IsActive
		{
			get
			{
				return this._status.Active;
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x060024F6 RID: 9462 RVA: 0x00097FB4 File Offset: 0x000961B4
		public string Url
		{
			get
			{
				string text = this._status.Url;
				if (!this._config.UseSecureEndpoint)
				{
					text = text.Replace("https://", "http://");
				}
				return text;
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x060024F7 RID: 9463 RVA: 0x00097FF0 File Offset: 0x000961F0
		public List<MOTDTemplate> Templates
		{
			get
			{
				return this._status.Templates;
			}
		}

		// Token: 0x060024F8 RID: 9464 RVA: 0x00098000 File Offset: 0x00096200
		public override void OnData(Hashtable data, Action<bool> cb)
		{
			this._status = new MOTDStatus(data);
			cb(true);
		}

		// Token: 0x060024F9 RID: 9465 RVA: 0x00098018 File Offset: 0x00096218
		public override void Initialize(Config config)
		{
			base.Initialize(config);
			this._config = config.MOTDConfig;
		}

		// Token: 0x04001708 RID: 5896
		private MOTDConfig _config;

		// Token: 0x04001709 RID: 5897
		private MOTDStatus _status = new MOTDStatus(null);
	}
}
