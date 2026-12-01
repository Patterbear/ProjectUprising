using System;

// Token: 0x02000716 RID: 1814
public class PhotosensitiveFXToggleEvent : GameEvent
{
	// Token: 0x06003593 RID: 13715 RVA: 0x0012D920 File Offset: 0x0012BB20
	public PhotosensitiveFXToggleEvent(bool fxEnabled)
	{
		this._fxEnabled = fxEnabled;
	}

	// Token: 0x17000742 RID: 1858
	// (get) Token: 0x06003594 RID: 13716 RVA: 0x0012D930 File Offset: 0x0012BB30
	public bool fxEnabled
	{
		get
		{
			return this._fxEnabled;
		}
	}

	// Token: 0x04003D9A RID: 15770
	private bool _fxEnabled;
}
