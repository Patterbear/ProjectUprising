using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000600 RID: 1536
	public class User
	{
		// Token: 0x06002AD0 RID: 10960 RVA: 0x000ACC10 File Offset: 0x000AAE10
		public User(Id id)
		{
			this.Id = id;
			this.Name = string.Empty;
			this.Email = string.Empty;
			this.GameCenterId = string.Empty;
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06002AD1 RID: 10961 RVA: 0x000ACC4C File Offset: 0x000AAE4C
		// (set) Token: 0x06002AD2 RID: 10962 RVA: 0x000ACC54 File Offset: 0x000AAE54
		public Id Id { get; private set; }

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06002AD3 RID: 10963 RVA: 0x000ACC60 File Offset: 0x000AAE60
		// (set) Token: 0x06002AD4 RID: 10964 RVA: 0x000ACC68 File Offset: 0x000AAE68
		public string Name { get; private set; }

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06002AD5 RID: 10965 RVA: 0x000ACC74 File Offset: 0x000AAE74
		public bool HasName
		{
			get
			{
				return !string.IsNullOrEmpty(this.Name);
			}
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06002AD6 RID: 10966 RVA: 0x000ACC84 File Offset: 0x000AAE84
		public string ShortName
		{
			get
			{
				return Hub.Instance.LoginManager.GetShortName(this.Name);
			}
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06002AD7 RID: 10967 RVA: 0x000ACC9C File Offset: 0x000AAE9C
		public string NamePostfix
		{
			get
			{
				return Hub.Instance.LoginManager.GetNamePostfix(this.Name, true);
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06002AD8 RID: 10968 RVA: 0x000ACCC0 File Offset: 0x000AAEC0
		// (set) Token: 0x06002AD9 RID: 10969 RVA: 0x000ACCC8 File Offset: 0x000AAEC8
		public string Email { get; private set; }

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06002ADA RID: 10970 RVA: 0x000ACCD4 File Offset: 0x000AAED4
		public bool HasEmail
		{
			get
			{
				return !string.IsNullOrEmpty(this.Email);
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06002ADB RID: 10971 RVA: 0x000ACCE4 File Offset: 0x000AAEE4
		// (set) Token: 0x06002ADC RID: 10972 RVA: 0x000ACCEC File Offset: 0x000AAEEC
		public string FacebookId { get; private set; }

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06002ADD RID: 10973 RVA: 0x000ACCF8 File Offset: 0x000AAEF8
		public bool HasFacebookId
		{
			get
			{
				return !string.IsNullOrEmpty(this.FacebookId);
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06002ADE RID: 10974 RVA: 0x000ACD08 File Offset: 0x000AAF08
		public bool IsGuest
		{
			get
			{
				return !this.HasEmail;
			}
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06002ADF RID: 10975 RVA: 0x000ACD14 File Offset: 0x000AAF14
		// (set) Token: 0x06002AE0 RID: 10976 RVA: 0x000ACD1C File Offset: 0x000AAF1C
		public string GameCenterId { get; private set; }

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06002AE1 RID: 10977 RVA: 0x000ACD28 File Offset: 0x000AAF28
		// (set) Token: 0x06002AE2 RID: 10978 RVA: 0x000ACD30 File Offset: 0x000AAF30
		public int CohortDate { get; private set; }

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06002AE3 RID: 10979 RVA: 0x000ACD3C File Offset: 0x000AAF3C
		// (set) Token: 0x06002AE4 RID: 10980 RVA: 0x000ACD44 File Offset: 0x000AAF44
		public int RevenueDate { get; private set; }

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06002AE5 RID: 10981 RVA: 0x000ACD50 File Offset: 0x000AAF50
		// (set) Token: 0x06002AE6 RID: 10982 RVA: 0x000ACD58 File Offset: 0x000AAF58
		public int LoginDate { get; private set; }

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06002AE7 RID: 10983 RVA: 0x000ACD64 File Offset: 0x000AAF64
		// (set) Token: 0x06002AE8 RID: 10984 RVA: 0x000ACD6C File Offset: 0x000AAF6C
		public int Level { get; private set; }

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06002AE9 RID: 10985 RVA: 0x000ACD78 File Offset: 0x000AAF78
		// (set) Token: 0x06002AEA RID: 10986 RVA: 0x000ACD80 File Offset: 0x000AAF80
		public int Revenue { get; private set; }

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06002AEB RID: 10987 RVA: 0x000ACD8C File Offset: 0x000AAF8C
		// (set) Token: 0x06002AEC RID: 10988 RVA: 0x000ACD94 File Offset: 0x000AAF94
		public string Naid { get; private set; }

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06002AED RID: 10989 RVA: 0x000ACDA0 File Offset: 0x000AAFA0
		// (set) Token: 0x06002AEE RID: 10990 RVA: 0x000ACDA8 File Offset: 0x000AAFA8
		public string Geo { get; private set; }

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06002AEF RID: 10991 RVA: 0x000ACDB4 File Offset: 0x000AAFB4
		// (set) Token: 0x06002AF0 RID: 10992 RVA: 0x000ACDBC File Offset: 0x000AAFBC
		public string GeoJoined { get; private set; }

		// Token: 0x06002AF1 RID: 10993 RVA: 0x000ACDC8 File Offset: 0x000AAFC8
		public void Update(object data)
		{
			this.Name = Dot.String("name", data, this.Name);
			this.Email = Dot.String("email", data, this.Email);
			this.GameCenterId = Dot.String("gcid", data, this.GameCenterId);
			this.FacebookId = Dot.String("fbid", data, this.FacebookId);
			this.CohortDate = Dot.Integer("cohort", data, this.CohortDate);
			this.Revenue = Dot.Integer("revenue", data, this.Revenue);
			this.RevenueDate = Dot.Integer("time_revenue", data, this.RevenueDate);
			this.LoginDate = Dot.Integer("time_last", data, this.LoginDate);
			this.Level = Dot.Integer("level", data, this.Level);
			this.Naid = Dot.String("naid", data, this.Naid);
			this.Geo = Dot.String("geo", data, this.Geo);
			this.GeoJoined = Dot.String("geo_join", data, this.GeoJoined);
		}

		// Token: 0x06002AF2 RID: 10994 RVA: 0x000ACEEC File Offset: 0x000AB0EC
		private Hashtable ToHashtable()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["uid"] = this.Id;
			hashtable["name"] = this.Name;
			return hashtable;
		}

		// Token: 0x06002AF3 RID: 10995 RVA: 0x000ACF24 File Offset: 0x000AB124
		public void Load(string key)
		{
			this.Update(SecurePrefs.GetJSON(key));
		}

		// Token: 0x06002AF4 RID: 10996 RVA: 0x000ACF34 File Offset: 0x000AB134
		public void Save(string key)
		{
			SecurePrefs.SetJSON(key, this.ToHashtable());
		}
	}
}
