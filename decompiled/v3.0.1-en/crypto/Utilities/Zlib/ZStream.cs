using System;

namespace Org.BouncyCastle.Utilities.Zlib
{
	// Token: 0x02000233 RID: 563
	public sealed class ZStream
	{
		// Token: 0x06000E9C RID: 3740 RVA: 0x000559BC File Offset: 0x00053BBC
		public int inflateInit()
		{
			return this.inflateInit(15);
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x000559C8 File Offset: 0x00053BC8
		public int inflateInit(int w)
		{
			return this.inflateInit(w, false);
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x000559D4 File Offset: 0x00053BD4
		public int inflateInit(int w, bool nowrap)
		{
			this.istate = new Inflate();
			return this.istate.inflateInit(this, (!nowrap) ? w : (-w));
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x000559FC File Offset: 0x00053BFC
		public int inflate(int f)
		{
			if (this.istate == null)
			{
				return -2;
			}
			return this.istate.inflate(this, f);
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x00055A1C File Offset: 0x00053C1C
		public int inflateEnd()
		{
			if (this.istate == null)
			{
				return -2;
			}
			int result = this.istate.inflateEnd(this);
			this.istate = null;
			return result;
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x00055A4C File Offset: 0x00053C4C
		public int deflateInit(int level)
		{
			return this.deflateInit(level, 15);
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x00055A58 File Offset: 0x00053C58
		public int deflateInit(int level, int bits)
		{
			return this.deflateInit(level, bits, false);
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x00055A64 File Offset: 0x00053C64
		public int deflateInit(int level, int bits, bool nowrap)
		{
			this.dstate = new Deflate();
			return this.dstate.deflateInit(this, level, (!nowrap) ? bits : (-bits));
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x00055A8C File Offset: 0x00053C8C
		public int deflate(int flush)
		{
			if (this.dstate == null)
			{
				return -2;
			}
			return this.dstate.deflate(this, flush);
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x00055AAC File Offset: 0x00053CAC
		public int deflateEnd()
		{
			if (this.dstate == null)
			{
				return -2;
			}
			int result = this.dstate.deflateEnd();
			this.dstate = null;
			return result;
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x00055ADC File Offset: 0x00053CDC
		internal void flush_pending()
		{
			int pending = this.dstate.pending;
			if (pending > this.avail_out)
			{
				pending = this.avail_out;
			}
			if (pending == 0)
			{
				return;
			}
			if (this.dstate.pending_buf.Length <= this.dstate.pending_out || this.next_out.Length <= this.next_out_index || this.dstate.pending_buf.Length < this.dstate.pending_out + pending || this.next_out.Length < this.next_out_index + pending)
			{
			}
			Array.Copy(this.dstate.pending_buf, this.dstate.pending_out, this.next_out, this.next_out_index, pending);
			this.next_out_index += pending;
			this.dstate.pending_out += pending;
			this.total_out += (long)pending;
			this.avail_out -= pending;
			this.dstate.pending -= pending;
			if (this.dstate.pending == 0)
			{
				this.dstate.pending_out = 0;
			}
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x00055C08 File Offset: 0x00053E08
		internal int read_buf(byte[] buf, int start, int size)
		{
			int num = this.avail_in;
			if (num > size)
			{
				num = size;
			}
			if (num == 0)
			{
				return 0;
			}
			this.avail_in -= num;
			if (this.dstate.noheader == 0)
			{
				this.adler = this._adler.adler32(this.adler, this.next_in, this.next_in_index, num);
			}
			Array.Copy(this.next_in, this.next_in_index, buf, start, num);
			this.next_in_index += num;
			this.total_in += (long)num;
			return num;
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x00055CA4 File Offset: 0x00053EA4
		public void free()
		{
			this.next_in = null;
			this.next_out = null;
			this.msg = null;
			this._adler = null;
		}

		// Token: 0x04000AC1 RID: 2753
		private const int MAX_WBITS = 15;

		// Token: 0x04000AC2 RID: 2754
		private const int DEF_WBITS = 15;

		// Token: 0x04000AC3 RID: 2755
		private const int Z_NO_FLUSH = 0;

		// Token: 0x04000AC4 RID: 2756
		private const int Z_PARTIAL_FLUSH = 1;

		// Token: 0x04000AC5 RID: 2757
		private const int Z_SYNC_FLUSH = 2;

		// Token: 0x04000AC6 RID: 2758
		private const int Z_FULL_FLUSH = 3;

		// Token: 0x04000AC7 RID: 2759
		private const int Z_FINISH = 4;

		// Token: 0x04000AC8 RID: 2760
		private const int MAX_MEM_LEVEL = 9;

		// Token: 0x04000AC9 RID: 2761
		private const int Z_OK = 0;

		// Token: 0x04000ACA RID: 2762
		private const int Z_STREAM_END = 1;

		// Token: 0x04000ACB RID: 2763
		private const int Z_NEED_DICT = 2;

		// Token: 0x04000ACC RID: 2764
		private const int Z_ERRNO = -1;

		// Token: 0x04000ACD RID: 2765
		private const int Z_STREAM_ERROR = -2;

		// Token: 0x04000ACE RID: 2766
		private const int Z_DATA_ERROR = -3;

		// Token: 0x04000ACF RID: 2767
		private const int Z_MEM_ERROR = -4;

		// Token: 0x04000AD0 RID: 2768
		private const int Z_BUF_ERROR = -5;

		// Token: 0x04000AD1 RID: 2769
		private const int Z_VERSION_ERROR = -6;

		// Token: 0x04000AD2 RID: 2770
		public byte[] next_in;

		// Token: 0x04000AD3 RID: 2771
		public int next_in_index;

		// Token: 0x04000AD4 RID: 2772
		public int avail_in;

		// Token: 0x04000AD5 RID: 2773
		public long total_in;

		// Token: 0x04000AD6 RID: 2774
		public byte[] next_out;

		// Token: 0x04000AD7 RID: 2775
		public int next_out_index;

		// Token: 0x04000AD8 RID: 2776
		public int avail_out;

		// Token: 0x04000AD9 RID: 2777
		public long total_out;

		// Token: 0x04000ADA RID: 2778
		public string msg;

		// Token: 0x04000ADB RID: 2779
		internal Deflate dstate;

		// Token: 0x04000ADC RID: 2780
		internal Inflate istate;

		// Token: 0x04000ADD RID: 2781
		internal int data_type;

		// Token: 0x04000ADE RID: 2782
		public long adler;

		// Token: 0x04000ADF RID: 2783
		internal Adler32 _adler = new Adler32();
	}
}
