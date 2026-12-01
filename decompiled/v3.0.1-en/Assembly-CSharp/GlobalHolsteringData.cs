using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000440 RID: 1088
[System.Serializable]
public class GlobalHolsteringData : ScriptableObject
{
	// Token: 0x170004FC RID: 1276
	// (get) Token: 0x0600232A RID: 9002 RVA: 0x000D6E24 File Offset: 0x000D5024
	public static GlobalHolsteringData Instance
	{
		get
		{
			if (GlobalHolsteringData._instance == null)
			{
				GlobalHolsteringData._instance = FusionLoader.Load<GlobalHolsteringData>(GlobalHolsteringData.GetDataPath(), eFileExtension.ASSET);
			}
			return GlobalHolsteringData._instance;
		}
	}

	// Token: 0x0600232B RID: 9003 RVA: 0x000D6E4C File Offset: 0x000D504C
	public GlobalHolsteringData.HolsteredPosition GetHolsteredPosition(eWeaponVariety variety, eGender gender)
	{
		GlobalHolsteringData.HolsteredAttachmentData holsteredAttachmentData;
		if (gender == eGender.Male)
		{
			holsteredAttachmentData = this.maleHolsteringAttachment.Find((GlobalHolsteringData.HolsteredAttachmentData attachmentWeaponVarietyData) => attachmentWeaponVarietyData.weaponVariety == variety);
		}
		else
		{
			holsteredAttachmentData = this.femaleHolsteringAttachment.Find((GlobalHolsteringData.HolsteredAttachmentData attachmentWeaponVarietyData) => attachmentWeaponVarietyData.weaponVariety == variety);
		}
		return (holsteredAttachmentData == null) ? null : holsteredAttachmentData.attachmentPosition;
	}

	// Token: 0x0600232C RID: 9004 RVA: 0x000D6EB8 File Offset: 0x000D50B8
	public static string GetDataPath()
	{
		return "Bundles/DataModels/GlobalHolsteringData";
	}

	// Token: 0x04002F6E RID: 12142
	public List<GlobalHolsteringData.HolsteredAttachmentData> maleHolsteringAttachment = new List<GlobalHolsteringData.HolsteredAttachmentData>();

	// Token: 0x04002F6F RID: 12143
	public List<GlobalHolsteringData.HolsteredAttachmentData> femaleHolsteringAttachment = new List<GlobalHolsteringData.HolsteredAttachmentData>();

	// Token: 0x04002F70 RID: 12144
	public static GlobalHolsteringData _instance;

	// Token: 0x02000441 RID: 1089
	[System.Serializable]
	public class HolsteredPosition
	{
		// Token: 0x04002F71 RID: 12145
		public eSkeletonBone attachmentBone = eSkeletonBone.Spine;

		// Token: 0x04002F72 RID: 12146
		public Vector3 positionLocalToAttachementBone = Vector3.zero;

		// Token: 0x04002F73 RID: 12147
		public Vector3 eulerRotationLocalToAttachementBone = Vector3.zero;
	}

	// Token: 0x02000442 RID: 1090
	[System.Serializable]
	public class HolsteredAttachmentData
	{
		// Token: 0x04002F74 RID: 12148
		public eWeaponVariety weaponVariety = eWeaponVariety.None;

		// Token: 0x04002F75 RID: 12149
		public GlobalHolsteringData.HolsteredPosition attachmentPosition = new GlobalHolsteringData.HolsteredPosition();
	}
}
