using System;
using System.IO;

namespace EB.IO
{
	// Token: 0x0200039B RID: 923
	public static class Path
	{
		// Token: 0x060016D6 RID: 5846 RVA: 0x0005FA98 File Offset: 0x0005DC98
		public static string Combine(string path1, string path2)
		{
			if (!string.IsNullOrEmpty(path2))
			{
				path2 = path2.TrimStart(Path.kPathCombineTrimChars);
			}
			return Path.Combine(path1, path2);
		}

		// Token: 0x04000EC7 RID: 3783
		public static char[] kPathCombineTrimChars = new char[]
		{
			Path.DirectorySeparatorChar,
			Path.AltDirectorySeparatorChar,
			Path.VolumeSeparatorChar
		};
	}
}
