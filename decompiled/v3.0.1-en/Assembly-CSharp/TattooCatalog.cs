using System;

// Token: 0x02000273 RID: 627
public class TattooCatalog : ModelCatalog<TattooModel>
{
	// Token: 0x170002EC RID: 748
	// (get) Token: 0x06001453 RID: 5203 RVA: 0x00095BCC File Offset: 0x00093DCC
	public static TattooCatalog Instance
	{
		get
		{
			if (TattooCatalog.sInstance == null)
			{
				TattooCatalog.sInstance = new TattooCatalog();
			}
			return TattooCatalog.sInstance;
		}
	}

	// Token: 0x06001454 RID: 5204 RVA: 0x00095BE8 File Offset: 0x00093DE8
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Tattoos";
	}

	// Token: 0x04001116 RID: 4374
	private static TattooCatalog sInstance;
}
