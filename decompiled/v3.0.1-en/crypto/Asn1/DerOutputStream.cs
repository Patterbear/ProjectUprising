using System;
using System.IO;
using Org.BouncyCastle.Asn1.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000057 RID: 87
	public class DerOutputStream : FilterStream
	{
		// Token: 0x0600011B RID: 283 RVA: 0x00006288 File Offset: 0x00004488
		public DerOutputStream(Stream os) : base(os)
		{
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00006294 File Offset: 0x00004494
		private void WriteLength(int length)
		{
			if (length > 127)
			{
				int num = 1;
				uint num2 = (uint)length;
				while ((num2 >>= 8) != 0U)
				{
					num++;
				}
				this.WriteByte((byte)(num | 128));
				for (int i = (num - 1) * 8; i >= 0; i -= 8)
				{
					this.WriteByte((byte)(length >> i));
				}
			}
			else
			{
				this.WriteByte((byte)length);
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00006300 File Offset: 0x00004500
		internal void WriteEncoded(int tag, byte[] bytes)
		{
			this.WriteByte((byte)tag);
			this.WriteLength(bytes.Length);
			this.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00006320 File Offset: 0x00004520
		internal void WriteTag(int flags, int tagNo)
		{
			if (tagNo < 31)
			{
				this.WriteByte((byte)(flags | tagNo));
			}
			else
			{
				this.WriteByte((byte)(flags | 31));
				if (tagNo < 128)
				{
					this.WriteByte((byte)tagNo);
				}
				else
				{
					byte[] array = new byte[5];
					int num = array.Length;
					array[--num] = (byte)(tagNo & 127);
					do
					{
						tagNo >>= 7;
						array[--num] = (byte)((tagNo & 127) | 128);
					}
					while (tagNo > 127);
					this.Write(array, num, array.Length - num);
				}
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000063AC File Offset: 0x000045AC
		internal void WriteEncoded(int flags, int tagNo, byte[] bytes)
		{
			this.WriteTag(flags, tagNo);
			this.WriteLength(bytes.Length);
			this.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000063CC File Offset: 0x000045CC
		protected void WriteNull()
		{
			this.WriteByte(5);
			this.WriteByte(0);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x000063DC File Offset: 0x000045DC
		public virtual void WriteObject(Asn1Encodable obj)
		{
			if (obj == null)
			{
				this.WriteNull();
			}
			else
			{
				obj.ToAsn1Object().Encode(this);
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x000063FC File Offset: 0x000045FC
		public virtual void WriteObject(Asn1Object obj)
		{
			if (obj == null)
			{
				this.WriteNull();
			}
			else
			{
				obj.Encode(this);
			}
		}
	}
}
