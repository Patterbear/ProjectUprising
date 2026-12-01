using System;
using UnityEngine;

// Token: 0x02000498 RID: 1176
public class SelectablePlayerComponent : Selectable
{
	// Token: 0x0600263E RID: 9790 RVA: 0x000E53CC File Offset: 0x000E35CC
	private void Awake()
	{
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
		EventManager.instance.AddListener<TouchStartEvent>(new EventManager.EventDelegate<TouchStartEvent>(this.OnTouchStart), 0);
		EventManager.instance.AddListener<TapEvent>(new EventManager.EventDelegate<TapEvent>(this.OnTap), 0);
	}

	// Token: 0x0600263F RID: 9791 RVA: 0x000E5420 File Offset: 0x000E3620
	private void OnDisable()
	{
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
		EventManager.instance.RemoveListener<TouchStartEvent>(new EventManager.EventDelegate<TouchStartEvent>(this.OnTouchStart));
		EventManager.instance.RemoveListener<TapEvent>(new EventManager.EventDelegate<TapEvent>(this.OnTap));
		if (this._playerInfoBar != null)
		{
			UnityEngine.Object.Destroy(this._playerInfoBar);
		}
	}

	// Token: 0x06002640 RID: 9792 RVA: 0x000E548C File Offset: 0x000E368C
	private void OnTouchStart(TouchStartEvent e)
	{
		this.OnTouchStartOrTap(e.target);
	}

	// Token: 0x06002641 RID: 9793 RVA: 0x000E549C File Offset: 0x000E369C
	private void OnTap(TapEvent e)
	{
		this.OnTouchStartOrTap(e.target);
	}

	// Token: 0x06002642 RID: 9794 RVA: 0x000E54AC File Offset: 0x000E36AC
	private void OnTouchStartOrTap(Transform target)
	{
		if (target == base.gameObject.transform)
		{
			if (this._playerInfoBar == null)
			{
				this._playerInfoBar = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/GlobalUI_Elements/UI_HeroBar_Container", UIHierarchyHelper.eUIType.HUD_Static, new UIAnchor.Side?(UIAnchor.Side.Bottom), false);
				if (this._playerInfoBar != null)
				{
					TrackedProxyPlayer trackedProxyPlayer = TrackedProxyPlayerManager.Instance.GetTrackedProxyPlayer(this.controller.PlayerInfo.Id);
					this._playerInfoBar.GetComponent<PlayerProxyInfoUI>().Initialize(trackedProxyPlayer, this.controller.PlayerInfo);
					GameEngine.Instance.SetOutlineTarget(base.gameObject, GameEngine.eOutlineColor.Friendly);
				}
			}
		}
		else if (this._playerInfoBar != null)
		{
			UnityEngine.Object.Destroy(this._playerInfoBar);
			this._playerInfoBar = null;
			GameEngine.Instance.SetOutlineTarget(null, GameEngine.eOutlineColor.Friendly);
		}
	}

	// Token: 0x06002643 RID: 9795 RVA: 0x000E558C File Offset: 0x000E378C
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		if (this._playerInfoBar != null)
		{
			evt.Use();
			UnityEngine.Object.Destroy(this._playerInfoBar);
			this._playerInfoBar = null;
			GameEngine.Instance.SetOutlineTarget(null, GameEngine.eOutlineColor.Friendly);
		}
	}

	// Token: 0x040030F5 RID: 12533
	public PlayerProxyController controller;

	// Token: 0x040030F6 RID: 12534
	private GameObject _playerInfoBar;
}
