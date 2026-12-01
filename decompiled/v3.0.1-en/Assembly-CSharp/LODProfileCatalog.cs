using System;
using System.Collections.Generic;

// Token: 0x0200070F RID: 1807
public class LODProfileCatalog : ModelCatalog<LODProfileModel>
{
	// Token: 0x17000741 RID: 1857
	// (get) Token: 0x0600357C RID: 13692 RVA: 0x0012D4FC File Offset: 0x0012B6FC
	public static LODProfileCatalog Instance
	{
		get
		{
			if (LODProfileCatalog.sInstance == null)
			{
				LODProfileCatalog.sInstance = new LODProfileCatalog();
			}
			return LODProfileCatalog.sInstance;
		}
	}

	// Token: 0x0600357D RID: 13693 RVA: 0x0012D518 File Offset: 0x0012B718
	public LODProfileModel GetModelForLOD(int lod)
	{
		List<LODProfileModel> list = this.LoadAndGetAllModels();
		LODProfileModel result = null;
		int num = 0;
		foreach (LODProfileModel lodprofileModel in list)
		{
			if (lodprofileModel.serverLod == lod)
			{
				return lodprofileModel;
			}
			if (lodprofileModel.serverLod < lod && lodprofileModel.serverLod > num)
			{
				result = lodprofileModel;
			}
		}
		return result;
	}

	// Token: 0x0600357E RID: 13694 RVA: 0x0012D5B4 File Offset: 0x0012B7B4
	public override string GetAssetPath()
	{
		return base.GetAssetPath() + "LODProfiles";
	}

	// Token: 0x04003D90 RID: 15760
	private static LODProfileCatalog sInstance;
}
