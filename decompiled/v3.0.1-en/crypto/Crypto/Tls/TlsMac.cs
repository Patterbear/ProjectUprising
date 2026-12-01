using System;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200019C RID: 412
	public class TlsMac
	{
		// Token: 0x06000877 RID: 2167 RVA: 0x0002E598 File Offset: 0x0002C798
		public TlsMac(TlsContext context, IDigest digest, byte[] key, int keyOff, int keyLen)
		{
			this.context = context;
			KeyParameter keyParameter = new KeyParameter(key, keyOff, keyLen);
			this.secret = Arrays.Clone(keyParameter.GetKey());
			if (digest is LongDigest)
			{
				this.digestBlockSize = 128;
				this.digestOverhead = 16;
			}
			else
			{
				this.digestBlockSize = 64;
				this.digestOverhead = 8;
			}
			if (TlsUtilities.IsSsl(context))
			{
				this.mac = new Ssl3Mac(digest);
				if (digest.GetDigestSize() == 20)
				{
					this.digestOverhead = 4;
				}
			}
			else
			{
				this.mac = new HMac(digest);
			}
			this.mac.Init(keyParameter);
			this.macLength = this.mac.GetMacSize();
			if (context.SecurityParameters.truncatedHMac)
			{
				this.macLength = Math.Min(this.macLength, 10);
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000878 RID: 2168 RVA: 0x0002E67C File Offset: 0x0002C87C
		public virtual int Size
		{
			get
			{
				return this.macLength;
			}
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0002E684 File Offset: 0x0002C884
		public virtual byte[] CalculateMac(long seqNo, byte type, byte[] message, int offset, int length)
		{
			ProtocolVersion serverVersion = this.context.ServerVersion;
			bool isSsl = serverVersion.IsSsl;
			byte[] array = new byte[(!isSsl) ? 13 : 11];
			TlsUtilities.WriteUint64(seqNo, array, 0);
			TlsUtilities.WriteUint8(type, array, 8);
			if (!isSsl)
			{
				TlsUtilities.WriteVersion(serverVersion, array, 9);
			}
			TlsUtilities.WriteUint16(length, array, array.Length - 2);
			this.mac.BlockUpdate(array, 0, array.Length);
			this.mac.BlockUpdate(message, offset, length);
			return this.Truncate(MacUtilities.DoFinal(this.mac));
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0002E718 File Offset: 0x0002C918
		public virtual byte[] CalculateMacConstantTime(long seqNo, byte type, byte[] message, int offset, int length, int fullLength, byte[] dummyData)
		{
			byte[] result = this.CalculateMac(seqNo, type, message, offset, length);
			int num = (!TlsUtilities.IsSsl(this.context)) ? 13 : 11;
			int num2 = this.GetDigestBlockCount(num + fullLength) - this.GetDigestBlockCount(num + length);
			while (--num2 >= 0)
			{
				this.mac.BlockUpdate(dummyData, 0, this.digestBlockSize);
			}
			this.mac.Update(dummyData[0]);
			this.mac.Reset();
			return result;
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0002E7A4 File Offset: 0x0002C9A4
		protected virtual int GetDigestBlockCount(int inputLength)
		{
			return (inputLength + this.digestOverhead) / this.digestBlockSize;
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0002E7B8 File Offset: 0x0002C9B8
		protected virtual byte[] Truncate(byte[] bs)
		{
			if (bs.Length <= this.macLength)
			{
				return bs;
			}
			return Arrays.CopyOf(bs, this.macLength);
		}

		// Token: 0x04000831 RID: 2097
		protected readonly TlsContext context;

		// Token: 0x04000832 RID: 2098
		protected readonly byte[] secret;

		// Token: 0x04000833 RID: 2099
		protected readonly IMac mac;

		// Token: 0x04000834 RID: 2100
		protected readonly int digestBlockSize;

		// Token: 0x04000835 RID: 2101
		protected readonly int digestOverhead;

		// Token: 0x04000836 RID: 2102
		protected readonly int macLength;
	}
}
