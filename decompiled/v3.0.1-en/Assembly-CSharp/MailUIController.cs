using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A14 RID: 2580
public class MailUIController : FusionScreenUI
{
	// Token: 0x17000CCC RID: 3276
	// (get) Token: 0x06004EA2 RID: 20130 RVA: 0x0019499C File Offset: 0x00192B9C
	public MailUIController.eMailMode CurrentMode
	{
		get
		{
			return this._currentMode;
		}
	}

	// Token: 0x06004EA3 RID: 20131 RVA: 0x001949A4 File Offset: 0x00192BA4
	private void Awake()
	{
		MailUIController.instance = this;
		this._mailObjList = new List<GameObject>();
		this._listedMailPrefab = Assets.Load<GameObject>("UIPrefabs/General/UI_ListedMailMessage_Container");
		this._messageManager = Hub.Instance.GetManager<FusionMessageManager>();
	}

	// Token: 0x06004EA4 RID: 20132 RVA: 0x001949D8 File Offset: 0x00192BD8
	protected override void OnDestroy()
	{
		base.OnDestroy();
		this.ClearMailList();
		Assets.Unload(this._listedMailPrefab);
	}

	// Token: 0x06004EA5 RID: 20133 RVA: 0x001949F4 File Offset: 0x00192BF4
	public override bool TakeBackButtonAction()
	{
		if (this.CurrentMode != MailUIController.eMailMode.MailListMode)
		{
			this.OnBackBtnClick();
			return true;
		}
		return false;
	}

	// Token: 0x06004EA6 RID: 20134 RVA: 0x00194A0C File Offset: 0x00192C0C
	private void Start()
	{
		this.messageNumLabel.text = string.Empty;
		this.editBtn.SetActive(false);
		this.SetMailListMode(0);
	}

	// Token: 0x06004EA7 RID: 20135 RVA: 0x00194A34 File Offset: 0x00192C34
	public void SetMailListMode(int page)
	{
		this.RequestPage(page, delegate(bool result)
		{
			if (!result)
			{
				return;
			}
			this.SetMode(MailUIController.eMailMode.MailListMode);
		});
	}

	// Token: 0x06004EA8 RID: 20136 RVA: 0x00194A4C File Offset: 0x00192C4C
	public void SetReadMode(MessageHeaderEntryData message)
	{
		int num = this._currentPageIndex * 10 + this._headersData.Headers.FindIndex((MessageHeaderEntryData x) => x == message);
		if (num >= 0)
		{
			this.SetReadMode(num);
		}
	}

	// Token: 0x06004EA9 RID: 20137 RVA: 0x00194A9C File Offset: 0x00192C9C
	public void SetReadMode(int mailIndex)
	{
		this.RequestMessage(mailIndex, delegate(MessageData message)
		{
			if (message == null)
			{
				return;
			}
			this._currentMessageIndex = mailIndex;
			this.SetMode(MailUIController.eMailMode.ReadMode);
			message.IsRead = true;
			EventManager.instance.Raise(new MailReadEvent());
			this.messageController.SetMessage(message);
		});
	}

