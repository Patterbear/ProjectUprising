using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace Ionic.BZip2
{
	// Token: 0x02000283 RID: 643
	public class ParallelBZip2OutputStream : Stream
	{
		// Token: 0x06000CD2 RID: 3282 RVA: 0x0002CEAC File Offset: 0x0002B0AC
		public ParallelBZip2OutputStream(Stream output) : this(output, BZip2.MaxBlockSize, false)
		{
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x0002CEBC File Offset: 0x0002B0BC
		public ParallelBZip2OutputStream(Stream output, int blockSize) : this(output, blockSize, false)
		{
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x0002CEC8 File Offset: 0x0002B0C8
		public ParallelBZip2OutputStream(Stream output, bool leaveOpen) : this(output, BZip2.MaxBlockSize, leaveOpen)
		{
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x0002CED8 File Offset: 0x0002B0D8
		public ParallelBZip2OutputStream(Stream output, int blockSize, bool leaveOpen)
		{
			if (blockSize < BZip2.MinBlockSize || blockSize > BZip2.MaxBlockSize)
			{
				string message = string.Format("blockSize={0} is out of range; must be between {1} and {2}", blockSize, BZip2.MinBlockSize, BZip2.MaxBlockSize);
				throw new ArgumentException(message, "blockSize");
			}
			this.output = output;
			if (!this.output.CanWrite)
			{
				throw new ArgumentException("The stream is not writable.", "output");
			}
			this.bw = new BitWriter(this.output);
			this.blockSize100k = blockSize;
			this.leaveOpen = leaveOpen;
			this.combinedCRC = 0U;
			this.MaxWorkers = 16;
			this.EmitHeader();
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x0002CFC0 File Offset: 0x0002B1C0
		private void InitializePoolOfWorkItems()
		{
			this.toWrite = new Queue<int>();
			this.toFill = new Queue<int>();
			this.pool = new List<WorkItem>();
			int num = ParallelBZip2OutputStream.BufferPairsPerCore * Environment.ProcessorCount;
			num = Math.Min(num, this.MaxWorkers);
			for (int i = 0; i < num; i++)
			{
				this.pool.Add(new WorkItem(i, this.blockSize100k));
				this.toFill.Enqueue(i);
			}
			this.newlyCompressedBlob = new AutoResetEvent(false);
			this.currentlyFilling = -1;
			this.lastFilled = -1;
			this.lastWritten = -1;
			this.latestCompressed = -1;
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000CD8 RID: 3288 RVA: 0x0002D064 File Offset: 0x0002B264
		// (set) Token: 0x06000CD9 RID: 3289 RVA: 0x0002D06C File Offset: 0x0002B26C
		public int MaxWorkers
		{
			get
			{
				return this._maxWorkers;
			}
			set
			{
				if (value < 4)
				{
					throw new ArgumentException("MaxWorkers", "Value must be 4 or greater.");
				}
				this._maxWorkers = value;
			}
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x0002D08C File Offset: 0x0002B28C
		public override void Close()
		{
			if (this.pendingException != null)
			{
				this.handlingException = true;
				Exception ex = this.pendingException;
				this.pendingException = null;
				throw ex;
			}
			if (this.handlingException)
			{
				return;
			}
			if (this.output == null)
			{
				return;
			}
			Stream stream = this.output;
			try
			{
				this.FlushOutput(true);
			}
			finally
			{
				this.output = null;
				this.bw = null;
			}
			if (!this.leaveOpen)
			{
				stream.Close();
			}
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x0002D128 File Offset: 0x0002B328
		private void FlushOutput(bool lastInput)
		{
			if (this.emitting)
			{
				return;
			}
			if (this.currentlyFilling >= 0)
			{
				WorkItem wi = this.pool[this.currentlyFilling];
				this.CompressOne(wi);
				this.currentlyFilling = -1;
			}
			if (lastInput)
			{
				this.EmitPendingBuffers(true, false);
				this.EmitTrailer();
			}
			else
			{
				this.EmitPendingBuffers(false, false);
			}
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x0002D190 File Offset: 0x0002B390
		public override void Flush()
		{
			if (this.output != null)
			{
				this.FlushOutput(false);
				this.bw.Flush();
				this.output.Flush();
			}
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x0002D1C8 File Offset: 0x0002B3C8
		private void EmitHeader()
		{
			byte[] array = new byte[]
			{
				66,
				90,
				104,
				(byte)(48 + this.blockSize100k)
			};
			this.output.Write(array, 0, array.Length);
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x0002D208 File Offset: 0x0002B408
		private void EmitTrailer()
		{
			this.bw.WriteByte(23);
			this.bw.WriteByte(114);
			this.bw.WriteByte(69);
			this.bw.WriteByte(56);
			this.bw.WriteByte(80);
			this.bw.WriteByte(144);
			this.bw.WriteInt(this.combinedCRC);
			this.bw.FinishAndPad();
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000CDF RID: 3295 RVA: 0x0002D284 File Offset: 0x0002B484
		public int BlockSize
		{
			get
			{
				return this.blockSize100k;
			}
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x0002D28C File Offset: 0x0002B48C
		public override void Write(byte[] buffer, int offset, int count)
		{
			bool mustWait = false;
			if (this.output == null)
			{
				throw new IOException("the stream is not open");
			}
			if (this.pendingException != null)
			{
				this.handlingException = true;
				Exception ex = this.pendingException;
				this.pendingException = null;
				throw ex;
			}
			if (offset < 0)
			{
				throw new IndexOutOfRangeException(string.Format("offset ({0}) must be > 0", offset));
			}
			if (count < 0)
			{
				throw new IndexOutOfRangeException(string.Format("count ({0}) must be > 0", count));
			}
			if (offset + count > buffer.Length)
			{
				throw new IndexOutOfRangeException(string.Format("offset({0}) count({1}) bLength({2})", offset, count, buffer.Length));
			}
			if (count == 0)
			{
				return;
			}
			if (!this.firstWriteDone)
			{
				this.InitializePoolOfWorkItems();
				this.firstWriteDone = true;
			}
			int num = 0;
			int num2 = count;
			for (;;)
			{
				this.EmitPendingBuffers(false, mustWait);
				mustWait = false;
				int index;
				if (this.currentlyFilling >= 0)
				{
					index = this.currentlyFilling;
					goto IL_124;
				}
				if (this.toFill.Count != 0)
				{
					index = this.toFill.Dequeue();
					this.lastFilled++;
					goto IL_124;
				}
				mustWait = true;
				IL_1A0:
				if (num2 <= 0)
				{
					goto Block_12;
				}
				continue;
				IL_124:
				WorkItem workItem = this.pool[index];
				workItem.ordinal = this.lastFilled;
				int num3 = workItem.Compressor.Fill(buffer, offset, num2);
				if (num3 != num2)
				{
					if (!ThreadPool.QueueUserWorkItem(new WaitCallback(this.CompressOne), workItem))
					{
						break;
					}
					this.currentlyFilling = -1;
					offset += num3;
				}
				else
				{
					this.currentlyFilling = index;
				}
				num2 -= num3;
				num += num3;
				goto IL_1A0;
			}
			throw new Exception("Cannot enqueue workitem");
			Block_12:
			this.totalBytesWrittenIn += (long)num;
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x0002D450 File Offset: 0x0002B650
		private void EmitPendingBuffers(bool doAll, bool mustWait)
		{
			if (this.emitting)
			{
				return;
			}
			this.emitting = true;
			if (doAll || mustWait)
			{
				this.newlyCompressedBlob.WaitOne();
			}
			do
			{
				int num = -1;
				int num2 = (!doAll) ? ((!mustWait) ? 0 : -1) : 200;
				int num3 = -1;
				do
				{
					if (Monitor.TryEnter(this.toWrite, num2))
					{
						num3 = -1;
						try
						{
							if (this.toWrite.Count > 0)
							{
								num3 = this.toWrite.Dequeue();
							}
						}
						finally
						{
							Monitor.Exit(this.toWrite);
						}
						if (num3 >= 0)
						{
							WorkItem workItem = this.pool[num3];
							if (workItem.ordinal != this.lastWritten + 1)
							{
								Queue<int> obj = this.toWrite;
								lock (obj)
								{
									this.toWrite.Enqueue(num3);
								}
								if (num == num3)
								{
									this.newlyCompressedBlob.WaitOne();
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
								BitWriter bitWriter = workItem.bw;
								bitWriter.Flush();
								MemoryStream ms = workItem.ms;
								ms.Seek(0L, SeekOrigin.Begin);
								long num4 = 0L;
								byte[] array = new byte[1024];
								int num5;
								while ((num5 = ms.Read(array, 0, array.Length)) > 0)
								{
									for (int i = 0; i < num5; i++)
									{
										this.bw.WriteByte(array[i]);
									}
									num4 += (long)num5;
								}
								if (bitWriter.NumRemainingBits > 0)
								{
									this.bw.WriteBits(bitWriter.NumRemainingBits, (uint)bitWriter.RemainingBits);
								}
								this.combinedCRC = (this.combinedCRC << 1 | this.combinedCRC >> 31);
								this.combinedCRC ^= workItem.Compressor.Crc32;
								this.totalBytesWrittenOut += num4;
								bitWriter.Reset();
								this.lastWritten = workItem.ordinal;
								workItem.ordinal = -1;
								this.toFill.Enqueue(workItem.index);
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
			while (doAll && this.lastWritten != this.latestCompressed);
			if (doAll)
			{
			}
			this.emitting = false;
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x0002D6E0 File Offset: 0x0002B8E0
		private void CompressOne(object wi)
		{
			WorkItem workItem = (WorkItem)wi;
			try
			{
				workItem.Compressor.CompressAndWrite();
				object obj = this.latestLock;
				lock (obj)
				{
					if (workItem.ordinal > this.latestCompressed)
					{
						this.latestCompressed = workItem.ordinal;
					}
				}
				Queue<int> obj2 = this.toWrite;
				lock (obj2)
				{
					this.toWrite.Enqueue(workItem.index);
				}
				this.newlyCompressedBlob.Set();
			}
			catch (Exception ex)
			{
				object obj3 = this.eLock;
				lock (obj3)
				{
					if (this.pendingException != null)
					{
						this.pendingException = ex;
					}
				}
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x0002D80C File Offset: 0x0002BA0C
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x0002D810 File Offset: 0x0002BA10
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x0002D814 File Offset: 0x0002BA14
		public override bool CanWrite
		{
			get
			{
				if (this.output == null)
				{
					throw new ObjectDisposedException("BZip2Stream");
				}
				return this.output.CanWrite;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x0002D838 File Offset: 0x0002BA38
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x0002D840 File Offset: 0x0002BA40
		// (set) Token: 0x06000CE8 RID: 3304 RVA: 0x0002D848 File Offset: 0x0002BA48
		public override long Position
		{
			get
			{
				return this.totalBytesWrittenIn;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000CE9 RID: 3305 RVA: 0x0002D850 File Offset: 0x0002BA50
		public long BytesWrittenOut
		{
			get
			{
				return this.totalBytesWrittenOut;
			}
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x0002D858 File Offset: 0x0002BA58
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x0002D860 File Offset: 0x0002BA60
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x0002D868 File Offset: 0x0002BA68
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x0002D870 File Offset: 0x0002BA70
		[Conditional("Trace")]
		private void TraceOutput(ParallelBZip2OutputStream.TraceBits bits, string format, params object[] varParams)
		{
			if ((bits & this.desiredTrace) != ParallelBZip2OutputStream.TraceBits.None)
			{
				object obj = this.outputLock;
				lock (obj)
				{
					int hashCode = Thread.CurrentThread.GetHashCode();
					Console.Write("{0:000} PBOS ", hashCode);
					Console.WriteLine(format, varParams);
				}
			}
		}

		// Token: 0x0400090F RID: 2319
		private static readonly int BufferPairsPerCore = 4;

		// Token: 0x04000910 RID: 2320
		private int _maxWorkers;

		// Token: 0x04000911 RID: 2321
		private bool firstWriteDone;

		// Token: 0x04000912 RID: 2322
		private int lastFilled;

		// Token: 0x04000913 RID: 2323
		private int lastWritten;

		// Token: 0x04000914 RID: 2324
		private int latestCompressed;

		// Token: 0x04000915 RID: 2325
		private int currentlyFilling;

		// Token: 0x04000916 RID: 2326
		private volatile Exception pendingException;

		// Token: 0x04000917 RID: 2327
		private bool handlingException;

		// Token: 0x04000918 RID: 2328
		private bool emitting;

		// Token: 0x04000919 RID: 2329
		private Queue<int> toWrite;

		// Token: 0x0400091A RID: 2330
		private Queue<int> toFill;

		// Token: 0x0400091B RID: 2331
		private List<WorkItem> pool;

		// Token: 0x0400091C RID: 2332
		private object latestLock = new object();

		// Token: 0x0400091D RID: 2333
		private object eLock = new object();

		// Token: 0x0400091E RID: 2334
		private object outputLock = new object();

		// Token: 0x0400091F RID: 2335
		private AutoResetEvent newlyCompressedBlob;

		// Token: 0x04000920 RID: 2336
		private long totalBytesWrittenIn;

		// Token: 0x04000921 RID: 2337
		private long totalBytesWrittenOut;

		// Token: 0x04000922 RID: 2338
		private bool leaveOpen;

		// Token: 0x04000923 RID: 2339
		private uint combinedCRC;

		// Token: 0x04000924 RID: 2340
		private Stream output;

		// Token: 0x04000925 RID: 2341
		private BitWriter bw;

		// Token: 0x04000926 RID: 2342
		private int blockSize100k;

		// Token: 0x04000927 RID: 2343
		private ParallelBZip2OutputStream.TraceBits desiredTrace = ParallelBZip2OutputStream.TraceBits.Crc | ParallelBZip2OutputStream.TraceBits.Write;

		// Token: 0x02000284 RID: 644
		[Flags]
		private enum TraceBits : uint
		{
			// Token: 0x04000929 RID: 2345
			None = 0U,
			// Token: 0x0400092A RID: 2346
			Crc = 1U,
			// Token: 0x0400092B RID: 2347
			Write = 2U,
			// Token: 0x0400092C RID: 2348
			All = 4294967295U
		}
	}
}
