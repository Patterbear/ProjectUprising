using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009FB RID: 2555
public class ListedMailUIController : MonoBehaviour
{
	// Token: 0x06004DEA RID: 19946 RVA: 0x00190AA0 File Offset: 0x0018ECA0
	public void SetMailPanel(MessageHeaderEntryData message)
	{
		this._message = message;
		this.mailIconRead.gameObject.SetActive(message.IsRead);
		if (message.IsRead)
		{
			this.mailIconNew.gameObject.SetActive(false);
			this.mailGiftIcon.SetActive(false);
		}
		else
		{
			this.mailIconNew.gameObject.SetActive(!message.HasPrize);
			this.mailGiftIcon.SetActive(message.HasPrize);
		}
		this.subjectName.SetLiteralText(message.Subject);
		DateTime date = message.Date;
		this.timeLabel.SetFormattedText("ID_DATE_TIME", new object[]
		{
			date.Month,
			date.Day,
			date.Year,
			date.ToString("HH"),
			date.ToString("mm"),
			date.ToString("ss")
		});
	}

	// Token: 0x06004DEB RID: 19947 RVA: 0x00190BAC File Offset: 0x0018EDAC
	public void OnMailClick()
	{
		if (MailUIController.instance != null)
		{
			MailUIController.eMailMode currentMode = MailUIController.instance.CurrentMode;
			if (currentMode != MailUIController.eMailMode.MailListMode)
			{
				if (currentMode == MailUIController.eMailMode.EditMode)
				{
					if (!this._message.IsMassMessage)
					{
						this.SetSelectStatus();
					}
				}
			}
			else
			{
				MailUIController.instance.SetReadMode(this._message);
			}
		}
	}

	// Token: 0x06004DEC RID: 19948 RVA: 0x00190C18 File Offset: 0x0018EE18
	public void SetSelectStatus()
	{
		if (this.CheckIfCanEdit())
		{
			this._isSelected = !this._isSelected;
			if (this._isSelected)
			{
				this.checkIcon.enabled = true;
			}
			else
			{
				this.checkIcon.enabled = false;
			}
		}
	}

	// Token: 0x06004DED RID: 19949 RVA: 0x00190C68 File Offset: 0x0018EE68
	public void SetEditStatus(bool isEdit)
	{
		this.checkIcon.enabled = false;
		if (this.CheckIfCanEdit())
		{
			this.checkBoxContainer.SetActive(isEdit);
		}
		if (isEdit)
		{
			this.contentTweener.PlayForward();
		}
		else
		{
			this.contentTweener.PlayReverse();
		}
	}

	// Token: 0x06004DEE RID: 19950 RVA: 0x00190CBC File Offset: 0x0018EEBC
	private bool CheckIfCanEdit()
	{
		return !this._message.IsMassMessage && !this._message.HasPrize;
	}

	// Token: 0x04005241 RID: 21057
	public UISprite mailIconNew;

	// Token: 0x04005242 RID: 21058
	public UISprite mailIconRead;

	// Token: 0x04005243 RID: 21059
	public UISprite mailBg;

	// Token: 0x04005244 RID: 21060
	public GameObject mailGiftIcon;

	// Token: 0x04005245 RID: 21061
	public GameObject checkBoxContainer;

	// Token: 0x04005246 RID: 21062
	public UISprite checkIcon;

	// Token: 0x04005247 RID: 21063
	public UILabel subjectName;

	// Token: 0x04005248 RID: 21064
	public UILabel timeLabel;

	// Token: 0x04005249 RID: 21065
	public TweenPosition contentTweener;

	// Token: 0x0400524A RID: 21066
	private MessageHeaderEntryData _message;

	// Token: 0x0400524B RID: 21067
	private bool _isSelected;
}
