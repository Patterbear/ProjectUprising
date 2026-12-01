using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Digests
{
	// Token: 0x020000FA RID: 250
	public class Sha3Digest : IDigest, IMemoable
	{
		// Token: 0x06000448 RID: 1096 RVA: 0x0001AA60 File Offset: 0x00018C60
		public Sha3Digest(int bitLength)
		{
			this.Init(bitLength);
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0001AAC0 File Offset: 0x00018CC0
		public Sha3Digest(Sha3Digest source)
		{
			this.CopyIn(source);
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0001AB38 File Offset: 0x00018D38
		private static ulong[] KeccakInitializeRoundConstants()
		{
			ulong[] array = new ulong[24];
			byte b = 1;
			for (int i = 0; i < 24; i++)
			{
				array[i] = 0UL;
				for (int j = 0; j < 7; j++)
				{
					int num = (1 << j) - 1;
					bool flag = (b & 1) != 0;
					if (flag)
					{
						array[i] ^= 1UL << num;
					}
					bool flag2 = (b & 128) != 0;
					b = (byte)(b << 1);
					if (flag2)
					{
						b ^= 113;
					}
				}
			}
			return array;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0001ABCC File Offset: 0x00018DCC
		private static int[] KeccakInitializeRhoOffsets()
		{
			int[] array = new int[25];
			int num = 0;
			array[0] = num;
			int num2 = 1;
			int num3 = 0;
			for (int i = 1; i < 25; i++)
			{
				num = (num + i & 63);
				array[num2 % 5 + 5 * (num3 % 5)] = num;
				int num4 = (0 * num2 + num3) % 5;
				int num5 = (2 * num2 + 3 * num3) % 5;
				num2 = num4;
				num3 = num5;
			}
			return array;
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0001AC34 File Offset: 0x00018E34
		private void ClearDataQueueSection(int off, int len)
		{
			for (int num = off; num != off + len; num++)
			{
				this.dataQueue[num] = 0;
			}
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0001AC60 File Offset: 0x00018E60
		private void CopyIn(Sha3Digest source)
		{
			Array.Copy(source.state, 0, this.state, 0, source.state.Length);
			Array.Copy(source.dataQueue, 0, this.dataQueue, 0, source.dataQueue.Length);
			this.rate = source.rate;
			this.bitsInQueue = source.bitsInQueue;
			this.fixedOutputLength = source.fixedOutputLength;
			this.squeezing = source.squeezing;
			this.bitsAvailableForSqueezing = source.bitsAvailableForSqueezing;
			this.chunk = Arrays.Clone(source.chunk);
			this.oneByte = Arrays.Clone(source.oneByte);
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x0001AD04 File Offset: 0x00018F04
		public virtual string AlgorithmName
		{
			get
			{
				return "SHA3-" + this.fixedOutputLength;
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0001AD1C File Offset: 0x00018F1C
		public virtual int GetDigestSize()
		{
			return this.fixedOutputLength / 8;
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0001AD28 File Offset: 0x00018F28
		public virtual void Update(byte input)
		{
			this.oneByte[0] = input;
			this.DoUpdate(this.oneByte, 0, 8L);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0001AD44 File Offset: 0x00018F44
		public virtual void BlockUpdate(byte[] input, int inOff, int len)
		{
			this.DoUpdate(input, inOff, (long)len * 8L);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0001AD54 File Offset: 0x00018F54
		public virtual int DoFinal(byte[] output, int outOff)
		{
			this.Squeeze(output, outOff, (long)this.fixedOutputLength);
			this.Reset();
			return this.GetDigestSize();
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0001AD74 File Offset: 0x00018F74
		public virtual void Reset()
		{
			this.Init(this.fixedOutputLength);
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0001AD84 File Offset: 0x00018F84
		public virtual int GetByteLength()
		{
			return this.rate / 8;
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0001AD90 File Offset: 0x00018F90
		private void Init(int bitLength)
		{
			if (bitLength != 0)
			{
				if (bitLength == 224)
				{
					this.InitSponge(1152, 448);
					return;
				}
				if (bitLength == 256)
				{
					this.InitSponge(1088, 512);
					return;
				}
				if (bitLength != 288)
				{
					if (bitLength == 384)
					{
						this.InitSponge(832, 768);
						return;
					}
					if (bitLength != 512)
					{
						throw new ArgumentException("must be one of 224, 256, 384, or 512.", "bitLength");
					}
					this.InitSponge(576, 1024);
					return;
				}
			}
			this.InitSponge(1024, 576);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0001AE5C File Offset: 0x0001905C
		private void DoUpdate(byte[] data, int off, long databitlen)
		{
			if (databitlen % 8L == 0L)
			{
				this.Absorb(data, off, databitlen);
			}
			else
			{
				this.Absorb(data, off, databitlen - databitlen % 8L);
				this.Absorb(new byte[]
				{
					(byte)(data[off + (int)(databitlen / 8L)] >> (int)(8L - databitlen % 8L))
				}, off, databitlen % 8L);
			}
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0001AEBC File Offset: 0x000190BC
		private void InitSponge(int rate, int capacity)
		{
			if (rate + capacity != 1600)
			{
				throw new InvalidOperationException("rate + capacity != 1600");
			}
			if (rate <= 0 || rate >= 1600 || rate % 64 != 0)
			{
				throw new InvalidOperationException("invalid rate value");
			}
			this.rate = rate;
			this.fixedOutputLength = 0;
			Arrays.Fill(this.state, 0);
			Arrays.Fill(this.dataQueue, 0);
			this.bitsInQueue = 0;
			this.squeezing = false;
			this.bitsAvailableForSqueezing = 0;
			this.fixedOutputLength = capacity / 2;
			this.chunk = new byte[rate / 8];
			this.oneByte = new byte[1];
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0001AF68 File Offset: 0x00019168
		private void AbsorbQueue()
		{
			this.KeccakAbsorb(this.state, this.dataQueue, this.rate / 8);
			this.bitsInQueue = 0;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0001AF8C File Offset: 0x0001918C
		private void Absorb(byte[] data, int off, long databitlen)
		{
			if (this.bitsInQueue % 8 != 0)
			{
				throw new InvalidOperationException("attempt to absorb with odd length queue.");
			}
			if (this.squeezing)
			{
				throw new InvalidOperationException("attempt to absorb while squeezing.");
			}
			long num = 0L;
			while (num < databitlen)
			{
				if (this.bitsInQueue == 0 && databitlen >= (long)this.rate && num <= databitlen - (long)this.rate)
				{
					long num2 = (databitlen - num) / (long)this.rate;
					for (long num3 = 0L; num3 < num2; num3 += 1L)
					{
						Array.Copy(data, (int)((long)off + num / 8L + num3 * (long)this.chunk.Length), this.chunk, 0, this.chunk.Length);
						this.KeccakAbsorb(this.state, this.chunk, this.chunk.Length);
					}
					num += num2 * (long)this.rate;
				}
				else
				{
					int num4 = (int)(databitlen - num);
					if (num4 + this.bitsInQueue > this.rate)
					{
						num4 = this.rate - this.bitsInQueue;
					}
					int num5 = num4 % 8;
					num4 -= num5;
					Array.Copy(data, off + (int)(num / 8L), this.dataQueue, this.bitsInQueue / 8, num4 / 8);
					this.bitsInQueue += num4;
					num += (long)num4;
					if (this.bitsInQueue == this.rate)
					{
						this.AbsorbQueue();
					}
					if (num5 > 0)
					{
						int num6 = (1 << num5) - 1;
						this.dataQueue[this.bitsInQueue / 8] = (byte)((int)data[off + (int)(num / 8L)] & num6);
						this.bitsInQueue += num5;
						num += (long)num5;
					}
				}
			}
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0001B130 File Offset: 0x00019330
		private void PadAndSwitchToSqueezingPhase()
		{
			if (this.bitsInQueue + 1 == this.rate)
			{
				byte[] array = this.dataQueue;
				int num = this.bitsInQueue / 8;
				array[num] |= (byte)(1 << this.bitsInQueue % 8);
				this.AbsorbQueue();
				this.ClearDataQueueSection(0, this.rate / 8);
			}
			else
			{
				this.ClearDataQueueSection((this.bitsInQueue + 7) / 8, this.rate / 8 - (this.bitsInQueue + 7) / 8);
				byte[] array2 = this.dataQueue;
				int num2 = this.bitsInQueue / 8;
				array2[num2] |= (byte)(1 << this.bitsInQueue % 8);
			}
			byte[] array3 = this.dataQueue;
			int num3 = (this.rate - 1) / 8;
			array3[num3] |= (byte)(1 << (this.rate - 1) % 8);
			this.AbsorbQueue();
			if (this.rate == 1024)
			{
				this.KeccakExtract1024bits(this.state, this.dataQueue);
				this.bitsAvailableForSqueezing = 1024;
			}
			else
			{
				this.KeccakExtract(this.state, this.dataQueue, this.rate / 64);
				this.bitsAvailableForSqueezing = this.rate;
			}
			this.squeezing = true;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0001B26C File Offset: 0x0001946C
		private void Squeeze(byte[] output, int offset, long outputLength)
		{
			if (!this.squeezing)
			{
				this.PadAndSwitchToSqueezingPhase();
			}
			if (outputLength % 8L != 0L)
			{
				throw new InvalidOperationException("outputLength not a multiple of 8");
			}
			int num2;
			for (long num = 0L; num < outputLength; num += (long)num2)
			{
				if (this.bitsAvailableForSqueezing == 0)
				{
					this.KeccakPermutation(this.state);
					if (this.rate == 1024)
					{
						this.KeccakExtract1024bits(this.state, this.dataQueue);
						this.bitsAvailableForSqueezing = 1024;
					}
					else
					{
						this.KeccakExtract(this.state, this.dataQueue, this.rate / 64);
						this.bitsAvailableForSqueezing = this.rate;
					}
				}
				num2 = this.bitsAvailableForSqueezing;
				if ((long)num2 > outputLength - num)
				{
					num2 = (int)(outputLength - num);
				}
				Array.Copy(this.dataQueue, (this.rate - this.bitsAvailableForSqueezing) / 8, output, offset + (int)(num / 8L), num2 / 8);
				this.bitsAvailableForSqueezing -= num2;
			}
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0001B370 File Offset: 0x00019570
		private static void FromBytesToWords(ulong[] stateAsWords, byte[] state)
		{
			for (int i = 0; i < 25; i++)
			{
				stateAsWords[i] = 0UL;
				int num = i * 8;
				for (int j = 0; j < 8; j++)
				{
					stateAsWords[i] |= ((ulong)state[num + j] & 255UL) << 8 * j;
				}
			}
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0001B3CC File Offset: 0x000195CC
		private static void FromWordsToBytes(byte[] state, ulong[] stateAsWords)
		{
			for (int i = 0; i < 25; i++)
			{
				int num = i * 8;
				for (int j = 0; j < 8; j++)
				{
					state[num + j] = (byte)(stateAsWords[i] >> 8 * j);
				}
			}
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0001B414 File Offset: 0x00019614
		private void KeccakPermutation(byte[] state)
		{
			ulong[] stateAsWords = new ulong[state.Length / 8];
			Sha3Digest.FromBytesToWords(stateAsWords, state);
			this.KeccakPermutationOnWords(stateAsWords);
			Sha3Digest.FromWordsToBytes(state, stateAsWords);
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0001B444 File Offset: 0x00019644
		private void KeccakPermutationAfterXor(byte[] state, byte[] data, int dataLengthInBytes)
		{
			for (int i = 0; i < dataLengthInBytes; i++)
			{
				int num = i;
				state[num] ^= data[i];
			}
			this.KeccakPermutation(state);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0001B47C File Offset: 0x0001967C
		private void KeccakPermutationOnWords(ulong[] state)
		{
			for (int i = 0; i < 24; i++)
			{
				this.Theta(state);
				this.Rho(state);
				this.Pi(state);
				this.Chi(state);
				Sha3Digest.Iota(state, i);
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0001B4C0 File Offset: 0x000196C0
		private void Theta(ulong[] A)
		{
			for (int i = 0; i < 5; i++)
			{
				this.C[i] = 0UL;
				for (int j = 0; j < 5; j++)
				{
					this.C[i] ^= A[i + 5 * j];
				}
			}
			for (int k = 0; k < 5; k++)
			{
				ulong num = this.C[(k + 1) % 5] << 1 ^ this.C[(k + 1) % 5] >> 63 ^ this.C[(k + 4) % 5];
				for (int l = 0; l < 5; l++)
				{
					A[k + 5 * l] ^= num;
				}
			}
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0001B578 File Offset: 0x00019778
		private void Rho(ulong[] A)
		{
			for (int i = 0; i < 5; i++)
			{
				for (int j = 0; j < 5; j++)
				{
					int num = i + 5 * j;
					A[num] = ((Sha3Digest.KeccakRhoOffsets[num] == 0) ? A[num] : (A[num] << Sha3Digest.KeccakRhoOffsets[num] ^ A[num] >> 64 - Sha3Digest.KeccakRhoOffsets[num]));
				}
			}
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0001B5E8 File Offset: 0x000197E8
		private void Pi(ulong[] A)
		{
			Array.Copy(A, 0, this.tempA, 0, this.tempA.Length);
			for (int i = 0; i < 5; i++)
			{
				for (int j = 0; j < 5; j++)
				{
					A[j + 5 * ((2 * i + 3 * j) % 5)] = this.tempA[i + 5 * j];
				}
			}
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0001B64C File Offset: 0x0001984C
		private void Chi(ulong[] A)
		{
			for (int i = 0; i < 5; i++)
			{
				for (int j = 0; j < 5; j++)
				{
					this.chiC[j] = (A[j + 5 * i] ^ (~A[(j + 1) % 5 + 5 * i] & A[(j + 2) % 5 + 5 * i]));
				}
				for (int k = 0; k < 5; k++)
				{
					A[k + 5 * i] = this.chiC[k];
				}
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0001B6C8 File Offset: 0x000198C8
		private static void Iota(ulong[] A, int indexRound)
		{
			A[0] ^= Sha3Digest.KeccakRoundConstants[indexRound];
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0001B6DC File Offset: 0x000198DC
		private void KeccakAbsorb(byte[] byteState, byte[] data, int dataInBytes)
		{
			this.KeccakPermutationAfterXor(byteState, data, dataInBytes);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0001B6E8 File Offset: 0x000198E8
		private void KeccakExtract1024bits(byte[] byteState, byte[] data)
		{
			Array.Copy(byteState, 0, data, 0, 128);
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0001B6F8 File Offset: 0x000198F8
		private void KeccakExtract(byte[] byteState, byte[] data, int laneCount)
		{
			Array.Copy(byteState, 0, data, 0, laneCount * 8);
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0001B708 File Offset: 0x00019908
		public IMemoable Copy()
		{
			return new Sha3Digest(this);
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0001B710 File Offset: 0x00019910
		public void Reset(IMemoable other)
		{
			Sha3Digest source = (Sha3Digest)other;
			this.CopyIn(source);
		}

		// Token: 0x040004B7 RID: 1207
		private static readonly ulong[] KeccakRoundConstants = Sha3Digest.KeccakInitializeRoundConstants();

		// Token: 0x040004B8 RID: 1208
		private static readonly int[] KeccakRhoOffsets = Sha3Digest.KeccakInitializeRhoOffsets();

		// Token: 0x040004B9 RID: 1209
		private byte[] state = new byte[200];

		// Token: 0x040004BA RID: 1210
		private byte[] dataQueue = new byte[192];

		// Token: 0x040004BB RID: 1211
		private int rate;

		// Token: 0x040004BC RID: 1212
		private int bitsInQueue;

		// Token: 0x040004BD RID: 1213
		private int fixedOutputLength;

		// Token: 0x040004BE RID: 1214
		private bool squeezing;

		// Token: 0x040004BF RID: 1215
		private int bitsAvailableForSqueezing;

		// Token: 0x040004C0 RID: 1216
		private byte[] chunk;

		// Token: 0x040004C1 RID: 1217
		private byte[] oneByte;

		// Token: 0x040004C2 RID: 1218
		private ulong[] C = new ulong[5];

		// Token: 0x040004C3 RID: 1219
		private ulong[] tempA = new ulong[25];

		// Token: 0x040004C4 RID: 1220
		private ulong[] chiC = new ulong[5];
	}
}
