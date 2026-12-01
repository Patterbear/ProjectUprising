using System;

// Token: 0x0200022A RID: 554
public class CharacterCatalog : ModelCatalog<CharacterModel>
{
	// Token: 0x170002BD RID: 701
	// (get) Token: 0x060012DF RID: 4831 RVA: 0x0008ED74 File Offset: 0x0008CF74
	public static CharacterCatalog Instance
	{
		get
		{
			if (CharacterCatalog.sInstance == null)
			{
				CharacterCatalog.sInstance = new CharacterCatalog();
			}
			return CharacterCatalog.sInstance;
		}
	}

	// Token: 0x060012E0 RID: 4832 RVA: 0x0008ED90 File Offset: 0x0008CF90
	public CharacterModel GetPlayerModel(string name, eGender gender)
	{
		return base.GetModel(name + ((gender != eGender.Male) ? "_F" : "_M"));
	}

	// Token: 0x060012E1 RID: 4833 RVA: 0x0008EDB4 File Offset: 0x0008CFB4
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "Characters";
	}

	// Token: 0x04000EBC RID: 3772
	private static CharacterCatalog sInstance;
}
