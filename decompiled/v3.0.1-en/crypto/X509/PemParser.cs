using System;
using System.IO;
using System.Text;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.X509
{
	// Token: 0x02000236 RID: 566
	internal class PemParser
	{
		// Token: 0x06000EAB RID: 3755 RVA: 0x00055CD4 File Offset: 0x00053ED4
		internal PemParser(string type)
		{
			this._header1 = "-----BEGIN " + type + "-----";
			this._header2 = "-----BEGIN X509 " + type + "-----";
			this._footer1 = "-----END " + type + "-----";
			this._footer2 = "-----END X509 " + type + "-----";
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x00055D40 File Offset: 0x00053F40
		private string ReadLine(Stream inStream)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num;
			do
			{
				while ((num = inStream.ReadByte()) != 13 && num != 10 && num >= 0)
				{
					if (num != 13)
					{
						stringBuilder.Append((char)num);
					}
				}
			}
			while (num >= 0 && stringBuilder.Length == 0);
			if (num < 0)
			{
				return null;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x00055DB0 File Offset: 0x00053FB0
		internal Asn1Sequence ReadPemObject(Stream inStream)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text;
			while ((text = this.ReadLine(inStream)) != null)
			{
				if (text.StartsWith(this._header1) || text.StartsWith(this._header2))
				{
					break;
				}
			}
			while ((text = this.ReadLine(inStream)) != null)
			{
				if (text.StartsWith(this._footer1) || text.StartsWith(this._footer2))
				{
					break;
				}
				stringBuilder.Append(text);
			}
			if (stringBuilder.Length == 0)
			{
				return null;
			}
			Asn1Object asn1Object = Asn1Object.FromByteArray(Base64.Decode(stringBuilder.ToString()));
			if (!(asn1Object is Asn1Sequence))
			{
				throw new IOException("malformed PEM data encountered");
			}
			return (Asn1Sequence)asn1Object;
		}

		// Token: 0x04000AE0 RID: 2784
		private readonly string _header1;

		// Token: 0x04000AE1 RID: 2785
		private readonly string _header2;

		// Token: 0x04000AE2 RID: 2786
		private readonly string _footer1;

		// Token: 0x04000AE3 RID: 2787
		private readonly string _footer2;
	}
}
