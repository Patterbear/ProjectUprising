using System;

namespace Org.BouncyCastle.Utilities.Zlib
{
	// Token: 0x0200022A RID: 554
	public sealed class Deflate
	{
		// Token: 0x06000E43 RID: 3651 RVA: 0x0004F694 File Offset: 0x0004D894
		internal Deflate()
		{
			this.dyn_ltree = new short[1146];
			this.dyn_dtree = new short[122];
			this.bl_tree = new short[78];
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x0004F720 File Offset: 0x0004D920
		static Deflate()
		{
			Deflate.config_table = new Deflate.Config[10];
			Deflate.config_table[0] = new Deflate.Config(0, 0, 0, 0, 0);
			Deflate.config_table[1] = new Deflate.Config(4, 4, 8, 4, 1);
			Deflate.config_table[2] = new Deflate.Config(4, 5, 16, 8, 1);
			Deflate.config_table[3] = new Deflate.Config(4, 6, 32, 32, 1);
			Deflate.config_table[4] = new Deflate.Config(4, 4, 16, 16, 2);
			Deflate.config_table[5] = new Deflate.Config(8, 16, 32, 32, 2);
			Deflate.config_table[6] = new Deflate.Config(8, 16, 128, 128, 2);
			Deflate.config_table[7] = new Deflate.Config(8, 32, 128, 256, 2);
			Deflate.config_table[8] = new Deflate.Config(32, 128, 258, 1024, 2);
			Deflate.config_table[9] = new Deflate.Config(32, 258, 258, 4096, 2);
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x0004F878 File Offset: 0x0004DA78
		internal void lm_init()
		{
			this.window_size = 2 * this.w_size;
			this.head[this.hash_size - 1] = 0;
			for (int i = 0; i < this.hash_size - 1; i++)
			{
				this.head[i] = 0;
			}
			this.max_lazy_match = Deflate.config_table[this.level].max_lazy;
			this.good_match = Deflate.config_table[this.level].good_length;
			this.nice_match = Deflate.config_table[this.level].nice_length;
			this.max_chain_length = Deflate.config_table[this.level].max_chain;
			this.strstart = 0;
			this.block_start = 0;
			this.lookahead = 0;
			this.match_length = (this.prev_length = 2);
			this.match_available = 0;
			this.ins_h = 0;
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x0004F954 File Offset: 0x0004DB54
		internal void tr_init()
		{
			this.l_desc.dyn_tree = this.dyn_ltree;
			this.l_desc.stat_desc = StaticTree.static_l_desc;
			this.d_desc.dyn_tree = this.dyn_dtree;
			this.d_desc.stat_desc = StaticTree.static_d_desc;
			this.bl_desc.dyn_tree = this.bl_tree;
			this.bl_desc.stat_desc = StaticTree.static_bl_desc;
			this.bi_buf = 0U;
			this.bi_valid = 0;
			this.last_eob_len = 8;
			this.init_block();
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x0004F9E0 File Offset: 0x0004DBE0
		internal void init_block()
		{
			for (int i = 0; i < 286; i++)
			{
				this.dyn_ltree[i * 2] = 0;
			}
			for (int j = 0; j < 30; j++)
			{
				this.dyn_dtree[j * 2] = 0;
			}
			for (int k = 0; k < 19; k++)
			{
				this.bl_tree[k * 2] = 0;
			}
			this.dyn_ltree[512] = 1;
			this.opt_len = (this.static_len = 0);
			this.last_lit = (this.matches = 0);
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x0004FA78 File Offset: 0x0004DC78
		internal void pqdownheap(short[] tree, int k)
		{
			int num = this.heap[k];
			for (int i = k << 1; i <= this.heap_len; i <<= 1)
			{
				if (i < this.heap_len && Deflate.smaller(tree, this.heap[i + 1], this.heap[i], this.depth))
				{
					i++;
				}
				if (Deflate.smaller(tree, num, this.heap[i], this.depth))
				{
					break;
				}
				this.heap[k] = this.heap[i];
				k = i;
			}
			this.heap[k] = num;
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x0004FB18 File Offset: 0x0004DD18
		internal static bool smaller(short[] tree, int n, int m, byte[] depth)
		{
			short num = tree[n * 2];
			short num2 = tree[m * 2];
			return num < num2 || (num == num2 && depth[n] <= depth[m]);
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x0004FB50 File Offset: 0x0004DD50
		internal void scan_tree(short[] tree, int max_code)
		{
			int num = -1;
			int num2 = (int)tree[1];
			int num3 = 0;
			int num4 = 7;
			int num5 = 4;
			if (num2 == 0)
			{
				num4 = 138;
				num5 = 3;
			}
			tree[(max_code + 1) * 2 + 1] = -1;
			for (int i = 0; i <= max_code; i++)
			{
				int num6 = num2;
				num2 = (int)tree[(i + 1) * 2 + 1];
				if (++num3 >= num4 || num6 != num2)
				{
					if (num3 < num5)
					{
						short[] array = this.bl_tree;
						int num7 = num6 * 2;
						array[num7] += (short)num3;
					}
					else if (num6 != 0)
					{
						if (num6 != num)
						{
							short[] array2 = this.bl_tree;
							int num8 = num6 * 2;
							array2[num8] += 1;
						}
						short[] array3 = this.bl_tree;
						int num9 = 32;
						array3[num9] += 1;
					}
					else if (num3 <= 10)
					{
						short[] array4 = this.bl_tree;
						int num10 = 34;
						array4[num10] += 1;
					}
					else
					{
						short[] array5 = this.bl_tree;
						int num11 = 36;
						array5[num11] += 1;
					}
					num3 = 0;
					num = num6;
					if (num2 == 0)
					{
						num4 = 138;
						num5 = 3;
					}
					else if (num6 == num2)
					{
						num4 = 6;
						num5 = 3;
					}
					else
					{
						num4 = 7;
						num5 = 4;
					}
				}
			}
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x0004FC84 File Offset: 0x0004DE84
		internal int build_bl_tree()
		{
			this.scan_tree(this.dyn_ltree, this.l_desc.max_code);
			this.scan_tree(this.dyn_dtree, this.d_desc.max_code);
			this.bl_desc.build_tree(this);
			int i;
			for (i = 18; i >= 3; i--)
			{
				if (this.bl_tree[(int)(Tree.bl_order[i] * 2 + 1)] != 0)
				{
					break;
				}
			}
			this.opt_len += 3 * (i + 1) + 5 + 5 + 4;
			return i;
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x0004FD14 File Offset: 0x0004DF14
		internal void send_all_trees(int lcodes, int dcodes, int blcodes)
		{
			this.send_bits(lcodes - 257, 5);
			this.send_bits(dcodes - 1, 5);
			this.send_bits(blcodes - 4, 4);
			for (int i = 0; i < blcodes; i++)
			{
				this.send_bits((int)this.bl_tree[(int)(Tree.bl_order[i] * 2 + 1)], 3);
			}
			this.send_tree(this.dyn_ltree, lcodes - 1);
			this.send_tree(this.dyn_dtree, dcodes - 1);
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x0004FD8C File Offset: 0x0004DF8C
		internal void send_tree(short[] tree, int max_code)
		{
			int num = -1;
			int num2 = (int)tree[1];
			int num3 = 0;
			int num4 = 7;
			int num5 = 4;
			if (num2 == 0)
			{
				num4 = 138;
				num5 = 3;
			}
			for (int i = 0; i <= max_code; i++)
			{
				int num6 = num2;
				num2 = (int)tree[(i + 1) * 2 + 1];
				if (++num3 >= num4 || num6 != num2)
				{
					if (num3 < num5)
					{
						do
						{
							this.send_code(num6, this.bl_tree);
						}
						while (--num3 != 0);
					}
					else if (num6 != 0)
					{
						if (num6 != num)
						{
							this.send_code(num6, this.bl_tree);
							num3--;
						}
						this.send_code(16, this.bl_tree);
						this.send_bits(num3 - 3, 2);
					}
					else if (num3 <= 10)
					{
						this.send_code(17, this.bl_tree);
						this.send_bits(num3 - 3, 3);
					}
					else
					{
						this.send_code(18, this.bl_tree);
						this.send_bits(num3 - 11, 7);
					}
					num3 = 0;
					num = num6;
					if (num2 == 0)
					{
						num4 = 138;
						num5 = 3;
					}
					else if (num6 == num2)
					{
						num4 = 6;
						num5 = 3;
					}
					else
					{
						num4 = 7;
						num5 = 4;
					}
				}
			}
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x0004FEC8 File Offset: 0x0004E0C8
		internal void put_byte(byte[] p, int start, int len)
		{
			Array.Copy(p, start, this.pending_buf, this.pending, len);
			this.pending += len;
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x0004FEEC File Offset: 0x0004E0EC
		internal void put_short(int w)
		{
			this.pending_buf[this.pending++] = (byte)w;
			this.pending_buf[this.pending++] = (byte)(w >> 8);
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x0004FF30 File Offset: 0x0004E130
		internal void putShortMSB(int b)
		{
			this.pending_buf[this.pending++] = (byte)(b >> 8);
			this.pending_buf[this.pending++] = (byte)b;
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x0004FF74 File Offset: 0x0004E174
		internal void send_code(int c, short[] tree)
		{
			int num = c * 2;
			this.send_bits((int)tree[num] & 65535, (int)tree[num + 1] & 65535);
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x0004FFA0 File Offset: 0x0004E1A0
		internal void send_bits(int val, int length)
		{
			if (this.bi_valid > 16 - length)
			{
				this.bi_buf |= (uint)((uint)val << this.bi_valid);
				this.pending_buf[this.pending++] = (byte)this.bi_buf;
				this.pending_buf[this.pending++] = (byte)(this.bi_buf >> 8);
				this.bi_buf = (uint)val >> 16 - this.bi_valid;
				this.bi_valid += length - 16;
			}
			else
			{
				this.bi_buf |= (uint)((uint)val << this.bi_valid);
				this.bi_valid += length;
			}
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x00050064 File Offset: 0x0004E264
		internal void _tr_align()
		{
			this.send_bits(2, 3);
			this.send_code(256, StaticTree.static_ltree);
			this.bi_flush();
			if (1 + this.last_eob_len + 10 - this.bi_valid < 9)
			{
				this.send_bits(2, 3);
				this.send_code(256, StaticTree.static_ltree);
				this.bi_flush();
			}
			this.last_eob_len = 7;
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x000500D0 File Offset: 0x0004E2D0
		internal bool _tr_tally(int dist, int lc)
		{
			this.pending_buf[this.d_buf + this.last_lit * 2] = (byte)(dist >> 8);
			this.pending_buf[this.d_buf + this.last_lit * 2 + 1] = (byte)dist;
			this.pending_buf[this.l_buf + this.last_lit] = (byte)lc;
			this.last_lit++;
			if (dist == 0)
			{
				short[] array = this.dyn_ltree;
				int num = lc * 2;
				array[num] += 1;
			}
			else
			{
				this.matches++;
				dist--;
				short[] array2 = this.dyn_ltree;
				int num2 = ((int)Tree._length_code[lc] + 256 + 1) * 2;
				array2[num2] += 1;
				short[] array3 = this.dyn_dtree;
				int num3 = Tree.d_code(dist) * 2;
				array3[num3] += 1;
			}
			if ((this.last_lit & 8191) == 0 && this.level > 2)
			{
				int num4 = this.last_lit * 8;
				int num5 = this.strstart - this.block_start;
				for (int i = 0; i < 30; i++)
				{
					num4 += (int)((long)this.dyn_dtree[i * 2] * (5L + (long)Tree.extra_dbits[i]));
				}
				num4 >>= 3;
				if (this.matches < this.last_lit / 2 && num4 < num5 / 2)
				{
					return true;
				}
			}
			return this.last_lit == this.lit_bufsize - 1;
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x00050238 File Offset: 0x0004E438
		internal void compress_block(short[] ltree, short[] dtree)
		{
			int num = 0;
			if (this.last_lit != 0)
			{
				do
				{
					int num2 = ((int)this.pending_buf[this.d_buf + num * 2] << 8 & 65280) | (int)(this.pending_buf[this.d_buf + num * 2 + 1] & byte.MaxValue);
					int num3 = (int)(this.pending_buf[this.l_buf + num] & byte.MaxValue);
					num++;
					if (num2 == 0)
					{
						this.send_code(num3, ltree);
					}
					else
					{
						int num4 = (int)Tree._length_code[num3];
						this.send_code(num4 + 256 + 1, ltree);
						int num5 = Tree.extra_lbits[num4];
						if (num5 != 0)
						{
							num3 -= Tree.base_length[num4];
							this.send_bits(num3, num5);
						}
						num2--;
						num4 = Tree.d_code(num2);
						this.send_code(num4, dtree);
						num5 = Tree.extra_dbits[num4];
						if (num5 != 0)
						{
							num2 -= Tree.base_dist[num4];
							this.send_bits(num2, num5);
						}
					}
				}
				while (num < this.last_lit);
			}
			this.send_code(256, ltree);
			this.last_eob_len = (int)ltree[513];
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x0005034C File Offset: 0x0004E54C
		internal void set_data_type()
		{
			int i = 0;
			int num = 0;
			int num2 = 0;
			while (i < 7)
			{
				num2 += (int)this.dyn_ltree[i * 2];
				i++;
			}
			while (i < 128)
			{
				num += (int)this.dyn_ltree[i * 2];
				i++;
			}
			while (i < 256)
			{
				num2 += (int)this.dyn_ltree[i * 2];
				i++;
			}
			this.data_type = ((num2 <= num >> 2) ? 1 : 0);
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x000503D8 File Offset: 0x0004E5D8
		internal void bi_flush()
		{
			if (this.bi_valid == 16)
			{
				this.pending_buf[this.pending++] = (byte)this.bi_buf;
				this.pending_buf[this.pending++] = (byte)(this.bi_buf >> 8);
				this.bi_buf = 0U;
				this.bi_valid = 0;
			}
			else if (this.bi_valid >= 8)
			{
				this.pending_buf[this.pending++] = (byte)this.bi_buf;
				this.bi_buf >>= 8;
				this.bi_buf &= 255U;
				this.bi_valid -= 8;
			}
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x000504A0 File Offset: 0x0004E6A0
		internal void bi_windup()
		{
			if (this.bi_valid > 8)
			{
				this.pending_buf[this.pending++] = (byte)this.bi_buf;
				this.pending_buf[this.pending++] = (byte)(this.bi_buf >> 8);
			}
			else if (this.bi_valid > 0)
			{
				this.pending_buf[this.pending++] = (byte)this.bi_buf;
			}
			this.bi_buf = 0U;
			this.bi_valid = 0;
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x00050538 File Offset: 0x0004E738
		internal void copy_block(int buf, int len, bool header)
		{
			this.bi_windup();
			this.last_eob_len = 8;
			if (header)
			{
				this.put_short((int)((short)len));
				this.put_short((int)((short)(~(short)len)));
			}
			this.put_byte(this.window, buf, len);
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x0005056C File Offset: 0x0004E76C
		internal void flush_block_only(bool eof)
		{
			this._tr_flush_block((this.block_start < 0) ? -1 : this.block_start, this.strstart - this.block_start, eof);
			this.block_start = this.strstart;
			this.strm.flush_pending();
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x000505BC File Offset: 0x0004E7BC
		internal int deflate_stored(int flush)
		{
			int num = 65535;
			if (num > this.pending_buf_size - 5)
			{
				num = this.pending_buf_size - 5;
			}
			for (;;)
			{
				if (this.lookahead <= 1)
				{
					this.fill_window();
					if (this.lookahead == 0 && flush == 0)
					{
						break;
					}
					if (this.lookahead == 0)
					{
						goto Block_5;
					}
				}
				this.strstart += this.lookahead;
				this.lookahead = 0;
				int num2 = this.block_start + num;
				if (this.strstart == 0 || this.strstart >= num2)
				{
					this.lookahead = this.strstart - num2;
					this.strstart = num2;
					this.flush_block_only(false);
					if (this.strm.avail_out == 0)
					{
						return 0;
					}
				}
				if (this.strstart - this.block_start >= this.w_size - 262)
				{
					this.flush_block_only(false);
					if (this.strm.avail_out == 0)
					{
						return 0;
					}
				}
			}
			return 0;
			Block_5:
			this.flush_block_only(flush == 4);
			if (this.strm.avail_out == 0)
			{
				return (flush != 4) ? 0 : 2;
			}
			return (flush != 4) ? 1 : 3;
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x000506F8 File Offset: 0x0004E8F8
		internal void _tr_stored_block(int buf, int stored_len, bool eof)
		{
			this.send_bits((!eof) ? 0 : 1, 3);
			this.copy_block(buf, stored_len, true);
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x00050718 File Offset: 0x0004E918
		internal void _tr_flush_block(int buf, int stored_len, bool eof)
		{
			int num = 0;
			int num2;
			int num3;
			if (this.level > 0)
			{
				if (this.data_type == 2)
				{
					this.set_data_type();
				}
				this.l_desc.build_tree(this);
				this.d_desc.build_tree(this);
				num = this.build_bl_tree();
				num2 = this.opt_len + 3 + 7 >> 3;
				num3 = this.static_len + 3 + 7 >> 3;
				if (num3 <= num2)
				{
					num2 = num3;
				}
			}
			else
			{
				num3 = (num2 = stored_len + 5);
			}
			if (stored_len + 4 <= num2 && buf != -1)
			{
				this._tr_stored_block(buf, stored_len, eof);
			}
			else if (num3 == num2)
			{
				this.send_bits(2 + ((!eof) ? 0 : 1), 3);
				this.compress_block(StaticTree.static_ltree, StaticTree.static_dtree);
			}
			else
			{
				this.send_bits(4 + ((!eof) ? 0 : 1), 3);
				this.send_all_trees(this.l_desc.max_code + 1, this.d_desc.max_code + 1, num + 1);
				this.compress_block(this.dyn_ltree, this.dyn_dtree);
			}
			this.init_block();
			if (eof)
			{
				this.bi_windup();
			}
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x00050840 File Offset: 0x0004EA40
		internal void fill_window()
		{
			for (;;)
			{
				int num = this.window_size - this.lookahead - this.strstart;
				int num2;
				if (num == 0 && this.strstart == 0 && this.lookahead == 0)
				{
					num = this.w_size;
				}
				else if (num == -1)
				{
					num--;
				}
				else if (this.strstart >= this.w_size + this.w_size - 262)
				{
					Array.Copy(this.window, this.w_size, this.window, 0, this.w_size);
					this.match_start -= this.w_size;
					this.strstart -= this.w_size;
					this.block_start -= this.w_size;
					num2 = this.hash_size;
					int num3 = num2;
					do
					{
						int num4 = (int)this.head[--num3] & 65535;
						this.head[num3] = (short)((num4 < this.w_size) ? 0 : (num4 - this.w_size));
					}
					while (--num2 != 0);
					num2 = this.w_size;
					num3 = num2;
					do
					{
						int num4 = (int)this.prev[--num3] & 65535;
						this.prev[num3] = (short)((num4 < this.w_size) ? 0 : (num4 - this.w_size));
					}
					while (--num2 != 0);
					num += this.w_size;
				}
				if (this.strm.avail_in == 0)
				{
					break;
				}
				num2 = this.strm.read_buf(this.window, this.strstart + this.lookahead, num);
				this.lookahead += num2;
				if (this.lookahead >= 3)
				{
					this.ins_h = (int)(this.window[this.strstart] & byte.MaxValue);
					this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[this.strstart + 1] & byte.MaxValue)) & this.hash_mask);
				}
				if (this.lookahead >= 262 || this.strm.avail_in == 0)
				{
					return;
				}
			}
		}

		// Token: 0x06000E5F RID: 3679 RVA: 0x00050A64 File Offset: 0x0004EC64
		internal int deflate_fast(int flush)
		{
			int num = 0;
			for (;;)
			{
				if (this.lookahead < 262)
				{
					this.fill_window();
					if (this.lookahead < 262 && flush == 0)
					{
						break;
					}
					if (this.lookahead == 0)
					{
						goto Block_4;
					}
				}
				if (this.lookahead >= 3)
				{
					this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[this.strstart + 2] & byte.MaxValue)) & this.hash_mask);
					num = ((int)this.head[this.ins_h] & 65535);
					this.prev[this.strstart & this.w_mask] = this.head[this.ins_h];
					this.head[this.ins_h] = (short)this.strstart;
				}
				if ((long)num != 0L && (this.strstart - num & 65535) <= this.w_size - 262 && this.strategy != 2)
				{
					this.match_length = this.longest_match(num);
				}
				bool flag;
				if (this.match_length >= 3)
				{
					flag = this._tr_tally(this.strstart - this.match_start, this.match_length - 3);
					this.lookahead -= this.match_length;
					if (this.match_length <= this.max_lazy_match && this.lookahead >= 3)
					{
						this.match_length--;
						do
						{
							this.strstart++;
							this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[this.strstart + 2] & byte.MaxValue)) & this.hash_mask);
							num = ((int)this.head[this.ins_h] & 65535);
							this.prev[this.strstart & this.w_mask] = this.head[this.ins_h];
							this.head[this.ins_h] = (short)this.strstart;
						}
						while (--this.match_length != 0);
						this.strstart++;
					}
					else
					{
						this.strstart += this.match_length;
						this.match_length = 0;
						this.ins_h = (int)(this.window[this.strstart] & byte.MaxValue);
						this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[this.strstart + 1] & byte.MaxValue)) & this.hash_mask);
					}
				}
				else
				{
					flag = this._tr_tally(0, (int)(this.window[this.strstart] & byte.MaxValue));
					this.lookahead--;
					this.strstart++;
				}
				if (flag)
				{
					this.flush_block_only(false);
					if (this.strm.avail_out == 0)
					{
						return 0;
					}
				}
			}
			return 0;
			Block_4:
			this.flush_block_only(flush == 4);
			if (this.strm.avail_out != 0)
			{
				return (flush != 4) ? 1 : 3;
			}
			if (flush == 4)
			{
				return 2;
			}
			return 0;
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x00050D8C File Offset: 0x0004EF8C
		internal int deflate_slow(int flush)
		{
			int num = 0;
			for (;;)
			{
				if (this.lookahead < 262)
				{
					this.fill_window();
					if (this.lookahead < 262 && flush == 0)
					{
						break;
					}
					if (this.lookahead == 0)
					{
						goto Block_4;
					}
				}
				if (this.lookahead >= 3)
				{
					this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[this.strstart + 2] & byte.MaxValue)) & this.hash_mask);
					num = ((int)this.head[this.ins_h] & 65535);
					this.prev[this.strstart & this.w_mask] = this.head[this.ins_h];
					this.head[this.ins_h] = (short)this.strstart;
				}
				this.prev_length = this.match_length;
				this.prev_match = this.match_start;
				this.match_length = 2;
				if (num != 0 && this.prev_length < this.max_lazy_match && (this.strstart - num & 65535) <= this.w_size - 262)
				{
					if (this.strategy != 2)
					{
						this.match_length = this.longest_match(num);
					}
					if (this.match_length <= 5 && (this.strategy == 1 || (this.match_length == 3 && this.strstart - this.match_start > 4096)))
					{
						this.match_length = 2;
					}
				}
				if (this.prev_length >= 3 && this.match_length <= this.prev_length)
				{
					int num2 = this.strstart + this.lookahead - 3;
					bool flag = this._tr_tally(this.strstart - 1 - this.prev_match, this.prev_length - 3);
					this.lookahead -= this.prev_length - 1;
					this.prev_length -= 2;
					do
					{
						if (++this.strstart <= num2)
						{
							this.ins_h = ((this.ins_h << this.hash_shift ^ (int)(this.window[this.strstart + 2] & byte.MaxValue)) & this.hash_mask);
							num = ((int)this.head[this.ins_h] & 65535);
							this.prev[this.strstart & this.w_mask] = this.head[this.ins_h];
							this.head[this.ins_h] = (short)this.strstart;
						}
					}
					while (--this.prev_length != 0);
					this.match_available = 0;
					this.match_length = 2;
					this.strstart++;
					if (flag)
					{
						this.flush_block_only(false);
						if (this.strm.avail_out == 0)
						{
							return 0;
						}
					}
				}
				else if (this.match_available != 0)
				{
					bool flag = this._tr_tally(0, (int)(this.window[this.strstart - 1] & byte.MaxValue));
					if (flag)
					{
						this.flush_block_only(false);
					}
					this.strstart++;
					this.lookahead--;
					if (this.strm.avail_out == 0)
					{
						return 0;
					}
				}
				else
				{
					this.match_available = 1;
					this.strstart++;
					this.lookahead--;
				}
			}
			return 0;
			Block_4:
			if (this.match_available != 0)
			{
				bool flag = this._tr_tally(0, (int)(this.window[this.strstart - 1] & byte.MaxValue));
				this.match_available = 0;
			}
			this.flush_block_only(flush == 4);
			if (this.strm.avail_out != 0)
			{
				return (flush != 4) ? 1 : 3;
			}
			if (flush == 4)
			{
				return 2;
			}
			return 0;
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x0005115C File Offset: 0x0004F35C
		internal int longest_match(int cur_match)
		{
			int num = this.max_chain_length;
			int num2 = this.strstart;
			int num3 = this.prev_length;
			int num4 = (this.strstart <= this.w_size - 262) ? 0 : (this.strstart - (this.w_size - 262));
			int num5 = this.nice_match;
			int num6 = this.w_mask;
			int num7 = this.strstart + 258;
			byte b = this.window[num2 + num3 - 1];
			byte b2 = this.window[num2 + num3];
			if (this.prev_length >= this.good_match)
			{
				num >>= 2;
			}
			if (num5 > this.lookahead)
			{
				num5 = this.lookahead;
			}
			do
			{
				int num8 = cur_match;
				if (this.window[num8 + num3] == b2 && this.window[num8 + num3 - 1] == b && this.window[num8] == this.window[num2] && this.window[++num8] == this.window[num2 + 1])
				{
					num2 += 2;
					num8++;
					while (this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && this.window[++num2] == this.window[++num8] && num2 < num7)
					{
					}
					int num9 = 258 - (num7 - num2);
					num2 = num7 - 258;
					if (num9 > num3)
					{
						this.match_start = cur_match;
						num3 = num9;
						if (num9 >= num5)
						{
							break;
						}
						b = this.window[num2 + num3 - 1];
						b2 = this.window[num2 + num3];
					}
				}
			}
			while ((cur_match = ((int)this.prev[cur_match & num6] & 65535)) > num4 && --num != 0);
			if (num3 <= this.lookahead)
			{
				return num3;
			}
			return this.lookahead;
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x000513F4 File Offset: 0x0004F5F4
		internal int deflateInit(ZStream strm, int level, int bits)
		{
			return this.deflateInit2(strm, level, 8, bits, 8, 0);
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x00051404 File Offset: 0x0004F604
		internal int deflateInit2(ZStream strm, int level, int method, int windowBits, int memLevel, int strategy)
		{
			int num = 0;
			strm.msg = null;
			if (level == -1)
			{
				level = 6;
			}
			if (windowBits < 0)
			{
				num = 1;
				windowBits = -windowBits;
			}
			if (memLevel < 1 || memLevel > 9 || method != 8 || windowBits < 9 || windowBits > 15 || level < 0 || level > 9 || strategy < 0 || strategy > 2)
			{
				return -2;
			}
			strm.dstate = this;
			this.noheader = num;
			this.w_bits = windowBits;
			this.w_size = 1 << this.w_bits;
			this.w_mask = this.w_size - 1;
			this.hash_bits = memLevel + 7;
			this.hash_size = 1 << this.hash_bits;
			this.hash_mask = this.hash_size - 1;
			this.hash_shift = (this.hash_bits + 3 - 1) / 3;
			this.window = new byte[this.w_size * 2];
			this.prev = new short[this.w_size];
			this.head = new short[this.hash_size];
			this.lit_bufsize = 1 << memLevel + 6;
			this.pending_buf = new byte[this.lit_bufsize * 4];
			this.pending_buf_size = this.lit_bufsize * 4;
			this.d_buf = this.lit_bufsize / 2;
			this.l_buf = 3 * this.lit_bufsize;
			this.level = level;
			this.strategy = strategy;
			this.method = (byte)method;
			return this.deflateReset(strm);
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x00051590 File Offset: 0x0004F790
		internal int deflateReset(ZStream strm)
		{
			strm.total_in = (strm.total_out = 0L);
			strm.msg = null;
			strm.data_type = 2;
			this.pending = 0;
			this.pending_out = 0;
			if (this.noheader < 0)
			{
				this.noheader = 0;
			}
			this.status = ((this.noheader == 0) ? 42 : 113);
			strm.adler = strm._adler.adler32(0L, null, 0, 0);
			this.last_flush = 0;
			this.tr_init();
			this.lm_init();
			return 0;
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x00051624 File Offset: 0x0004F824
		internal int deflateEnd()
		{
			if (this.status != 42 && this.status != 113 && this.status != 666)
			{
				return -2;
			}
			this.pending_buf = null;
			this.head = null;
			this.prev = null;
			this.window = null;
			return (this.status != 113) ? 0 : -3;
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x00051690 File Offset: 0x0004F890
		internal int deflate(ZStream strm, int flush)
		{
			if (flush > 4 || flush < 0)
			{
				return -2;
			}
			if (strm.next_out == null || (strm.next_in == null && strm.avail_in != 0) || (this.status == 666 && flush != 4))
			{
				strm.msg = Deflate.z_errmsg[4];
				return -2;
			}
			if (strm.avail_out == 0)
			{
				strm.msg = Deflate.z_errmsg[7];
				return -5;
			}
			this.strm = strm;
			int num = this.last_flush;
			this.last_flush = flush;
			if (this.status == 42)
			{
				int num2 = 8 + (this.w_bits - 8 << 4) << 8;
				int num3 = (this.level - 1 & 255) >> 1;
				if (num3 > 3)
				{
					num3 = 3;
				}
				num2 |= num3 << 6;
				if (this.strstart != 0)
				{
					num2 |= 32;
				}
				num2 += 31 - num2 % 31;
				this.status = 113;
				this.putShortMSB(num2);
				if (this.strstart != 0)
				{
					this.putShortMSB((int)(strm.adler >> 16));
					this.putShortMSB((int)(strm.adler & 65535L));
				}
				strm.adler = strm._adler.adler32(0L, null, 0, 0);
			}
			if (this.pending != 0)
			{
				strm.flush_pending();
				if (strm.avail_out == 0)
				{
					this.last_flush = -1;
					return 0;
				}
			}
			else if (strm.avail_in == 0 && flush <= num && flush != 4)
			{
				strm.msg = Deflate.z_errmsg[7];
				return -5;
			}
			if (this.status == 666 && strm.avail_in != 0)
			{
				strm.msg = Deflate.z_errmsg[7];
				return -5;
			}
			if (strm.avail_in != 0 || this.lookahead != 0 || (flush != 0 && this.status != 666))
			{
				int num4 = -1;
				switch (Deflate.config_table[this.level].func)
				{
				case 0:
					num4 = this.deflate_stored(flush);
					break;
				case 1:
					num4 = this.deflate_fast(flush);
					break;
				case 2:
					num4 = this.deflate_slow(flush);
					break;
				}
				if (num4 == 2 || num4 == 3)
				{
					this.status = 666;
				}
				if (num4 == 0 || num4 == 2)
				{
					if (strm.avail_out == 0)
					{
						this.last_flush = -1;
					}
					return 0;
				}
				if (num4 == 1)
				{
					if (flush == 1)
					{
						this._tr_align();
					}
					else
					{
						this._tr_stored_block(0, 0, false);
						if (flush == 3)
						{
							for (int i = 0; i < this.hash_size; i++)
							{
								this.head[i] = 0;
							}
						}
					}
					strm.flush_pending();
					if (strm.avail_out == 0)
					{
						this.last_flush = -1;
						return 0;
					}
				}
			}
			if (flush != 4)
			{
				return 0;
			}
			if (this.noheader != 0)
			{
				return 1;
			}
			this.putShortMSB((int)(strm.adler >> 16));
			this.putShortMSB((int)(strm.adler & 65535L));
			strm.flush_pending();
			this.noheader = -1;
			return (this.pending == 0) ? 1 : 0;
		}

		// Token: 0x0400098D RID: 2445
		private const int MAX_MEM_LEVEL = 9;

		// Token: 0x0400098E RID: 2446
		private const int Z_DEFAULT_COMPRESSION = -1;

		// Token: 0x0400098F RID: 2447
		private const int MAX_WBITS = 15;

		// Token: 0x04000990 RID: 2448
		private const int DEF_MEM_LEVEL = 8;

		// Token: 0x04000991 RID: 2449
		private const int STORED = 0;

		// Token: 0x04000992 RID: 2450
		private const int FAST = 1;

		// Token: 0x04000993 RID: 2451
		private const int SLOW = 2;

		// Token: 0x04000994 RID: 2452
		private const int NeedMore = 0;

		// Token: 0x04000995 RID: 2453
		private const int BlockDone = 1;

		// Token: 0x04000996 RID: 2454
		private const int FinishStarted = 2;

		// Token: 0x04000997 RID: 2455
		private const int FinishDone = 3;

		// Token: 0x04000998 RID: 2456
		private const int PRESET_DICT = 32;

		// Token: 0x04000999 RID: 2457
		private const int Z_FILTERED = 1;

		// Token: 0x0400099A RID: 2458
		private const int Z_HUFFMAN_ONLY = 2;

		// Token: 0x0400099B RID: 2459
		private const int Z_DEFAULT_STRATEGY = 0;

		// Token: 0x0400099C RID: 2460
		private const int Z_NO_FLUSH = 0;

		// Token: 0x0400099D RID: 2461
		private const int Z_PARTIAL_FLUSH = 1;

		// Token: 0x0400099E RID: 2462
		private const int Z_SYNC_FLUSH = 2;

		// Token: 0x0400099F RID: 2463
		private const int Z_FULL_FLUSH = 3;

		// Token: 0x040009A0 RID: 2464
		private const int Z_FINISH = 4;

		// Token: 0x040009A1 RID: 2465
		private const int Z_OK = 0;

		// Token: 0x040009A2 RID: 2466
		private const int Z_STREAM_END = 1;

		// Token: 0x040009A3 RID: 2467
		private const int Z_NEED_DICT = 2;

		// Token: 0x040009A4 RID: 2468
		private const int Z_ERRNO = -1;

		// Token: 0x040009A5 RID: 2469
		private const int Z_STREAM_ERROR = -2;

		// Token: 0x040009A6 RID: 2470
		private const int Z_DATA_ERROR = -3;

		// Token: 0x040009A7 RID: 2471
		private const int Z_MEM_ERROR = -4;

		// Token: 0x040009A8 RID: 2472
		private const int Z_BUF_ERROR = -5;

		// Token: 0x040009A9 RID: 2473
		private const int Z_VERSION_ERROR = -6;

		// Token: 0x040009AA RID: 2474
		private const int INIT_STATE = 42;

		// Token: 0x040009AB RID: 2475
		private const int BUSY_STATE = 113;

		// Token: 0x040009AC RID: 2476
		private const int FINISH_STATE = 666;

		// Token: 0x040009AD RID: 2477
		private const int Z_DEFLATED = 8;

		// Token: 0x040009AE RID: 2478
		private const int STORED_BLOCK = 0;

		// Token: 0x040009AF RID: 2479
		private const int STATIC_TREES = 1;

		// Token: 0x040009B0 RID: 2480
		private const int DYN_TREES = 2;

		// Token: 0x040009B1 RID: 2481
		private const int Z_BINARY = 0;

		// Token: 0x040009B2 RID: 2482
		private const int Z_ASCII = 1;

		// Token: 0x040009B3 RID: 2483
		private const int Z_UNKNOWN = 2;

		// Token: 0x040009B4 RID: 2484
		private const int Buf_size = 16;

		// Token: 0x040009B5 RID: 2485
		private const int REP_3_6 = 16;

		// Token: 0x040009B6 RID: 2486
		private const int REPZ_3_10 = 17;

		// Token: 0x040009B7 RID: 2487
		private const int REPZ_11_138 = 18;

		// Token: 0x040009B8 RID: 2488
		private const int MIN_MATCH = 3;

		// Token: 0x040009B9 RID: 2489
		private const int MAX_MATCH = 258;

		// Token: 0x040009BA RID: 2490
		private const int MIN_LOOKAHEAD = 262;

		// Token: 0x040009BB RID: 2491
		private const int MAX_BITS = 15;

		// Token: 0x040009BC RID: 2492
		private const int D_CODES = 30;

		// Token: 0x040009BD RID: 2493
		private const int BL_CODES = 19;

		// Token: 0x040009BE RID: 2494
		private const int LENGTH_CODES = 29;

		// Token: 0x040009BF RID: 2495
		private const int LITERALS = 256;

		// Token: 0x040009C0 RID: 2496
		private const int L_CODES = 286;

		// Token: 0x040009C1 RID: 2497
		private const int HEAP_SIZE = 573;

		// Token: 0x040009C2 RID: 2498
		private const int END_BLOCK = 256;

		// Token: 0x040009C3 RID: 2499
		private static readonly Deflate.Config[] config_table;

		// Token: 0x040009C4 RID: 2500
		private static readonly string[] z_errmsg = new string[]
		{
			"need dictionary",
			"stream end",
			"",
			"file error",
			"stream error",
			"data error",
			"insufficient memory",
			"buffer error",
			"incompatible version",
			""
		};

		// Token: 0x040009C5 RID: 2501
		internal ZStream strm;

		// Token: 0x040009C6 RID: 2502
		internal int status;

		// Token: 0x040009C7 RID: 2503
		internal byte[] pending_buf;

		// Token: 0x040009C8 RID: 2504
		internal int pending_buf_size;

		// Token: 0x040009C9 RID: 2505
		internal int pending_out;

		// Token: 0x040009CA RID: 2506
		internal int pending;

		// Token: 0x040009CB RID: 2507
		internal int noheader;

		// Token: 0x040009CC RID: 2508
		internal byte data_type;

		// Token: 0x040009CD RID: 2509
		internal byte method;

		// Token: 0x040009CE RID: 2510
		internal int last_flush;

		// Token: 0x040009CF RID: 2511
		internal int w_size;

		// Token: 0x040009D0 RID: 2512
		internal int w_bits;

		// Token: 0x040009D1 RID: 2513
		internal int w_mask;

		// Token: 0x040009D2 RID: 2514
		internal byte[] window;

		// Token: 0x040009D3 RID: 2515
		internal int window_size;

		// Token: 0x040009D4 RID: 2516
		internal short[] prev;

		// Token: 0x040009D5 RID: 2517
		internal short[] head;

		// Token: 0x040009D6 RID: 2518
		internal int ins_h;

		// Token: 0x040009D7 RID: 2519
		internal int hash_size;

		// Token: 0x040009D8 RID: 2520
		internal int hash_bits;

		// Token: 0x040009D9 RID: 2521
		internal int hash_mask;

		// Token: 0x040009DA RID: 2522
		internal int hash_shift;

		// Token: 0x040009DB RID: 2523
		internal int block_start;

		// Token: 0x040009DC RID: 2524
		internal int match_length;

		// Token: 0x040009DD RID: 2525
		internal int prev_match;

		// Token: 0x040009DE RID: 2526
		internal int match_available;

		// Token: 0x040009DF RID: 2527
		internal int strstart;

		// Token: 0x040009E0 RID: 2528
		internal int match_start;

		// Token: 0x040009E1 RID: 2529
		internal int lookahead;

		// Token: 0x040009E2 RID: 2530
		internal int prev_length;

		// Token: 0x040009E3 RID: 2531
		internal int max_chain_length;

		// Token: 0x040009E4 RID: 2532
		internal int max_lazy_match;

		// Token: 0x040009E5 RID: 2533
		internal int level;

		// Token: 0x040009E6 RID: 2534
		internal int strategy;

		// Token: 0x040009E7 RID: 2535
		internal int good_match;

		// Token: 0x040009E8 RID: 2536
		internal int nice_match;

		// Token: 0x040009E9 RID: 2537
		internal short[] dyn_ltree;

		// Token: 0x040009EA RID: 2538
		internal short[] dyn_dtree;

		// Token: 0x040009EB RID: 2539
		internal short[] bl_tree;

		// Token: 0x040009EC RID: 2540
		internal Tree l_desc = new Tree();

		// Token: 0x040009ED RID: 2541
		internal Tree d_desc = new Tree();

		// Token: 0x040009EE RID: 2542
		internal Tree bl_desc = new Tree();

		// Token: 0x040009EF RID: 2543
		internal short[] bl_count = new short[16];

		// Token: 0x040009F0 RID: 2544
		internal int[] heap = new int[573];

		// Token: 0x040009F1 RID: 2545
		internal int heap_len;

		// Token: 0x040009F2 RID: 2546
		internal int heap_max;

		// Token: 0x040009F3 RID: 2547
		internal byte[] depth = new byte[573];

		// Token: 0x040009F4 RID: 2548
		internal int l_buf;

		// Token: 0x040009F5 RID: 2549
		internal int lit_bufsize;

		// Token: 0x040009F6 RID: 2550
		internal int last_lit;

		// Token: 0x040009F7 RID: 2551
		internal int d_buf;

		// Token: 0x040009F8 RID: 2552
		internal int opt_len;

		// Token: 0x040009F9 RID: 2553
		internal int static_len;

		// Token: 0x040009FA RID: 2554
		internal int matches;

		// Token: 0x040009FB RID: 2555
		internal int last_eob_len;

		// Token: 0x040009FC RID: 2556
		internal uint bi_buf;

		// Token: 0x040009FD RID: 2557
		internal int bi_valid;

		// Token: 0x0200022B RID: 555
		internal class Config
		{
			// Token: 0x06000E67 RID: 3687 RVA: 0x000519D0 File Offset: 0x0004FBD0
			internal Config(int good_length, int max_lazy, int nice_length, int max_chain, int func)
			{
				this.good_length = good_length;
				this.max_lazy = max_lazy;
				this.nice_length = nice_length;
				this.max_chain = max_chain;
				this.func = func;
			}

			// Token: 0x040009FE RID: 2558
			internal int good_length;

			// Token: 0x040009FF RID: 2559
			internal int max_lazy;

			// Token: 0x04000A00 RID: 2560
			internal int nice_length;

			// Token: 0x04000A01 RID: 2561
			internal int max_chain;

			// Token: 0x04000A02 RID: 2562
			internal int func;
		}
	}
}
