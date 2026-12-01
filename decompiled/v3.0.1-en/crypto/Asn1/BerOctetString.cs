using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000037 RID: 55
	public class BerOctetString : DerOctetString, IEnumerable
	{
		// Token: 0x06000062 RID: 98 RVA: 0x000036C4 File Offset: 0x000018C4
		public BerOctetString(byte[] str) : base(str)
		{
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000036D0 File Offset: 0x000018D0
		public BerOctetString(IEnumerable octets) : base(BerOctetString.ToBytes(octets))
		{
			this.octs = octets;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000036E8 File Offset: 0x000018E8
		private static byte[] ToBytes(IEnumerable octs)
		{
			MemoryStream memoryStream = new MemoryStream();
			IEnumerator enumerator = octs.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DerOctetString derOctetString = (DerOctetString)obj;
					byte[] octets = derOctetString.GetOctets();
					memoryStream.Write(octets, 0, octets.Length);
				}
			}
			finally
			{
				IDisposable disposable;
				if ((disposable = (enumerator as IDisposable)) != null)
				{
					disposable.Dispose();
				}
			}
			return memoryStream.ToArray();
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003764 File Offset: 0x00001964
		public override byte[] GetOctets()
		{
			return this.str;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000376C File Offset: 0x0000196C
		public IEnumerator GetEnumerator()
		{
			if (this.octs == null)
			{
				return this.GenerateOcts().GetEnumerator();
			}
			return this.octs.GetEnumerator();
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003790 File Offset: 0x00001990
		private IList GenerateOcts()
		{
			IList list = Platform.CreateArrayList();
			for (int i = 0; i < this.str.Length; i += 1000)
			{
				int num = Math.Min(this.str.Length, i + 1000);
				byte[] array = new byte[num - i];
				Array.Copy(this.str, i, array, 0, array.Length);
				list.Add(new DerOctetString(array));
			}
			return list;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003800 File Offset: 0x00001A00
		internal override void Encode(DerOutputStream derOut)
		{
			if (derOut is Asn1OutputStream || derOut is BerOutputStream)
			{
				derOut.WriteByte(36);
				derOut.WriteByte(128);
				IEnumerator enumerator = this.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DerOctetString obj2 = (DerOctetString)obj;
						derOut.WriteObject(obj2);
					}
				}
				finally
				{
					IDisposable disposable;
					if ((disposable = (enumerator as IDisposable)) != null)
					{
						disposable.Dispose();
					}
				}
				derOut.WriteByte(0);
				derOut.WriteByte(0);
			}
			else
			{
				base.Encode(derOut);
			}
		}

		// Token: 0x0400010A RID: 266
		private const int MaxLength = 1000;

		// Token: 0x0400010B RID: 267
		private readonly IEnumerable octs;
	}
}
