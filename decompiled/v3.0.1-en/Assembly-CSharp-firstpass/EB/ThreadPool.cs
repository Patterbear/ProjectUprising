using System;
using System.Collections.Generic;
using System.Threading;

namespace EB
{
	// Token: 0x02000394 RID: 916
	public class ThreadPool
	{
		// Token: 0x060016A8 RID: 5800 RVA: 0x0005F0B8 File Offset: 0x0005D2B8
		public ThreadPool(int maxThreads)
		{
			this._maxThreads = maxThreads;
			this._queue = new Queue<ThreadPool.AsyncTask>(16);
			this._event = new AutoResetEvent(false);
			this.Start();
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x0005F0F4 File Offset: 0x0005D2F4
		public ThreadPool.AsyncTask Queue(Action<object> action, object state)
		{
			ThreadPool.AsyncTask asyncTask = new ThreadPool.AsyncTask();
			asyncTask.action = action;
			asyncTask.state = state;
			Queue<ThreadPool.AsyncTask> queue = this._queue;
			lock (queue)
			{
				this._queue.Enqueue(asyncTask);
			}
			this.Wakeup();
			return asyncTask;
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x0005F160 File Offset: 0x0005D360
		public void Wait()
		{
			while (this.JoinForOne())
			{
			}
		}

		// Token: 0x060016AB RID: 5803 RVA: 0x0005F174 File Offset: 0x0005D374
		private bool JoinForOne()
		{
			ThreadPool.AsyncTask asyncTask = null;
			Queue<ThreadPool.AsyncTask> queue = this._queue;
			lock (queue)
			{
				if (this._queue.Count > 0)
				{
					asyncTask = this._queue.Dequeue();
				}
			}
			if (asyncTask == null)
			{
				return false;
			}
			try
			{
				asyncTask.action(asyncTask.state);
			}
			catch (Exception exception)
			{
				asyncTask.exception = exception;
			}
			asyncTask.done = true;
			return true;
		}

		// Token: 0x060016AC RID: 5804 RVA: 0x0005F220 File Offset: 0x0005D420
		private void _Thread()
		{
			try
			{
				Thread.CurrentThread.Name = "threadpool";
			}
			catch
			{
			}
			while (this._running)
			{
				if (!this.JoinForOne())
				{
					this._event.WaitOne();
				}
			}
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x0005F28C File Offset: 0x0005D48C
		private void Start()
		{
			if (!this._running)
			{
				this._running = true;
				for (int i = 0; i < this._maxThreads; i++)
				{
					Thread thread = new Thread(new ThreadStart(this._Thread), 262144);
					thread.Start();
				}
			}
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x0005F2E0 File Offset: 0x0005D4E0
		private void Wakeup()
		{
			try
			{
				this._event.Set();
			}
			catch
			{
			}
		}

		// Token: 0x04000EAF RID: 3759
		private readonly int _maxThreads;

		// Token: 0x04000EB0 RID: 3760
		private Queue<ThreadPool.AsyncTask> _queue;

		// Token: 0x04000EB1 RID: 3761
		private AutoResetEvent _event;

		// Token: 0x04000EB2 RID: 3762
		private bool _running;

		// Token: 0x02000395 RID: 917
		public class AsyncTask
		{
			// Token: 0x04000EB3 RID: 3763
			public Exception exception;

			// Token: 0x04000EB4 RID: 3764
			public bool done;

			// Token: 0x04000EB5 RID: 3765
			public Action<object> action;

			// Token: 0x04000EB6 RID: 3766
			public object state;
		}
	}
}
