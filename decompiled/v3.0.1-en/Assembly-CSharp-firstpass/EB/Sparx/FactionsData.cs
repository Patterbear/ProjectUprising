using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000523 RID: 1315
	public class FactionsData
	{
		// Token: 0x06002269 RID: 8809 RVA: 0x0008C898 File Offset: 0x0008AA98
		public FactionsData(Hashtable data = null)
		{
			this.Enabled = false;
			this.MinLevel = 0;
			this.ReLogin = false;
			this.StartDate = 0;
			this.EndDate = 0;
			this.ResetInterval = 0;
			this.PreSelectDuration = 0;
			this.GraceDuration = 0;
			this.Title = string.Empty;
			this._banner = string.Empty;
			this._banners3 = false;
			this.ShortDesc = string.Empty;
			this.LongDesc = string.Empty;
			this.PreLoginUIPrompt = false;
			if (data != null)
			{
				this.Enabled = Dot.Bool("enabled", data, this.Enabled);
				this.MinLevel = Dot.Integer("minLevel", data, this.MinLevel);
				this.ReLogin = Dot.Bool("relogin", data, this.ReLogin);
				this.StartDate = Dot.Integer("startDate", data, this.StartDate);
				this.EndDate = Dot.Integer("endDate", data, this.EndDate);
				this.ResetInterval = Dot.Integer("resetInterval", data, this.ResetInterval);
				this.PreSelectDuration = Dot.Integer("pre", data, this.PreSelectDuration);
				this.GraceDuration = Dot.Integer("grace", data, this.GraceDuration);
				this.Title = Dot.Loc("title", data, string.Empty);
				this._banner = Dot.Loc("banner", data, string.Empty);
				this._banners3 = Dot.Bool("banners3", data, false);
				this.ShortDesc = Dot.Loc("sdesc", data, string.Empty);
				this.LongDesc = Dot.Loc("ldesc", data, string.Empty);
				this.PreLoginUIPrompt = Dot.Bool("loginPrompt", data, this.PreLoginUIPrompt);
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x0600226A RID: 8810 RVA: 0x0008CA5C File Offset: 0x0008AC5C
		// (set) Token: 0x0600226B RID: 8811 RVA: 0x0008CA64 File Offset: 0x0008AC64
		public bool Enabled { get; private set; }

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x0600226C RID: 8812 RVA: 0x0008CA70 File Offset: 0x0008AC70
		// (set) Token: 0x0600226D RID: 8813 RVA: 0x0008CA78 File Offset: 0x0008AC78
		public int MinLevel { get; private set; }

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x0600226E RID: 8814 RVA: 0x0008CA84 File Offset: 0x0008AC84
		// (set) Token: 0x0600226F RID: 8815 RVA: 0x0008CA8C File Offset: 0x0008AC8C
		public bool ReLogin { get; private set; }

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06002270 RID: 8816 RVA: 0x0008CA98 File Offset: 0x0008AC98
		// (set) Token: 0x06002271 RID: 8817 RVA: 0x0008CAA0 File Offset: 0x0008ACA0
		public int StartDate { get; private set; }

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06002272 RID: 8818 RVA: 0x0008CAAC File Offset: 0x0008ACAC
		// (set) Token: 0x06002273 RID: 8819 RVA: 0x0008CAB4 File Offset: 0x0008ACB4
		public int EndDate { get; private set; }

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06002274 RID: 8820 RVA: 0x0008CAC0 File Offset: 0x0008ACC0
		// (set) Token: 0x06002275 RID: 8821 RVA: 0x0008CAC8 File Offset: 0x0008ACC8
		public int ResetInterval { get; private set; }

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06002276 RID: 8822 RVA: 0x0008CAD4 File Offset: 0x0008ACD4
		// (set) Token: 0x06002277 RID: 8823 RVA: 0x0008CADC File Offset: 0x0008ACDC
		public int PreSelectDuration { get; private set; }

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06002278 RID: 8824 RVA: 0x0008CAE8 File Offset: 0x0008ACE8
		// (set) Token: 0x06002279 RID: 8825 RVA: 0x0008CAF0 File Offset: 0x0008ACF0
		public int GraceDuration { get; private set; }

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x0600227A RID: 8826 RVA: 0x0008CAFC File Offset: 0x0008ACFC
		// (set) Token: 0x0600227B RID: 8827 RVA: 0x0008CB04 File Offset: 0x0008AD04
		public string Title { get; private set; }

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x0600227C RID: 8828 RVA: 0x0008CB10 File Offset: 0x0008AD10
		// (set) Token: 0x0600227D RID: 8829 RVA: 0x0008CB18 File Offset: 0x0008AD18
		public string ShortDesc { get; private set; }

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x0600227E RID: 8830 RVA: 0x0008CB24 File Offset: 0x0008AD24
		// (set) Token: 0x0600227F RID: 8831 RVA: 0x0008CB2C File Offset: 0x0008AD2C
		public string LongDesc { get; private set; }

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06002280 RID: 8832 RVA: 0x0008CB38 File Offset: 0x0008AD38
		// (set) Token: 0x06002281 RID: 8833 RVA: 0x0008CB40 File Offset: 0x0008AD40
		public bool PreLoginUIPrompt { get; private set; }

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06002282 RID: 8834 RVA: 0x0008CB4C File Offset: 0x0008AD4C
		public string Banner
		{
			get
			{
				FactionsManager factionsManager = (!(Hub.Instance != null)) ? null : Hub.Instance.FactionsManager;
				if (factionsManager != null)
				{
					return factionsManager.BuildImagePath(this._banner, this._banners3);
				}
				return this._banner;
			}
		}

		// Token: 0x040015C7 RID: 5575
		private string _banner;

		// Token: 0x040015C8 RID: 5576
		private bool _banners3;
	}
}
