using System;
using System.Threading;

namespace Pathfinding
{
	// Token: 0x0200002B RID: 43
	public class ThreadControlQueue
	{
		// Token: 0x060001E9 RID: 489 RVA: 0x000109B4 File Offset: 0x0000EBB4
		public ThreadControlQueue(int numReceivers)
		{
			this.numReceivers = numReceivers;
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060001EA RID: 490 RVA: 0x000109E8 File Offset: 0x0000EBE8
		public bool IsEmpty
		{
			get
			{
				return this.head == null;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060001EB RID: 491 RVA: 0x000109F4 File Offset: 0x0000EBF4
		public bool IsTerminating
		{
			get
			{
				return this.terminate;
			}
		}

		// Token: 0x060001EC RID: 492 RVA: 0x000109FC File Offset: 0x0000EBFC
		public void Block()
		{
			object obj = this.lockObj;
			lock (obj)
			{
				this.blocked = true;
				this.block.Reset();
			}
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00010A54 File Offset: 0x0000EC54
		public void Unblock()
		{
			object obj = this.lockObj;
			lock (obj)
			{
				this.blocked = false;
				this.block.Set();
			}
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00010AAC File Offset: 0x0000ECAC
		public void Lock()
		{
			Monitor.Enter(this.lockObj);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00010ABC File Offset: 0x0000ECBC
		public void Unlock()
		{
			Monitor.Exit(this.lockObj);
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x00010ACC File Offset: 0x0000ECCC
		public bool AllReceiversBlocked
		{
			get
			{
				return this.blocked && this.blockedReceivers == this.numReceivers;
			}
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00010AEC File Offset: 0x0000ECEC
		public void PushFront(Path p)
		{
			if (this.terminate)
			{
				return;
			}
			object obj = this.lockObj;
			lock (obj)
			{
				if (this.tail == null)
				{
					this.head = p;
					this.tail = p;
					if (this.starving && !this.blocked)
					{
						this.starving = false;
						this.block.Set();
					}
					else
					{
						this.starving = false;
					}
				}
				else
				{
					p.next = this.head;
					this.head = p;
				}
			}
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00010BA0 File Offset: 0x0000EDA0
		public void Push(Path p)
		{
			if (this.terminate)
			{
				return;
			}
			object obj = this.lockObj;
			lock (obj)
			{
				if (this.tail == null)
				{
					this.head = p;
					this.tail = p;
					if (this.starving && !this.blocked)
					{
						this.starving = false;
						this.block.Set();
					}
					else
					{
						this.starving = false;
					}
				}
				else
				{
					this.tail.next = p;
					this.tail = p;
				}
			}
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00010C54 File Offset: 0x0000EE54
		private void Starving()
		{
			this.starving = true;
			this.block.Reset();
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00010C6C File Offset: 0x0000EE6C
		public void TerminateReceivers()
		{
			this.terminate = true;
			this.block.Set();
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00010C84 File Offset: 0x0000EE84
		public Path Pop()
		{
			Path result;
			lock (this.lockObj)
			{
				if (this.terminate)
				{
					this.blockedReceivers++;
					throw new ThreadControlQueue.QueueTerminationException();
				}
				if (this.head == null)
				{
					this.Starving();
				}
				while (this.blocked || this.starving)
				{
					this.blockedReceivers++;
					if (this.terminate)
					{
						throw new ThreadControlQueue.QueueTerminationException();
					}
					if (this.blockedReceivers != this.numReceivers)
					{
						if (this.blockedReceivers > this.numReceivers)
						{
							throw new InvalidOperationException(string.Concat(new object[]
							{
								"More receivers are blocked than specified in constructor (",
								this.blockedReceivers,
								" > ",
								this.numReceivers,
								")"
							}));
						}
					}
					Monitor.Exit(this.lockObj);
					this.block.WaitOne();
					Monitor.Enter(this.lockObj);
					this.blockedReceivers--;
					if (this.head == null)
					{
						this.Starving();
					}
				}
				Path path = this.head;
				if (this.head.next == null)
				{
					this.tail = null;
				}
				this.head = this.head.next;
				result = path;
			}
			return result;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00010E18 File Offset: 0x0000F018
		public void ReceiverTerminated()
		{
			Monitor.Enter(this.lockObj);
			this.blockedReceivers++;
			Monitor.Exit(this.lockObj);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00010E4C File Offset: 0x0000F04C
		public Path PopNoBlock(bool blockedBefore)
		{
			Path result;
			lock (this.lockObj)
			{
				if (this.terminate)
				{
					this.blockedReceivers++;
					throw new ThreadControlQueue.QueueTerminationException();
				}
				if (this.head == null)
				{
					this.Starving();
				}
				if (this.blocked || this.starving)
				{
					if (!blockedBefore)
					{
						this.blockedReceivers++;
						if (this.terminate)
						{
							throw new ThreadControlQueue.QueueTerminationException();
						}
						if (this.blockedReceivers != this.numReceivers)
						{
							if (this.blockedReceivers > this.numReceivers)
							{
								throw new InvalidOperationException(string.Concat(new object[]
								{
									"More receivers are blocked than specified in constructor (",
									this.blockedReceivers,
									" > ",
									this.numReceivers,
									")"
								}));
							}
						}
					}
					result = null;
				}
				else
				{
					if (blockedBefore)
					{
						this.blockedReceivers--;
					}
					Path path = this.head;
					if (this.head.next == null)
					{
						this.tail = null;
					}
					this.head = this.head.next;
					result = path;
				}
			}
			return result;
		}

		// Token: 0x0400016A RID: 362
		private Path head;

		// Token: 0x0400016B RID: 363
		private Path tail;

		// Token: 0x0400016C RID: 364
		private object lockObj = new object();

		// Token: 0x0400016D RID: 365
		private int numReceivers;

		// Token: 0x0400016E RID: 366
		private bool blocked;

		// Token: 0x0400016F RID: 367
		private int blockedReceivers;

		// Token: 0x04000170 RID: 368
		private bool starving;

		// Token: 0x04000171 RID: 369
		private bool terminate;

		// Token: 0x04000172 RID: 370
		private ManualResetEvent block = new ManualResetEvent(true);

		// Token: 0x0200002C RID: 44
		public class QueueTerminationException : Exception
		{
		}
	}
}
