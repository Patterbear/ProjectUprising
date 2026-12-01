using System;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x0200009F RID: 159
	[AddComponentMenu("Pathfinding/Modifiers/Alternative Path")]
	[Serializable]
	public class AlternativePath : MonoModifier
	{
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0003A6BC File Offset: 0x000388BC
		public override ModifierData input
		{
			get
			{
				return ModifierData.Original;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x0003A6C0 File Offset: 0x000388C0
		public override ModifierData output
		{
			get
			{
				return ModifierData.All;
			}
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x0003A6C4 File Offset: 0x000388C4
		public override void Apply(Path p, ModifierData source)
		{
			if (this == null)
			{
				return;
			}
			object obj = this.lockObject;
			lock (obj)
			{
				this.toBeApplied = p.path.ToArray();
				if (!this.waitingForApply)
				{
					this.waitingForApply = true;
					AstarPath.OnPathPreSearch = (OnPathDelegate)Delegate.Combine(AstarPath.OnPathPreSearch, new OnPathDelegate(this.ApplyNow));
				}
			}
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x0003A758 File Offset: 0x00038958
		public new void OnDestroy()
		{
			this.destroyed = true;
			object obj = this.lockObject;
			lock (obj)
			{
				if (!this.waitingForApply)
				{
					this.waitingForApply = true;
					AstarPath.OnPathPreSearch = (OnPathDelegate)Delegate.Combine(AstarPath.OnPathPreSearch, new OnPathDelegate(this.ClearOnDestroy));
				}
			}
			this.OnDestroy();
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x0003A7DC File Offset: 0x000389DC
		private void ClearOnDestroy(Path p)
		{
			object obj = this.lockObject;
			lock (obj)
			{
				AstarPath.OnPathPreSearch = (OnPathDelegate)Delegate.Remove(AstarPath.OnPathPreSearch, new OnPathDelegate(this.ClearOnDestroy));
				this.waitingForApply = false;
				this.InversePrevious();
			}
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x0003A84C File Offset: 0x00038A4C
		private void InversePrevious()
		{
			int seed = this.prevSeed;
			this.rnd = new System.Random(seed);
			if (this.prevNodes != null)
			{
				bool flag = false;
				int num = this.rnd.Next(this.randomStep);
				for (int i = num; i < this.prevNodes.Length; i += this.rnd.Next(1, this.randomStep))
				{
					if ((ulong)this.prevNodes[i].Penalty < (ulong)((long)this.prevPenalty))
					{
						flag = true;
					}
					this.prevNodes[i].Penalty = (uint)((ulong)this.prevNodes[i].Penalty - (ulong)((long)this.prevPenalty));
				}
				if (flag)
				{
					Debug.LogWarning("Penalty for some nodes has been reset while this modifier was active. Penalties might not be correctly set.");
				}
			}
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0003A908 File Offset: 0x00038B08
		private void ApplyNow(Path somePath)
		{
			object obj = this.lockObject;
			lock (obj)
			{
				this.waitingForApply = false;
				AstarPath.OnPathPreSearch = (OnPathDelegate)Delegate.Remove(AstarPath.OnPathPreSearch, new OnPathDelegate(this.ApplyNow));
				this.InversePrevious();
				if (!this.destroyed)
				{
					int seed = this.seedGenerator.Next();
					this.rnd = new System.Random(seed);
					if (this.toBeApplied != null)
					{
						int num = this.rnd.Next(this.randomStep);
						for (int i = num; i < this.toBeApplied.Length; i += this.rnd.Next(1, this.randomStep))
						{
							this.toBeApplied[i].Penalty = (uint)((ulong)this.toBeApplied[i].Penalty + (ulong)((long)this.penalty));
						}
					}
					this.prevPenalty = this.penalty;
					this.prevSeed = seed;
					this.prevNodes = this.toBeApplied;
				}
			}
		}

		// Token: 0x040004AF RID: 1199
		public int penalty = 1000;

		// Token: 0x040004B0 RID: 1200
		public int randomStep = 10;

		// Token: 0x040004B1 RID: 1201
		private GraphNode[] prevNodes;

		// Token: 0x040004B2 RID: 1202
		private int prevSeed;

		// Token: 0x040004B3 RID: 1203
		private int prevPenalty;

		// Token: 0x040004B4 RID: 1204
		private bool waitingForApply;

		// Token: 0x040004B5 RID: 1205
		private object lockObject = new object();

		// Token: 0x040004B6 RID: 1206
		private System.Random rnd = new System.Random();

		// Token: 0x040004B7 RID: 1207
		private System.Random seedGenerator = new System.Random();

		// Token: 0x040004B8 RID: 1208
		private bool destroyed;

		// Token: 0x040004B9 RID: 1209
		private GraphNode[] toBeApplied;
	}
}
