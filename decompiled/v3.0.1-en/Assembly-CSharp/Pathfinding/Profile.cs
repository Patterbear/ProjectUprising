using System;
using System.Diagnostics;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x020000D0 RID: 208
	internal class Profile
	{
		// Token: 0x06000787 RID: 1927 RVA: 0x00045BE0 File Offset: 0x00043DE0
		public Profile(string name)
		{
			this.name = name;
			this.w = new Stopwatch();
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x00045C08 File Offset: 0x00043E08
		public int ControlValue()
		{
			return this.control;
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00045C10 File Offset: 0x00043E10
		[Conditional("PROFILE")]
		public void Start()
		{
			if (this.dontCountFirst && this.counter == 1)
			{
				return;
			}
			this.w.Start();
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00045C38 File Offset: 0x00043E38
		[Conditional("PROFILE")]
		public void Stop()
		{
			this.counter++;
			if (this.dontCountFirst && this.counter == 1)
			{
				return;
			}
			this.w.Stop();
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00045C6C File Offset: 0x00043E6C
		[Conditional("PROFILE")]
		public void Log()
		{
			Debug.Log(this.ToString());
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00045C7C File Offset: 0x00043E7C
		[Conditional("PROFILE")]
		public void ConsoleLog()
		{
			Console.WriteLine(this.ToString());
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00045C8C File Offset: 0x00043E8C
		[Conditional("PROFILE")]
		public void Stop(int control)
		{
			this.counter++;
			if (this.dontCountFirst && this.counter == 1)
			{
				return;
			}
			this.w.Stop();
			if (this.control == 1073741824)
			{
				this.control = control;
			}
			else if (this.control != control)
			{
				throw new Exception(string.Concat(new object[]
				{
					"Control numbers do not match ",
					this.control,
					" != ",
					control
				}));
			}
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00045D2C File Offset: 0x00043F2C
		[Conditional("PROFILE")]
		public void Control(Profile other)
		{
			if (this.ControlValue() != other.ControlValue())
			{
				throw new Exception(string.Concat(new object[]
				{
					"Control numbers do not match (",
					this.name,
					" ",
					other.name,
					") ",
					this.ControlValue(),
					" != ",
					other.ControlValue()
				}));
			}
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00045DAC File Offset: 0x00043FAC
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				this.name,
				" #",
				this.counter,
				" ",
				this.w.Elapsed.TotalMilliseconds.ToString("0.0 ms"),
				" avg: ",
				(this.w.Elapsed.TotalMilliseconds / (double)this.counter).ToString("0.00 ms")
			});
		}

		// Token: 0x040005CB RID: 1483
		private const bool PROFILE_MEM = false;

		// Token: 0x040005CC RID: 1484
		public string name;

		// Token: 0x040005CD RID: 1485
		private Stopwatch w;

		// Token: 0x040005CE RID: 1486
		private int counter;

		// Token: 0x040005CF RID: 1487
		private long mem;

		// Token: 0x040005D0 RID: 1488
		private long smem;

		// Token: 0x040005D1 RID: 1489
		private int control = 1073741824;

		// Token: 0x040005D2 RID: 1490
		private bool dontCountFirst;
	}
}
