using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Macs
{
	// Token: 0x02000126 RID: 294
	public class HMac : IMac
	{
		// Token: 0x0600058F RID: 1423 RVA: 0x000230BC File Offset: 0x000212BC
		public HMac(IDigest digest)
		{
			this.digest = digest;
			this.digestSize = digest.GetDigestSize();
			this.blockLength = digest.GetByteLength();
			this.inputPad = new byte[this.blockLength];
			this.outputBuf = new byte[this.blockLength + this.digestSize];
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x00023118 File Offset: 0x00021318
		public virtual void Init(ICipherParameters parameters)
		{
			this.digest.Reset();
			byte[] key = ((KeyParameter)parameters).GetKey();
			int num = key.Length;
			if (num > this.blockLength)
			{
				this.digest.BlockUpdate(key, 0, num);
				this.digest.DoFinal(this.inputPad, 0);
				num = this.digestSize;
			}
			else
			{
				Array.Copy(key, 0, this.inputPad, 0, num);
			}
			Array.Clear(this.inputPad, num, this.blockLength - num);
			Array.Copy(this.inputPad, 0, this.outputBuf, 0, this.blockLength);
			HMac.XorPad(this.inputPad, this.blockLength, 54);
			HMac.XorPad(this.outputBuf, this.blockLength, 92);
			if (this.digest is IMemoable)
			{
				this.opadState = ((IMemoable)this.digest).Copy();
				((IDigest)this.opadState).BlockUpdate(this.outputBuf, 0, this.blockLength);
			}
			this.digest.BlockUpdate(this.inputPad, 0, this.inputPad.Length);
			if (this.digest is IMemoable)
			{
				this.ipadState = ((IMemoable)this.digest).Copy();
			}
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00023260 File Offset: 0x00021460
		public virtual int GetMacSize()
		{
			return this.digestSize;
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00023268 File Offset: 0x00021468
		public virtual void Update(byte input)
		{
			this.digest.Update(input);
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00023278 File Offset: 0x00021478
		public virtual void BlockUpdate(byte[] input, int inOff, int len)
		{
			this.digest.BlockUpdate(input, inOff, len);
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00023288 File Offset: 0x00021488
		public virtual int DoFinal(byte[] output, int outOff)
		{
			this.digest.DoFinal(this.outputBuf, this.blockLength);
			if (this.opadState != null)
			{
				((IMemoable)this.digest).Reset(this.opadState);
				this.digest.BlockUpdate(this.outputBuf, this.blockLength, this.digest.GetDigestSize());
			}
			else
			{
				this.digest.BlockUpdate(this.outputBuf, 0, this.outputBuf.Length);
			}
			int result = this.digest.DoFinal(output, outOff);
			Array.Clear(this.outputBuf, this.blockLength, this.digestSize);
			if (this.ipadState != null)
			{
				((IMemoable)this.digest).Reset(this.ipadState);
			}
			else
			{
				this.digest.BlockUpdate(this.inputPad, 0, this.inputPad.Length);
			}
			return result;
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00023378 File Offset: 0x00021578
		public virtual void Reset()
		{
			this.digest.Reset();
			this.digest.BlockUpdate(this.inputPad, 0, this.inputPad.Length);
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x000233A0 File Offset: 0x000215A0
		private static void XorPad(byte[] pad, int len, byte n)
		{
			for (int i = 0; i < len; i++)
			{
				int num = i;
				pad[num] ^= n;
			}
		}

		// Token: 0x04000578 RID: 1400
		private const byte IPAD = 54;

		// Token: 0x04000579 RID: 1401
		private const byte OPAD = 92;

		// Token: 0x0400057A RID: 1402
		private readonly IDigest digest;

		// Token: 0x0400057B RID: 1403
		private readonly int digestSize;

		// Token: 0x0400057C RID: 1404
		private readonly int blockLength;

		// Token: 0x0400057D RID: 1405
		private IMemoable ipadState;

		// Token: 0x0400057E RID: 1406
		private IMemoable opadState;

		// Token: 0x0400057F RID: 1407
		private readonly byte[] inputPad;

		// Token: 0x04000580 RID: 1408
		private readonly byte[] outputBuf;
	}
}
