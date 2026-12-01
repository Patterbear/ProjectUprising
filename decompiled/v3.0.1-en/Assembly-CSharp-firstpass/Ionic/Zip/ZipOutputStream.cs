using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Ionic.Crc;
using Ionic.Zlib;

namespace Ionic.Zip
{
	// Token: 0x020002AC RID: 684
	public class ZipOutputStream : Stream
	{
		// Token: 0x06000F3D RID: 3901 RVA: 0x00039A7C File Offset: 0x00037C7C
		public ZipOutputStream(Stream stream) : this(stream, false)
		{
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x00039A88 File Offset: 0x00037C88
		public ZipOutputStream(string fileName)
		{
			this._alternateEncoding = Encoding.UTF8;
			this._maxBufferPairs = 16;
			base..ctor();
			Stream stream = File.Open(fileName, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
			this._Init(stream, false, fileName);
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x00039AC4 File Offset: 0x00037CC4
		public ZipOutputStream(Stream stream, bool leaveOpen)
		{
			this._alternateEncoding = Encoding.UTF8;
			this._maxBufferPairs = 16;
			base..ctor();
			this._Init(stream, leaveOpen, null);
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x00039AF4 File Offset: 0x00037CF4
		private void _Init(Stream stream, bool leaveOpen, string name)
		{
			this._outputStream = ((!stream.CanRead) ? new CountingStream(stream) : stream);
			this.CompressionLevel = CompressionLevel.Default;
			this.CompressionMethod = CompressionMethod.Deflate;
			this._encryption = EncryptionAlgorithm.None;
			this._entriesWritten = new Dictionary<string, ZipEntry>(StringComparer.Ordinal);
			this._zip64 = Zip64Option.Default;
			this._leaveUnderlyingStreamOpen = leaveOpen;
			this.Strategy = CompressionStrategy.Default;
			this._name = (name ?? "(stream)");
			this.ParallelDeflateThreshold = -1L;
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x00039B74 File Offset: 0x00037D74
		public override string ToString()
		{
			return string.Format("ZipOutputStream::{0}(leaveOpen({1})))", this._name, this._leaveUnderlyingStreamOpen);
		}

		// Token: 0x17000166 RID: 358
		// (set) Token: 0x06000F42 RID: 3906 RVA: 0x00039B94 File Offset: 0x00037D94
		public string Password
		{
			set
			{
				if (this._disposed)
				{
					this._exceptionPending = true;
					throw new InvalidOperationException("The stream has been closed.");
				}
				this._password = value;
				if (this._password == null)
				{
					this._encryption = EncryptionAlgorithm.None;
				}
				else if (this._encryption == EncryptionAlgorithm.None)
				{
					this._encryption = EncryptionAlgorithm.PkzipWeak;
				}
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000F43 RID: 3907 RVA: 0x00039BF0 File Offset: 0x00037DF0
		// (set) Token: 0x06000F44 RID: 3908 RVA: 0x00039BF8 File Offset: 0x00037DF8
		public EncryptionAlgorithm Encryption
		{
			get
			{
				return this._encryption;
			}
			set
			{
				if (this._disposed)
				{
					this._exceptionPending = true;
					throw new InvalidOperationException("The stream has been closed.");
				}
				if (value == EncryptionAlgorithm.Unsupported)
				{
					this._exceptionPending = true;
					throw new InvalidOperationException("You may not set Encryption to that value.");
				}
				this._encryption = value;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000F45 RID: 3909 RVA: 0x00039C38 File Offset: 0x00037E38
		// (set) Token: 0x06000F46 RID: 3910 RVA: 0x00039C40 File Offset: 0x00037E40
		public int CodecBufferSize { get; set; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000F47 RID: 3911 RVA: 0x00039C4C File Offset: 0x00037E4C
		// (set) Token: 0x06000F48 RID: 3912 RVA: 0x00039C54 File Offset: 0x00037E54
		public CompressionStrategy Strategy { get; set; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000F49 RID: 3913 RVA: 0x00039C60 File Offset: 0x00037E60
		// (set) Token: 0x06000F4A RID: 3914 RVA: 0x00039C68 File Offset: 0x00037E68
		public ZipEntryTimestamp Timestamp
		{
			get
			{
				return this._timestamp;
			}
			set
			{
				if (this._disposed)
				{
					this._exceptionPending = true;
					throw new InvalidOperationException("The stream has been closed.");
				}
				this._timestamp = value;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000F4B RID: 3915 RVA: 0x00039C9C File Offset: 0x00037E9C
		// (set) Token: 0x06000F4C RID: 3916 RVA: 0x00039CA4 File Offset: 0x00037EA4
		public CompressionLevel CompressionLevel { get; set; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000F4D RID: 3917 RVA: 0x00039CB0 File Offset: 0x00037EB0
		// (set) Token: 0x06000F4E RID: 3918 RVA: 0x00039CB8 File Offset: 0x00037EB8
		public CompressionMethod CompressionMethod { get; set; }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000F4F RID: 3919 RVA: 0x00039CC4 File Offset: 0x00037EC4
		// (set) Token: 0x06000F50 RID: 3920 RVA: 0x00039CCC File Offset: 0x00037ECC
		public string Comment
		{
			get
			{
				return this._comment;
			}
			set
			{
				if (this._disposed)
				{
					this._exceptionPending = true;
					throw new InvalidOperationException("The stream has been closed.");
				}
				this._comment = value;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000F51 RID: 3921 RVA: 0x00039D00 File Offset: 0x00037F00
		// (set) Token: 0x06000F52 RID: 3922 RVA: 0x00039D08 File Offset: 0x00037F08
		public Zip64Option EnableZip64
		{
			get
			{
				return this._zip64;
			}
			set
			{
				if (this._disposed)
				{
					this._exceptionPending = true;
					throw new InvalidOperationException("The stream has been closed.");
				}
				this._zip64 = value;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000F53 RID: 3923 RVA: 0x00039D3C File Offset: 0x00037F3C
		public bool OutputUsedZip64
		{
			get
			{
				return this._anyEntriesUsedZip64 || this._directoryNeededZip64;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000F54 RID: 3924 RVA: 0x00039D54 File Offset: 0x00037F54
		// (set) Token: 0x06000F55 RID: 3925 RVA: 0x00039D60 File Offset: 0x00037F60
		public bool IgnoreCase
		{
			get
			{
				return !this._DontIgnoreCase;
			}
			set
			{
				this._DontIgnoreCase = !value;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000F56 RID: 3926 RVA: 0x00039D6C File Offset: 0x00037F6C
		// (set) Token: 0x06000F57 RID: 3927 RVA: 0x00039D8C File Offset: 0x00037F8C
		[Obsolete("Beginning with v1.9.1.6 of DotNetZip, this property is obsolete. It will be removed in a future version of the library. Use AlternateEncoding and AlternateEncodingUsage instead.")]
		public bool UseUnicodeAsNecessary
		{
			get
			{
				return this._alternateEncoding == Encoding.UTF8 && this.AlternateEncodingUsage == ZipOption.AsNecessary;
			}
			set
			{
				if (value)
				{
					this._alternateEncoding = Encoding.UTF8;
					this._alternateEncodingUsage = ZipOption.AsNecessary;
				}
				else
				{
					this._alternateEncoding = ZipOutputStream.DefaultEncoding;
					this._alternateEncodingUsage = ZipOption.Default;
				}
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000F58 RID: 3928 RVA: 0x00039DC0 File Offset: 0x00037FC0
		// (set) Token: 0x06000F59 RID: 3929 RVA: 0x00039DD8 File Offset: 0x00037FD8
		[Obsolete("use AlternateEncoding and AlternateEncodingUsage instead.")]
		public Encoding ProvisionalAlternateEncoding
		{
			get
			{
				if (this._alternateEncodingUsage == ZipOption.AsNecessary)
				{
					return this._alternateEncoding;
				}
				return null;
			}
			set
			{
				this._alternateEncoding = value;
				this._alternateEncodingUsage = ZipOption.AsNecessary;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000F5A RID: 3930 RVA: 0x00039DE8 File Offset: 0x00037FE8
		// (set) Token: 0x06000F5B RID: 3931 RVA: 0x00039DF0 File Offset: 0x00037FF0
		public Encoding AlternateEncoding
		{
			get
			{
				return this._alternateEncoding;
			}
			set
			{
				this._alternateEncoding = value;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000F5C RID: 3932 RVA: 0x00039DFC File Offset: 0x00037FFC
		// (set) Token: 0x06000F5D RID: 3933 RVA: 0x00039E04 File Offset: 0x00038004
		public ZipOption AlternateEncodingUsage
		{
			get
			{
				return this._alternateEncodingUsage;
			}
			set
			{
				this._alternateEncodingUsage = value;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000F5E RID: 3934 RVA: 0x00039E10 File Offset: 0x00038010
		public static Encoding DefaultEncoding
		{
			get
			{
				return Encoding.UTF8;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000F60 RID: 3936 RVA: 0x00039E54 File Offset: 0x00038054
		// (set) Token: 0x06000F5F RID: 3935 RVA: 0x00039E18 File Offset: 0x00038018
		public long ParallelDeflateThreshold
		{
			get
			{
				return this._ParallelDeflateThreshold;
			}
			set
			{
				if (value != 0L && value != -1L && value < 65536L)
				{
					throw new ArgumentOutOfRangeException("value must be greater than 64k, or 0, or -1");
				}
				this._ParallelDeflateThreshold = value;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000F61 RID: 3937 RVA: 0x00039E5C File Offset: 0x0003805C
		// (set) Token: 0x06000F62 RID: 3938 RVA: 0x00039E64 File Offset: 0x00038064
		public int ParallelDeflateMaxBufferPairs
		{
			get
			{
				return this._maxBufferPairs;
			}
			set
			{
				if (value < 4)
				{
					throw new ArgumentOutOfRangeException("ParallelDeflateMaxBufferPairs", "Value must be 4 or greater.");
				}
				this._maxBufferPairs = value;
			}
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00039E84 File Offset: 0x00038084
		private void InsureUniqueEntry(ZipEntry ze1)
		{
			if (this._entriesWritten.ContainsKey(ze1.FileName))
			{
				this._exceptionPending = true;
				throw new ArgumentException(string.Format("The entry '{0}' already exists in the zip archive.", ze1.FileName));
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000F64 RID: 3940 RVA: 0x00039EC4 File Offset: 0x000380C4
		internal Stream OutputStream
		{
			get
			{
				return this._outputStream;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000F65 RID: 3941 RVA: 0x00039ECC File Offset: 0x000380CC
		internal string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x00039ED4 File Offset: 0x000380D4
		public bool ContainsEntry(string name)
		{
			return this._entriesWritten.ContainsKey(SharedUtilities.NormalizePathForUseInZipFile(name));
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x00039EE8 File Offset: 0x000380E8
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				this._exceptionPending = true;
				throw new InvalidOperationException("The stream has been closed.");
			}
			if (buffer == null)
			{
				this._exceptionPending = true;
				throw new ArgumentNullException("buffer");
			}
			if (this._currentEntry == null)
			{
				this._exceptionPending = true;
				throw new InvalidOperationException("You must call PutNextEntry() before calling Write().");
			}
			if (this._currentEntry.IsDirectory)
			{
				this._exceptionPending = true;
				throw new InvalidOperationException("You cannot Write() data for an entry that is a directory.");
			}
			if (this._needToWriteEntryHeader)
			{
				this._InitiateCurrentEntry(false);
			}
			if (count != 0)
			{
				this._entryOutputStream.Write(buffer, offset, count);
			}
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x00039F90 File Offset: 0x00038190
		public ZipEntry PutNextEntry(string entryName)
		{
			if (string.IsNullOrEmpty(entryName))
			{
				throw new ArgumentNullException("entryName");
			}
			if (this._disposed)
			{
				this._exceptionPending = true;
				throw new InvalidOperationException("The stream has been closed.");
			}
			this._FinishCurrentEntry();
			this._currentEntry = ZipEntry.CreateForZipOutputStream(entryName);
			this._currentEntry._container = new ZipContainer(this);
			ZipEntry currentEntry = this._currentEntry;
			currentEntry._BitField |= 8;
			this._currentEntry.SetEntryTimes(DateTime.Now, DateTime.Now, DateTime.Now);
			this._currentEntry.CompressionLevel = this.CompressionLevel;
			this._currentEntry.CompressionMethod = this.CompressionMethod;
			this._currentEntry.Password = this._password;
			this._currentEntry.Encryption = this.Encryption;
			this._currentEntry.AlternateEncoding = this.AlternateEncoding;
			this._currentEntry.AlternateEncodingUsage = this.AlternateEncodingUsage;
			if (entryName.EndsWith("/"))
			{
				this._currentEntry.MarkAsDirectory();
			}
			this._currentEntry.EmitTimesInWindowsFormatWhenSaving = ((this._timestamp & ZipEntryTimestamp.Windows) != ZipEntryTimestamp.None);
			this._currentEntry.EmitTimesInUnixFormatWhenSaving = ((this._timestamp & ZipEntryTimestamp.Unix) != ZipEntryTimestamp.None);
			this.InsureUniqueEntry(this._currentEntry);
			this._needToWriteEntryHeader = true;
			return this._currentEntry;
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x0003A0F0 File Offset: 0x000382F0
		private void _InitiateCurrentEntry(bool finishing)
		{
			this._entriesWritten.Add(this._currentEntry.FileName, this._currentEntry);
			this._entryCount++;
			if (this._entryCount > 65534 && this._zip64 == Zip64Option.Default)
			{
				this._exceptionPending = true;
				throw new InvalidOperationException("Too many entries. Consider setting ZipOutputStream.EnableZip64.");
			}
			this._currentEntry.WriteHeader(this._outputStream, (!finishing) ? 0 : 99);
			this._currentEntry.StoreRelativeOffset();
			if (!this._currentEntry.IsDirectory)
			{
				this._currentEntry.WriteSecurityMetadata(this._outputStream);
				this._currentEntry.PrepOutputStream(this._outputStream, (!finishing) ? -1L : 0L, out this._outputCounter, out this._encryptor, out this._deflater, out this._entryOutputStream);
			}
			this._needToWriteEntryHeader = false;
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x0003A1E0 File Offset: 0x000383E0
		private void _FinishCurrentEntry()
		{
			if (this._currentEntry != null)
			{
				if (this._needToWriteEntryHeader)
				{
					this._InitiateCurrentEntry(true);
				}
				this._currentEntry.FinishOutputStream(this._outputStream, this._outputCounter, this._encryptor, this._deflater, this._entryOutputStream);
				this._currentEntry.PostProcessOutput(this._outputStream);
				if (this._currentEntry.OutputUsedZip64 != null)
				{
					this._anyEntriesUsedZip64 |= this._currentEntry.OutputUsedZip64.Value;
				}
				this._outputCounter = null;
				this._encryptor = (this._deflater = null);
				this._entryOutputStream = null;
			}
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x0003A29C File Offset: 0x0003849C
		protected override void Dispose(bool disposing)
		{
			if (this._disposed)
			{
				return;
			}
			if (disposing && !this._exceptionPending)
			{
				this._FinishCurrentEntry();
				this._directoryNeededZip64 = ZipOutput.WriteCentralDirectoryStructure(this._outputStream, this._entriesWritten.Values, 1U, this._zip64, this.Comment, new ZipContainer(this));
				CountingStream countingStream = this._outputStream as CountingStream;
				Stream stream;
				if (countingStream != null)
				{
					stream = countingStream.WrappedStream;
					countingStream.Dispose();
				}
				else
				{
					stream = this._outputStream;
				}
				if (!this._leaveUnderlyingStreamOpen)
				{
					stream.Dispose();
				}
				this._outputStream = null;
			}
			this._disposed = true;
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000F6C RID: 3948 RVA: 0x0003A348 File Offset: 0x00038548
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000F6D RID: 3949 RVA: 0x0003A34C File Offset: 0x0003854C
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000F6E RID: 3950 RVA: 0x0003A350 File Offset: 0x00038550
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000F6F RID: 3951 RVA: 0x0003A354 File Offset: 0x00038554
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000F70 RID: 3952 RVA: 0x0003A35C File Offset: 0x0003855C
		// (set) Token: 0x06000F71 RID: 3953 RVA: 0x0003A36C File Offset: 0x0003856C
		public override long Position
		{
			get
			{
				return this._outputStream.Position;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x0003A374 File Offset: 0x00038574
		public override void Flush()
		{
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x0003A378 File Offset: 0x00038578
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException("Read");
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x0003A384 File Offset: 0x00038584
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException("Seek");
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x0003A390 File Offset: 0x00038590
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04000A49 RID: 2633
		private EncryptionAlgorithm _encryption;

		// Token: 0x04000A4A RID: 2634
		private ZipEntryTimestamp _timestamp;

		// Token: 0x04000A4B RID: 2635
		internal string _password;

		// Token: 0x04000A4C RID: 2636
		private string _comment;

		// Token: 0x04000A4D RID: 2637
		private Stream _outputStream;

		// Token: 0x04000A4E RID: 2638
		private ZipEntry _currentEntry;

		// Token: 0x04000A4F RID: 2639
		internal Zip64Option _zip64;

		// Token: 0x04000A50 RID: 2640
		private Dictionary<string, ZipEntry> _entriesWritten;

		// Token: 0x04000A51 RID: 2641
		private int _entryCount;

		// Token: 0x04000A52 RID: 2642
		private ZipOption _alternateEncodingUsage;

		// Token: 0x04000A53 RID: 2643
		private Encoding _alternateEncoding;

		// Token: 0x04000A54 RID: 2644
		private bool _leaveUnderlyingStreamOpen;

		// Token: 0x04000A55 RID: 2645
		private bool _disposed;

		// Token: 0x04000A56 RID: 2646
		private bool _exceptionPending;

		// Token: 0x04000A57 RID: 2647
		private bool _anyEntriesUsedZip64;

		// Token: 0x04000A58 RID: 2648
		private bool _directoryNeededZip64;

		// Token: 0x04000A59 RID: 2649
		private CountingStream _outputCounter;

		// Token: 0x04000A5A RID: 2650
		private Stream _encryptor;

		// Token: 0x04000A5B RID: 2651
		private Stream _deflater;

		// Token: 0x04000A5C RID: 2652
		private CrcCalculatorStream _entryOutputStream;

		// Token: 0x04000A5D RID: 2653
		private bool _needToWriteEntryHeader;

		// Token: 0x04000A5E RID: 2654
		private string _name;

		// Token: 0x04000A5F RID: 2655
		private bool _DontIgnoreCase;

		// Token: 0x04000A60 RID: 2656
		internal ParallelDeflateOutputStream ParallelDeflater;

		// Token: 0x04000A61 RID: 2657
		private long _ParallelDeflateThreshold;

		// Token: 0x04000A62 RID: 2658
		private int _maxBufferPairs;
	}
}
