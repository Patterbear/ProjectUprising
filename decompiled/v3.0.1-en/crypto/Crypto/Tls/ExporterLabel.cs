using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000171 RID: 369
	public abstract class ExporterLabel
	{
		// Token: 0x0400078A RID: 1930
		public const string client_finished = "client finished";

		// Token: 0x0400078B RID: 1931
		public const string server_finished = "server finished";

		// Token: 0x0400078C RID: 1932
		public const string master_secret = "master secret";

		// Token: 0x0400078D RID: 1933
		public const string key_expansion = "key expansion";

		// Token: 0x0400078E RID: 1934
		public const string client_EAP_encryption = "client EAP encryption";

		// Token: 0x0400078F RID: 1935
		public const string ttls_keying_material = "ttls keying material";

		// Token: 0x04000790 RID: 1936
		public const string ttls_challenge = "ttls challenge";

		// Token: 0x04000791 RID: 1937
		public const string dtls_srtp = "EXTRACTOR-dtls_srtp";

		// Token: 0x04000792 RID: 1938
		public static readonly string extended_master_secret = "extended master secret";
	}
}
