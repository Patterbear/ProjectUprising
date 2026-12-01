using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009B4 RID: 2484
public class InfluenceMajordomoUIController : MonoBehaviour
{
	// Token: 0x06004B5D RID: 19293 RVA: 0x00184794 File Offset: 0x00182994
	public void Initialize(GuildManager guildManager)
	{
		this._dialogueBubbleTween = new UITweenActivator(this.dialogueBubble, 0, true);
		this.paginatedCounter.OnPageChanged += this.OnPageChanged;
		this._manager = guildManager;
		this.Refresh();
	}

	// Token: 0x06004B5E RID: 19294 RVA: 0x001847D0 File Offset: 0x001829D0
	public void Refresh()
	{
		GuildData.eMajordomoState majordomoState = this.GetMajordomoState();
		this.SetMajordomoLocked(GuildData.eMajordomoState.Locked == majordomoState);
		switch (majordomoState)
		{
		case GuildData.eMajordomoState.Locked:
			this.majordomoLockedLabel.SetFormattedText("ID_UI_RankReq", new object[]
			{
				this.GetUnlockLevel()
			});
			break;
		case GuildData.eMajordomoState.Available:
			this.loadMajordomoModel();
			this.majordomoDialogueLabel.SetFormattedText("ID_UI_AVAILABLE_OPPORTUNITY_NOTSTARTED", new object[]
			{
				this.GetFocusStarsystem()
			});
			this.majordomoNameLabel.SetLiteralText(this.GetMajordomoName());
			break;
		case GuildData.eMajordomoState.Complete:
			this.loadMajordomoModel();
			this.majordomoDialogueLabel.SetFormattedText("ID_UI_NEXT_OPPORTUNITY", new object[]
			{
				this.GetFocusStarsystem()
			});
			this.majordomoNameLabel.SetLiteralText(this.GetMajordomoName());
			break;
		case GuildData.eMajordomoState.SectorBattle:
			this.loadMajordomoModel();
			this.majordomoDialogueLabel.SetFormattedText("ID_UI_BATTLE_BLOCKED_OPPORTUNITY", new object[]
			{
				this.GetFocusStarsystem()
			});
			this.majordomoNameLabel.SetLiteralText(this.GetMajordomoName());
			break;
		case GuildData.eMajordomoState.NoOpportunities:
			this.loadMajordomoModel();
			this.majordomoDialogueLabel.SetFormattedText("ID_UI_NOCARTELOPPORTUNITY", new object[]
			{
				this.GetFocusStarsystem()
			});
			this.majordomoNameLabel.SetLiteralText(this.GetMajordomoName());
			break;
		case GuildData.eMajordomoState.Started:
			this.loadMajordomoModel();
			this.majordomoDialogueLabel.SetFormattedText("ID_UI_AVAILABLE_OPPORTUNITY", new object[]
			{
				this.GetFocusStarsystem()
			});
			this.majordomoNameLabel.SetLiteralText(this.GetMajordomoName());
			break;
		}
	}

	// Token: 0x06004B5F RID: 19295 RVA: 0x00184964 File Offset: 0x00182B64
	private void SetMajordomoLocked(bool isLocked)
	{
		this.ShowLocked(isLocked);
		this.ShowUnlocked(!isLocked);
	}

	// Token: 0x06004B60 RID: 19296 RVA: 0x00184978 File Offset: 0x00182B78
	private void ShowLocked(bool show)
	{
		for (int i = 0; i < this.locked.Length; i++)
		{
			this.locked[i].SetActive(show);
		}
	}

	// Token: 0x06004B61 RID: 19297 RVA: 0x001849AC File Offset: 0x00182BAC
	private void ShowUnlocked(bool show)
	{
		for (int i = 0; i < this.unlocked.Length; i++)
		{
			this.unlocked[i].SetActive(show);
		}
	}

	// Token: 0x06004B62 RID: 19298 RVA: 0x001849E0 File Offset: 0x00182BE0
	private void loadMajordomoModel()
	{
		if (this.scene == null)
		{
			this.scene = UIScene.LoadScene(false);
			this.scene.PlaceBehindNewUI();
			CharacterModel model = CharacterCatalog.Instance.GetModel("NPC/Opportunity/Majordomo");
			this.scene.InitializeCharacter(model, false);
			this.scene.SetLocator(this.locatorWidget);
			SkinnedMeshRenderer componentInChildren = this.scene.portraitController.GetComponentInChildren<SkinnedMeshRenderer>();
			this.holoMaterial = componentInChildren.material;
			this.holoMaterial.shader = this.holoshader;
		}
		Window window = UIUtils.FindParentWindow(base.gameObject);
		if (window != null && UIWindowingSystem.Instance != null)
		{
			this.scene.Show(window == UIWindowingSystem.Instance.Topmost);
		}
	}

