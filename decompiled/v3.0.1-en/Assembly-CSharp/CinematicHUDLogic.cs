using System;
using UnityEngine;

// Token: 0x02000949 RID: 2377
public class CinematicHUDLogic : MonoBehaviour
{
	// Token: 0x060047C7 RID: 18375 RVA: 0x001721FC File Offset: 0x001703FC
	private void OnEnable()
	{
		this._upperBarSprite = new OpaqueScreenHUDLogic.SpriteFader<UISprite>(this.upperBar);
		this._lowerBarSprite = new OpaqueScreenHUDLogic.SpriteFader<UISprite>(this.lowerBar);
	}

	// Token: 0x060047C8 RID: 18376 RVA: 0x0017222C File Offset: 0x0017042C
	private void OnDisable()
	{
	}

	// Token: 0x060047C9 RID: 18377 RVA: 0x00172230 File Offset: 0x00170430
	private void Update()
	{
		this._upperBarSprite.Update();
		this._lowerBarSprite.Update();
	}

	// Token: 0x060047CA RID: 18378 RVA: 0x00172248 File Offset: 0x00170448
	private void OnCinematicEvent(CinematicEvent evt)
	{
		if (evt.GetSwitches().AreLetterBoxBarsRequired())
		{
			if (evt.GetCinematicEventType() == CinematicEvent.CinematicEventType.starting)
			{
				this._upperBarSprite.FadeToOpaque(0.5f);
				this._lowerBarSprite.FadeToOpaque(0.5f);
			}
			else if (evt.GetCinematicEventType() == CinematicEvent.CinematicEventType.ending)
			{
				this._upperBarSprite.FadeToTransparent(0.5f);
				this._lowerBarSprite.FadeToTransparent(0.5f);
			}
		}
	}

	// Token: 0x04004D12 RID: 19730
	public GameObject upperBar;

	// Token: 0x04004D13 RID: 19731
	public GameObject lowerBar;

	// Token: 0x04004D14 RID: 19732
	private OpaqueScreenHUDLogic.SpriteFader<UISprite> _upperBarSprite;

	// Token: 0x04004D15 RID: 19733
	private OpaqueScreenHUDLogic.SpriteFader<UISprite> _lowerBarSprite;
}
