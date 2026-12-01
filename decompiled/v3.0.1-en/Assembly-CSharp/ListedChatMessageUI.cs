using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000943 RID: 2371
public class ListedChatMessageUI : MonoBehaviour
{
	// Token: 0x17000BE2 RID: 3042
	// (get) Token: 0x060047A6 RID: 18342 RVA: 0x00171A4C File Offset: 0x0016FC4C
	// (set) Token: 0x060047A7 RID: 18343 RVA: 0x00171A54 File Offset: 0x0016FC54
	public GameObject Anchor
	{
		get
		{
			return this._anchor;
		}
		set
		{
			this._anchor = value;
			this.UpdateAnchor();
		}
	}

	// Token: 0x060047A8 RID: 18344 RVA: 0x00171A64 File Offset: 0x0016FC64
	public void OnTextClick()
	{
		if (this.messageModel.announcement)
		{
			string urlAtPosition = this.message.GetUrlAtPosition(UICamera.lastWorldPosition);
			if (!string.IsNullOrEmpty(urlAtPosition))
			{
				if (urlAtPosition == "c")
				{
					base.GetComponent<ContextMenuHandler>().OnContextMenuClick();
				}
				else if (GlobalUIData.Instance.allowArmoryCondition.EvaluateCondition())
				{
					GearModel dataModel = ModelLoader.Instance.GetDataModel<GearModel>(int.Parse(urlAtPosition));
					if (dataModel != null)
					{
						ArmorySetModel mainSet = dataModel.MainSet;
						if (mainSet != null)
						{
							ArmoryMetaSetModel metaSet = mainSet.MetaSet;
							if (metaSet != null)
							{
								UIArmoryDetails.OpenAtMetaSet(metaSet);
								return;
							}
						}
					}
				}
			}
		}
		else
		{
			base.GetComponent<ContextMenuHandler>().OnContextMenuClick();
		}
	}

	// Token: 0x060047A9 RID: 18345 RVA: 0x00171B2C File Offset: 0x0016FD2C
	public void UpdateAnchor()
	{
		this.background.leftAnchor.target = this._anchor.transform;
		this.background.leftAnchor.absolute = 20;
		this.background.rightAnchor.target = this._anchor.transform;
		this.background.rightAnchor.absolute = -20;
		this.background.ResetAnchors();
	}

	// Token: 0x060047AA RID: 18346 RVA: 0x00171BA0 File Offset: 0x0016FDA0
	public void SetMessageInfo(ListedChatMessageModel model)
	{
		this.messageModel = model;
		this.userName.LiteralText = model.userName;
		this.heroName.LiteralText = model.heroName;
		if (model.heroColor != null)
		{
			this.heroName.color = model.heroColor.Value;
		}
		this.heroLevel.LiteralText = model.heroLevel.ToString();
		this.timestamp.LiteralText = model.timestamp;
		ContextMenuController.eContextMenuMode mode = ContextMenuController.eContextMenuMode.GlobalChatMenu;
		switch (ChatTabUI.instance.GetCurrentChannel())
		{
		case eChatChannelType.Global:
			mode = ContextMenuController.eContextMenuMode.GlobalChatMenu;
			break;
		case eChatChannelType.Party:
			mode = ContextMenuController.eContextMenuMode.PartyChatMenu;
			break;
		case eChatChannelType.Private:
			mode = ContextMenuController.eContextMenuMode.PrivateChatMenu;
			break;
		}
		base.gameObject.GetComponent<ContextMenuHandler>().SetPlayerInfo(mode, new ContextMenuController.PlayerInfo(model.playerId, model.userName, model.guildId));
		int value = UIUtils.CeilOfDivision((int)NGUIText.CalculatePrintedSize(model.message).x, this.message.width);
		this.message.supportEncoding = this.messageModel.announcement;
		this.message.height = Mathf.Clamp(value, 2, 10) * this.message.fontSize;
		this.message.LiteralText = model.message;
		if (!string.IsNullOrEmpty(this.messageModel.guildId))
		{
			this.emblem.SetEmblem(this.messageModel.guildEmblem);
			this.emblem.SetGuildId(this.messageModel.guildId);
		}
		else
		{
			this.emblem.gameObject.SetActive(false);
		}
	}

	// Token: 0x04004CF8 RID: 19704
	public UILabel heroName;

	// Token: 0x04004CF9 RID: 19705
	public UILabel heroLevel;

	// Token: 0x04004CFA RID: 19706
	public UILabel userName;

	// Token: 0x04004CFB RID: 19707
	public UILabel timestamp;

	// Token: 0x04004CFC RID: 19708
	public UILabel message;

	// Token: 0x04004CFD RID: 19709
	public UISprite background;

	// Token: 0x04004CFE RID: 19710
	public UISprite selected;

	// Token: 0x04004CFF RID: 19711
	public GuildEmblemUIController emblem;

	// Token: 0x04004D00 RID: 19712
	public ListedChatMessageModel messageModel;

	// Token: 0x04004D01 RID: 19713
	private GameObject _anchor;
}
