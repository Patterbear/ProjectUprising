using System;

namespace Org.BouncyCastle.Utilities.Zlib
{
	// Token: 0x0200022E RID: 558
	internal sealed class Inflate
	{
		// Token: 0x06000E76 RID: 3702 RVA: 0x00053E84 File Offset: 0x00052084
		internal int inflateReset(ZStream z)
		{
			if (z == null || z.istate == null)
			{
				return -2;
			}
			z.total_in = (z.total_out = 0L);
			z.msg = null;
			z.istate.mode = ((z.istate.nowrap == 0) ? 0 : 7);
			z.istate.blocks.reset(z, null);
			return 0;
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x00053EF4 File Offset: 0x000520F4
		internal int inflateEnd(ZStream z)
		{
			if (this.blocks != null)
			{
				this.blocks.free(z);
			}
			this.blocks = null;
			return 0;
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x00053F18 File Offset: 0x00052118
		internal int inflateInit(ZStream z, int w)
		{
			z.msg = null;
			this.blocks = null;
			this.nowrap = 0;
			if (w < 0)
			{
				w = -w;
				this.nowrap = 1;
			}
			if (w < 8 || w > 15)
			{
				this.inflateEnd(z);
				return -2;
			}
			this.wbits = w;
			z.istate.blocks = new InfBlocks(z, (z.istate.nowrap == 0) ? this : null, 1 << w);
			this.inflateReset(z);
			return 0;
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x00053FA4 File Offset: 0x000521A4
		internal int inflate(ZStream z, int f)
		{
			if (z == null || z.istate == null || z.next_in == null)
			{
				return -2;
			}
			f = ((f != 4) ? 0 : -5);
			int num = -5;
			for (;;)
			{
				switch (z.istate.mode)
				{
				case 0:
					if (z.avail_in == 0)
					{
						return num;
					}
					num = f;
					z.avail_in--;
					z.total_in += 1L;
					if (((z.istate.method = (int)z.next_in[z.next_in_index++]) & 15) != 8)
					{
						z.istate.mode = 13;
						z.msg = "unknown compression method";
						z.istate.marker = 5;
						continue;
					}
					if ((z.istate.method >> 4) + 8 > z.istate.wbits)
					{
						z.istate.mode = 13;
						z.msg = "invalid window size";
						z.istate.marker = 5;
						continue;
					}
					z.istate.mode = 1;
					goto IL_15F;
				case 1:
					goto IL_15F;
				case 2:
					goto IL_215;
				case 3:
					goto IL_286;
				case 4:
					goto IL_2FE;
				case 5:
					goto IL_375;
				case 6:
					goto IL_3F2;
				case 7:
					num = z.istate.blocks.proc(z, num);
					if (num == -3)
					{
						z.istate.mode = 13;
						z.istate.marker = 0;
						continue;
					}
					if (num == 0)
					{
						num = f;
					}
					if (num != 1)
					{
						return num;
					}
					num = f;
					z.istate.blocks.reset(z, z.istate.was);
					if (z.istate.nowrap != 0)
					{
						z.istate.mode = 12;
						continue;
					}
					z.istate.mode = 8;
					goto IL_4B4;
				case 8:
					goto IL_4B4;
				case 9:
					goto IL_526;
				case 10:
					goto IL_59F;
				case 11:
					goto IL_617;
				case 12:
					return 1;
				case 13:
					return -3;
				}
				break;
				continue;
				IL_15F:
				if (z.avail_in == 0)
				{
					return num;
				}
				num = f;
				z.avail_in--;
				z.total_in += 1L;
				int num2 = (int)(z.next_in[z.next_in_index++] & byte.MaxValue);
				if (((z.istate.method << 8) + num2) % 31 != 0)
				{
					z.istate.mode = 13;
					z.msg = "incorrect header check";
					z.istate.marker = 5;
					continue;
				}
				if ((num2 & 32) == 0)
				{
					z.istate.mode = 7;
					continue;
				}
				goto IL_204;
				IL_617:
				if (z.avail_in == 0)
				{
					return num;
				}
				num = f;
				z.avail_in--;
				z.total_in += 1L;
				z.istate.need += ((long)z.next_in[z.next_in_index++] & 255L);
				if ((int)z.istate.was[0] != (int)z.istate.need)
				{
					z.istate.mode = 13;
					z.msg = "incorrect data check";
					z.istate.marker = 5;
					continue;
				}
				goto IL_6BD;
				IL_59F:
				if (z.avail_in == 0)
				{
					return num;
				}
				num = f;
				z.avail_in--;
				z.total_in += 1L;
				z.istate.need += ((long)((long)(z.next_in[z.next_in_index++] & byte.MaxValue) << 8) & 65280L);
				z.istate.mode = 11;
				goto IL_617;
				IL_526:
				if (z.avail_in == 0)
				{
					return num;
				}
				num = f;
				z.avail_in--;
				z.total_in += 1L;
				z.istate.need += ((long)((long)(z.next_in[z.next_in_index++] & byte.MaxValue) << 16) & 16711680L);
				z.istate.mode = 10;
				goto IL_59F;
				IL_4B4:
				if (z.avail_in == 0)
				{
					return num;
				}
				num = f;
				z.avail_in--;
				z.total_in += 1L;
				z.istate.need = ((long)((long)(z.next_in[z.next_in_index++] & byte.MaxValue) << 24) & (long)((ulong)-16777216));
				z.istate.mode = 9;
				goto IL_526;
			}
			return -2;
			IL_204:
			z.istate.mode = 2;
			IL_215:
			if (z.avail_in == 0)
			{
				return num;
			}
			num = f;
			z.avail_in--;
			z.total_in += 1L;
			z.istate.need = ((long)((long)(z.next_in[z.next_in_index++] & byte.MaxValue) << 24) & (long)((ulong)-16777216));
			z.istate.mode = 3;
			IL_286:
			if (z.avail_in == 0)
			{
				return num;
			}
			num = f;
			z.avail_in--;
			z.total_in += 1L;
			z.istate.need += ((long)((long)(z.next_in[z.next_in_index++] & byte.MaxValue) << 16) & 16711680L);
			z.istate.mode = 4;
			IL_2FE:
			if (z.avail_in == 0)
			{
				return num;
			}
			num = f;
			z.avail_in--;
			z.total_in += 1L;
			z.istate.need += ((long)((long)(z.next_in[z.next_in_index++] & byte.MaxValue) << 8) & 65280L);
			z.istate.mode = 5;
			IL_375:
			if (z.avail_in == 0)
			{
				return num;
			}
			z.avail_in--;
			z.total_in += 1L;
			z.istate.need += ((long)z.next_in[z.next_in_index++] & 255L);
			z.adler = z.istate.need;
			z.istate.mode = 6;
			return 2;
			IL_3F2:
			z.istate.mode = 13;
			z.msg = "need dictionary";
			z.istate.marker = 0;
			return -2;
			IL_6BD:
			z.istate.mode = 12;
			return 1;
		}

		// Token: 0x04000A4E RID: 2638
		private const int MAX_WBITS = 15;

		// Token: 0x04000A4F RID: 2639
		private const int PRESET_DICT = 32;

		// Token: 0x04000A50 RID: 2640
		internal const int Z_NO_FLUSH = 0;

		// Token: 0x04000A51 RID: 2641
		internal const int Z_PARTIAL_FLUSH = 1;

		// Token: 0x04000A52 RID: 2642
		internal const int Z_SYNC_FLUSH = 2;

		// Token: 0x04000A53 RID: 2643
		internal const int Z_FULL_FLUSH = 3;

		// Token: 0x04000A54 RID: 2644
		internal const int Z_FINISH = 4;

		// Token: 0x04000A55 RID: 2645
		private const int Z_DEFLATED = 8;

		// Token: 0x04000A56 RID: 2646
		private const int Z_OK = 0;

		// Token: 0x04000A57 RID: 2647
		private const int Z_STREAM_END = 1;

		// Token: 0x04000A58 RID: 2648
		private const int Z_NEED_DICT = 2;

		// Token: 0x04000A59 RID: 2649
		private const int Z_ERRNO = -1;

		// Token: 0x04000A5A RID: 2650
		private const int Z_STREAM_ERROR = -2;

		// Token: 0x04000A5B RID: 2651
		private const int Z_DATA_ERROR = -3;

		// Token: 0x04000A5C RID: 2652
		private const int Z_MEM_ERROR = -4;

		// Token: 0x04000A5D RID: 2653
		private const int Z_BUF_ERROR = -5;

		// Token: 0x04000A5E RID: 2654
		private const int Z_VERSION_ERROR = -6;

		// Token: 0x04000A5F RID: 2655
		private const int METHOD = 0;

		// Token: 0x04000A60 RID: 2656
		private const int FLAG = 1;

		// Token: 0x04000A61 RID: 2657
		private const int DICT4 = 2;

		// Token: 0x04000A62 RID: 2658
		private const int DICT3 = 3;

		// Token: 0x04000A63 RID: 2659
		private const int DICT2 = 4;

		// Token: 0x04000A64 RID: 2660
		private const int DICT1 = 5;

		// Token: 0x04000A65 RID: 2661
		private const int DICT0 = 6;

		// Token: 0x04000A66 RID: 2662
		private const int BLOCKS = 7;

		// Token: 0x04000A67 RID: 2663
		private const int CHECK4 = 8;

		// Token: 0x04000A68 RID: 2664
		private const int CHECK3 = 9;

		// Token: 0x04000A69 RID: 2665
		private const int CHECK2 = 10;

		// Token: 0x04000A6A RID: 2666
		private const int CHECK1 = 11;

		// Token: 0x04000A6B RID: 2667
		private const int DONE = 12;

		// Token: 0x04000A6C RID: 2668
		private const int BAD = 13;

		// Token: 0x04000A6D RID: 2669
		internal int mode;

		// Token: 0x04000A6E RID: 2670
		internal int method;

		// Token: 0x04000A6F RID: 2671
		internal long[] was = new long[1];

		// Token: 0x04000A70 RID: 2672
		internal long need;

		// Token: 0x04000A71 RID: 2673
		internal int marker;

		// Token: 0x04000A72 RID: 2674
		internal int nowrap;

		// Token: 0x04000A73 RID: 2675
		internal int wbits;

		// Token: 0x04000A74 RID: 2676
		internal InfBlocks blocks;

		// Token: 0x04000A75 RID: 2677
		private static readonly byte[] mark = new byte[]
		{
			0,
			0,
			byte.MaxValue,
			byte.MaxValue
		};
	}
}
