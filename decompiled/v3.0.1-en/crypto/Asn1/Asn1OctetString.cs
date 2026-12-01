using System;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000029 RID: 41
	public abstract class Asn1OctetString : Asn1Object, Asn1OctetStringParser, IAsn1Convertible
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00002884 File Offset: 0x00000A84
		internal Asn1OctetString(byte[] str)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			this.str = str;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000028A4 File Offset: 0x00000AA4
		public static Asn1OctetString GetInstance(object obj)
		{
			if (obj == null || obj is Asn1OctetString)
			{
				return (Asn1OctetString)obj;
			}
			if (obj is Asn1TaggedObject)
			{
				return Asn1OctetString.GetInstance(((Asn1TaggedObject)obj).GetObject());
			}
			throw new ArgumentException("illegal object in GetInstance: " + obj.GetType().Name);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002900 File Offset: 0x00000B00
		public Stream GetOctetStream()
		{
			return new MemoryStream(this.str, false);
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002910 File Offset: 0x00000B10
		public virtual byte[] GetOctets()
		{
			return this.str;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002918 File Offset: 0x00000B18
		protected override int Asn1GetHashCode()
		{
			return Arrays.GetHashCode(this.GetOctets());
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002928 File Offset: 0x00000B28
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerOctetString derOctetString = asn1Object as DerOctetString;
			return derOctetString != null && Arrays.AreEqual(this.GetOctets(), derOctetString.GetOctets());
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002958 File Offset: 0x00000B58
		public override string ToString()
		{
			return "#" + Hex.ToHexString(this.str);
		}

		// Token: 0x040000FF RID: 255
		internal byte[] str;
	}
}
