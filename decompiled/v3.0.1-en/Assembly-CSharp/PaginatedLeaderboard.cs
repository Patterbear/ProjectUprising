using System;
using UnityEngine;

// Token: 0x02000A41 RID: 2625
public abstract class PaginatedLeaderboard<T> : PaginatedDisplay<T>
{
	// Token: 0x17000CF9 RID: 3321
	// (get) Token: 0x06004FFF RID: 20479 RVA: 0x0019B170 File Offset: 0x00199370
	public override bool ShouldUseLoadingSpinner
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06005000 RID: 20480 RVA: 0x0019B174 File Offset: 0x00199374
	public void GoToMe()
	{
		base.SetCurrentPage(this._myPage, false);
	}

	// Token: 0x06005001 RID: 20481
	protected abstract int GetLocalPlayerRank();

	// Token: 0x06005002 RID: 20482 RVA: 0x0019B184 File Offset: 0x00199384
	protected override void UpdateValues()
	{
		base.UpdateValues();
		if (base.ItemsPerPage > 0)
		{
			int localPlayerRank = this.GetLocalPlayerRank();
			this._myPage = ((localPlayerRank < 0) ? -1 : Mathf.Min(base.MaxPage, localPlayerRank / base.ItemsPerPage));
		}
		if (this.meButton != null)
		{
			this.meButton.isEnabled = (this._myPage >= 0 && base.CurrentPage != this._myPage);
		}
	}

	// Token: 0x06005003 RID: 20483 RVA: 0x0019B20C File Offset: 0x0019940C
	protected override string GetLocalizedErrorString()
	{
		return GlobalStringData.GetLocalizedString("ID_UIPREFAB_LeaderboardEmpty", true);
	}

	// Token: 0x0400549D RID: 21661
	public UIButton meButton;

	// Token: 0x0400549E RID: 21662
	private int _myPage = -1;
}
