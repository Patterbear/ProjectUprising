using System;
using System.Collections;
using EB.Sparx;

// Token: 0x02000A28 RID: 2600
public class UIModalDungeonFailureWindow : UIModalWindow
{
	// Token: 0x06004F2E RID: 20270 RVA: 0x00197420 File Offset: 0x00195620
	public override void SetModel(UIModalModel model)
	{
		base.SetModel(model);
		QuestLine questLine;
		DungeonModel forcedDungeon = StoryLogQuery.GetForcedDungeon(out questLine);
		this.abortLabel.text = ((!GameStateManager.Instance.GetCurrentDungeon().isTutorial && GlobalUIData.Instance.IsFirstLevelFinished() && !(forcedDungeon != null)) ? "ID_UIPREFAB_Exit_Mission" : "ID_UIPREFAB_Restart_Mission");
		this._canAutoBackstack = false;
		UIHierarchyHelper.Instance.ShowRegularHUD(false, 1f);
	}

	// Token: 0x06004F2F RID: 20271 RVA: 0x0019749C File Offset: 0x0019569C
	public override IEnumerator OnOpened()
	{
		base.SetAllowBackAndClose(false);
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
		this.ToggleActions(true);
		yield return base.StartCoroutine(base.OnOpened());
		yield break;
	}

	// Token: 0x06004F30 RID: 20272 RVA: 0x001974B8 File Offset: 0x001956B8
	public override void OnRefuse()
	{
		this.ToggleActions(false);
		this._hasAnswered = true;
		base.ExecuteAction(eModalButtons.Decline);
	}

	// Token: 0x06004F31 RID: 20273 RVA: 0x001974D0 File Offset: 0x001956D0
	protected override void OnDestroy()
	{
		base.OnDestroy();
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
		if (UIHierarchyHelper.Instance != null)
		{
			UIHierarchyHelper.Instance.ShowRegularHUD(true, 1f);
		}
	}

	// Token: 0x06004F32 RID: 20274 RVA: 0x0019751C File Offset: 0x0019571C
	private void ToggleActions(bool enable)
	{
		this.abortButton.isEnabled = enable;
		base.SetButtonsEnabled(eModalButtons.Accept | eModalButtons.Decline | eModalButtons.Cancel, enable);
	}

	// Token: 0x06004F33 RID: 20275 RVA: 0x00197534 File Offset: 0x00195734
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		this.OnRefuse();
	}

	// Token: 0x040053D1 RID: 21457
	public UIButton abortButton;

	// Token: 0x040053D2 RID: 21458
	public UILabel abortLabel;
}
