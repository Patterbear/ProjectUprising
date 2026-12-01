using System;

// Token: 0x0200048D RID: 1165
[Serializable]
public class Scene
{
	// Token: 0x06002587 RID: 9607 RVA: 0x000E1E6C File Offset: 0x000E006C
	public Scene(string name, string displayName, string path)
	{
		this.Name = name;
		this.DisplayName = displayName;
		this.Path = path;
	}

	// Token: 0x040030A4 RID: 12452
	public string Name;

	// Token: 0x040030A5 RID: 12453
	public string DisplayName;

	// Token: 0x040030A6 RID: 12454
	public string Path;
}
