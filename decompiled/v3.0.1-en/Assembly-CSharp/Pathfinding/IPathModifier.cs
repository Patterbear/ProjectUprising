using System;

namespace Pathfinding
{
	// Token: 0x020000A3 RID: 163
	public interface IPathModifier
	{
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000624 RID: 1572
		// (set) Token: 0x06000625 RID: 1573
		int Priority { get; set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000626 RID: 1574
		ModifierData input { get; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000627 RID: 1575
		ModifierData output { get; }

		// Token: 0x06000628 RID: 1576
		void ApplyOriginal(Path p);

		// Token: 0x06000629 RID: 1577
		void Apply(Path p, ModifierData source);

		// Token: 0x0600062A RID: 1578
		void PreProcess(Path p);
	}
}
