using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000470 RID: 1136
	public class AutoRefreshingUpdate : Dot.IDotListItem
	{
		// Token: 0x06001B5F RID: 7007 RVA: 0x00075E0C File Offset: 0x0007400C
		public AutoRefreshingUpdate(Hashtable data = null)
		{
			this.Name = string.Empty;
			this.Error = string.Empty;
			this.CheckHash = string.Empty;
			this.NextRefresh = AutoRefreshingUpdate.kNoRefreshTime;
			this.Data = null;
			if (data != null)
			{
				this.Name = Dot.String("name", data, string.Empty);
				this.Error = Dot.String("err", data, string.Empty);
				this.CheckHash = Dot.String("check", data, null);
				this.NextRefresh = Dot.Integer("refresh", data, AutoRefreshingUpdate.kNoRefreshTime);
				this.Data = Dot.Object(this.Name, data, null);
			}
			if (this.Data == null)
			{
				this.Data = new Hashtable();
			}
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x00075ED8 File Offset: 0x000740D8
		public AutoRefreshingUpdate(string err, string checkHash, int nextRefresh, Hashtable data)
		{
			this.Name = string.Empty;
			this.Error = err;
			this.CheckHash = checkHash;
			this.NextRefresh = nextRefresh;
			this.Data = data;
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06001B62 RID: 7010 RVA: 0x00075F20 File Offset: 0x00074120
		public bool IsValid
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name) && !string.IsNullOrEmpty(this.CheckHash) && this.NextRefresh != AutoRefreshingUpdate.kNoRefreshTime;
			}
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x00075F60 File Offset: 0x00074160
		public override string ToString()
		{
			return string.Format("Name:{0} Valid:{1}, Error:{2} Hash:{3} Next:{4} Data:{5}", new object[]
			{
				this.Name,
				this.IsValid,
				this.Error,
				this.CheckHash,
				this.NextRefresh,
				this.Data != null
			});
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06001B64 RID: 7012 RVA: 0x00075FC8 File Offset: 0x000741C8
		// (set) Token: 0x06001B65 RID: 7013 RVA: 0x00075FD0 File Offset: 0x000741D0
		public string Name { get; private set; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06001B66 RID: 7014 RVA: 0x00075FDC File Offset: 0x000741DC
		// (set) Token: 0x06001B67 RID: 7015 RVA: 0x00075FE4 File Offset: 0x000741E4
		public string Error { get; private set; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06001B68 RID: 7016 RVA: 0x00075FF0 File Offset: 0x000741F0
		// (set) Token: 0x06001B69 RID: 7017 RVA: 0x00075FF8 File Offset: 0x000741F8
		public string CheckHash { get; private set; }

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06001B6A RID: 7018 RVA: 0x00076004 File Offset: 0x00074204
		// (set) Token: 0x06001B6B RID: 7019 RVA: 0x0007600C File Offset: 0x0007420C
		public int NextRefresh { get; private set; }

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06001B6C RID: 7020 RVA: 0x00076018 File Offset: 0x00074218
		// (set) Token: 0x06001B6D RID: 7021 RVA: 0x00076020 File Offset: 0x00074220
		public Hashtable Data { get; private set; }

		// Token: 0x0400129D RID: 4765
		public static readonly int kNoRefreshTime = -2;
	}
}
