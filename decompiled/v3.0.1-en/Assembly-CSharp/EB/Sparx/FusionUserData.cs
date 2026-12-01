using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200084E RID: 2126
	public class FusionUserData
	{
		// Token: 0x06003DEA RID: 15850 RVA: 0x00150BA4 File Offset: 0x0014EDA4
		public FusionUserData(Hashtable data)
		{
			this.Uid = new Id(Dot.Find("uid", data));
			this.Naid = Dot.Integer("naid", data, 0);
			this.Version = Dot.String("version", data, string.Empty);
			this.Cl = Dot.Integer("cl", data, 0);
			this.Locale = Dot.String("locale", data, string.Empty);
			this.Language = Dot.String("lang", data, string.Empty);
			this.Platform = Dot.String("platform", data, string.Empty);
			this.Ip = Dot.String("ip", data, string.Empty);
			this.Geo = Dot.String("geo", data, string.Empty);
			this.TimeJoin = Dot.Integer("time_join", data, 0);
			this.Revenue = Dot.Integer("revenue", data, 0);
			this.Fbid = Dot.String("fbid", data, string.Empty);
			this.Exp = Dot.Object("exp", data, new Hashtable());
			Hashtable obj = Dot.Object("payments", data, new Hashtable());
			this.PaymentPayouts = Dot.Object("payouts", obj, new Hashtable());
			this.PaymentProducts = Dot.Object("products", obj, new Hashtable());
			this.Logins = Dot.Integer("logins", data, 0);
			this.TimeRevenue = Dot.Integer("time_revenue", data, 0);
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x06003DEB RID: 15851 RVA: 0x00150D28 File Offset: 0x0014EF28
		// (set) Token: 0x06003DEC RID: 15852 RVA: 0x00150D30 File Offset: 0x0014EF30
		public Id Uid { get; private set; }

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x06003DED RID: 15853 RVA: 0x00150D3C File Offset: 0x0014EF3C
		// (set) Token: 0x06003DEE RID: 15854 RVA: 0x00150D44 File Offset: 0x0014EF44
		public int Naid { get; private set; }

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x06003DEF RID: 15855 RVA: 0x00150D50 File Offset: 0x0014EF50
		// (set) Token: 0x06003DF0 RID: 15856 RVA: 0x00150D58 File Offset: 0x0014EF58
		public string Version { get; private set; }

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x06003DF1 RID: 15857 RVA: 0x00150D64 File Offset: 0x0014EF64
		// (set) Token: 0x06003DF2 RID: 15858 RVA: 0x00150D6C File Offset: 0x0014EF6C
		public int Cl { get; private set; }

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x06003DF3 RID: 15859 RVA: 0x00150D78 File Offset: 0x0014EF78
		// (set) Token: 0x06003DF4 RID: 15860 RVA: 0x00150D80 File Offset: 0x0014EF80
		public string Locale { get; private set; }

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x06003DF5 RID: 15861 RVA: 0x00150D8C File Offset: 0x0014EF8C
		// (set) Token: 0x06003DF6 RID: 15862 RVA: 0x00150D94 File Offset: 0x0014EF94
		public string Language { get; private set; }

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x06003DF7 RID: 15863 RVA: 0x00150DA0 File Offset: 0x0014EFA0
		// (set) Token: 0x06003DF8 RID: 15864 RVA: 0x00150DA8 File Offset: 0x0014EFA8
		public string Platform { get; private set; }

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x06003DF9 RID: 15865 RVA: 0x00150DB4 File Offset: 0x0014EFB4
		// (set) Token: 0x06003DFA RID: 15866 RVA: 0x00150DBC File Offset: 0x0014EFBC
		public string Ip { get; private set; }

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x06003DFB RID: 15867 RVA: 0x00150DC8 File Offset: 0x0014EFC8
		// (set) Token: 0x06003DFC RID: 15868 RVA: 0x00150DD0 File Offset: 0x0014EFD0
		public string Geo { get; private set; }

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x06003DFD RID: 15869 RVA: 0x00150DDC File Offset: 0x0014EFDC
		// (set) Token: 0x06003DFE RID: 15870 RVA: 0x00150DE4 File Offset: 0x0014EFE4
		public int TimeJoin { get; private set; }

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x06003DFF RID: 15871 RVA: 0x00150DF0 File Offset: 0x0014EFF0
		// (set) Token: 0x06003E00 RID: 15872 RVA: 0x00150DF8 File Offset: 0x0014EFF8
		public int Revenue { get; private set; }

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06003E01 RID: 15873 RVA: 0x00150E04 File Offset: 0x0014F004
		// (set) Token: 0x06003E02 RID: 15874 RVA: 0x00150E0C File Offset: 0x0014F00C
		public string Fbid { get; private set; }

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06003E03 RID: 15875 RVA: 0x00150E18 File Offset: 0x0014F018
		// (set) Token: 0x06003E04 RID: 15876 RVA: 0x00150E20 File Offset: 0x0014F020
		public Hashtable Exp { get; private set; }

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06003E05 RID: 15877 RVA: 0x00150E2C File Offset: 0x0014F02C
		// (set) Token: 0x06003E06 RID: 15878 RVA: 0x00150E34 File Offset: 0x0014F034
		public Hashtable PaymentPayouts { get; private set; }

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06003E07 RID: 15879 RVA: 0x00150E40 File Offset: 0x0014F040
		// (set) Token: 0x06003E08 RID: 15880 RVA: 0x00150E48 File Offset: 0x0014F048
		public Hashtable PaymentProducts { get; private set; }

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x06003E09 RID: 15881 RVA: 0x00150E54 File Offset: 0x0014F054
		// (set) Token: 0x06003E0A RID: 15882 RVA: 0x00150E5C File Offset: 0x0014F05C
		public int Logins { get; private set; }

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x06003E0B RID: 15883 RVA: 0x00150E68 File Offset: 0x0014F068
		// (set) Token: 0x06003E0C RID: 15884 RVA: 0x00150E70 File Offset: 0x0014F070
		public int TimeRevenue { get; private set; }
	}
}