	// Token: 0x06004EAA RID: 20138 RVA: 0x00194AD8 File Offset: 0x00192CD8
	private void SetAvailableUI()
	{
		this.messageListGrid.gameObject.SetActive(this._currentMode == MailUIController.eMailMode.MailListMode || this._currentMode == MailUIController.eMailMode.EditMode);
		this.titleLabel.text = ((this._currentMode != MailUIController.eMailMode.ReadMode) ? "ID_UI_MAIL_INBOX" : "ID_UI_MESSAGE");
		this.cancelBtn.SetActive(this._currentMode == MailUIController.eMailMode.EditMode);
		this.deleteBtn.SetActive(this._currentMode == MailUIController.eMailMode.ReadMode || this._currentMode == MailUIController.eMailMode.EditMode);
		this.backBtn.SetActive(this._currentMode == MailUIController.eMailMode.ReadMode);
		this.frameWithBackButton.SetActive(this._currentMode == MailUIController.eMailMode.ReadMode);
		this.frameWithoutBackButton.SetActive(this._currentMode != MailUIController.eMailMode.ReadMode);
		this.checkBoxContainer.SetActive(this._currentMode == MailUIController.eMailMode.EditMode);
		this.pageMailListContainer.SetActive(this._currentMode == MailUIController.eMailMode.MailListMode);
		this.pageMessageContainer.SetActive(this._currentMode == MailUIController.eMailMode.ReadMode);
		this.messageController.gameObject.SetActive(this._currentMode == MailUIController.eMailMode.ReadMode);
		bool flag = this.deleteBtn.activeSelf || this.cancelBtn.activeSelf;
		foreach (GameObject gameObject in this.hideWhenButtonsActive)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(!flag);
			}
		}
	}

	// Token: 0x06004EAB RID: 20139 RVA: 0x00194C54 File Offset: 0x00192E54
	private void UpdateMessageNumLabel()
	{
		if (this._headersData == null)
		{
			UnityEngine.Debug.LogError("Mail UI got no headers");
			this.messageNumLabel.SetFormattedText("ID_UI_LIST_INDEX", new object[]
			{
				0,
				0
			});
			return;
		}
		if (this._currentMode == MailUIController.eMailMode.ReadMode)
		{
			this.messageNumLabel.SetFormattedText("ID_UI_LIST_INDEX", new object[]
			{
				(this._currentMessageIndex + 1).ToString(),
				this._headersData.TotalCount
			});
		}
		else if (this._headersData.TotalCount > 0)
		{
			int num = this._currentPageIndex * 10;
			int num2 = Mathf.Min(num + 10, this._headersData.TotalCount);
			string text = (num + 1 != num2) ? ((num + 1).ToString() + "-" + num2.ToString()) : num2.ToString();
			this.messageNumLabel.SetFormattedText("ID_UI_LIST_INDEX", new object[]
			{
				text,
				this._headersData.TotalCount.ToString()
			});
		}
		else
		{
			this.messageNumLabel.SetFormattedText("ID_UI_LIST_INDEX", new object[]
			{
				0,
				0
			});
		}
	}

	// Token: 0x06004EAC RID: 20140 RVA: 0x00194DB0 File Offset: 0x00192FB0
	private void SetMode(MailUIController.eMailMode mode)
	{
		this._currentMode = mode;
		this.SetAvailableUI();
		switch (this._currentMode)
		{
		case MailUIController.eMailMode.MailListMode:
			this.UpdateMailList();
			this.UpdateMessageNumLabel();
			this.UpdatePageBtn();
			break;
		case MailUIController.eMailMode.ReadMode:
			this.UpdateMessageNumLabel();
			this.UpdatePageBtn();
			break;
		}
		this.Recenter();
	}

	// Token: 0x06004EAD RID: 20141 RVA: 0x00194E18 File Offset: 0x00193018
	private void UpdateMailList()
	{
		this.SetAvailableUI();
		this.ClearMailList();
		this.UpdatePageBtn();
		for (int i = 0; i < 10; i++)
		{
			if (this._headersData.Headers.Count <= i)
			{
				break;
			}
			if (this._headersData.Headers[i] != null)
			{
				GameObject gameObject = NGUITools.AddChild(this.messageListGrid.gameObject, this._listedMailPrefab);
				gameObject.GetComponent<ListedMailUIController>().SetMailPanel(this._headersData.Headers[i]);
				this._mailObjList.Add(gameObject);
			}
		}
		this.messageListGrid.repositionNow = true;
		this.Recenter();
	}

	// Token: 0x06004EAE RID: 20142 RVA: 0x00194ED4 File Offset: 0x001930D4
	private void Recenter()
	{
		this.mailListScrollView.ResetPosition();
	}

	// Token: 0x06004EAF RID: 20143 RVA: 0x00194EE4 File Offset: 0x001930E4
	private void UpdateMailListData()
	{
		this.UpdatePageBtn();
		for (int i = 0; i < this._mailObjList.Count; i++)
		{
			if (i < this._headersData.Headers.Count && this._headersData.Headers[i] != null)
			{
				this._mailObjList[i].SetActive(true);
				this._mailObjList[i].GetComponent<ListedMailUIController>().SetMailPanel(this._headersData.Headers[i]);
			}
			else
			{
				this._mailObjList[i].SetActive(false);
			}
		}
	}

	// Token: 0x06004EB0 RID: 20144 RVA: 0x00194F90 File Offset: 0x00193190
	private void UpdatePageBtn()
	{
		if (this._currentMode == MailUIController.eMailMode.MailListMode)
		{
			int num = UIUtils.CeilOfDivision(this._headersData.TotalCount, 10);
			this.leftBtn.isEnabled = (this._currentPageIndex > 0);
			this.rightBtn.isEnabled = (this._currentPageIndex + 1 < num);
		}
		else if (this._currentMode == MailUIController.eMailMode.ReadMode)
		{
			this.upBtn.isEnabled = (this._currentMessageIndex > 0);
			this.downBtn.isEnabled = (this._currentMessageIndex + 1 < this._headersData.TotalCount);
		}
	}

	// Token: 0x06004EB1 RID: 20145 RVA: 0x0019502C File Offset: 0x0019322C
	private void ClearMailList()
	{
		foreach (GameObject gameObject in this._mailObjList)
		{
			gameObject.name = "zzz";
			UnityEngine.Object.Destroy(gameObject);
		}
		this._mailObjList.Clear();
	}

	// Token: 0x06004EB2 RID: 20146 RVA: 0x001950A8 File Offset: 0x001932A8
	public void SetDeleteBtn(bool canDelete)
	{
		if (this._currentMode == MailUIController.eMailMode.ReadMode)
		{
			this.deleteBtn.GetComponent<UIButton>().isEnabled = canDelete;
			foreach (GameObject gameObject in this.hideWhenButtonsActive)
			{
				if (gameObject != null)
				{
					gameObject.SetActive(!canDelete);
				}
			}
		}
	}

	// Token: 0x06004EB3 RID: 20147 RVA: 0x00195108 File Offset: 0x00193308
	public void OnBackBtnClick()
	{
		this.SetMailListMode(this._currentPageIndex);
	}

	// Token: 0x06004EB4 RID: 20148 RVA: 0x00195118 File Offset: 0x00193318
	public void OnLeftBtnClick()
	{
		this.SetMailListMode(Mathf.Max(0, this._currentPageIndex - 1));
	}

	// Token: 0x06004EB5 RID: 20149 RVA: 0x00195130 File Offset: 0x00193330
	public void OnRightBtnClick()
	{
		if (this._headersData == null)
		{
			UnityEngine.Debug.LogError("Mail UI got no headers");
			return;
		}
		int num = UIUtils.CeilOfDivision(this._headersData.TotalCount, 10);
		this.SetMailListMode(Mathf.Min(num - 1, this._currentPageIndex + 1));
	}

	// Token: 0x06004EB6 RID: 20150 RVA: 0x0019517C File Offset: 0x0019337C
	public void OnUpBtnClick()
	{
		this.SetReadMode(Mathf.Max(0, this._currentMessageIndex - 1));
	}

	// Token: 0x06004EB7 RID: 20151 RVA: 0x00195194 File Offset: 0x00193394
	public void OnDownBtnClick()
	{
		if (this._headersData == null)
		{
			UnityEngine.Debug.LogError("Mail UI got no headers");
			return;
		}
		this.SetReadMode(Mathf.Min(this._headersData.TotalCount - 1, this._currentMessageIndex + 1));
	}

	// Token: 0x06004EB8 RID: 20152 RVA: 0x001951D8 File Offset: 0x001933D8
	public void OnDeleteBtnClick()
	{
		MailUIController.eMailMode currentMode = this._currentMode;
		if (currentMode == MailUIController.eMailMode.ReadMode)
		{
			this.DeleteMail(this._currentMessageIndex, delegate(bool result, bool pageUpdated)
			{
				if (!result)
				{
					return;
				}
				if (this._headersData.TotalCount == ((!pageUpdated) ? 1 : 0))
				{
					this.SetMailListMode(0);
					return;
				}
				int num = this._currentMessageIndex;
				if (this._currentMessageIndex >= this._headersData.TotalCount - ((!pageUpdated) ? 1 : 0))
				{
					num--;
				}
				this.SetReadMode(num);
			});
		}
	}

	// Token: 0x06004EB9 RID: 20153 RVA: 0x00195218 File Offset: 0x00193418
	private void RequestMessage(int mailIndex, System.Action<MessageData> onResult)
	{
		if (onResult == null)
		{
			return;
		}
		SparxAPI.ShowLoadingSpinner();
		this.RequestMessageHeader(mailIndex, delegate(MessageHeaderEntryData header)
		{
			if (header == null)
			{
				SparxAPI.HideLoadingSpinner();
				onResult(null);
			}
			else
			{
				this._messageManager.Read(header.MessageId, header.IsMassMessage, !header.IsRead, delegate(eResponseCode response, MessageData data)
				{
					SparxAPI.HideLoadingSpinner();
					if (this == null)
					{
						return;
					}
					if (response != eResponseCode.Success)
					{
						UnityEngine.Debug.Log(response);
					}
					onResult((response != eResponseCode.Success) ? null : data);
				});
			}
		});
	}

	// Token: 0x06004EBA RID: 20154 RVA: 0x00195260 File Offset: 0x00193460
	private void RequestPage(int pageIndex, System.Action<bool> onResult)
	{
		SparxAPI.ShowLoadingSpinner();
		this._messageManager.GetMessageHeaders(pageIndex * 10, 10, delegate(eResponseCode response, MessageHeadersData headers)
		{
			SparxAPI.HideLoadingSpinner();
			if (this == null)
			{
				return;
			}
			if (response != eResponseCode.Success)
			{
				UnityEngine.Debug.Log(response);
			}
			this._currentPageIndex = pageIndex;
			this._headersData = headers;
			if (onResult != null)
			{
				onResult(response == eResponseCode.Success);
			}
		});
	}

	// Token: 0x06004EBB RID: 20155 RVA: 0x001952B0 File Offset: 0x001934B0
	private void RequestMessageHeader(int mailIndex, System.Action<MessageHeaderEntryData> onResult)
	{
		if (onResult == null)
		{
			return;
		}
		if (mailIndex < 0)
		{
			onResult(null);
		}
		else
		{
			int num = mailIndex / 10;
			int mailOffset = mailIndex % 10;
			if (num != this._currentPageIndex)
			{
				SparxAPI.ShowLoadingSpinner();
				this.RequestPage(num, delegate(bool success)
				{
					SparxAPI.HideLoadingSpinner();
					if (success && this._headersData.Headers.Count > mailOffset)
					{
						onResult(this._headersData.Headers[mailOffset]);
					}
					else
					{
						onResult(null);
					}
				});
			}
			else if (this._headersData.Headers.Count > mailOffset)
			{
				onResult(this._headersData.Headers[mailOffset]);
			}
			else
			{
				onResult(null);
			}
		}
	}

	// Token: 0x06004EBC RID: 20156 RVA: 0x00195390 File Offset: 0x00193590
	private void DeleteMail(int mailIndex, System.Action<bool, bool> onResult)
	{
		if (mailIndex < 0)
		{
			if (onResult != null)
			{
				onResult(false, false);
			}
			return;
		}
		int pageIndex = mailIndex / 10;
		int mailOffset = mailIndex % 10;
		SparxAPI.ShowLoadingSpinner();
		this.RequestMessageHeader(mailIndex, delegate(MessageHeaderEntryData header)
		{
			if (header == null)
			{
				SparxAPI.HideLoadingSpinner();
				if (onResult != null)
				{
					onResult(false, false);
				}
				return;
			}
			this._messageManager.Delete(header.MessageId, header.IsMassMessage, delegate(eResponseCode response)
			{
				if (this == null)
				{
					SparxAPI.HideLoadingSpinner();
					return;
				}
				if (response != eResponseCode.Success)
				{
					SparxAPI.HideLoadingSpinner();
					UnityEngine.Debug.Log(response);
					if (onResult != null)
					{
						onResult(false, false);
					}
					return;
				}
				int pageIndex = (mailOffset != 0 || this._headersData.Headers.Count != 1 || pageIndex <= 0) ? pageIndex : pageIndex--;
				this.RequestPage(pageIndex, delegate(bool result)
				{
					SparxAPI.HideLoadingSpinner();
					if (onResult != null)
					{
						onResult(true, result);
					}
				});
			});
		});
	}

	// Token: 0x04005300 RID: 21248
	private const int MailPerPageNum = 10;

	// Token: 0x04005301 RID: 21249
	public UIGrid messageListGrid;

	// Token: 0x04005302 RID: 21250
	public GameObject messageCountContainer;

	// Token: 0x04005303 RID: 21251
	public GameObject pageMailListContainer;

	// Token: 0x04005304 RID: 21252
	public GameObject checkBoxContainer;

	// Token: 0x04005305 RID: 21253
	public GameObject deleteBtn;

	// Token: 0x04005306 RID: 21254
	public GameObject cancelBtn;

	// Token: 0x04005307 RID: 21255
	public GameObject editBtn;

	// Token: 0x04005308 RID: 21256
	public GameObject[] hideWhenButtonsActive;

	// Token: 0x04005309 RID: 21257
	public UILabel messageNumLabel;

	// Token: 0x0400530A RID: 21258
	public UILabel titleLabel;

	// Token: 0x0400530B RID: 21259
	public MailMessageUIController messageController;

	// Token: 0x0400530C RID: 21260
	public GameObject pageMessageContainer;

	// Token: 0x0400530D RID: 21261
	public GameObject backBtn;

	// Token: 0x0400530E RID: 21262
	public GameObject frameWithBackButton;

	// Token: 0x0400530F RID: 21263
	public GameObject frameWithoutBackButton;

	// Token: 0x04005310 RID: 21264
	public UISprite selectAllIcon;

	// Token: 0x04005311 RID: 21265
	public UIButton leftBtn;

	// Token: 0x04005312 RID: 21266
	public UIButton rightBtn;

	// Token: 0x04005313 RID: 21267
	public UIButton upBtn;

	// Token: 0x04005314 RID: 21268
	public UIButton downBtn;

	// Token: 0x04005315 RID: 21269
	public UIScrollView mailListScrollView;

	// Token: 0x04005316 RID: 21270
	public UIWidget recenterAnchor;

	// Token: 0x04005317 RID: 21271
	public static MailUIController instance;

	// Token: 0x04005318 RID: 21272
	private MailUIController.eMailMode _currentMode;

	// Token: 0x04005319 RID: 21273
	private MessageHeadersData _headersData;

	// Token: 0x0400531A RID: 21274
	private int _currentMessageIndex;

	// Token: 0x0400531B RID: 21275
	private GameObject _listedMailPrefab;

	// Token: 0x0400531C RID: 21276
	private int _currentPageIndex;

	// Token: 0x0400531D RID: 21277
	private List<GameObject> _mailObjList;

	// Token: 0x0400531E RID: 21278
	private FusionMessageManager _messageManager;

	// Token: 0x02000A15 RID: 2581
	public enum eMailMode
	{
		// Token: 0x04005320 RID: 21280
		MailListMode,
		// Token: 0x04005321 RID: 21281
		EditMode,
		// Token: 0x04005322 RID: 21282
		ReadMode
	}
}