	// Token: 0x06004B63 RID: 19299 RVA: 0x00184AAC File Offset: 0x00182CAC
	private void OnPageChanged(int page)
	{
		this._dialogueBubbleTween.ResetToBeginning();
		if (page == 0 && this.paginatedCounter.NumPages > 1)
		{
			this._dialogueBubbleTween.PlayForward();
		}
		else if (this._wasTweenInitialized)
		{
			this._dialogueBubbleTween.PlayReverse();
		}
		else
		{
			this._wasTweenInitialized = true;
		}
	}

	// Token: 0x06004B64 RID: 19300 RVA: 0x00184B10 File Offset: 0x00182D10
	private void OnDestroy()
	{
		if (this.scene != null)
		{
			this.scene.Destroy();
			if (this.holoMaterial != null)
			{
				UnityEngine.Object.Destroy(this.holoMaterial);
			}
		}
	}

	// Token: 0x06004B65 RID: 19301 RVA: 0x00184B58 File Offset: 0x00182D58
	private void OnEnable()
	{
		if (this.scene != null)
		{
			this.scene.Show();
		}
		this.majordomoBackground.SetActive(true);
	}

	// Token: 0x06004B66 RID: 19302 RVA: 0x00184B90 File Offset: 0x00182D90
	private void OnDisable()
	{
		if (this.scene != null)
		{
			this.scene.Hide();
		}
		this.majordomoBackground.SetActive(false);
	}

	// Token: 0x06004B67 RID: 19303 RVA: 0x00184BC8 File Offset: 0x00182DC8
	private GuildData.eMajordomoState GetMajordomoState()
	{
		if (this._manager != null)
		{
			return this._manager.GetMajordomoState();
		}
		return GuildData.eMajordomoState.Available;
	}

	// Token: 0x06004B68 RID: 19304 RVA: 0x00184BE4 File Offset: 0x00182DE4
	private string GetFocusStarsystem()
	{
		if (this._manager != null)
		{
			string currentOrNextMajordomoTargetId = this._manager.getCurrentOrNextMajordomoTargetId();
			FusionSectorRoot sectorRoot = SectorMapHelper.GetSectorRoot();
			if (sectorRoot == null)
			{
				Debug.LogError("Could not fetch sector root. Error populating data");
			}
			if (sectorRoot.StarSystemsById.ContainsKey(currentOrNextMajordomoTargetId))
			{
				return sectorRoot.StarSystemsById[currentOrNextMajordomoTargetId].DisplayName.ToString().ToUpper();
			}
		}
		return "UNKNOWN";
	}

	// Token: 0x06004B69 RID: 19305 RVA: 0x00184C50 File Offset: 0x00182E50
	private string GetMajordomoName()
	{
		if (this._manager != null && this._manager.CurrentGuild != null)
		{
			return this._manager.CurrentGuild.MajordomoName;
		}
		return "STKDRD500";
	}

	// Token: 0x06004B6A RID: 19306 RVA: 0x00184C84 File Offset: 0x00182E84
	private int GetUnlockLevel()
	{
		if (this._manager != null && this._manager.Config != null)
		{
			return this._manager.Config.majordomoUnlockLevel;
		}
		return 1;
	}

	// Token: 0x0400503C RID: 20540
	public GameObject[] locked;

	// Token: 0x0400503D RID: 20541
	public GameObject[] unlocked;

	// Token: 0x0400503E RID: 20542
	public GameObject majordomoBackground;

	// Token: 0x0400503F RID: 20543
	public UIWidget locatorWidget;

	// Token: 0x04005040 RID: 20544
	public Shader holoshader;

	// Token: 0x04005041 RID: 20545
	public PaginatedScrollCounter paginatedCounter;

	// Token: 0x04005042 RID: 20546
	public UILabel majordomoLockedLabel;

	// Token: 0x04005043 RID: 20547
	public UILabel majordomoNameLabel;

	// Token: 0x04005044 RID: 20548
	public UILabel majordomoDialogueLabel;

	// Token: 0x04005045 RID: 20549
	public GameObject dialogueBubble;

	// Token: 0x04005046 RID: 20550
	private GuildManager _manager;

	// Token: 0x04005047 RID: 20551
	private Shader _shaderBackup;

	// Token: 0x04005048 RID: 20552
	private Material holoMaterial;

	// Token: 0x04005049 RID: 20553
	private UIScene scene;

	// Token: 0x0400504A RID: 20554
	private UITweenActivator _dialogueBubbleTween;

	// Token: 0x0400504B RID: 20555
	private bool _wasTweenInitialized;
}
