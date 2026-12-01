using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000028 RID: 40
	public abstract class Asn1Object : Asn1Encodable
	{
		// Token: 0x06000021 RID: 33 RVA: 0x00002824 File Offset: 0x00000A24
		public static Asn1Object FromByteArray(byte[] data)
		{
			Asn1Object result;
			try
			{
				result = new Asn1InputStream(data).ReadObject();
			}
			catch (InvalidCastException)
			{
				throw new IOException("cannot recognise object in stream");
			}
			return result;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x0000286C File Offset: 0x00000A6C
		public sealed override Asn1Object ToAsn1Object()
		{
			return this;
		}

		// Token: 0x06000023 RID: 35
		internal abstract void Encode(DerOutputStream derOut);

		// Token: 0x06000024 RID: 36
		protected abstract bool Asn1Equals(Asn1Object asn1Object);

		// Token: 0x06000025 RID: 37
		protected abstract int Asn1GetHashCode();

		// Token: 0x06000026 RID: 38 RVA: 0x00002870 File Offset: 0x00000A70
		internal bool CallAsn1Equals(Asn1Object obj)
		{
			return this.Asn1Equals(obj);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x0000287C File Offset: 0x00000A7C
		internal int CallAsn1GetHashCode()
		{
			return this.Asn1GetHashCode();
		}
	}
}
