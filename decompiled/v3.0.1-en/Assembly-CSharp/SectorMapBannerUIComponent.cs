using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x020007AF RID: 1967
public abstract class SectorMapBannerUIComponent<T> : MonoBehaviour where T : MapElementBase
{
	// Token: 0x1700079B RID: 1947
	// (get) Token: 0x0600391D RID: 14621 RVA: 0x0014288C File Offset: 0x00140A8C
	public T MapElement
	{
		get
		{
			return this._mapElement;
		}
	}

	// Token: 0x0600391E RID: 14622 RVA: 0x00142894 File Offset: 0x00140A94
	public virtual void SetMapElement(T mapElementBase)
	{
		this._mapElement = mapElementBase;
		if (this.displayNameLabel != null)
		{
			this.displayNameLabel.LiteralText = this._mapElement.DisplayName;
		}
		SectorMapContentDescriptor content = SectorMapHelper.GetContent(mapElementBase);
		this.SetupSprite(this.nonBattleIcon, new Func<SectorMapIcon>(content.GetNonBattleIcon));
		this.SetupSprite(this.battleIcon, new Func<SectorMapIcon>(content.GetBattleIcon));
		this.SetupSprite(this.forceIcon1, new Func<SectorMapIcon>(content.GetForceIcon_1));
		this.SetupSprite(this.forceIcon2, new Func<SectorMapIcon>(content.GetForceIcon_2));
		this.isSectorBattle = (content.hasBattleMission || content.hasBattleOpportunity);
		this.Reposition();
	}

	// Token: 0x0600391F RID: 14623 RVA: 0x00142964 File Offset: 0x00140B64
	private void SetupSprite(UISprite icon, Func<SectorMapIcon> getIconFunc)
	{
		if (icon != null)
		{
			SectorMapIcon sectorMapIcon = getIconFunc();
			if (sectorMapIcon.IsValid)
			{
				icon.spriteName = sectorMapIcon.icon;
				icon.color = sectorMapIcon.color;
				icon.gameObject.SetActive(true);
				if (sectorMapIcon.icon == SectorMapIcon.CartelOpportunityIcon.icon)
				{
					UISprite[] componentsInChildren = base.GetComponentsInChildren<UISprite>();
					foreach (UISprite uisprite in componentsInChildren)
					{
						uisprite.depth += 2;
					}
				}
			}
			else
			{
				icon.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06003920 RID: 14624
	public abstract void OnClick();

	// Token: 0x06003921 RID: 14625
	public abstract void Reposition();

	// Token: 0x06003922 RID: 14626 RVA: 0x00142A1C File Offset: 0x00140C1C
	public bool IsOnLeft()
	{
		return base.transform.localPosition.x <= 0f;
	}

	// Token: 0x04004254 RID: 16980
	public UILabel displayNameLabel;

	// Token: 0x04004255 RID: 16981
	public UISprite nonBattleIcon;

	// Token: 0x04004256 RID: 16982
	public UISprite battleIcon;

	// Token: 0x04004257 RID: 16983
	public UISprite forceIcon1;

	// Token: 0x04004258 RID: 16984
	public UISprite forceIcon2;

	// Token: 0x04004259 RID: 16985
	public bool isSectorBattle;

	// Token: 0x0400425A RID: 16986
	protected T _mapElement;
}
