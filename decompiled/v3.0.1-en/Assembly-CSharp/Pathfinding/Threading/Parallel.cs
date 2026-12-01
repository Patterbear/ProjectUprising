using System;
using System.Threading;

namespace Pathfinding.Threading
{
	// Token: 0x020000C9 RID: 201
	public class Parallel
	{
		// Token: 0x06000759 RID: 1881 RVA: 0x0004433C File Offset: 0x0004253C
		private void Initialize()
		{
			Parallel.threadsCount = Environment.ProcessorCount;
			if (Parallel.threadsCount <= 1)
			{
				return;
			}
			this.jobAvailable = new AutoResetEvent[Parallel.threadsCount];
			this.threadIdle = new ManualResetEvent[Parallel.threadsCount];
			this.threads = new Thread[Parallel.threadsCount];
			for (int i = 0; i < Parallel.threadsCount; i++)
			{
				this.jobAvailable[i] = new AutoResetEvent(false);
				this.threadIdle[i] = new ManualResetEvent(true);
				this.threads[i] = new Thread(new ParameterizedThreadStart(this.WorkerThread));
				this.threads[i].IsBackground = false;
				this.threads[i].Start(i);
			}
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x000443FC File Offset: 0x000425FC
		public void Close()
		{
			this.loopBody = null;
			for (int i = 0; i < Parallel.threadsCount; i++)
			{
				this.jobAvailable[i].Set();
			}
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00044434 File Offset: 0x00042634
		public static void For(int start, int stop, Parallel.ForLoopBody loopBody)
		{
			Parallel.For(start, stop, 1, loopBody);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00044440 File Offset: 0x00042640
		public static void For(int start, int stop, int stepLength, Parallel.ForLoopBody loopBody)
		{
			Parallel.For(start, stop, stepLength, loopBody, true);
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0004444C File Offset: 0x0004264C
		public static void For(int start, int stop, int stepLength, Parallel.ForLoopBody loopBody, bool close)
		{
			Parallel parallel = new Parallel();
			parallel.Initialize();
			parallel.ForLoop(start, stop, stepLength, loopBody, close);
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00044474 File Offset: 0x00042674
		public void ForLoop(int start, int stop, int stepLength, Parallel.ForLoopBody loopBody, bool close)
		{
			object obj = Parallel.sync;
			lock (obj)
			{
				stepLength = ((stepLength >= 1) ? stepLength : 1);
				this.currentIndex = start;
				this.stopIndex = stop;
				this.loopBody = loopBody;
				this.step = stepLength;
				if (Parallel.threadsCount <= 1)
				{
					for (int i = start; i < stop; i += stepLength)
					{
						loopBody(i);
					}
				}
				else
				{
					for (int j = 0; j < Parallel.threadsCount; j++)
					{
						this.threadIdle[j].Reset();
						this.jobAvailable[j].Set();
					}
					for (int k = 0; k < Parallel.threadsCount; k++)
					{
						this.threadIdle[k].WaitOne();
					}
					if (close)
					{
						this.Close();
					}
				}
			}
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00044570 File Offset: 0x00042770
		private void WorkerThread(object index)
		{
			int num = (int)index;
			for (;;)
			{
				this.jobAvailable[num].WaitOne();
				if (this.loopBody == null)
				{
					break;
				}
				bool flag;
				do
				{
					int num2 = Interlocked.Add(ref this.currentIndex, Parallel.iterationStepLength * this.step);
					int num3 = num2 - Parallel.iterationStepLength * this.step;
					flag = false;
					if (num2 >= this.stopIndex)
					{
						flag = true;
						num2 = this.stopIndex;
					}
					for (int i = num3; i < num2; i += this.step)
					{
						this.loopBody(i);
					}
				}
				while (!flag);
				this.threadIdle[num].Set();
			}
		}

		// Token: 0x040005B0 RID: 1456
		private Parallel Instance;

		// Token: 0x040005B1 RID: 1457
		private AutoResetEvent[] jobAvailable;

		// Token: 0x040005B2 RID: 1458
		private ManualResetEvent[] threadIdle;

		// Token: 0x040005B3 RID: 1459
		private Thread[] threads;

		// Token: 0x040005B4 RID: 1460
		private static object sync = new object();

		// Token: 0x040005B5 RID: 1461
		private int currentIndex;

		// Token: 0x040005B6 RID: 1462
		private int stopIndex;

		// Token: 0x040005B7 RID: 1463
		private int step = 1;

		// Token: 0x040005B8 RID: 1464
		private Parallel.ForLoopBody loopBody;

		// Token: 0x040005B9 RID: 1465
		public static int threadsCount = Environment.ProcessorCount;

		// Token: 0x040005BA RID: 1466
		public static int iterationStepLength = 10;

		// Token: 0x02000B31 RID: 2865
		// (Invoke) Token: 0x06005800 RID: 22528
		public delegate void ForLoopBody(int i);
	}
}
