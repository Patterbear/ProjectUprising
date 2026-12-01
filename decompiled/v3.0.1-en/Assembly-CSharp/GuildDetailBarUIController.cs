using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020009A0 RID: 2464
public class GuildDetailBarUIController : MonoBehaviour
{
	// Token: 0x06004AA5 RID: 19109 RVA: 0x00180AE8 File Offset: 0x0017ECE8
	private void Awake()
	{
		Hub.Instance.GetManager<GuildManager>().GetConfig(delegate(eResponseCode err, GuildConfigData data)
		{
			if (err == eResponseCode.Success)
			{
				this._guildConfig = data;
			}
		});
	}

	// Token: 0x06004AA6 RID: 19110 RVA: 0x00180B08 File Offset: 0x0017ED08
	public void SetData(GuildData data)
	{
		this._data = data;
		this.Refresh();
		GuildManager manager = Hub.Instance.GetManager<GuildManager>();
		if (data == manager.CurrentGuild)
		{
			GuildManager guildManager = manager;
			guildManager.OnGuildInfoUpdate = (EB.Action<GuildData>)Delegate.Combine(guildManager.OnGuildInfoUpdate, new EB.Action<GuildData>(this.UpdateData));
		}
	}

	// Token: 0x06004AA7 RID: 19111 RVA: 0x00180B5C File Offset: 0x0017ED5C
	private void UpdateData(GuildData data)
	{
		this._data = data;
		this.Refresh();
	}

	// Token: 0x06004AA8 RID: 19112 RVA: 0x00180B6C File Offset: 0x0017ED6C
	private void OnDestroy()
	{
		GuildManager manager = Hub.Instance.GetManager<GuildManager>();
		manager.OnGuildInfoUpdate = (EB.Action<GuildData>)Delegate.Remove(manager.OnGuildInfoUpdate, new EB.Action<GuildData>(this.UpdateData));
	}

	// Token: 0x06004AA9 RID: 19113 RVA: 0x00180B9C File Offset: 0x0017ED9C
	private void Refresh()
	{
		if (this._data == null)
		{
			return;
		}
		if (this.nameLabel != null)
		{
			this.nameLabel.LiteralText = this._data.Name;
		}
		if (this.rankLabel != null)
		{
			this.rankLabel.LiteralText = this._data.Rank.ToString();
		}
		if (this.membersLabel != null && this._guildConfig != null)
		{
			this.membersLabel.SetFormattedText("ID_UI_AMT_OF_AMT", new object[]
			{
				this._data.MemberCount.ToString(),
				this._guildConfig.MemberLimit
			});
		}
		if (this.descriptionLabel != null)
		{
			this.descriptionLabel.LiteralText = this._data.Description;
		}
		string empty = string.Empty;
		float value = 1f;
		GuildUIController.GetXPSliderData(this._data, out value, out empty);
		if (this.xpSlider != null)
		{
			this.xpSlider.value = value;
		}
		if (this.xpLabel != null)
		{
			this.xpLabel.LiteralText = empty;
		}
		if (this.emblem != null && this._data.Emblem != null)
		{
			this.emblem.SetEmblem(new GuildEmblem(this._data.Emblem));
		}
	}

	// Token: 0x04004FA0 RID: 20384
	public UILabel nameLabel;

	// Token: 0x04004FA1 RID: 20385
	public UILabel rankLabel;

	// Token: 0x04004FA2 RID: 20386
	public UILabel membersLabel;

	// Token: 0x04004FA3 RID: 20387
	public UILabel powerLabel;

	// Token: 0x04004FA4 RID: 20388
	public UILabel descriptionLabel;

	// Token: 0x04004FA5 RID: 20389
	public UISlider xpSlider;

	// Token: 0x04004FA6 RID: 20390
	public UILabel xpLabel;

	// Token: 0x04004FA7 RID: 20391
	public GuildEmblemUIController emblem;

	// Token: 0x04004FA8 RID: 20392
	private GuildData _data;

	// Token: 0x04004FA9 RID: 20393
	private GuildConfigData _guildConfig;
}
