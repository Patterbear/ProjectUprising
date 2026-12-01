using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000940 RID: 2368
public class ChatTargetPanelUI : MonoBehaviour
{
	// Token: 0x17000BDF RID: 3039
	// (get) Token: 0x0600478D RID: 18317 RVA: 0x001712F8 File Offset: 0x0016F4F8
	private bool IsAtBottom
	{
		get
		{
			if (this.scrollViewPanel == null)
			{
				return false;
			}
			SpringPanel component = this.scrollViewPanel.GetComponent<SpringPanel>();
			return (!(component != null) || this.scrollViewPanel.transform.localPosition.y > -1000f) && this.scrollViewPanel.transform.localPosition.y >= ((!(component == null)) ? component.target.y : this.startPosition.y) - 100f;
		}
	}

	// Token: 0x17000BE0 RID: 3040
	// (get) Token: 0x0600478E RID: 18318 RVA: 0x001713A0 File Offset: 0x0016F5A0
	public int MessageCount
	{
		get
		{
			return this._totalCount;
		}
	}

	// Token: 0x0600478F RID: 18319 RVA: 0x001713A8 File Offset: 0x0016F5A8
	public void AddMessage(GameObject messageGO)
	{
		if (messageGO == null)
		{
			return;
		}
		this._totalCount++;
		GameObject gameObject = (this.messages.Count != 0) ? this.messages[this.messages.Count - 1] : null;
		float y = (!(gameObject == null)) ? gameObject.transform.localPosition.y : ((float)this.MessageCount * 10f);
		this.messages.Add(messageGO);
		messageGO.transform.parent = this.contentsTable.transform;
		messageGO.transform.localPosition = new Vector3(messageGO.transform.localPosition.x, y, messageGO.transform.localPosition.z);
		messageGO.name = messageGO.name.Insert(0, this.MessageCount.ToString() + "_");
		ListedChatMessageUI component = messageGO.GetComponent<ListedChatMessageUI>();
		if (component != null)
		{
			component.Anchor = this.scrollViewPanel.gameObject;
		}
		ListedChatTitleBarUI component2 = messageGO.GetComponent<ListedChatTitleBarUI>();
		if (component2 != null)
		{
			component2.Anchor = this.scrollViewPanel.gameObject;
		}
		ContextMenuHandler component3 = messageGO.GetComponent<ContextMenuHandler>();
		if (component3)
		{
			component3.menuParent = base.gameObject;
		}
		if (this.messages.Count > 30)
		{
			GameObject obj = this.messages[0];
			UnityEngine.Object.Destroy(obj);
			this.messages.RemoveAt(0);
		}
		this.RefreshElements();
		if (!this._isDisabled)
		{
			base.StartCoroutine(this.WaitForReposition(false));
		}
	}

	// Token: 0x06004790 RID: 18320 RVA: 0x00171574 File Offset: 0x0016F774
	public void SetActive(bool active)
	{
		NGUITools.SetActive(base.gameObject, active);
	}

	// Token: 0x06004791 RID: 18321 RVA: 0x00171584 File Offset: 0x0016F784
	public void OnTweenEnded()
	{
		if (base.gameObject.activeInHierarchy)
		{
			base.StartCoroutine(this.WaitForReposition(false));
		}
	}

	// Token: 0x06004792 RID: 18322 RVA: 0x001715B0 File Offset: 0x0016F7B0
	public void SetChatChannel(ChatChannel channel)
	{
		this.chatChannel = channel;
		this.RefreshElements();
	}

	// Token: 0x06004793 RID: 18323 RVA: 0x001715C0 File Offset: 0x0016F7C0
	public void RemoveMessagesFrom(Id id)
	{
		foreach (object obj in this.contentsTable.transform)
		{
			Transform transform = (Transform)obj;
			ListedChatMessageUI component = transform.GetComponent<ListedChatMessageUI>();
			if (component != null && component.messageModel.playerId == id)
			{
				UnityEngine.Object.Destroy(transform.gameObject);
			}
		}
		if (!this._isDisabled)
		{
			Coroutines.NextFrame(delegate
			{
				if (this == null)
				{
					return;
				}
				base.StartCoroutine(this.WaitForReposition(false));
			});
		}
	}

	// Token: 0x06004794 RID: 18324 RVA: 0x00171680 File Offset: 0x0016F880
	private void UnpauseDelayCheck()
	{
		if (this == null)
		{
			return;
		}
		if (this.IsAtBottom && this.manager.paused)
		{
			this.manager.Unpause();
		}
		this.delayHandler = null;
	}

