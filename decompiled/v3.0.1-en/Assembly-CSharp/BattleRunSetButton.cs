using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000746 RID: 1862
public class BattleRunSetButton : NormalRunSetButton
{
	// Token: 0x0600367D RID: 13949 RVA: 0x00132870 File Offset: 0x00130A70
	protected override void Awake()
	{
		base.Awake();
		this._missionSet = eMissionSet.Battle;
	}

	// Token: 0x0600367E RID: 13950 RVA: 0x00132880 File Offset: 0x00130A80
	protected override void UpdateState()
	{
		bool meetsBattleCondition = GlobalUIData.Instance.sectorBattlesAvailable.EvaluateCondition();
		this.button.isEnabled = meetsBattleCondition;
		this.lockedState.SetActive(!meetsBattleCondition);
		this.lockedLabel.SetFormattedText("ID_UI_MILESTONE_LEVEL", new object[]
		{
			GlobalUIData.Instance.sectorBattlesAvailable.comparison.value
		});
		this.unlockedWidgets.ForEach(delegate(UIWidget widget)
		{
			widget.enabled = meetsBattleCondition;
		});
		base.UpdateState();
	}

	// Token: 0x04003F04 RID: 16132
	public UIButton button;

	// Token: 0x04003F05 RID: 16133
	public GameObject lockedState;

	// Token: 0x04003F06 RID: 16134
	public UILabel lockedLabel;

	// Token: 0x04003F07 RID: 16135
	public List<UIWidget> unlockedWidgets;
}
