using System;
using System.Runtime.InteropServices;

namespace Ionic.Zlib
{
	// Token: 0x020002CD RID: 717
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000D")]
	public sealed class ZlibCodec
	{
		// Token: 0x0600107F RID: 4223 RVA: 0x00043FD8 File Offset: 0x000421D8
		public ZlibCodec()
		{
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x00043FF0 File Offset: 0x000421F0
		public ZlibCodec(CompressionMode mode)
		{
			if (mode == CompressionMode.Compress)
			{
				int num = this.InitializeDeflate();
				if (num != 0)
				{
					throw new ZlibException("Cannot initialize for deflate.");
				}
			}
			else
			{
				if (mode != CompressionMode.Decompress)
				{
					throw new ZlibException("Invalid ZlibStreamFlavor.");
				}
				int num2 = this.InitializeInflate();
				if (num2 != 0)
				{
					throw new ZlibException("Cannot initialize for inflate.");
				}
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06001081 RID: 4225 RVA: 0x00044064 File Offset: 0x00042264
		public int Adler32
		{
			get
			{
				return (int)this._Adler32;
			}
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x0004406C File Offset: 0x0004226C
		public int InitializeInflate()
		{
			return this.InitializeInflate(this.WindowBits);
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x0004407C File Offset: 0x0004227C
		public int InitializeInflate(bool expectRfc1950Header)
		{
			return this.InitializeInflate(this.WindowBits, expectRfc1950Header);
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x0004408C File Offset: 0x0004228C
		public int InitializeInflate(int windowBits)
		{
			this.WindowBits = windowBits;
			return this.InitializeInflate(windowBits, true);
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x000440A0 File Offset: 0x000422A0
		public int InitializeInflate(int windowBits, bool expectRfc1950Header)
		{
			this.WindowBits = windowBits;
			if (this.dstate != null)
			{
				throw new ZlibException("You may not call InitializeInflate() after calling InitializeDeflate().");
			}
			this.istate = new InflateManager(expectRfc1950Header);
			return this.istate.Initialize(this, windowBits);
		}

		// Token: 0x06001086 RID: 4230 RVA: 0x000440E4 File Offset: 0x000422E4
		public int Inflate(FlushType flush)
		{
			if (this.istate == null)
			{
				throw new ZlibException("No Inflate State!");
			}
			return this.istate.Inflate(flush);
		}

		// Token: 0x06001087 RID: 4231 RVA: 0x00044114 File Offset: 0x00042314
		public int EndInflate()
		{
			if (this.istate == null)
			{
				throw new ZlibException("No Inflate State!");
			}
			int result = this.istate.End();
			this.istate = null;
			return result;
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x0004414C File Offset: 0x0004234C
		public int SyncInflate()
		{
			if (this.istate == null)
			{
				throw new ZlibException("No Inflate State!");
			}
			return this.istate.Sync();
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x00044170 File Offset: 0x00042370
		public int InitializeDeflate()
		{
			return this._InternalInitializeDeflate(true);
		}

		// Token: 0x0600108A RID: 4234 RVA: 0x0004417C File Offset: 0x0004237C
		public int InitializeDeflate(CompressionLevel level)
		{
			this.CompressLevel = level;
			return this._InternalInitializeDeflate(true);
		}

		// Token: 0x0600108B RID: 4235 RVA: 0x0004418C File Offset: 0x0004238C
		public int InitializeDeflate(CompressionLevel level, bool wantRfc1950Header)
		{
			this.CompressLevel = level;
			return this._InternalInitializeDeflate(wantRfc1950Header);
		}

		// Token: 0x0600108C RID: 4236 RVA: 0x0004419C File Offset: 0x0004239C
		public int InitializeDeflate(CompressionLevel level, int bits)
		{
			this.CompressLevel = level;
			this.WindowBits = bits;
			return this._InternalInitializeDeflate(true);
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x000441B4 File Offset: 0x000423B4
		public int InitializeDeflate(CompressionLevel level, int bits, bool wantRfc1950Header)
		{
			this.CompressLevel = level;
			this.WindowBits = bits;
			return this._InternalInitializeDeflate(wantRfc1950Header);
		}

		// Token: 0x0600108E RID: 4238 RVA: 0x000441CC File Offset: 0x000423CC
		private int _InternalInitializeDeflate(bool wantRfc1950Header)
		{
			if (this.istate != null)
			{
				throw new ZlibException("You may not call InitializeDeflate() after calling InitializeInflate().");
			}
			this.dstate = new DeflateManager();
			this.dstate.WantRfc1950HeaderBytes = wantRfc1950Header;
			return this.dstate.Initialize(this, this.CompressLevel, this.WindowBits, this.Strategy);
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x00044224 File Offset: 0x00042424
		public int Deflate(FlushType flush)
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			return this.dstate.Deflate(flush);
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x00044254 File Offset: 0x00042454
		public int EndDeflate()
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			this.dstate = null;
			return 0;
		}

		// Token: 0x06001091 RID: 4241 RVA: 0x00044274 File Offset: 0x00042474
		public void ResetDeflate()
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			this.dstate.Reset();
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x00044298 File Offset: 0x00042498
		public int SetDeflateParams(CompressionLevel level, CompressionStrategy strategy)
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			return this.dstate.SetParams(level, strategy);
		}

		// Token: 0x06001093 RID: 4243 RVA: 0x000442C0 File Offset: 0x000424C0
		public int SetDictionary(byte[] dictionary)
		{
			if (this.istate != null)
			{
				return this.istate.SetDictionary(dictionary);
			}
			if (this.dstate != null)
			{
				return this.dstate.SetDictionary(dictionary);
			}
			throw new ZlibException("No Inflate or Deflate state!");
		}

		// Token: 0x06001094 RID: 4244 RVA: 0x00044308 File Offset: 0x00042508
		internal void flush_pending()
		{
			int num = this.dstate.pendingCount;
			if (num > this.AvailableBytesOut)
			{
				num = this.AvailableBytesOut;
			}
			if (num == 0)
			{
				return;
			}
			if (this.dstate.pending.Length <= this.dstate.nextPending || this.OutputBuffer.Length <= this.NextOut || this.dstate.pending.Length < this.dstate.nextPending + num || this.OutputBuffer.Length < this.NextOut + num)
			{
				throw new ZlibException(string.Format("Invalid State. (pending.Length={0}, pendingCount={1})", this.dstate.pending.Length, this.dstate.pendingCount));
			}
			Array.Copy(this.dstate.pending, this.dstate.nextPending, this.OutputBuffer, this.NextOut, num);
			this.NextOut += num;
			this.dstate.nextPending += num;
			this.TotalBytesOut += (long)num;
			this.AvailableBytesOut -= num;
			this.dstate.pendingCount -= num;
			if (this.dstate.pendingCount == 0)
			{
				this.dstate.nextPending = 0;
			}
		}

		// Token: 0x06001095 RID: 4245 RVA: 0x00044468 File Offset: 0x00042668
		internal int read_buf(byte[] buf, int start, int size)
		{
			int num = this.AvailableBytesIn;
			if (num > size)
			{
				num = size;
			}
			if (num == 0)
			{
				return 0;
			}
			this.AvailableBytesIn -= num;
			if (this.dstate.WantRfc1950HeaderBytes)
			{
				this._Adler32 = Adler.Adler32(this._Adler32, this.InputBuffer, this.NextIn, num);
			}
			Array.Copy(this.InputBuffer, this.NextIn, buf, start, num);
			this.NextIn += num;
			this.TotalBytesIn += (long)num;
			return num;
		}

		// Token: 0x04000BDD RID: 3037
		public byte[] InputBuffer;

		// Token: 0x04000BDE RID: 3038
		public int NextIn;

		// Token: 0x04000BDF RID: 3039
		public int AvailableBytesIn;

		// Token: 0x04000BE0 RID: 3040
		public long TotalBytesIn;

		// Token: 0x04000BE1 RID: 3041
		public byte[] OutputBuffer;

		// Token: 0x04000BE2 RID: 3042
		public int NextOut;

		// Token: 0x04000BE3 RID: 3043
		public int AvailableBytesOut;

		// Token: 0x04000BE4 RID: 3044
		public long TotalBytesOut;

		// Token: 0x04000BE5 RID: 3045
		public string Message;

		// Token: 0x04000BE6 RID: 3046
		internal DeflateManager dstate;

		// Token: 0x04000BE7 RID: 3047
		internal InflateManager istate;

		// Token: 0x04000BE8 RID: 3048
		internal uint _Adler32;

		// Token: 0x04000BE9 RID: 3049
		public CompressionLevel CompressLevel = CompressionLevel.Default;

		// Token: 0x04000BEA RID: 3050
		public int WindowBits = 15;

		// Token: 0x04000BEB RID: 3051
		public CompressionStrategy Strategy;
	}
}
