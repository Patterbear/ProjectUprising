using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using Ionic.Crc;

namespace Ionic.Zlib
{
	// Token: 0x020002BE RID: 702
	public class ParallelDeflateOutputStream : Stream
	{
		// Token: 0x0600102E RID: 4142 RVA: 0x00041C64 File Offset: 0x0003FE64
		public ParallelDeflateOutputStream(Stream stream) : this(stream, CompressionLevel.Default, CompressionStrategy.Default, false)
		{
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x00041C70 File Offset: 0x0003FE70
		public ParallelDeflateOutputStream(Stream stream, CompressionLevel level) : this(stream, level, CompressionStrategy.Default, false)
		{
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x00041C7C File Offset: 0x0003FE7C
		public ParallelDeflateOutputStream(Stream stream, bool leaveOpen) : this(stream, CompressionLevel.Default, CompressionStrategy.Default, leaveOpen)
		{
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x00041C88 File Offset: 0x0003FE88
		public ParallelDeflateOutputStream(Stream stream, CompressionLevel level, bool leaveOpen) : this(stream, CompressionLevel.Default, CompressionStrategy.Default, leaveOpen)
		{
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x00041C94 File Offset: 0x0003FE94
		public ParallelDeflateOutputStream(Stream stream, CompressionLevel level, CompressionStrategy strategy, bool leaveOpen)
		{
			this._outStream = stream;
			this._compressLevel = level;
			this.Strategy = strategy;
			this._leaveOpen = leaveOpen;
			this.MaxBufferPairs = 16;
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06001034 RID: 4148 RVA: 0x00041D18 File Offset: 0x0003FF18
		// (set) Token: 0x06001035 RID: 4149 RVA: 0x00041D20 File Offset: 0x0003FF20
		public CompressionStrategy Strategy { get; private set; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06001036 RID: 4150 RVA: 0x00041D2C File Offset: 0x0003FF2C
		// (set) Token: 0x06001037 RID: 4151 RVA: 0x00041D34 File Offset: 0x0003FF34
		public int MaxBufferPairs
		{
			get
			{
				return this._maxBufferPairs;
			}
			set
			{
				if (value < 4)
				{
					throw new ArgumentException("MaxBufferPairs", "Value must be 4 or greater.");
				}
				this._maxBufferPairs = value;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x00041D54 File Offset: 0x0003FF54
		// (set) Token: 0x06001039 RID: 4153 RVA: 0x00041D5C File Offset: 0x0003FF5C
		public int BufferSize
		{
			get
			{
				return this._bufferSize;
			}
			set
			{
				if (value < 1024)
				{
					throw new ArgumentOutOfRangeException("BufferSize", "BufferSize must be greater than 1024 bytes");
				}
				this._bufferSize = value;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x00041D8C File Offset: 0x0003FF8C
		public int Crc32
		{
			get
			{
				return this._Crc32;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x00041D94 File Offset: 0x0003FF94
		public long BytesProcessed
		{
			get
			{
				return this._totalBytesProcessed;
			}
		}

		// Token: 0x0600103C RID: 4156 RVA: 0x00041D9C File Offset: 0x0003FF9C
		private void _InitializePoolOfWorkItems()
		{
			this._toWrite = new Queue<int>();
			this._toFill = new Queue<int>();
			this._pool = new List<WorkItem>();
			int num = ParallelDeflateOutputStream.BufferPairsPerCore * Environment.ProcessorCount;
			num = Math.Min(num, this._maxBufferPairs);
			for (int i = 0; i < num; i++)
			{
				this._pool.Add(new WorkItem(this._bufferSize, this._compressLevel, this.Strategy, i));
				this._toFill.Enqueue(i);
			}
			this._newlyCompressedBlob = new AutoResetEvent(false);
			this._runningCrc = new CRC32();
			this._currentlyFilling = -1;
			this._lastFilled = -1;
			this._lastWritten = -1;
			this._latestCompressed = -1;
		}

		// Token: 0x0600103D RID: 4157 RVA: 0x00041E58 File Offset: 0x00040058
		public override void Write(byte[] buffer, int offset, int count)
		{
			bool mustWait = false;
			if (this._isClosed)
			{
				throw new InvalidOperationException();
			}
			if (this._pendingException != null)
			{
				this._handlingException = true;
				Exception pendingException = this._pendingException;
				this._pendingException = null;
				throw pendingException;
			}
			if (count == 0)
			{
				return;
			}
			if (!this._firstWriteDone)
			{
				this._InitializePoolOfWorkItems();
				this._firstWriteDone = true;
			}
			for (;;)
			{
				this.EmitPendingBuffers(false, mustWait);
				mustWait = false;
				int num;
				if (this._currentlyFilling >= 0)
				{
					num = this._currentlyFilling;
					goto IL_AF;
				}
				if (this._toFill.Count != 0)
				{
					num = this._toFill.Dequeue();
					this._lastFilled++;
					goto IL_AF;
				}
				mustWait = true;
				IL_173:
				if (count <= 0)
				{
					return;
				}
				continue;
				IL_AF:
				WorkItem workItem = this._pool[num];
				int num2 = (workItem.buffer.Length - workItem.inputBytesAvailable <= count) ? (workItem.buffer.Length - workItem.inputBytesAvailable) : count;
				workItem.ordinal = this._lastFilled;
				Buffer.BlockCopy(buffer, offset, workItem.buffer, workItem.inputBytesAvailable, num2);
				count -= num2;
				offset += num2;
				workItem.inputBytesAvailable += num2;
				if (workItem.inputBytesAvailable == workItem.buffer.Length)
				{
					if (!ThreadPool.QueueUserWorkItem(new WaitCallback(this._DeflateOne), workItem))
					{
						break;
					}
					this._currentlyFilling = -1;
				}
				else
				{
					this._currentlyFilling = num;
				}
				if (count > 0)
				{
					goto IL_173;
				}
				goto IL_173;
			}
			throw new Exception("Cannot enqueue workitem");
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x00041FE0 File Offset: 0x000401E0
		private void _FlushFinish()
		{
			byte[] array = new byte[128];
			ZlibCodec zlibCodec = new ZlibCodec();
			int num = zlibCodec.InitializeDeflate(this._compressLevel, false);
			zlibCodec.InputBuffer = null;
			zlibCodec.NextIn = 0;
			zlibCodec.AvailableBytesIn = 0;
			zlibCodec.OutputBuffer = array;
			zlibCodec.NextOut = 0;
			zlibCodec.AvailableBytesOut = array.Length;
			num = zlibCodec.Deflate(FlushType.Finish);
			if (num != 1 && num != 0)
			{
				throw new Exception("deflating: " + zlibCodec.Message);
			}
			if (array.Length - zlibCodec.AvailableBytesOut > 0)
			{
				this._outStream.Write(array, 0, array.Length - zlibCodec.AvailableBytesOut);
			}
			zlibCodec.EndDeflate();
			this._Crc32 = this._runningCrc.Crc32Result;
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x000420A4 File Offset: 0x000402A4
		private void _Flush(bool lastInput)
		{
			if (this._isClosed)
			{
				throw new InvalidOperationException();
			}
			if (this.emitting)
			{
				return;
			}
			if (this._currentlyFilling >= 0)
			{
				WorkItem wi = this._pool[this._currentlyFilling];
				this._DeflateOne(wi);
				this._currentlyFilling = -1;
			}
			if (lastInput)
			{
				this.EmitPendingBuffers(true, false);
				this._FlushFinish();
			}
			else
			{
				this.EmitPendingBuffers(false, false);
			}
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x0004211C File Offset: 0x0004031C
		public override void Flush()
		{
			if (this._pendingException != null)
			{
				this._handlingException = true;
				Exception pendingException = this._pendingException;
				this._pendingException = null;
				throw pendingException;
			}
			if (this._handlingException)
			{
				return;
			}
			this._Flush(false);
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x00042164 File Offset: 0x00040364
		public override void Close()
		{
			if (this._pendingException != null)
			{
				this._handlingException = true;
				Exception pendingException = this._pendingException;
				this._pendingException = null;
				throw pendingException;
			}
			if (this._handlingException)
			{
				return;
			}
			if (this._isClosed)
			{
				return;
			}
			this._Flush(true);
			if (!this._leaveOpen)
			{
				this._outStream.Close();
			}
			this._isClosed = true;
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x000421D8 File Offset: 0x000403D8
		public new void Dispose()
		{
			this.Close();
			this._pool = null;
			this.Dispose(true);
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x000421F0 File Offset: 0x000403F0
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		// Token: 0x06001044 RID: 4164 RVA: 0x000421FC File Offset: 0x000403FC
		public void Reset(Stream stream)
		{
			if (!this._firstWriteDone)
			{
				return;
			}
			this._toWrite.Clear();
			this._toFill.Clear();
			foreach (WorkItem workItem in this._pool)
			{
				this._toFill.Enqueue(workItem.index);
				workItem.ordinal = -1;
			}
			this._firstWriteDone = false;
			this._totalBytesProcessed = 0L;
			this._runningCrc = new CRC32();
			this._isClosed = false;
			this._currentlyFilling = -1;
			this._lastFilled = -1;
			this._lastWritten = -1;
			this._latestCompressed = -1;
			this._outStream = stream;
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x000422DC File Offset: 0x000404DC
		private void EmitPendingBuffers(bool doAll, bool mustWait)
		{
			if (this.emitting)
			{
				return;
			}
			this.emitting = true;
			if (doAll || mustWait)
			{
				this._newlyCompressedBlob.WaitOne();
			}
			do
			{
				int num = -1;
				int num2 = (!doAll) ? ((!mustWait) ? 0 : -1) : 200;
				int num3 = -1;
				do
				{
					if (Monitor.TryEnter(this._toWrite, num2))
					{
						num3 = -1;
						try
						{
							if (this._toWrite.Count > 0)
							{
								num3 = this._toWrite.Dequeue();
							}
						}
						finally
						{
							Monitor.Exit(this._toWrite);
						}
						if (num3 >= 0)
						{
							WorkItem workItem = this._pool[num3];
							if (workItem.ordinal != this._lastWritten + 1)
							{
								Queue<int> toWrite = this._toWrite;
								lock (toWrite)
								{
									this._toWrite.Enqueue(num3);
								}
								if (num == num3)
								{
									this._newlyCompressedBlob.WaitOne();
									num = -1;
								}
								else if (num == -1)
								{
									num = num3;
								}
							}
							else
							{
								num = -1;
								this._outStream.Write(workItem.compressed, 0, workItem.compressedBytesAvailable);
								this._runningCrc.Combine(workItem.crc, workItem.inputBytesAvailable);
								this._totalBytesProcessed += (long)workItem.inputBytesAvailable;
								workItem.inputBytesAvailable = 0;
								this._lastWritten = workItem.ordinal;
								this._toFill.Enqueue(workItem.index);
								if (num2 == -1)
								{
									num2 = 0;
								}
							}
						}
					}
					else
					{
						num3 = -1;
					}
				}
				while (num3 >= 0);
			}
			while (doAll && this._lastWritten != this._latestCompressed);
			this.emitting = false;
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x000424C0 File Offset: 0x000406C0
		private void _DeflateOne(object wi)
		{
			WorkItem workItem = (WorkItem)wi;
			try
			{
				CRC32 crc = new CRC32();
				crc.SlurpBlock(workItem.buffer, 0, workItem.inputBytesAvailable);
				this.DeflateOneSegment(workItem);
				workItem.crc = crc.Crc32Result;
				object latestLock = this._latestLock;
				lock (latestLock)
				{
					if (workItem.ordinal > this._latestCompressed)
					{
						this._latestCompressed = workItem.ordinal;
					}
				}
				Queue<int> toWrite = this._toWrite;
				lock (toWrite)
				{
					this._toWrite.Enqueue(workItem.index);
				}
				this._newlyCompressedBlob.Set();
			}
			catch (Exception pendingException)
			{
				object eLock = this._eLock;
				lock (eLock)
				{
					if (this._pendingException != null)
					{
						this._pendingException = pendingException;
					}
				}
			}
		}

		// Token: 0x06001047 RID: 4167 RVA: 0x00042610 File Offset: 0x00040810
		private bool DeflateOneSegment(WorkItem workitem)
		{
			ZlibCodec compressor = workitem.compressor;
			compressor.ResetDeflate();
			compressor.NextIn = 0;
			compressor.AvailableBytesIn = workitem.inputBytesAvailable;
			compressor.NextOut = 0;
			compressor.AvailableBytesOut = workitem.compressed.Length;
			do
			{
				compressor.Deflate(FlushType.None);
			}
			while (compressor.AvailableBytesIn > 0 || compressor.AvailableBytesOut == 0);
			compressor.Deflate(FlushType.Sync);
			workitem.compressedBytesAvailable = (int)compressor.TotalBytesOut;
			return true;
		}

		// Token: 0x06001048 RID: 4168 RVA: 0x00042688 File Offset: 0x00040888
		[Conditional("Trace")]
		private void TraceOutput(ParallelDeflateOutputStream.TraceBits bits, string format, params object[] varParams)
		{
			if ((bits & this._DesiredTrace) != ParallelDeflateOutputStream.TraceBits.None)
			{
				object outputLock = this._outputLock;
				lock (outputLock)
				{
					int hashCode = Thread.CurrentThread.GetHashCode();
					Console.Write("{0:000} PDOS ", hashCode);
					Console.WriteLine(format, varParams);
				}
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x000426FC File Offset: 0x000408FC
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600104A RID: 4170 RVA: 0x00042700 File Offset: 0x00040900
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600104B RID: 4171 RVA: 0x00042704 File Offset: 0x00040904
		public override bool CanWrite
		{
			get
			{
				return this._outStream.CanWrite;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600104C RID: 4172 RVA: 0x00042714 File Offset: 0x00040914
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600104D RID: 4173 RVA: 0x0004271C File Offset: 0x0004091C
		// (set) Token: 0x0600104E RID: 4174 RVA: 0x0004272C File Offset: 0x0004092C
		public override long Position
		{
			get
			{
				return this._outStream.Position;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x00042734 File Offset: 0x00040934
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x0004273C File Offset: 0x0004093C
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x00042744 File Offset: 0x00040944
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04000B55 RID: 2901
		private static readonly int IO_BUFFER_SIZE_DEFAULT = 65536;

		// Token: 0x04000B56 RID: 2902
		private static readonly int BufferPairsPerCore = 4;

		// Token: 0x04000B57 RID: 2903
		private List<WorkItem> _pool;

		// Token: 0x04000B58 RID: 2904
		private bool _leaveOpen;

		// Token: 0x04000B59 RID: 2905
		private bool emitting;

		// Token: 0x04000B5A RID: 2906
		private Stream _outStream;

		// Token: 0x04000B5B RID: 2907
		private int _maxBufferPairs;

		// Token: 0x04000B5C RID: 2908
		private int _bufferSize = ParallelDeflateOutputStream.IO_BUFFER_SIZE_DEFAULT;

		// Token: 0x04000B5D RID: 2909
		private AutoResetEvent _newlyCompressedBlob;

		// Token: 0x04000B5E RID: 2910
		private object _outputLock = new object();

		// Token: 0x04000B5F RID: 2911
		private bool _isClosed;

		// Token: 0x04000B60 RID: 2912
		private bool _firstWriteDone;

		// Token: 0x04000B61 RID: 2913
		private int _currentlyFilling;

		// Token: 0x04000B62 RID: 2914
		private int _lastFilled;

		// Token: 0x04000B63 RID: 2915
		private int _lastWritten;

		// Token: 0x04000B64 RID: 2916
		private int _latestCompressed;

		// Token: 0x04000B65 RID: 2917
		private int _Crc32;

		// Token: 0x04000B66 RID: 2918
		private CRC32 _runningCrc;

		// Token: 0x04000B67 RID: 2919
		private object _latestLock = new object();

		// Token: 0x04000B68 RID: 2920
		private Queue<int> _toWrite;

		// Token: 0x04000B69 RID: 2921
		private Queue<int> _toFill;

		// Token: 0x04000B6A RID: 2922
		private long _totalBytesProcessed;

		// Token: 0x04000B6B RID: 2923
		private CompressionLevel _compressLevel;

		// Token: 0x04000B6C RID: 2924
		private volatile Exception _pendingException;

		// Token: 0x04000B6D RID: 2925
		private bool _handlingException;

		// Token: 0x04000B6E RID: 2926
		private object _eLock = new object();

		// Token: 0x04000B6F RID: 2927
		private ParallelDeflateOutputStream.TraceBits _DesiredTrace = ParallelDeflateOutputStream.TraceBits.EmitLock | ParallelDeflateOutputStream.TraceBits.EmitEnter | ParallelDeflateOutputStream.TraceBits.EmitBegin | ParallelDeflateOutputStream.TraceBits.EmitDone | ParallelDeflateOutputStream.TraceBits.EmitSkip | ParallelDeflateOutputStream.TraceBits.Session | ParallelDeflateOutputStream.TraceBits.Compress | ParallelDeflateOutputStream.TraceBits.WriteEnter | ParallelDeflateOutputStream.TraceBits.WriteTake;

		// Token: 0x020002BF RID: 703
		[Flags]
		private enum TraceBits : uint
		{
			// Token: 0x04000B72 RID: 2930
			None = 0U,
			// Token: 0x04000B73 RID: 2931
			NotUsed1 = 1U,
			// Token: 0x04000B74 RID: 2932
			EmitLock = 2U,
			// Token: 0x04000B75 RID: 2933
			EmitEnter = 4U,
			// Token: 0x04000B76 RID: 2934
			EmitBegin = 8U,
			// Token: 0x04000B77 RID: 2935
			EmitDone = 16U,
			// Token: 0x04000B78 RID: 2936
			EmitSkip = 32U,
			// Token: 0x04000B79 RID: 2937
			EmitAll = 58U,
			// Token: 0x04000B7A RID: 2938
			Flush = 64U,
			// Token: 0x04000B7B RID: 2939
			Lifecycle = 128U,
			// Token: 0x04000B7C RID: 2940
			Session = 256U,
			// Token: 0x04000B7D RID: 2941
			Synch = 512U,
			// Token: 0x04000B7E RID: 2942
			Instance = 1024U,
			// Token: 0x04000B7F RID: 2943
			Compress = 2048U,
			// Token: 0x04000B80 RID: 2944
			Write = 4096U,
			// Token: 0x04000B81 RID: 2945
			WriteEnter = 8192U,
			// Token: 0x04000B82 RID: 2946
			WriteTake = 16384U,
			// Token: 0x04000B83 RID: 2947
			All = 4294967295U
		}
	}
}
