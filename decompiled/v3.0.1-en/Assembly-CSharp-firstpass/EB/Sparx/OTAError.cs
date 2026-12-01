using System;

namespace EB.Sparx
{
	// Token: 0x020004ED RID: 1261
	public class OTAError
	{
		// Token: 0x06002050 RID: 8272 RVA: 0x000840B0 File Offset: 0x000822B0
		public OTAError(OTAError.eErrorType errorType, object data)
		{
			this.ErrorType = errorType;
			this.Data = data;
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06002051 RID: 8273 RVA: 0x000840C8 File Offset: 0x000822C8
		// (set) Token: 0x06002052 RID: 8274 RVA: 0x000840D0 File Offset: 0x000822D0
		public OTAError.eErrorType ErrorType { get; private set; }

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06002053 RID: 8275 RVA: 0x000840DC File Offset: 0x000822DC
		// (set) Token: 0x06002054 RID: 8276 RVA: 0x000840E4 File Offset: 0x000822E4
		public object Data { get; private set; }

		// Token: 0x020004EE RID: 1262
		public enum eErrorType
		{
			// Token: 0x040014B7 RID: 5303
			Undefined,
			// Token: 0x040014B8 RID: 5304
			OutOfDiskSpace,
			// Token: 0x040014B9 RID: 5305
			CacheDisabled,
			// Token: 0x040014BA RID: 5306
			NoNetwork
		}
	}
}
