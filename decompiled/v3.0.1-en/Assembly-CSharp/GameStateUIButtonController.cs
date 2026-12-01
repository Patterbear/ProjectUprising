using System;
using UnityEngine;

// Token: 0x02000B0E RID: 2830
public class GameStateUIButtonController : MonoBehaviour
{
	// Token: 0x060056C0 RID: 22208 RVA: 0x001BF298 File Offset: 0x001BD498
	public void OnButtonClick()
	{
		switch (this.gameState)
		{
		case eGameState.CharacterSelector:
			GameStateManager.ToCharacterSelect();
			break;
		case eGameState.Overworld:
			GameStateManager.ToOverworld(false, CharacterManager.Instance.GetCurrentCharacterRegion(), -1, null, null);
			break;
		case eGameState.SpiritRealm:
			GameStateManager.ToSpiritRealm();
			break;
		case eGameState.GachaMachine:
			UIHierarchyHelper.Instance.EnableUIInteraction(false);
			GameStateManager.ToGachaMachine();
			break;
		}
	}

	// Token: 0x04005B80 RID: 23424
	public eGameState gameState;
}
