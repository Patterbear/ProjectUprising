using System;

// Token: 0x02000371 RID: 881
public struct TitleSequenceData
{
	// Token: 0x06001F53 RID: 8019 RVA: 0x000CA154 File Offset: 0x000C8354
	public TitleSequenceData(string inPath, eTitleLocalizationStyle inLoc)
	{
		this.path = inPath;
		this.loc = inLoc;
	}

	// Token: 0x06001F54 RID: 8020 RVA: 0x000CA164 File Offset: 0x000C8364
	public static TitleSequenceData Create()
	{
		return new TitleSequenceData(string.Empty, eTitleLocalizationStyle.none);
	}

	// Token: 0x040017F6 RID: 6134
	public string path;

	// Token: 0x040017F7 RID: 6135
	public eTitleLocalizationStyle loc;
}
