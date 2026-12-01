using System;
using System.IO;
using System.Text;
using Ionic.Crc;

namespace Ionic.Zip
{
	// Token: 0x020002AB RID: 683
	public class ZipInputStream : Stream
	{
		// Token: 0x06000F24 RID: 3876 RVA: 0x000396E4 File Offset: 0x000378E4
		public ZipInputStream(Stream stream) : this(stream, false)
		{
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x000396F0 File Offset: 0x000378F0
		public ZipInputStream(string fileName)
		{
			Stream stream = File.Open(fileName, FileMode.Open, FileAccess.Read, FileShare.Read);
			this._Init(stream, false, fileName);
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x00039718 File Offset: 0x00037918
		public ZipInputStream(Stream stream, bool leaveOpen)
		{
			this._Init(stream, leaveOpen, null);
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x0003972C File Offset: 0x0003792C
		private void _Init(Stream stream, bool leaveOpen, string name)
		{
			this._inputStream = stream;
			if (!this._inputStream.CanRead)
			{
				throw new ZipException("The stream must be readable.");
			}
			this._container = new ZipContainer(this);
			this._provisionalAlternateEncoding = Encoding.GetEncoding("IBM437");
			this._leaveUnderlyingStreamOpen = leaveOpen;
			this._findRequired = true;
			this._name = (name ?? "(stream)");
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x00039798 File Offset: 0x00037998
		public override string ToString()
		{
			return string.Format("ZipInputStream::{0}(leaveOpen({1})))", this._name, this._leaveUnderlyingStreamOpen);
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000F29 RID: 3881 RVA: 0x000397B8 File Offset: 0x000379B8
		// (set) Token: 0x06000F2A RID: 3882 RVA: 0x000397C0 File Offset: 0x000379C0
		public Encoding ProvisionalAlternateEncoding
		{
			get
			{
				return this._provisionalAlternateEncoding;
			}
			set
			{
				this._provisionalAlternateEncoding = value;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000F2B RID: 3883 RVA: 0x000397CC File Offset: 0x000379CC
		// (set) Token: 0x06000F2C RID: 3884 RVA: 0x000397D4 File Offset: 0x000379D4
		public int CodecBufferSize { get; set; }

		// Token: 0x1700015F RID: 351
		// (set) Token: 0x06000F2D RID: 3885 RVA: 0x000397E0 File Offset: 0x000379E0
		public string Password
		{
			set
			{
				if (this._closed)
				{
					this._exceptionPending = true;
					throw new InvalidOperationException("The stream has been closed.");
				}
				this._Password = value;
			}
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x00039814 File Offset: 0x00037A14
		private void SetupStream()
		{
			this._crcStream = this._currentEntry.InternalOpenReader(this._Password);
			this._LeftToRead = this._crcStream.Length;
			this._needSetup = false;
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000F2F RID: 3887 RVA: 0x00039848 File Offset: 0x00037A48
		internal Stream ReadStream
		{
			get
			{
				return this._inputStream;
			}
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x00039850 File Offset: 0x00037A50
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._closed)
			{
				this._exceptionPending = true;
				throw new InvalidOperationException("The stream has been closed.");
			}
			if (this._needSetup)
			{
				this.SetupStream();
			}
			if (this._LeftToRead == 0L)
			{
				return 0;
			}
			int count2 = (this._LeftToRead <= (long)count) ? ((int)this._LeftToRead) : count;
			int num = this._crcStream.Read(buffer, offset, count2);
			this._LeftToRead -= (long)num;
			if (this._LeftToRead == 0L)
			{
				int crc = this._crcStream.Crc;
				this._currentEntry.VerifyCrcAfterExtract(crc);
				this._inputStream.Seek(this._endOfEntry, SeekOrigin.Begin);
			}
			return num;
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x00039908 File Offset: 0x00037B08
		public ZipEntry GetNextEntry()
		{
			if (this._findRequired)
			{
				long num = SharedUtilities.FindSignature(this._inputStream, 67324752);
				if (num == -1L)
				{
					return null;
				}
				this._inputStream.Seek(-4L, SeekOrigin.Current);
			}
			else if (this._firstEntry)
			{
				this._inputStream.Seek(this._endOfEntry, SeekOrigin.Begin);
			}
			this._currentEntry = ZipEntry.ReadEntry(this._container, !this._firstEntry);
			this._endOfEntry = this._inputStream.Position;
			this._firstEntry = true;
			this._needSetup = true;
			this._findRequired = false;
			return this._currentEntry;
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x000399B4 File Offset: 0x00037BB4
		protected override void Dispose(bool disposing)
		{
			if (this._closed)
			{
				return;
			}
			if (disposing)
			{
				if (this._exceptionPending)
				{
					return;
				}
				if (!this._leaveUnderlyingStreamOpen)
				{
					this._inputStream.Dispose();
				}
			}
			this._closed = true;
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000F33 RID: 3891 RVA: 0x000399F4 File Offset: 0x00037BF4
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000F34 RID: 3892 RVA: 0x000399F8 File Offset: 0x00037BF8
		public override bool CanSeek
		{
			get
			{
				return this._inputStream.CanSeek;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000F35 RID: 3893 RVA: 0x00039A08 File Offset: 0x00037C08
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000F36 RID: 3894 RVA: 0x00039A0C File Offset: 0x00037C0C
		public override long Length
		{
			get
			{
				return this._inputStream.Length;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000F37 RID: 3895 RVA: 0x00039A1C File Offset: 0x00037C1C
		// (set) Token: 0x06000F38 RID: 3896 RVA: 0x00039A2C File Offset: 0x00037C2C
		public override long Position
		{
			get
			{
				return this._inputStream.Position;
			}
			set
			{
				this.Seek(value, SeekOrigin.Begin);
			}
		}

		// Token: 0x06000F39 RID: 3897 RVA: 0x00039A38 File Offset: 0x00037C38
		public override void Flush()
		{
			throw new NotSupportedException("Flush");
		}

		// Token: 0x06000F3A RID: 3898 RVA: 0x00039A44 File Offset: 0x00037C44
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException("Write");
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x00039A50 File Offset: 0x00037C50
		public override long Seek(long offset, SeekOrigin origin)
		{
			this._findRequired = true;
			return this._inputStream.Seek(offset, origin);
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x00039A74 File Offset: 0x00037C74
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04000A39 RID: 2617
		private Stream _inputStream;

		// Token: 0x04000A3A RID: 2618
		private Encoding _provisionalAlternateEncoding;

		// Token: 0x04000A3B RID: 2619
		private ZipEntry _currentEntry;

		// Token: 0x04000A3C RID: 2620
		private bool _firstEntry;

		// Token: 0x04000A3D RID: 2621
		private bool _needSetup;

		// Token: 0x04000A3E RID: 2622
		private ZipContainer _container;

		// Token: 0x04000A3F RID: 2623
		private CrcCalculatorStream _crcStream;

		// Token: 0x04000A40 RID: 2624
		private long _LeftToRead;

		// Token: 0x04000A41 RID: 2625
		internal string _Password;

		// Token: 0x04000A42 RID: 2626
		private long _endOfEntry;

		// Token: 0x04000A43 RID: 2627
		private string _name;

		// Token: 0x04000A44 RID: 2628
		private bool _leaveUnderlyingStreamOpen;

		// Token: 0x04000A45 RID: 2629
		private bool _closed;

		// Token: 0x04000A46 RID: 2630
		private bool _findRequired;

		// Token: 0x04000A47 RID: 2631
		private bool _exceptionPending;
	}
}
