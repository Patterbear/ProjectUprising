using System;

namespace Pathfinding.Serialization
{
	// Token: 0x02000046 RID: 70
	public class SerializeSettings
	{
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000341 RID: 833 RVA: 0x000185C8 File Offset: 0x000167C8
		public static SerializeSettings Settings
		{
			get
			{
				return new SerializeSettings
				{
					nodes = false
				};
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000342 RID: 834 RVA: 0x000185E4 File Offset: 0x000167E4
		public static SerializeSettings All
		{
			get
			{
				return new SerializeSettings
				{
					nodes = true
				};
			}
		}

		// Token: 0x04000234 RID: 564
		public bool nodes = true;

		// Token: 0x04000235 RID: 565
		public bool prettyPrint;

		// Token: 0x04000236 RID: 566
		public bool editorSettings;
	}
}
