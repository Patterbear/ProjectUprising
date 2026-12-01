using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A47 RID: 2631
public class PlayerIconLogic : MonoBehaviour
{
	// Token: 0x17000CFC RID: 3324
	// (get) Token: 0x06005018 RID: 20504 RVA: 0x0019B774 File Offset: 0x00199974
	private UITextureAsync playerIconTexture
	{
		get
		{
			if (this._playerIconTexture == null)
			{
				this._playerIconTexture = base.gameObject.GetComponent<UITextureAsync>();
			}
			return this._playerIconTexture;
		}
	}

	// Token: 0x06005019 RID: 20505 RVA: 0x0019B7AC File Offset: 0x001999AC
	private void Start()
	{
		this.RefreshPlayerPortrait();
		EventManager.instance.AddListener<PlayerPortraitChangedEvent>(new EventManager.EventDelegate<PlayerPortraitChangedEvent>(this.OnPlayerPortraitChanged), 0);
	}

	// Token: 0x0600501A RID: 20506 RVA: 0x0019B7CC File Offset: 0x001999CC
	private void OnDestroy()
	{
		EventManager.instance.RemoveListener<PlayerPortraitChangedEvent>(new EventManager.EventDelegate<PlayerPortraitChangedEvent>(this.OnPlayerPortraitChanged));
	}

	// Token: 0x0600501B RID: 20507 RVA: 0x0019B7E4 File Offset: 0x001999E4
	private void OnEnable()
	{
		this.RefreshPlayerPortrait();
	}

	// Token: 0x0600501C RID: 20508 RVA: 0x0019B7EC File Offset: 0x001999EC
	private void OnPlayerPortraitChanged(PlayerPortraitChangedEvent evt)
	{
		if (evt.PlayerID == this._playerId)
		{
			this.RefreshPlayerPortrait();
		}
	}

	// Token: 0x0600501D RID: 20509 RVA: 0x0019B80C File Offset: 0x00199A0C
	private void RefreshPlayerPortrait()
	{
		if (this._playerId == null || !this._playerId.Valid)
		{
			this._playerId = Hub.Instance.LoginManager.LocalUserId;
		}
		SocialManager socialManager = Hub.Instance.GetManager("SocialManager") as SocialManager;
		if (socialManager != null)
		{
			string playerImageUrl = socialManager.GetPlayerImageUrl(this._playerId);
			this.playerIconTexture.LoadMainTexture(playerImageUrl);
		}
	}

	// Token: 0x0600501E RID: 20510 RVA: 0x0019B884 File Offset: 0x00199A84
	public void SetPlayerID(Id playerID)
	{
		this._playerId = playerID;
		this.RefreshPlayerPortrait();
	}

	// Token: 0x0600501F RID: 20511 RVA: 0x0019B894 File Offset: 0x00199A94
	public void SetColor(Color c)
	{
		this.playerIconTexture.color = c;
	}

	// Token: 0x06005020 RID: 20512 RVA: 0x0019B8A4 File Offset: 0x00199AA4
	public void SetAlpha(float alpha)
	{
		this.playerIconTexture.color = new Color(1f, 1f, 1f, alpha);
	}

	// Token: 0x040054AF RID: 21679
	private Id _playerId;

	// Token: 0x040054B0 RID: 21680
	private UITextureAsync _playerIconTexture;
}
