using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020005CA RID: 1482
	public class URLRequest
	{
		// Token: 0x060028D5 RID: 10453 RVA: 0x000A660C File Offset: 0x000A480C
		public string GetString(string name, string defaultValue = "")
		{
			return Dot.String(name, this.data, defaultValue);
		}

		// Token: 0x060028D6 RID: 10454 RVA: 0x000A661C File Offset: 0x000A481C
		public int GetInt(string name, int defaultValue = 0)
		{
			return Dot.Integer(name, this.data, defaultValue);
		}

		// Token: 0x060028D7 RID: 10455 RVA: 0x000A662C File Offset: 0x000A482C
		public long GetLong(string name, long defaultValue = 0L)
		{
			return Dot.Long(name, this.data, defaultValue);
		}

		// Token: 0x04001905 RID: 6405
		public string url;

		// Token: 0x04001906 RID: 6406
		public Uri uri;

		// Token: 0x04001907 RID: 6407
		public Hashtable data;
	}
}
