using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000952 RID: 2386
public class ContextMenuHandler : MonoBehaviour
{
	// Token: 0x17000BED RID: 3053
	// (get) Token: 0x06004816 RID: 18454 RVA: 0x0017377C File Offset: 0x0017197C
	// (set) Token: 0x06004817 RID: 18455 RVA: 0x00173784 File Offset: 0x00171984
	public System.Predicate<ContextMenuButton.eAction> ActionFilter { get; set; }

	// Token: 0x06004818 RID: 18456 RVA: 0x00173790 File Offset: 0x00171990
	private void Awake()
	{
		this._menuPrefab = Assets.Load<GameObject>("UIPrefabs/General/UI_PopUpMenu_Container");
	}

	// Token: 0x06004819 RID: 18457 RVA: 0x001737A4 File Offset: 0x001719A4
	private void OnDestroy()
	{
		Assets.Unload(this._menuPrefab);
	}

	// Token: 0x0600481A RID: 18458 RVA: 0x001737B4 File Offset: 0x001719B4
	public void SetPlayerInfo(ContextMenuController.eContextMenuMode mode, ContextMenuController.PlayerInfo info)
	{
		this._mode = mode;
		this._playerInfo = info;
		this.Refresh();
	}

	// Token: 0x0600481B RID: 18459 RVA: 0x001737CC File Offset: 0x001719CC
	public void OnContextMenuClick()
	{
		if ((ContextMenuController.Current == null || ContextMenuController.Current.IsReady) && null != this._playerInfo.playerId && (this._playerInfo.playerId != Hub.Instance.LoginManager.LocalUserId || this._mode == ContextMenuController.eContextMenuMode.LeaveGuildMenu))
		{
			this.SetBackground(true);
			this._menuObj = UIHierarchyHelper.Instance.LoadAndPlace(this._menuPrefab, UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center));
			if (null == this._menuObj)
			{
				return;
			}
			this._controller = this._menuObj.GetComponent<ContextMenuController>();
			if (null == this._controller)
			{
				return;
			}
			if (this.isVertical)
			{
				this._controller.PointVerticalAt(this.menuPosition.position);
			}
			else
			{
				if (UICamera.currentTouch != null)
				{
					this._previousTouchPos = UICamera.currentTouch.pos;
				}
				Vector3 vector = UICamera.mainCamera.ScreenToWorldPoint(new Vector3(this._previousTouchPos.x, this._previousTouchPos.y, 0f));
				this._controller.PointAt(new Vector3(vector.x, this.menuPosition.position.y, this.menuPosition.position.z));
			}
			this._controller.SetMenu(this._mode, this._playerInfo, this.ActionFilter);
			ContextMenuController controller = this._controller;
			controller.OnClose = (System.Action)Delegate.Combine(controller.OnClose, new System.Action(delegate()
			{
				this.SetBackground(false);
			}));
		}
	}

	// Token: 0x0600481C RID: 18460 RVA: 0x00173984 File Offset: 0x00171B84
	public void SetBackground(bool isSelect)
	{
		if (this.chatBg != null)
		{
			if (this.useSelectionAsSprite)
			{
				this.chatBg.spriteName = ((!isSelect) ? "SWK_BG_ListItems" : "SWK_BG_ListItems");
			}
			else
			{
				this.chatBg.gameObject.SetActive(isSelect);
			}
		}
	}

	// Token: 0x0600481D RID: 18461 RVA: 0x001739E4 File Offset: 0x00171BE4
	private void Refresh()
	{
		if (null != this._controller)
		{
			if (this._controller.IsAtConfirmationStage)
			{
				this._controller.Player = this._playerInfo;
			}
			else
			{
				this._controller.Close();
				this.OnContextMenuClick();
			}
		}
	}

	// Token: 0x04004D5D RID: 19805
	public bool isVertical;

	// Token: 0x04004D5E RID: 19806
	public bool useSelectionAsSprite;

	// Token: 0x04004D5F RID: 19807
	private ContextMenuController.eContextMenuMode _mode;

	// Token: 0x04004D60 RID: 19808
	public UISprite chatBg;

	// Token: 0x04004D61 RID: 19809
	public Transform menuPosition;

	// Token: 0x04004D62 RID: 19810
	public GameObject menuParent;

	// Token: 0x04004D63 RID: 19811
	private ContextMenuController.PlayerInfo _playerInfo;

	// Token: 0x04004D64 RID: 19812
	private GameObject _menuPrefab;

	// Token: 0x04004D65 RID: 19813
	private GameObject _menuObj;

	// Token: 0x04004D66 RID: 19814
	private ContextMenuController _controller;

	// Token: 0x04004D67 RID: 19815
	private Vector2 _previousTouchPos = Vector2.zero;
}
