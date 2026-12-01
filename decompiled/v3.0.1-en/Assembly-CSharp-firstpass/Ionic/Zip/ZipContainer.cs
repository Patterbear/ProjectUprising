using System;
using System.IO;
using System.Text;
using Ionic.Zlib;

namespace Ionic.Zip
{
	// Token: 0x020002AD RID: 685
	internal class ZipContainer
	{
		// Token: 0x06000F76 RID: 3958 RVA: 0x0003A398 File Offset: 0x00038598
		public ZipContainer(object o)
		{
			this._zf = (o as ZipFile);
			this._zos = (o as ZipOutputStream);
			this._zis = (o as ZipInputStream);
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000F77 RID: 3959 RVA: 0x0003A3D0 File Offset: 0x000385D0
		public ZipFile ZipFile
		{
			get
			{
				return this._zf;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000F78 RID: 3960 RVA: 0x0003A3D8 File Offset: 0x000385D8
		public ZipOutputStream ZipOutputStream
		{
			get
			{
				return this._zos;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x0003A3E0 File Offset: 0x000385E0
		public string Name
		{
			get
			{
				if (this._zf != null)
				{
					return this._zf.Name;
				}
				if (this._zis != null)
				{
					throw new NotSupportedException();
				}
				return this._zos.Name;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000F7A RID: 3962 RVA: 0x0003A418 File Offset: 0x00038618
		public string Password
		{
			get
			{
				if (this._zf != null)
				{
					return this._zf._Password;
				}
				if (this._zis != null)
				{
					return this._zis._Password;
				}
				return this._zos._password;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x0003A454 File Offset: 0x00038654
		public Zip64Option Zip64
		{
			get
			{
				if (this._zf != null)
				{
					return this._zf._zip64;
				}
				if (this._zis != null)
				{
					throw new NotSupportedException();
				}
				return this._zos._zip64;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000F7C RID: 3964 RVA: 0x0003A48C File Offset: 0x0003868C
		public int BufferSize
		{
			get
			{
				if (this._zf != null)
				{
					return this._zf.BufferSize;
				}
				if (this._zis != null)
				{
					throw new NotSupportedException();
				}
				return 0;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000F7D RID: 3965 RVA: 0x0003A4B8 File Offset: 0x000386B8
		// (set) Token: 0x06000F7E RID: 3966 RVA: 0x0003A4EC File Offset: 0x000386EC
		public ParallelDeflateOutputStream ParallelDeflater
		{
			get
			{
				if (this._zf != null)
				{
					return this._zf.ParallelDeflater;
				}
				if (this._zis != null)
				{
					return null;
				}
				return this._zos.ParallelDeflater;
			}
			set
			{
				if (this._zf != null)
				{
					this._zf.ParallelDeflater = value;
				}
				else if (this._zos != null)
				{
					this._zos.ParallelDeflater = value;
				}
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000F7F RID: 3967 RVA: 0x0003A524 File Offset: 0x00038724
		public long ParallelDeflateThreshold
		{
			get
			{
				if (this._zf != null)
				{
					return this._zf.ParallelDeflateThreshold;
				}
				return this._zos.ParallelDeflateThreshold;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000F80 RID: 3968 RVA: 0x0003A554 File Offset: 0x00038754
		public int ParallelDeflateMaxBufferPairs
		{
			get
			{
				if (this._zf != null)
				{
					return this._zf.ParallelDeflateMaxBufferPairs;
				}
				return this._zos.ParallelDeflateMaxBufferPairs;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000F81 RID: 3969 RVA: 0x0003A584 File Offset: 0x00038784
		public int CodecBufferSize
		{
			get
			{
				if (this._zf != null)
				{
					return this._zf.CodecBufferSize;
				}
				if (this._zis != null)
				{
					return this._zis.CodecBufferSize;
				}
				return this._zos.CodecBufferSize;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000F82 RID: 3970 RVA: 0x0003A5CC File Offset: 0x000387CC
		public CompressionStrategy Strategy
		{
			get
			{
				if (this._zf != null)
				{
					return this._zf.Strategy;
				}
				return this._zos.Strategy;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000F83 RID: 3971 RVA: 0x0003A5FC File Offset: 0x000387FC
		public Zip64Option UseZip64WhenSaving
		{
			get
			{
				if (this._zf != null)
				{
					return this._zf.UseZip64WhenSaving;
				}
				return this._zos.EnableZip64;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000F84 RID: 3972 RVA: 0x0003A62C File Offset: 0x0003882C
		public Encoding AlternateEncoding
		{
			get
			{
				if (this._zf != null)
				{
					return this._zf.AlternateEncoding;
				}
				if (this._zos != null)
				{
					return this._zos.AlternateEncoding;
				}
				return null;
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000F85 RID: 3973 RVA: 0x0003A660 File Offset: 0x00038860
		public Encoding DefaultEncoding
		{
			get
			{
				if (this._zf != null)
				{
					return ZipFile.DefaultEncoding;
				}
				if (this._zos != null)
				{
					return ZipOutputStream.DefaultEncoding;
				}
				return null;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000F86 RID: 3974 RVA: 0x0003A688 File Offset: 0x00038888
		public ZipOption AlternateEncodingUsage
		{
			get
			{
				if (this._zf != null)
				{
					return this._zf.AlternateEncodingUsage;
				}
				if (this._zos != null)
				{
					return this._zos.AlternateEncodingUsage;
				}
				return ZipOption.Default;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000F87 RID: 3975 RVA: 0x0003A6BC File Offset: 0x000388BC
		public Stream ReadStream
		{
			get
			{
				if (this._zf != null)
				{
					return this._zf.ReadStream;
				}
				return this._zis.ReadStream;
			}
		}

		// Token: 0x04000A67 RID: 2663
		private ZipFile _zf;

		// Token: 0x04000A68 RID: 2664
		private ZipOutputStream _zos;

		// Token: 0x04000A69 RID: 2665
		private ZipInputStream _zis;
	}
}
