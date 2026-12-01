using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000972 RID: 2418
public class DungeonDifficultyTab : MonoBehaviour
{
	// Token: 0x06004902 RID: 18690 RVA: 0x00178AF8 File Offset: 0x00176CF8
	public void SetSelected(bool isSelected)
	{
		this.selectedObject.SetActive(isSelected);
		this.unselectedObject.SetActive(!isSelected);
	}

	// Token: 0x06004903 RID: 18691 RVA: 0x00178B18 File Offset: 0x00176D18
	public void OnSelect()
	{
		if (!this.selectedObject.activeSelf)
		{
			this.dungeonDifficultySelectionHUDLogic.ChangeDifficultyFromTab(this.dungeonDifficulty);
		}
	}

	// Token: 0x04004E2B RID: 20011
	public QuestDifficulty.QuestDifficultyType dungeonDifficulty;

	// Token: 0x04004E2C RID: 20012
	public GameObject selectedObject;

	// Token: 0x04004E2D RID: 20013
	public GameObject unselectedObject;

	// Token: 0x04004E2E RID: 20014
	public DungeonDifficultySelectionHUDLogic dungeonDifficultySelectionHUDLogic;

	// Token: 0x04004E2F RID: 20015
	public UIButton button;
}
