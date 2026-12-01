using System;
using UnityEngine;

// Token: 0x020002A5 RID: 677
public class CharacterComponentPixie : MonoBehaviour
{
	// Token: 0x06001651 RID: 5713 RVA: 0x000A0F0C File Offset: 0x0009F10C
	public static bool IsPixieCharacterModel(CharacterModel model)
	{
		PlayerController playerController = PlayerManager.LocalPlayerController();
		if (null != playerController && null != playerController.Pixie)
		{
			CharacterComponentPixie component = playerController.Pixie.GetComponent<CharacterComponentPixie>();
			if (null != component && model.GetId() == component.modelID)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04001260 RID: 4704
	public int modelID;
}
