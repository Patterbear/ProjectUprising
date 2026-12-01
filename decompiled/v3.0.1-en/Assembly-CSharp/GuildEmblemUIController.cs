using System;
using UnityEngine;

// Token: 0x020009A7 RID: 2471
public class GuildEmblemUIController : MonoBehaviour
{
	// Token: 0x17000C4F RID: 3151
	// (set) Token: 0x06004AD9 RID: 19161 RVA: 0x00181FAC File Offset: 0x001801AC
	public bool IconVisible
	{
		set
		{
			this.iconSprite.gameObject.SetActive(value);
		}
	}

	// Token: 0x17000C50 RID: 3152
	// (get) Token: 0x06004ADA RID: 19162 RVA: 0x00181FC0 File Offset: 0x001801C0
	// (set) Token: 0x06004ADB RID: 19163 RVA: 0x00181FD0 File Offset: 0x001801D0
	public GuildEmblemElementModel Shield
	{
		get
		{
			return this._emblem.shield;
		}
		set
		{
			this._emblem.shield = value;
			if (this._emblem.shield != null)
			{
				this.shieldSprite.LoadMainTexture((!this.useSmallTextures) ? this._emblem.shield.sprite.fileName : this._emblem.shield.SmallSprite);
			}
		}
	}

	// Token: 0x17000C51 RID: 3153
	// (get) Token: 0x06004ADC RID: 19164 RVA: 0x00182040 File Offset: 0x00180240
	// (set) Token: 0x06004ADD RID: 19165 RVA: 0x00182050 File Offset: 0x00180250
	public GuildEmblemElementModel Icon
	{
		get
		{
			return this._emblem.icon;
		}
		set
		{
			this._emblem.icon = value;
			if (this._emblem.icon != null)
			{
				this.iconSprite.LoadMainTexture((!this.useSmallTextures) ? this._emblem.icon.sprite.fileName : this._emblem.icon.SmallSprite);
			}
		}
	}

	// Token: 0x17000C52 RID: 3154
	// (get) Token: 0x06004ADE RID: 19166 RVA: 0x001820C0 File Offset: 0x001802C0
	// (set) Token: 0x06004ADF RID: 19167 RVA: 0x001820D0 File Offset: 0x001802D0
	public GuildEmblemElementModel ShieldColor
	{
		get
		{
			return this._emblem.shieldColor;
		}
		set
		{
			this._emblem.shieldColor = value;
			if (this._emblem.shieldColor != null)
			{
				this.shieldSprite.color = this._emblem.shieldColor.color;
			}
		}
	}

	// Token: 0x17000C53 RID: 3155
	// (get) Token: 0x06004AE0 RID: 19168 RVA: 0x00182110 File Offset: 0x00180310
	// (set) Token: 0x06004AE1 RID: 19169 RVA: 0x00182120 File Offset: 0x00180320
	public GuildEmblemElementModel IconColor
	{
		get
		{
			return this._emblem.iconColor;
		}
		set
		{
			this._emblem.iconColor = value;
			if (this._emblem.iconColor != null)
			{
				this.iconSprite.color = this._emblem.iconColor.color;
			}
		}
	}

	// Token: 0x06004AE2 RID: 19170 RVA: 0x00182160 File Offset: 0x00180360
	public void SetEmblem(GuildEmblem emblem)
	{
		this.SetGuildData(emblem.shield, emblem.icon, emblem.shieldColor, emblem.iconColor);
	}

	// Token: 0x06004AE3 RID: 19171 RVA: 0x00182190 File Offset: 0x00180390
	public void SetGuildData(GuildEmblemElementModel shield, GuildEmblemElementModel icon, GuildEmblemElementModel shieldColor, GuildEmblemElementModel iconColor)
	{
		this.Shield = shield;
		this.Icon = icon;
		this.ShieldColor = shieldColor;
		this.IconColor = iconColor;
	}

	// Token: 0x06004AE4 RID: 19172 RVA: 0x001821BC File Offset: 0x001803BC
	public void SetGuildId(string id)
	{
		this._guildId = id;
	}

	// Token: 0x06004AE5 RID: 19173 RVA: 0x001821C8 File Offset: 0x001803C8
	public void ViewGuild()
	{
		if (this._guildId != null)
		{
			GuildUIController.ShowGuildDetails(this._guildId, false);
		}
	}

	// Token: 0x04004FD8 RID: 20440
	public UITextureAsync shieldSprite;

	// Token: 0x04004FD9 RID: 20441
	public UITextureAsync iconSprite;

	// Token: 0x04004FDA RID: 20442
	public bool useSmallTextures;

	// Token: 0x04004FDB RID: 20443
	private GuildEmblem _emblem;

	// Token: 0x04004FDC RID: 20444
	private string _guildId;
}
