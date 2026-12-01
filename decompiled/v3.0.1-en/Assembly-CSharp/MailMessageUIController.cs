using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A13 RID: 2579
public class MailMessageUIController : MonoBehaviour
{
	// Token: 0x06004E9B RID: 20123 RVA: 0x00194584 File Offset: 0x00192784
	private void Awake()
	{
		this._prizePrefab = (FusionLoader.Load("UIPrefabs/General/UI_GiftRedeem_Container", eFileExtension.PREFAB) as GameObject);
	}

	// Token: 0x06004E9C RID: 20124 RVA: 0x0019459C File Offset: 0x0019279C
	private void OnDestroy()
	{
		Assets.Unload(this._prizePrefab);
	}

	// Token: 0x06004E9D RID: 20125 RVA: 0x001945AC File Offset: 0x001927AC
	private void OnDisable()
	{
		this.RemoveGifts();
	}

	// Token: 0x06004E9E RID: 20126 RVA: 0x001945B4 File Offset: 0x001927B4
	public void SetMessage(MessageData message)
	{
		this.RemoveGifts();
		this._message = message;
		bool flag = message.Prizes != null && message.Prizes.Count > 0;
		this.mailGiftIcon.SetActive(flag);
		if (null != this.mailReadIcon)
		{
			this.mailReadIcon.SetActive(!flag);
		}
		this.subjectName.SetLiteralText(message.Subject);
		if (message.TemplateData != null)
		{
			if (message.TemplateData.ContainsKey("body"))
			{
				this.bodyText.LiteralText = UIUtils.ReplaceUserIDToken(message.TemplateData["body"].ToString());
				this.bodyText.GetComponent<UIWidget>().ResizeCollider();
			}
		}
		else
		{
			DebugSystem.LogWarning("Message " + message.MessageId + "'s TemplateData is Null");
		}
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
		this.bodyImage.gameObject.SetActive(false);
		this.bodyImageBackground.SetActive(false);
		if (message.TemplateData.ContainsKey("imageUrl"))
		{
			string text = UIUtils.ReplaceUserIDToken(message.TemplateData["imageUrl"] as string);
			if (!string.IsNullOrEmpty(text))
			{
				this.bodyImage.LoadMainTexture(text);
				this.bodyImage.gameObject.SetActive(true);
				this.bodyImageBackground.SetActive(true);
			}
		}
		if (message.Prizes != null && message.Prizes.Count > 0)
		{
			foreach (PrizeData prizeData in message.Prizes)
			{
				if (prizeData.Type != PrizeData.PrizeType.Unknown)
				{
					GameObject gameObject = NGUITools.AddChild(this.prizeTable.gameObject, this._prizePrefab);
					GiftRedeemerUIController component = gameObject.GetComponent<GiftRedeemerUIController>();
					component.SetRedeemer(prizeData);
					this._gifts.Add(component);
				}
			}
			this.prizeTable.repositionNow = true;
		}
		this.UpdateDeleteBtn();
	}

	// Token: 0x06004E9F RID: 20127 RVA: 0x00194858 File Offset: 0x00192A58
	public void UpdateDeleteBtn()
	{
		bool deleteBtn = true;
		if (this._message.Prizes != null && this._message.Prizes.Count > 0)
		{
			foreach (PrizeData prizeData in this._message.Prizes)
			{
				if (prizeData.Type != PrizeData.PrizeType.Unknown && !prizeData.IsClaimed)
				{
					deleteBtn = false;
					break;
				}
			}
		}
		MailUIController.instance.SetDeleteBtn(deleteBtn);
	}

	// Token: 0x06004EA0 RID: 20128 RVA: 0x0019490C File Offset: 0x00192B0C
	private void RemoveGifts()
	{
		Transform transform = new GameObject("temp").transform;
		transform.gameObject.SetActive(false);
		for (int i = 0; i < this._gifts.Count; i++)
		{
			this._gifts[i].transform.parent = transform;
			UnityEngine.Object.Destroy(this._gifts[i].gameObject);
		}
		this._gifts.Clear();
		UnityEngine.Object.Destroy(transform.gameObject);
	}

	// Token: 0x040052F4 RID: 21236
	public GameObject mailGiftIcon;

	// Token: 0x040052F5 RID: 21237
	public GameObject mailReadIcon;

	// Token: 0x040052F6 RID: 21238
	public UILabel subjectName;

	// Token: 0x040052F7 RID: 21239
	public UILabel bodyText;

	// Token: 0x040052F8 RID: 21240
	public UILabel timeLabel;

	// Token: 0x040052F9 RID: 21241
	public UITable prizeTable;

	// Token: 0x040052FA RID: 21242
	public UITextureAsync bodyImage;

	// Token: 0x040052FB RID: 21243
	public GameObject bodyImageBackground;

	// Token: 0x040052FC RID: 21244
	public bool canRedeem = true;

	// Token: 0x040052FD RID: 21245
	private GameObject _prizePrefab;

	// Token: 0x040052FE RID: 21246
	private MessageData _message;

	// Token: 0x040052FF RID: 21247
	private List<GiftRedeemerUIController> _gifts = new List<GiftRedeemerUIController>();
}
