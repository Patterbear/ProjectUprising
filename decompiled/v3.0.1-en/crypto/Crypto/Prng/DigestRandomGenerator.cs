using System;

namespace Org.BouncyCastle.Crypto.Prng
{
	// Token: 0x02000153 RID: 339
	public class DigestRandomGenerator : IRandomGenerator
	{
		// Token: 0x0600068B RID: 1675 RVA: 0x0002712C File Offset: 0x0002532C
		public DigestRandomGenerator(IDigest digest)
		{
			this.digest = digest;
			this.seed = new byte[digest.GetDigestSize()];
			this.seedCounter = 1L;
			this.state = new byte[digest.GetDigestSize()];
			this.stateCounter = 1L;
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00027178 File Offset: 0x00025378
		public void AddSeedMaterial(byte[] inSeed)
		{
			lock (this)
			{
				this.DigestUpdate(inSeed);
				this.DigestUpdate(this.seed);
				this.DigestDoFinal(this.seed);
			}
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x000271C8 File Offset: 0x000253C8
		public void AddSeedMaterial(long rSeed)
		{
			lock (this)
			{
				this.DigestAddCounter(rSeed);
				this.DigestUpdate(this.seed);
				this.DigestDoFinal(this.seed);
			}
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x00027218 File Offset: 0x00025418
		public void NextBytes(byte[] bytes)
		{
			this.NextBytes(bytes, 0, bytes.Length);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00027228 File Offset: 0x00025428
		public void NextBytes(byte[] bytes, int start, int len)
		{
			lock (this)
			{
				int num = 0;
				this.GenerateState();
				int num2 = start + len;
				for (int i = start; i < num2; i++)
				{
					if (num == this.state.Length)
					{
						this.GenerateState();
						num = 0;
					}
					bytes[i] = this.state[num++];
				}
			}
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x0002729C File Offset: 0x0002549C
		private void CycleSeed()
		{
			this.DigestUpdate(this.seed);
			long seedVal;
			this.seedCounter = (seedVal = this.seedCounter) + 1L;
			this.DigestAddCounter(seedVal);
			this.DigestDoFinal(this.seed);
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x000272DC File Offset: 0x000254DC
		private void GenerateState()
		{
			long seedVal;
			this.stateCounter = (seedVal = this.stateCounter) + 1L;
			this.DigestAddCounter(seedVal);
			this.DigestUpdate(this.state);
			this.DigestUpdate(this.seed);
			this.DigestDoFinal(this.state);
			if (this.stateCounter % 10L == 0L)
			{
				this.CycleSeed();
			}
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0002733C File Offset: 0x0002553C
		private void DigestAddCounter(long seedVal)
		{
			ulong num = (ulong)seedVal;
			for (int num2 = 0; num2 != 8; num2++)
			{
				this.digest.Update((byte)num);
				num >>= 8;
			}
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00027370 File Offset: 0x00025570
		private void DigestUpdate(byte[] inSeed)
		{
			this.digest.BlockUpdate(inSeed, 0, inSeed.Length);
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x00027384 File Offset: 0x00025584
		private void DigestDoFinal(byte[] result)
		{
			this.digest.DoFinal(result, 0);
		}

		// Token: 0x04000613 RID: 1555
		private const long CYCLE_COUNT = 10L;

		// Token: 0x04000614 RID: 1556
		private long stateCounter;

		// Token: 0x04000615 RID: 1557
		private long seedCounter;

		// Token: 0x04000616 RID: 1558
		private IDigest digest;

		// Token: 0x04000617 RID: 1559
		private byte[] state;

		// Token: 0x04000618 RID: 1560
		private byte[] seed;
	}
}
