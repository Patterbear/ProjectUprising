using System;

namespace EB.FileSystem
{
	// Token: 0x020003A7 RID: 935
	public class HttpDriver : Driver
	{
		// Token: 0x0600174F RID: 5967 RVA: 0x00062890 File Offset: 0x00060A90
		public bool Exists(string filename, out string url, FindOptions options)
		{
			url = string.Empty;
			if (filename.StartsWith("http://") || filename.StartsWith("https://"))
			{
				url = filename;
				return true;
			}
			return false;
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06001750 RID: 5968 RVA: 0x000628C0 File Offset: 0x00060AC0
		public string Name
		{
			get
			{
				return "http";
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06001751 RID: 5969 RVA: 0x000628C8 File Offset: 0x00060AC8
		public bool Remote
		{
			get
			{
				return false;
			}
		}
	}
}
