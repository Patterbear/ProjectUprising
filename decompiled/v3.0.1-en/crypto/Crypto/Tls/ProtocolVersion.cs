using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000174 RID: 372
	public sealed class ProtocolVersion
	{
		// Token: 0x06000771 RID: 1905 RVA: 0x0002A4F0 File Offset: 0x000286F0
		private ProtocolVersion(int v, string name)
		{
			this.version = (v & 65535);
			this.name = name;
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x0002A594 File Offset: 0x00028794
		public int MajorVersion
		{
			get
			{
				return this.version >> 8;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x0002A5A0 File Offset: 0x000287A0
		public int MinorVersion
		{
			get
			{
				return this.version & 255;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x0002A5B0 File Offset: 0x000287B0
		public bool IsDtls
		{
			get
			{
				return this.MajorVersion == 254;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x0002A5C0 File Offset: 0x000287C0
		public bool IsSsl
		{
			get
			{
				return this == ProtocolVersion.SSLv3;
			}
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x0002A5CC File Offset: 0x000287CC
		public ProtocolVersion GetEquivalentTLSVersion()
		{
			if (!this.IsDtls)
			{
				return this;
			}
			if (this == ProtocolVersion.DTLSv10)
			{
				return ProtocolVersion.TLSv11;
			}
			return ProtocolVersion.TLSv12;
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x0002A5F4 File Offset: 0x000287F4
		public bool IsEqualOrEarlierVersionOf(ProtocolVersion version)
		{
			if (this.MajorVersion != version.MajorVersion)
			{
				return false;
			}
			int num = version.MinorVersion - this.MinorVersion;
			return (!this.IsDtls) ? (num >= 0) : (num <= 0);
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x0002A640 File Offset: 0x00028840
		public override bool Equals(object other)
		{
			return this == other || (other is ProtocolVersion && this.Equals((ProtocolVersion)other));
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x0002A668 File Offset: 0x00028868
		public bool Equals(ProtocolVersion other)
		{
			return other != null && this.version == other.version;
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x0002A684 File Offset: 0x00028884
		public override int GetHashCode()
		{
			return this.version;
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x0002A68C File Offset: 0x0002888C
		public static ProtocolVersion Get(int major, int minor)
		{
			if (major != 3)
			{
				if (major != 254)
				{
					throw new TlsFatalAlert(47);
				}
				switch (minor)
				{
				case 253:
					return ProtocolVersion.DTLSv12;
				case 254:
					throw new TlsFatalAlert(47);
				case 255:
					return ProtocolVersion.DTLSv10;
				default:
					return ProtocolVersion.GetUnknownVersion(major, minor, "DTLS");
				}
			}
			else
			{
				switch (minor)
				{
				case 0:
					return ProtocolVersion.SSLv3;
				case 1:
					return ProtocolVersion.TLSv10;
				case 2:
					return ProtocolVersion.TLSv11;
				case 3:
					return ProtocolVersion.TLSv12;
				default:
					return ProtocolVersion.GetUnknownVersion(major, minor, "TLS");
				}
			}
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x0002A73C File Offset: 0x0002893C
		public override string ToString()
		{
			return this.name;
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x0002A744 File Offset: 0x00028944
		private static ProtocolVersion GetUnknownVersion(int major, int minor, string prefix)
		{
			TlsUtilities.CheckUint8(major);
			TlsUtilities.CheckUint8(minor);
			int num = major << 8 | minor;
			string str = Platform.ToUpperInvariant(Convert.ToString(65536 | num, 16).Substring(1));
			return new ProtocolVersion(num, prefix + " 0x" + str);
		}

		// Token: 0x040007B3 RID: 1971
		public static readonly ProtocolVersion SSLv3 = new ProtocolVersion(768, "SSL 3.0");

		// Token: 0x040007B4 RID: 1972
		public static readonly ProtocolVersion TLSv10 = new ProtocolVersion(769, "TLS 1.0");

		// Token: 0x040007B5 RID: 1973
		public static readonly ProtocolVersion TLSv11 = new ProtocolVersion(770, "TLS 1.1");

		// Token: 0x040007B6 RID: 1974
		public static readonly ProtocolVersion TLSv12 = new ProtocolVersion(771, "TLS 1.2");

		// Token: 0x040007B7 RID: 1975
		public static readonly ProtocolVersion DTLSv10 = new ProtocolVersion(65279, "DTLS 1.0");

		// Token: 0x040007B8 RID: 1976
		public static readonly ProtocolVersion DTLSv12 = new ProtocolVersion(65277, "DTLS 1.2");

		// Token: 0x040007B9 RID: 1977
		private readonly int version;

		// Token: 0x040007BA RID: 1978
		private readonly string name;
	}
}
