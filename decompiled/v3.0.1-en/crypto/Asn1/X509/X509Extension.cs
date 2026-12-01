using System;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x020000BA RID: 186
	public class X509Extension
	{
		// Token: 0x0600028B RID: 651 RVA: 0x0000C588 File Offset: 0x0000A788
		public X509Extension(bool critical, Asn1OctetString value)
		{
			this.critical = critical;
			this.value = value;
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600028C RID: 652 RVA: 0x0000C5A0 File Offset: 0x0000A7A0
		public bool IsCritical
		{
			get
			{
				return this.critical;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600028D RID: 653 RVA: 0x0000C5A8 File Offset: 0x0000A7A8
		public Asn1OctetString Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000C5B0 File Offset: 0x0000A7B0
		public override int GetHashCode()
		{
			int hashCode = this.Value.GetHashCode();
			return (!this.IsCritical) ? (~hashCode) : hashCode;
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000C5DC File Offset: 0x0000A7DC
		public override bool Equals(object obj)
		{
			X509Extension x509Extension = obj as X509Extension;
			return x509Extension != null && this.Value.Equals(x509Extension.Value) && this.IsCritical == x509Extension.IsCritical;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000C620 File Offset: 0x0000A820
		public static Asn1Object ConvertValueToObject(X509Extension ext)
		{
			Asn1Object result;
			try
			{
				result = Asn1Object.FromByteArray(ext.Value.GetOctets());
			}
			catch (Exception innerException)
			{
				throw new ArgumentException("can't convert extension", innerException);
			}
			return result;
		}

		// Token: 0x0400032F RID: 815
		internal bool critical;

		// Token: 0x04000330 RID: 816
		internal Asn1OctetString value;
	}
}
