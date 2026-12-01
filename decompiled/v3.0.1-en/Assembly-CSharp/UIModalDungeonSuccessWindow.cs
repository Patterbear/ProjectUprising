using System;
using System.Collections;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A29 RID: 2601
public class UIModalDungeonSuccessWindow : UIModalSuccessWindow
{
	// Token: 0x17000CE4 RID: 3300
	// (get) Token: 0x06004F35 RID: 20277 RVA: 0x00197558 File Offset: 0x00195758
	public override bool RenderWorldWhileFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004F36 RID: 20278 RVA: 0x0019755C File Offset: 0x0019575C
	private void SaveEndOfLevelMemory()
	{
		if (LevelDescriptor.current != null)
		{
			LevelDescriptor.current.DestroyZones();
		}
		GameEngine.Instance.DoMemoryWarning();
		if (Camera.main != null)
		{
			Camera.main.farClipPlane = Camera.main.nearClipPlane + 1f;
		}
	}

	// Token: 0x06004F37 RID: 20279 RVA: 0x001975B8 File Offset: 0x001957B8
	private IEnumerator SetModalCoroutine(UIModalModel model)
	{
		base.SetModel(model);
		base.Scene.SetLocator(this.locator);
		this.sceneDoors.GetComponent<Animator>().speed = 0f;
		this.SaveEndOfLevelMemory();
		yield return new WaitForSeconds(0.1f);
		this.sceneDoors.GetComponent<Animator>().speed = this.doorOpenSpeed;
		if (this.wings != null)
		{
			this.wings.SetActive(false);
		}
		base.Scene.InitializeLocalPlayer(InventoryPlayerUIController.eAnimatorControllerType.Victory, false);
		base.StartCoroutine(base.Scene.GetComponentInChildren<InventoryPlayerUIController>().PlayVictoryAnimation());
		this._canAutoBackstack = false;
		UIHierarchyHelper.Instance.ShowRegularHUD(false, 1f);
		UIModalDungeonSuccessModel dungeonSuccessModel = model as UIModalDungeonSuccessModel;
		if (dungeonSuccessModel != null && this.storyProgressUI != null)
		{
			if (dungeonSuccessModel.task != null)
			{
				QuestLine line = dungeonSuccessModel.task.Line;
				if (line != null)
				{
					this.storyProgressUI.gameObject.SetActive(true);
					if (this.taskNameLabel != null && this.lineNameLabel != null)
					{
						this.taskNameLabel.LiteralText = dungeonSuccessModel.task.DisplayName;
						this.lineNameLabel.LiteralText = line.DisplayName;
					}
					if (this.storyProgressUI != null)
					{
						this.storyProgressUI.SetUpXP(line, 0);
					}
					yield break;
				}
			}
			this.storyProgressUI.gameObject.SetActive(false);
		}
		if (!MultiplayerSession.InMultiplayerGame)
		{
			this.leaderboard.SetActive(false);
		}
		yield break;
	}

	// Token: 0x06004F38 RID: 20280 RVA: 0x001975E4 File Offset: 0x001957E4
	public override void SetModel(UIModalModel model)
	{
		base.StartCoroutine(this.SetModalCoroutine(model));
	}

	// Token: 0x06004F39 RID: 20281 RVA: 0x001975F4 File Offset: 0x001957F4
	public override IEnumerator WaitForAnimation()
	{
		yield return new WaitForSeconds(this.openDoorAt);
		if (base.Scene != null && base.Scene.environmentHolder != null)
		{
			Animator animator = base.Scene.environmentHolder.GetComponentInChildren<Animator>();
			if (animator != null)
			{
				animator.Play("Open");
			}
		}
		if (!this._hasAnimationBeenSkipped)
		{
			this.BeginAnimation();
		}
		yield break;
	}

	// Token: 0x06004F3A RID: 20282 RVA: 0x00197610 File Offset: 0x00195810
	protected override void BeginAnimation()
	{
		base.BeginAnimation();
		if (this.wings != null)
		{
			this.wings.SetActive(true);
		}
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_VictoryScreen_Enter, true);
	}

	// Token: 0x06004F3B RID: 20283 RVA: 0x00197644 File Offset: 0x00195844
	protected override void QuitScreen()
	{
		if (!MultiplayerSession.InMultiplayerGame)
		{
			this.ShowOffers(delegate
			{
				base.QuitScreen();
			});
		}
		else if (this.leaderboard.activeSelf)
		{
			this.ShowOffers(delegate
			{
				base.QuitScreen();
			});
		}
		else
		{
			this.leaderboard.SetActive(true);
			base.Scene.Hide();
			this.disableOnLeaderboard.SetActive(false);
			if (this.storyProgressUI != null)
			{
				this.storyProgressUI.gameObject.SetActive(false);
			}
			if (null != this.continueButton)
			{
				if (this.useContinueAsButton)
				{
					this.continueButton.GetComponent<UIButton>().enabled = true;
				}
				else
				{
					this.continueButton.SetActive(true);
				}
			}
			this._hasAnimationBeenSkipped = true;
		}
	}

	// Token: 0x06004F3C RID: 20284 RVA: 0x00197724 File Offset: 0x00195924
	protected void ShowOffers(Action onFinished)
	{
		SpecialOffersUI.CheckAndShowOffers(SpecialOffersUI.eOfferType.Dungeon, delegate
		{
			onFinished();
		}, false);
	}

	// Token: 0x040053D3 RID: 21459
	public GameObject leaderboard;

	// Token: 0x040053D4 RID: 21460
	public GameObject disableOnLeaderboard;

	// Token: 0x040053D5 RID: 21461
	public GameObject wings;

	// Token: 0x040053D6 RID: 21462
	public UILabel lineNameLabel;

	// Token: 0x040053D7 RID: 21463
	public UILabel taskNameLabel;

	// Token: 0x040053D8 RID: 21464
	public StoryQuestProgressHUDLogic storyProgressUI;

	// Token: 0x040053D9 RID: 21465
	public UIWidget locator;

	// Token: 0x040053DA RID: 21466
	public float openDoorAt = 2f;

	// Token: 0x040053DB RID: 21467
	private bool _hasAnimationBeenSkipped;
}
