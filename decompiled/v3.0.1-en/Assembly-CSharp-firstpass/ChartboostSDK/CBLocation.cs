using System;
using System.Collections;

namespace ChartboostSDK
{
	// Token: 0x02000277 RID: 631
	public sealed class CBLocation
	{
		// Token: 0x06000BEE RID: 3054 RVA: 0x00027D04 File Offset: 0x00025F04
		private CBLocation(string name)
		{
			this.name = name;
			CBLocation.map.Add(name, this);
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x00027E38 File Offset: 0x00026038
		public override string ToString()
		{
			return this.name;
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00027E40 File Offset: 0x00026040
		public static CBLocation locationFromName(string name)
		{
			if (name == null)
			{
				return CBLocation.Default;
			}
			if (CBLocation.map[name] != null)
			{
				return CBLocation.map[name] as CBLocation;
			}
			return new CBLocation(name);
		}

		// Token: 0x04000853 RID: 2131
		private readonly string name;

		// Token: 0x04000854 RID: 2132
		private static Hashtable map = new Hashtable();

		// Token: 0x04000855 RID: 2133
		public static readonly CBLocation Default = new CBLocation("Default");

		// Token: 0x04000856 RID: 2134
		public static readonly CBLocation Startup = new CBLocation("Startup");

		// Token: 0x04000857 RID: 2135
		public static readonly CBLocation HomeScreen = new CBLocation("Home Screen");

		// Token: 0x04000858 RID: 2136
		public static readonly CBLocation MainMenu = new CBLocation("Main Menu");

		// Token: 0x04000859 RID: 2137
		public static readonly CBLocation GameScreen = new CBLocation("Game Screen");

		// Token: 0x0400085A RID: 2138
		public static readonly CBLocation Achievements = new CBLocation("Achievements");

		// Token: 0x0400085B RID: 2139
		public static readonly CBLocation Quests = new CBLocation("Quests");

		// Token: 0x0400085C RID: 2140
		public static readonly CBLocation Pause = new CBLocation("Pause");

		// Token: 0x0400085D RID: 2141
		public static readonly CBLocation LevelStart = new CBLocation("Level Start");

		// Token: 0x0400085E RID: 2142
		public static readonly CBLocation LevelComplete = new CBLocation("Level Complete");

		// Token: 0x0400085F RID: 2143
		public static readonly CBLocation TurnComplete = new CBLocation("Turn Complete");

		// Token: 0x04000860 RID: 2144
		public static readonly CBLocation IAPStore = new CBLocation("IAP Store");

		// Token: 0x04000861 RID: 2145
		public static readonly CBLocation ItemStore = new CBLocation("Item Store");

		// Token: 0x04000862 RID: 2146
		public static readonly CBLocation GameOver = new CBLocation("Game Over");

		// Token: 0x04000863 RID: 2147
		public static readonly CBLocation LeaderBoard = new CBLocation("Leaderboard");

		// Token: 0x04000864 RID: 2148
		public static readonly CBLocation Settings = new CBLocation("Settings");

		// Token: 0x04000865 RID: 2149
		public static readonly CBLocation Quit = new CBLocation("Quit");
	}
}
