using System;

namespace Org.BouncyCastle.Utilities.Zlib
{
	// Token: 0x0200022C RID: 556
	internal sealed class InfBlocks
	{
		// Token: 0x06000E68 RID: 3688 RVA: 0x00051A00 File Offset: 0x0004FC00
		internal InfBlocks(ZStream z, object checkfn, int w)
		{
			this.hufts = new int[4320];
			this.window = new byte[w];
			this.end = w;
			this.checkfn = checkfn;
			this.mode = 0;
			this.reset(z, null);
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x00051AAC File Offset: 0x0004FCAC
		internal void reset(ZStream z, long[] c)
		{
			if (c != null)
			{
				c[0] = this.check;
			}
			if (this.mode == 4 || this.mode == 5)
			{
			}
			if (this.mode == 6)
			{
				this.codes.free(z);
			}
			this.mode = 0;
			this.bitk = 0;
			this.bitb = 0;
			this.read = (this.write = 0);
			if (this.checkfn != null)
			{
				z.adler = (this.check = z._adler.adler32(0L, null, 0, 0));
			}
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x00051B48 File Offset: 0x0004FD48
		internal int proc(ZStream z, int r)
		{
			int num = z.next_in_index;
			int num2 = z.avail_in;
			int num3 = this.bitb;
			int i = this.bitk;
			int num4 = this.write;
			int num5 = (num4 >= this.read) ? (this.end - num4) : (this.read - num4 - 1);
			int num6;
			for (;;)
			{
				switch (this.mode)
				{
				case 0:
					while (i < 3)
					{
						if (num2 == 0)
						{
							goto IL_9D;
						}
						r = 0;
						num2--;
						num3 |= (int)(z.next_in[num++] & byte.MaxValue) << i;
						i += 8;
					}
					num6 = (num3 & 7);
					this.last = (num6 & 1);
					switch (num6 >> 1)
					{
					case 0:
						num3 >>= 3;
						i -= 3;
						num6 = (i & 7);
						num3 >>= num6;
						i -= num6;
						this.mode = 1;
						break;
					case 1:
					{
						int[] array = new int[1];
						int[] array2 = new int[1];
						int[][] array3 = new int[1][];
						int[][] array4 = new int[1][];
						InfTree.inflate_trees_fixed(array, array2, array3, array4, z);
						this.codes.init(array[0], array2[0], array3[0], 0, array4[0], 0, z);
						num3 >>= 3;
						i -= 3;
						this.mode = 6;
						break;
					}
					case 2:
						num3 >>= 3;
						i -= 3;
						this.mode = 3;
						break;
					case 3:
						goto IL_1D2;
					}
					continue;
				case 1:
					while (i < 32)
					{
						if (num2 == 0)
						{
							goto IL_24E;
						}
						r = 0;
						num2--;
						num3 |= (int)(z.next_in[num++] & byte.MaxValue) << i;
						i += 8;
					}
					if ((~num3 >> 16 & 65535) != (num3 & 65535))
					{
						goto Block_8;
					}
					this.left = (num3 & 65535);
					i = (num3 = 0);
					this.mode = ((this.left == 0) ? ((this.last == 0) ? 0 : 7) : 2);
					continue;
				case 2:
					if (num2 == 0)
					{
						goto Block_11;
					}
					if (num5 == 0)
					{
						if (num4 == this.end && this.read != 0)
						{
							num4 = 0;
							num5 = ((num4 >= this.read) ? (this.end - num4) : (this.read - num4 - 1));
						}
						if (num5 == 0)
						{
							this.write = num4;
							r = this.inflate_flush(z, r);
							num4 = this.write;
							num5 = ((num4 >= this.read) ? (this.end - num4) : (this.read - num4 - 1));
							if (num4 == this.end && this.read != 0)
							{
								num4 = 0;
								num5 = ((num4 >= this.read) ? (this.end - num4) : (this.read - num4 - 1));
							}
							if (num5 == 0)
							{
								goto Block_21;
							}
						}
					}
					r = 0;
					num6 = this.left;
					if (num6 > num2)
					{
						num6 = num2;
					}
					if (num6 > num5)
					{
						num6 = num5;
					}
					Array.Copy(z.next_in, num, this.window, num4, num6);
					num += num6;
					num2 -= num6;
					num4 += num6;
					num5 -= num6;
					if ((this.left -= num6) != 0)
					{
						continue;
					}
					this.mode = ((this.last == 0) ? 0 : 7);
					continue;
				case 3:
					while (i < 14)
					{
						if (num2 == 0)
						{
							goto IL_574;
						}
						r = 0;
						num2--;
						num3 |= (int)(z.next_in[num++] & byte.MaxValue) << i;
						i += 8;
					}
					num6 = (this.table = (num3 & 16383));
					if ((num6 & 31) > 29 || (num6 >> 5 & 31) > 29)
					{
						goto IL_60B;
					}
					num6 = 258 + (num6 & 31) + (num6 >> 5 & 31);
					if (this.blens == null || this.blens.Length < num6)
					{
						this.blens = new int[num6];
					}
					else
					{
						for (int j = 0; j < num6; j++)
						{
							this.blens[j] = 0;
						}
					}
					num3 >>= 14;
					i -= 14;
					this.index = 0;
					this.mode = 4;
					goto IL_6DF;
				case 4:
					goto IL_6DF;
				case 5:
					goto IL_880;
				case 6:
					goto IL_C72;
				case 7:
					goto IL_D4C;
				case 8:
					goto IL_DEF;
				case 9:
					goto IL_E36;
				}
				break;
				for (;;)
				{
					IL_880:
					num6 = this.table;
					if (this.index >= 258 + (num6 & 31) + (num6 >> 5 & 31))
					{
						break;
					}
					num6 = this.bb[0];
					while (i < num6)
					{
						if (num2 == 0)
						{
							goto IL_8C5;
						}
						r = 0;
						num2--;
						num3 |= (int)(z.next_in[num++] & byte.MaxValue) << i;
						i += 8;
					}
					if (this.tb[0] == -1)
					{
					}
					num6 = this.hufts[(this.tb[0] + (num3 & InfBlocks.inflate_mask[num6])) * 3 + 1];
					int num7 = this.hufts[(this.tb[0] + (num3 & InfBlocks.inflate_mask[num6])) * 3 + 2];
					if (num7 < 16)
					{
						num3 >>= num6;
						i -= num6;
						this.blens[this.index++] = num7;
					}
					else
					{
						int num8 = (num7 != 18) ? (num7 - 14) : 7;
						int num9 = (num7 != 18) ? 3 : 11;
						while (i < num6 + num8)
						{
							if (num2 == 0)
							{
								goto IL_9F1;
							}
							r = 0;
							num2--;
							num3 |= (int)(z.next_in[num++] & byte.MaxValue) << i;
							i += 8;
						}
						num3 >>= num6;
						i -= num6;
						num9 += (num3 & InfBlocks.inflate_mask[num8]);
						num3 >>= num8;
						i -= num8;
						num8 = this.index;
						num6 = this.table;
						if (num8 + num9 > 258 + (num6 & 31) + (num6 >> 5 & 31) || (num7 == 16 && num8 < 1))
						{
							goto IL_AC5;
						}
						num7 = ((num7 != 16) ? 0 : this.blens[num8 - 1]);
						do
						{
							this.blens[num8++] = num7;
						}
						while (--num9 != 0);
						this.index = num8;
					}
				}
				this.tb[0] = -1;
				int[] array5 = new int[1];
				int[] array6 = new int[1];
				int[] array7 = new int[1];
				int[] array8 = new int[1];
				array5[0] = 9;
				array6[0] = 6;
				num6 = this.table;
				num6 = this.inftree.inflate_trees_dynamic(257 + (num6 & 31), 1 + (num6 >> 5 & 31), this.blens, array5, array6, array7, array8, this.hufts, z);
				if (num6 != 0)
				{
					goto Block_48;
				}
				this.codes.init(array5[0], array6[0], this.hufts, array7[0], this.hufts, array8[0], z);
				this.mode = 6;
				goto IL_C72;
				continue;
				IL_C72:
				this.bitb = num3;
				this.bitk = i;
				z.avail_in = num2;
				z.total_in += (long)(num - z.next_in_index);
				z.next_in_index = num;
				this.write = num4;
				if ((r = this.codes.proc(this, z, r)) != 1)
				{
					goto Block_50;
				}
				r = 0;
				this.codes.free(z);
				num = z.next_in_index;
				num2 = z.avail_in;
				num3 = this.bitb;
				i = this.bitk;
				num4 = this.write;
				num5 = ((num4 >= this.read) ? (this.end - num4) : (this.read - num4 - 1));
				if (this.last == 0)
				{
					this.mode = 0;
					continue;
				}
				goto IL_D40;
				IL_6DF:
				while (this.index < 4 + (this.table >> 10))
				{
					while (i < 3)
					{
						if (num2 == 0)
						{
							goto IL_6F8;
						}
						r = 0;
						num2--;
						num3 |= (int)(z.next_in[num++] & byte.MaxValue) << i;
						i += 8;
					}
					this.blens[InfBlocks.border[this.index++]] = (num3 & 7);
					num3 >>= 3;
					i -= 3;
				}
				while (this.index < 19)
				{
					this.blens[InfBlocks.border[this.index++]] = 0;
				}
				this.bb[0] = 7;
				num6 = this.inftree.inflate_trees_bits(this.blens, this.bb, this.tb, this.hufts, z);
				if (num6 != 0)
				{
					goto Block_34;
				}
				this.index = 0;
				this.mode = 5;
				goto IL_880;
			}
			r = -2;
			this.bitb = num3;
			this.bitk = i;
			z.avail_in = num2;
			z.total_in += (long)(num - z.next_in_index);
			z.next_in_index = num;
			this.write = num4;
			return this.inflate_flush(z, r);
			IL_9D:
			this.bitb = num3;
			this.bitk = i;
			z.avail_in = num2;
			z.total_in += (long)(num - z.next_in_index);
			z.next_in_index = num;
			this.write = num4;
			return this.inflate_flush(z, r);
			IL_1D2:
			num3 >>= 3;
			i -= 3;
			this.mode = 9;
			z.msg = "invalid block type";
			r = -3;
			this.bitb = num3;
			this.bitk = i;
			z.avail_in = num2;
			z.total_in += (long)(num - z.next_in_index);
			z.next_in_index = num;
			this.write = num4;
			return this.inflate_flush(z, r);
			IL_24E:
			this.bitb = num3;
			this.bitk = i;
			z.avail_in = num2;
			z.total_in += (long)(num - z.next_in_index);
			z.next_in_index = num;
			this.write = num4;
			return this.inflate_flush(z, r);
			Block_8:
			this.mode = 9;
			z.msg = "invalid stored block lengths";
			r = -3;
			this.bitb = num3;
			this.bitk = i;
			z.avail_in = num2;
			z.total_in += (long)(num - z.next_in_index);
			z.next_in_index = num;
			this.write = num4;
			return this.inflate_flush(z, r);
			Block_11:
			this.bitb = num3;
			this.bitk = i;
			z.avail_in = num2;
			z.total_in += (long)(num - z.next_in_index);
			z.next_in_index = num;
			this.write = num4;
			return this.inflate_flush(z, r);
			Block_21:
			this.bitb = num3;
			this.bitk = i;
			z.avail_in = num2;
			z.total_in += (long)(num - z.next_in_index);
			z.next_in_index = num;
			this.write = num4;
			return this.inflate_flush(z, r);
			IL_574:
			this.bitb = num3;
			this.bitk = i;
			z.avail_in = num2;
			z.total_in += (long)(num - z.next_in_index);
			z.next_in_index = num;
			this.write = num4;
			return this.inflate_flush(z, r);
			IL_60B:
			this.mode = 9;
			z.msg = "too many length or distance symbols";
			r = -3;
			this.bitb = num3;
			this.bitk = i;
			z.avail_in = num2;
			z.total_in += (long)(num - z.next_in_index);
			z.next_in_index = num;
			this.write = num4;
			return this.inflate_flush(z, r);
			IL_6F8:
			this.bitb = num3;
			this.bitk = i;
			z.avail_in = num2;
			z.total_in += (long)(num - z.next_in_index);
			z.next_in_index = num;
			this.write = num4;
			return this.inflate_flush(z, r);
			Block_34:
			r = num6;
			if (r == -3)
			{
				this.blens = null;
				this.mode = 9;
			}
			this.bitb = num3;
			this.bitk = i;
			z.avail_in = num2;
			z.total_in += (long)(num - z.next_in_index);
			z.next_in_index = num;
			this.write = num4;
			return this.inflate_flush(z, r);
			IL_8C5:
			this.bitb = num3;
			this.bitk = i;
			z.avail_in = num2;
			z.total_in += (long)(num - z.next_in_index);
			z.next_in_index = num;
			this.write = num4;
			return this.inflate_flush(z, r);
			IL_9F1:
			this.bitb = num3;
			this.bitk = i;
			z.avail_in = num2;
			z.total_in += (long)(num - z.next_in_index);
			z.next_in_index = num;
			this.write = num4;
			return this.inflate_flush(z, r);
			IL_AC5:
			this.blens = null;
			this.mode = 9;
			z.msg = "invalid bit length repeat";
			r = -3;
			this.bitb = num3;
			this.bitk = i;
			z.avail_in = num2;
			z.total_in += (long)(num - z.next_in_index);
			z.next_in_index = num;
			this.write = num4;
			return this.inflate_flush(z, r);
			Block_48:
			if (num6 == -3)
			{
				this.blens = null;
				this.mode = 9;
			}
			r = num6;
			this.bitb = num3;
			this.bitk = i;
			z.avail_in = num2;
			z.total_in += (long)(num - z.next_in_index);
			z.next_in_index = num;
			this.write = num4;
			return this.inflate_flush(z, r);
			Block_50:
			return this.inflate_flush(z, r);
			IL_D40:
			this.mode = 7;
			IL_D4C:
			this.write = num4;
			r = this.inflate_flush(z, r);
			num4 = this.write;
			int num10 = (num4 >= this.read) ? (this.end - num4) : (this.read - num4 - 1);
			if (this.read != this.write)
			{
				this.bitb = num3;
				this.bitk = i;
				z.avail_in = num2;
				z.total_in += (long)(num - z.next_in_index);
				z.next_in_index = num;
				this.write = num4;
				return this.inflate_flush(z, r);
			}
			this.mode = 8;
			IL_DEF:
			r = 1;
			this.bitb = num3;
			this.bitk = i;
			z.avail_in = num2;
			z.total_in += (long)(num - z.next_in_index);
			z.next_in_index = num;
			this.write = num4;
			return this.inflate_flush(z, r);
			IL_E36:
			r = -3;
			this.bitb = num3;
			this.bitk = i;
			z.avail_in = num2;
			z.total_in += (long)(num - z.next_in_index);
			z.next_in_index = num;
			this.write = num4;
			return this.inflate_flush(z, r);
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x00052A20 File Offset: 0x00050C20
		internal void free(ZStream z)
		{
			this.reset(z, null);
			this.window = null;
			this.hufts = null;
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x00052A38 File Offset: 0x00050C38
		internal int inflate_flush(ZStream z, int r)
		{
			int num = z.next_out_index;
			int num2 = this.read;
			int num3 = ((num2 > this.write) ? this.end : this.write) - num2;
			if (num3 > z.avail_out)
			{
				num3 = z.avail_out;
			}
			if (num3 != 0 && r == -5)
			{
				r = 0;
			}
			z.avail_out -= num3;
			z.total_out += (long)num3;
			if (this.checkfn != null)
			{
				z.adler = (this.check = z._adler.adler32(this.check, this.window, num2, num3));
			}
			Array.Copy(this.window, num2, z.next_out, num, num3);
			num += num3;
			num2 += num3;
			if (num2 == this.end)
			{
				num2 = 0;
				if (this.write == this.end)
				{
					this.write = 0;
				}
				num3 = this.write - num2;
				if (num3 > z.avail_out)
				{
					num3 = z.avail_out;
				}
				if (num3 != 0 && r == -5)
				{
					r = 0;
				}
				z.avail_out -= num3;
				z.total_out += (long)num3;
				if (this.checkfn != null)
				{
					z.adler = (this.check = z._adler.adler32(this.check, this.window, num2, num3));
				}
				Array.Copy(this.window, num2, z.next_out, num, num3);
				num += num3;
				num2 += num3;
			}
			z.next_out_index = num;
			this.read = num2;
			return r;
		}

		// Token: 0x04000A03 RID: 2563
		private const int MANY = 1440;

		// Token: 0x04000A04 RID: 2564
		private const int Z_OK = 0;

		// Token: 0x04000A05 RID: 2565
		private const int Z_STREAM_END = 1;

		// Token: 0x04000A06 RID: 2566
		private const int Z_NEED_DICT = 2;

		// Token: 0x04000A07 RID: 2567
		private const int Z_ERRNO = -1;

		// Token: 0x04000A08 RID: 2568
		private const int Z_STREAM_ERROR = -2;

		// Token: 0x04000A09 RID: 2569
		private const int Z_DATA_ERROR = -3;

		// Token: 0x04000A0A RID: 2570
		private const int Z_MEM_ERROR = -4;

		// Token: 0x04000A0B RID: 2571
		private const int Z_BUF_ERROR = -5;

		// Token: 0x04000A0C RID: 2572
		private const int Z_VERSION_ERROR = -6;

		// Token: 0x04000A0D RID: 2573
		private const int TYPE = 0;

		// Token: 0x04000A0E RID: 2574
		private const int LENS = 1;

		// Token: 0x04000A0F RID: 2575
		private const int STORED = 2;

		// Token: 0x04000A10 RID: 2576
		private const int TABLE = 3;

		// Token: 0x04000A11 RID: 2577
		private const int BTREE = 4;

		// Token: 0x04000A12 RID: 2578
		private const int DTREE = 5;

		// Token: 0x04000A13 RID: 2579
		private const int CODES = 6;

		// Token: 0x04000A14 RID: 2580
		private const int DRY = 7;

		// Token: 0x04000A15 RID: 2581
		private const int DONE = 8;

		// Token: 0x04000A16 RID: 2582
		private const int BAD = 9;

		// Token: 0x04000A17 RID: 2583
		private static readonly int[] inflate_mask = new int[]
		{
			0,
			1,
			3,
			7,
			15,
			31,
			63,
			127,
			255,
			511,
			1023,
			2047,
			4095,
			8191,
			16383,
			32767,
			65535
		};

		// Token: 0x04000A18 RID: 2584
		private static readonly int[] border = new int[]
		{
			16,
			17,
			18,
			0,
			8,
			7,
			9,
			6,
			10,
			5,
			11,
			4,
			12,
			3,
			13,
			2,
			14,
			1,
			15
		};

		// Token: 0x04000A19 RID: 2585
		internal int mode;

		// Token: 0x04000A1A RID: 2586
		internal int left;

		// Token: 0x04000A1B RID: 2587
		internal int table;

		// Token: 0x04000A1C RID: 2588
		internal int index;

		// Token: 0x04000A1D RID: 2589
		internal int[] blens;

		// Token: 0x04000A1E RID: 2590
		internal int[] bb = new int[1];

		// Token: 0x04000A1F RID: 2591
		internal int[] tb = new int[1];

		// Token: 0x04000A20 RID: 2592
		internal InfCodes codes = new InfCodes();

		// Token: 0x04000A21 RID: 2593
		private int last;

		// Token: 0x04000A22 RID: 2594
		internal int bitk;

		// Token: 0x04000A23 RID: 2595
		internal int bitb;

		// Token: 0x04000A24 RID: 2596
		internal int[] hufts;

		// Token: 0x04000A25 RID: 2597
		internal byte[] window;

		// Token: 0x04000A26 RID: 2598
		internal int end;

		// Token: 0x04000A27 RID: 2599
		internal int read;

		// Token: 0x04000A28 RID: 2600
		internal int write;

		// Token: 0x04000A29 RID: 2601
		internal object checkfn;

		// Token: 0x04000A2A RID: 2602
		internal long check;

		// Token: 0x04000A2B RID: 2603
		internal InfTree inftree = new InfTree();
	}
}
