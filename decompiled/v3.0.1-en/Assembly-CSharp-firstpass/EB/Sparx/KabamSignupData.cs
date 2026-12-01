using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000540 RID: 1344
	public class KabamSignupData
	{
		// Token: 0x060023BF RID: 9151 RVA: 0x0009357C File Offset: 0x0009177C
		public KabamSignupData(Hashtable data = null)
		{
			this.KabamID = string.Empty;
			this.NextTrigger = Time.Now;
			this.Status = string.Empty;
			this.Version = string.Empty;
			this.Set = string.Empty;
			this.Awards = new List<RedeemerItem>();
			this.MinPlayerLevel = 0;
			if (data != null)
			{
				this.UpdateSignupUserData(data);
				this.Version = Dot.String("version", data, this.Version);
				this.Set = Dot.String("set", data, this.Set);
				this.Awards = Dot.List<RedeemerItem>("awards", data, this.Awards, false);
				this.MinPlayerLevel = Dot.Integer("minlvl", data, this.MinPlayerLevel);
			}
		}

		// Token: 0x060023C0 RID: 9152 RVA: 0x00093644 File Offset: 0x00091844
		public void UpdateSignupUserData(Hashtable data)
		{
			this.KabamID = Dot.String("kId", data, this.KabamID);
			Hashtable hashtable = Dot.Object("kabamsignup", data, null);
			if (hashtable != null)
			{
				this.NextTrigger = Dot.Integer("t", hashtable, Time.Now);
				this.Status = Dot.String("s", hashtable, string.Empty);
			}
		}

		// Token: 0x060023C1 RID: 9153 RVA: 0x000936A8 File Offset: 0x000918A8
		public bool ShouldPromptSignup()
		{
			if (Hub.Instance.LoginManager == null)
			{
				return false;
			}
			User localUser = Hub.Instance.LoginManager.LocalUser;
			if (localUser == null || localUser.Level < this.MinPlayerLevel)
			{
				return false;
			}
			if (!string.IsNullOrEmpty(this.KabamID))
			{
				return false;
			}
			if (this.Status == "n" || this.Status == "c" || this.Status == "p")
			{
				return false;
			}
			int now = Time.Now;
			return this.NextTrigger < now;
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x00093754 File Offset: 0x00091954
		public bool ShouldDisplayBadge()
		{
			if (Hub.Instance.LoginManager == null)
			{
				return false;
			}
			User localUser = Hub.Instance.LoginManager.LocalUser;
			return localUser != null && localUser.Level >= this.MinPlayerLevel && (this.ShouldPromptSignup() || this.Status == "p");
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x000937B8 File Offset: 0x000919B8
		public bool CanClaimRewards()
		{
			if (Hub.Instance.LoginManager == null)
			{
				return false;
			}
			User localUser = Hub.Instance.LoginManager.LocalUser;
			return localUser.Level >= this.MinPlayerLevel && this.Status == "p";
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x060023C4 RID: 9156 RVA: 0x0009380C File Offset: 0x00091A0C
		// (set) Token: 0x060023C5 RID: 9157 RVA: 0x00093814 File Offset: 0x00091A14
		public string KabamID { get; private set; }

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x060023C6 RID: 9158 RVA: 0x00093820 File Offset: 0x00091A20
		// (set) Token: 0x060023C7 RID: 9159 RVA: 0x00093828 File Offset: 0x00091A28
		public int NextTrigger { get; private set; }

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x060023C8 RID: 9160 RVA: 0x00093834 File Offset: 0x00091A34
		// (set) Token: 0x060023C9 RID: 9161 RVA: 0x0009383C File Offset: 0x00091A3C
		public string Status { get; private set; }

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x060023CA RID: 9162 RVA: 0x00093848 File Offset: 0x00091A48
		// (set) Token: 0x060023CB RID: 9163 RVA: 0x00093850 File Offset: 0x00091A50
		public string Version { get; private set; }

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x060023CC RID: 9164 RVA: 0x0009385C File Offset: 0x00091A5C
		// (set) Token: 0x060023CD RID: 9165 RVA: 0x00093864 File Offset: 0x00091A64
		public string Set { get; private set; }

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x060023CE RID: 9166 RVA: 0x00093870 File Offset: 0x00091A70
		// (set) Token: 0x060023CF RID: 9167 RVA: 0x00093878 File Offset: 0x00091A78
		public List<RedeemerItem> Awards { get; private set; }

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x060023D0 RID: 9168 RVA: 0x00093884 File Offset: 0x00091A84
		// (set) Token: 0x060023D1 RID: 9169 RVA: 0x0009388C File Offset: 0x00091A8C
		public int MinPlayerLevel { get; private set; }
	}
}