	// Token: 0x06004795 RID: 18325 RVA: 0x001716C8 File Offset: 0x0016F8C8
	private void Update()
	{
		if (!this.IsAtBottom && !this.manager.paused)
		{
			this.manager.Pause(this.chatChannel.ChannelType);
		}
		else if (this.IsAtBottom && this.manager.paused && this.delayHandler == null)
		{
			this.delayHandler = Coroutines.SetTimeout(new EB.Action(this.UnpauseDelayCheck), 1000);
		}
	}

	// Token: 0x06004796 RID: 18326 RVA: 0x00171750 File Offset: 0x0016F950
	private IEnumerator WaitForReposition(bool needRepositionAfterWait = false)
	{
		this.contentsTable.Reposition();
		yield return null;
		this.scrollViewPanel.widgetsAreStatic = false;
		if (needRepositionAfterWait)
		{
			this.contentsTable.Reposition();
		}
		yield return null;
		yield return new WaitForEndOfFrame();
		this.scrollViewPanel.widgetsAreStatic = true;
		this.scrollViewPanel.alpha = 1f;
		yield break;
	}

	// Token: 0x06004797 RID: 18327 RVA: 0x0017177C File Offset: 0x0016F97C
	private void Awake()
	{
		this.manager = Hub.Instance.GetManager<FusionChatManager>();
	}

	// Token: 0x06004798 RID: 18328 RVA: 0x00171790 File Offset: 0x0016F990
	private void Start()
	{
		this.startPosition = this.scrollViewPanel.transform.localPosition;
	}

	// Token: 0x06004799 RID: 18329 RVA: 0x001717A8 File Offset: 0x0016F9A8
	private void OnEnable()
	{
		this._isDisabled = false;
		this.RefreshElements();
		this.scrollViewPanel.alpha = 0f;
		base.StartCoroutine(this.WaitForReposition(true));
	}

	// Token: 0x0600479A RID: 18330 RVA: 0x001717E0 File Offset: 0x0016F9E0
	public void OnActionButton()
	{
		if (this.chatChannel != null)
		{
			this.chatChannel.OnActionButton();
		}
	}

	// Token: 0x0600479B RID: 18331 RVA: 0x001717F8 File Offset: 0x0016F9F8
	private void OnDisable()
	{
		this.delayHandler = null;
		this._isDisabled = true;
		this.Stop();
	}

	// Token: 0x0600479C RID: 18332 RVA: 0x00171810 File Offset: 0x0016FA10
	private void OnDestroy()
	{
		this.Stop();
	}

	// Token: 0x0600479D RID: 18333 RVA: 0x00171818 File Offset: 0x0016FA18
	private void Stop()
	{
		if (this.delayHandler != null)
		{
			Coroutines.ClearTimeout(this.delayHandler);
		}
	}

	// Token: 0x0600479E RID: 18334 RVA: 0x00171830 File Offset: 0x0016FA30
	private void RefreshElements()
	{
		if (this.chatChannel != null)
		{
			if (this.actionButton != null)
			{
				this.actionButton.gameObject.SetActive(this.chatChannel.IsActionButtonEnabled());
			}
			if (this.infoObj != null)
			{
				this.infoObj.SetActive(this.chatChannel.ShouldShowInfoPanel());
			}
		}
		else if (this.actionButton != null)
		{
			this.actionButton.gameObject.SetActive(false);
		}
	}

	// Token: 0x04004CD8 RID: 19672
	private const int PAUSE_THRESHOLD = 100;

	// Token: 0x04004CD9 RID: 19673
	private const int UNPAUSE_DELAY = 1000;

	// Token: 0x04004CDA RID: 19674
	private const int BOTTOM_SPRING_THRESHOLD = -1000;

	// Token: 0x04004CDB RID: 19675
	public UIPanel scrollViewPanel;

	// Token: 0x04004CDC RID: 19676
	public UITable contentsTable;

	// Token: 0x04004CDD RID: 19677
	public GameObject infoObj;

	// Token: 0x04004CDE RID: 19678
	public UIButton actionButton;

	// Token: 0x04004CDF RID: 19679
	public ChatChannel chatChannel;

	// Token: 0x04004CE0 RID: 19680
	public UISprite background;

	// Token: 0x04004CE1 RID: 19681
	public bool shouldReusePanel;

	// Token: 0x04004CE2 RID: 19682
	private bool _isDisabled = true;

	// Token: 0x04004CE3 RID: 19683
	private GameObject reportMessage;

	// Token: 0x04004CE4 RID: 19684
	private List<GameObject> messages = new List<GameObject>();

	// Token: 0x04004CE5 RID: 19685
	private int _totalCount;

	// Token: 0x04004CE6 RID: 19686
	private object delayHandler;

	// Token: 0x04004CE7 RID: 19687
	public Vector3 startPosition;

	// Token: 0x04004CE8 RID: 19688
	private FusionChatManager manager;
}
