using System;
using UnityEngine;

// Token: 0x0200094C RID: 2380
public class ConfirmaitonPanelUI : MonoBehaviour
{
	// Token: 0x060047D6 RID: 18390 RVA: 0x00172528 File Offset: 0x00170728
	private void Awake()
	{
		ConfirmaitonPanelUI._instance = this;
		NGUITools.SetActive(this.invitationPanel, false);
	}

	// Token: 0x060047D7 RID: 18391 RVA: 0x0017253C File Offset: 0x0017073C
	public static void ShowInvitationUI(string keyword, bool isLocal, Action<bool> callback)
	{
		if (ConfirmaitonPanelUI._instance != null)
		{
			ConfirmaitonPanelUI._instance.ShowInvitationUIInternal(keyword, isLocal, callback);
		}
	}

	// Token: 0x060047D8 RID: 18392 RVA: 0x0017255C File Offset: 0x0017075C
	private void ShowInvitationUIInternal(string keyword, bool isLeader, Action<bool> callback)
	{
		this._callback = callback;
		if (isLeader)
		{
			this.message.SetFormattedText("ID_UI_CONFIRM_ENTER", new object[]
			{
				keyword
			});
			this.addedString = this.message.text;
			this._acceptBtnLabel.text = "ID_UI_YES";
			this._refuseBtnLabel.text = "ID_UI_CANCEL";
		}
		else
		{
			this.message.SetFormattedText("ID_UI_NOT_PARTY_LEADER", new object[]
			{
				keyword
			});
			this.addedString = this.message.text;
			this._acceptBtnLabel.text = "ID_UI_LEAVE_PARTY";
			this._refuseBtnLabel.text = "ID_UI_CANCEL";
		}
		NGUITools.SetActive(this.invitationPanel, true);
	}

	// Token: 0x060047D9 RID: 18393 RVA: 0x00172620 File Offset: 0x00170820
	private void OnInvitationAccept()
	{
		if (this._callback != null)
		{
			this._callback(true);
		}
		this.Close();
	}

	// Token: 0x060047DA RID: 18394 RVA: 0x00172640 File Offset: 0x00170840
	private void OnInvitationRefuse()
	{
		if (this._callback != null)
		{
			this._callback(false);
		}
		this.Close();
	}

	// Token: 0x060047DB RID: 18395 RVA: 0x00172660 File Offset: 0x00170860
	private void Close()
	{
		NGUITools.SetActive(this.invitationPanel, false);
		this.message.SetLiteralText(this.message.text.Remove(0, this.addedString.Length));
	}

	// Token: 0x060047DC RID: 18396 RVA: 0x001726A0 File Offset: 0x001708A0
	private void OnCloseClick()
	{
		this.Close();
	}

	// Token: 0x04004D1D RID: 19741
	public GameObject invitationPanel;

	// Token: 0x04004D1E RID: 19742
	public UILabel message;

	// Token: 0x04004D1F RID: 19743
	public UILabel _acceptBtnLabel;

	// Token: 0x04004D20 RID: 19744
	public UILabel _refuseBtnLabel;

	// Token: 0x04004D21 RID: 19745
	private Action<bool> _callback;

	// Token: 0x04004D22 RID: 19746
	private string addedString = string.Empty;

	// Token: 0x04004D23 RID: 19747
	private static ConfirmaitonPanelUI _instance;
}
