using System;

namespace EB
{
	// Token: 0x02000360 RID: 864
	public static class Flag
	{
		// Token: 0x0600153A RID: 5434 RVA: 0x00057320 File Offset: 0x00055520
		public static bool IsSet<EnumType>(EnumType val, EnumType flag)
		{
			return (Convert.ToInt32(val) & Convert.ToInt32(flag)) != 0;
		}

		// Token: 0x0600153B RID: 5435 RVA: 0x00057340 File Offset: 0x00055540
		public static EnumType Set<EnumType>(ref EnumType val, EnumType flag)
		{
			val = Flag.Set<EnumType>(val, flag);
			return val;
		}

		// Token: 0x0600153C RID: 5436 RVA: 0x0005735C File Offset: 0x0005555C
		public static EnumType Set<EnumType>(EnumType val, EnumType flag)
		{
			val = (EnumType)((object)(Convert.ToInt32(val) | Convert.ToInt32(flag)));
			return val;
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x00057390 File Offset: 0x00055590
		public static EnumType Unset<EnumType>(ref EnumType val, EnumType flag)
		{
			val = Flag.Unset<EnumType>(val, flag);
			return val;
		}

		// Token: 0x0600153E RID: 5438 RVA: 0x000573AC File Offset: 0x000555AC
		public static EnumType Unset<EnumType>(EnumType val, EnumType flag)
		{
			val = (EnumType)((object)(Convert.ToInt32(val) & ~Convert.ToInt32(flag)));
			return val;
		}

		// Token: 0x0600153F RID: 5439 RVA: 0x000573D4 File Offset: 0x000555D4
		public static EnumType Set<EnumType>(ref EnumType val, EnumType flag, bool set)
		{
			val = ((!set) ? Flag.Unset<EnumType>(ref val, flag) : Flag.Set<EnumType>(ref val, flag));
			return val;
		}

		// Token: 0x06001540 RID: 5440 RVA: 0x000573FC File Offset: 0x000555FC
		public static EnumType Set<EnumType>(EnumType val, EnumType flag, bool set)
		{
			val = ((!set) ? Flag.Unset<EnumType>(ref val, flag) : Flag.Set<EnumType>(ref val, flag));
			return val;
		}
	}
}
