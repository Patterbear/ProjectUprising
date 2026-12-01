using System;
using com.amazon.device.iap.cpt.log;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x02000027 RID: 39
	public class AmazonLogger
	{
		// Token: 0x06000150 RID: 336 RVA: 0x00006038 File Offset: 0x00004238
		public AmazonLogger(string tag)
		{
			this.tag = tag;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00006048 File Offset: 0x00004248
		public void Debug(string msg)
		{
			AmazonLogging.Log(AmazonLogging.AmazonLoggingLevel.Verbose, this.tag, msg);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00006058 File Offset: 0x00004258
		public string getTag()
		{
			return this.tag;
		}

		// Token: 0x04000084 RID: 132
		private readonly string tag;
	}
}
