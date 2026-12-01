using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000223 RID: 547
[System.Serializable]
public class GlobalAudioData : ScriptableObject
{
	// Token: 0x170002B4 RID: 692
	// (get) Token: 0x0600129E RID: 4766 RVA: 0x0008D114 File Offset: 0x0008B314
	public static GlobalAudioData Instance
	{
		get
		{
			if (GlobalAudioData._instance == null)
			{
				GlobalAudioData._instance = FusionLoader.Load<GlobalAudioData>("Bundles/DataModels/GlobalAudioData", eFileExtension.ASSET);
				if (GlobalAudioData._instance == null)
				{
					GlobalAudioData._instance = ScriptableObject.CreateInstance<GlobalAudioData>();
				}
			}
			return GlobalAudioData._instance;
		}
	}

	// Token: 0x0600129F RID: 4767 RVA: 0x0008D160 File Offset: 0x0008B360
	public FusionAudio.eEvent GetItemEquipSound(eItemSlot slot, eClass @class, eGender gender, eWeaponVariety variety = eWeaponVariety.None)
	{
		for (int i = 0; i < this.equipmentSounds.Count; i++)
		{
			if (this.equipmentSounds[i].slot == slot && this.equipmentSounds[i].@class == @class && this.equipmentSounds[i].gender == gender && (this.equipmentSounds[i].slot != eItemSlot.Weapon || this.equipmentSounds[i].variety == variety))
			{
				return this.equipmentSounds[i].soundEvent;
			}
		}
		if (slot == eItemSlot.Weapon && variety != eWeaponVariety.None)
		{
			this.GetItemEquipSound(slot, @class, gender, eWeaponVariety.None);
		}
		return FusionAudio.eEvent.None;
	}

	// Token: 0x04000E8C RID: 3724
	private static GlobalAudioData _instance;

	// Token: 0x04000E8D RID: 3725
	public List<GlobalAudioData.EquipmentSoundData> equipmentSounds = new List<GlobalAudioData.EquipmentSoundData>();

	// Token: 0x02000224 RID: 548
	[System.Serializable]
	public class EquipmentSoundData
	{
		// Token: 0x04000E8E RID: 3726
		[Parameter("Sound Event", "")]
		public FusionAudio.eEvent soundEvent;

		// Token: 0x04000E8F RID: 3727
		[Parameter("Slot", "")]
		public eItemSlot slot;

		// Token: 0x04000E90 RID: 3728
		[Parameter("Class", "")]
		public eClass @class = eClass.Player;

		// Token: 0x04000E91 RID: 3729
		[Parameter("Gender", "")]
		public eGender gender;

		// Token: 0x04000E92 RID: 3730
		[Parameter("Weapon Type", "")]
		public eWeaponVariety variety = eWeaponVariety.None;
	}
}
