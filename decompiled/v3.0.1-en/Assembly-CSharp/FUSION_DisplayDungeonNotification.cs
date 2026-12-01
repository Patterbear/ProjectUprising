using System;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x0200066B RID: 1643
[ActionCategory("Fusion UI")]
public class FUSION_DisplayDungeonNotification : FsmStateAction
{
	// Token: 0x06003389 RID: 13193 RVA: 0x00124FF8 File Offset: 0x001231F8
	public override void Awake()
	{
		this._gameInfoLogic = (GameInfoLogic)UnityEngine.Object.FindObjectOfType(typeof(GameInfoLogic));
	}

	// Token: 0x0600338A RID: 13194 RVA: 0x00125014 File Offset: 0x00123214
	public override void OnEnter()
	{
		base.OnEnter();
		this._gameInfoLogic.OnGameInfoChange(this.textToDisplay.Value, this.timeDisplayed.Value, 1f);
		base.Finish();
	}

	// Token: 0x04003B83 RID: 15235
	public FsmString textToDisplay;

	// Token: 0x04003B84 RID: 15236
	public FsmFloat timeDisplayed;

	// Token: 0x04003B85 RID: 15237
	private GameInfoLogic _gameInfoLogic;
}
