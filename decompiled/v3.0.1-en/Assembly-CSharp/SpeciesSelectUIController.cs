using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200061B RID: 1563
public class SpeciesSelectUIController : MonoBehaviour
{
	// Token: 0x140000A7 RID: 167
	// (add) Token: 0x060032BB RID: 12987 RVA: 0x00121348 File Offset: 0x0011F548
	// (remove) Token: 0x060032BC RID: 12988 RVA: 0x00121364 File Offset: 0x0011F564
	public event SpeciesSelectUIController.OnGenderChanged GenderChangedEvent;

	// Token: 0x140000A8 RID: 168
	// (add) Token: 0x060032BD RID: 12989 RVA: 0x00121380 File Offset: 0x0011F580
	// (remove) Token: 0x060032BE RID: 12990 RVA: 0x0012139C File Offset: 0x0011F59C
	public event SpeciesSelectUIController.OnRaceSelected RaceSelectedEvent;

	// Token: 0x060032BF RID: 12991 RVA: 0x001213B8 File Offset: 0x0011F5B8
	private void Awake()
	{
		this.pTweener = base.gameObject.GetComponent<TweenPosition>();
		this.aTweener = base.gameObject.GetComponent<TweenAlpha>();
	}

	// Token: 0x060032C0 RID: 12992 RVA: 0x001213E8 File Offset: 0x0011F5E8
	public void SetGender(eGender gender)
	{
		this._currentSelectedGender = gender;
		if (gender == eGender.Male)
		{
			this.maleBtn.transform.Find("Highlight").gameObject.SetActive(true);
			this.femaleBtn.transform.Find("Highlight").gameObject.SetActive(false);
		}
		else
		{
			this.maleBtn.transform.Find("Highlight").gameObject.SetActive(false);
			this.femaleBtn.transform.Find("Highlight").gameObject.SetActive(true);
		}
	}

	// Token: 0x060032C1 RID: 12993 RVA: 0x00121488 File Offset: 0x0011F688
	private void SetRace(RaceModel race)
	{
		if (this._currentRace == null)
		{
			this.Show();
		}
		this._currentRace = race;
		this.speciesLabel.text = "ID_" + race;
	}

	// Token: 0x060032C2 RID: 12994 RVA: 0x001214CC File Offset: 0x0011F6CC
	public void OnGenderBtnClicked(GameObject clickedBtn)
	{
		string name = clickedBtn.name;
		if (name != null)
		{
			if (SpeciesSelectUIController.<>f__switch$map15 == null)
			{
				SpeciesSelectUIController.<>f__switch$map15 = new Dictionary<string, int>(2)
				{
					{
						"UI_Button_Male",
						0
					},
					{
						"UI_Button_Female",
						1
					}
				};
			}
			int num;
			if (SpeciesSelectUIController.<>f__switch$map15.TryGetValue(name, out num))
			{
				if (num != 0)
				{
					if (num == 1)
					{
						this.SetGender(eGender.Female);
					}
				}
				else
				{
					this.SetGender(eGender.Male);
				}
			}
		}
		if (this.GenderChangedEvent != null)
		{
			this.GenderChangedEvent(this._currentSelectedGender);
		}
	}

	// Token: 0x060032C3 RID: 12995 RVA: 0x00121570 File Offset: 0x0011F770
	public void OnSelectBtnClicked()
	{
		if (this._currentRace == null)
		{
			return;
		}
		if (this.RaceSelectedEvent != null)
		{
			this.RaceSelectedEvent(this._currentRace);
			this.Hide();
		}
	}

	// Token: 0x060032C4 RID: 12996 RVA: 0x001215B4 File Offset: 0x0011F7B4
	private void Show()
	{
		this.aTweener.PlayForward();
		this.pTweener.PlayForward();
	}

	// Token: 0x060032C5 RID: 12997 RVA: 0x001215CC File Offset: 0x0011F7CC
	public void Hide()
	{
		this._currentRace = null;
		this.aTweener.PlayReverse();
		this.pTweener.PlayReverse();
	}

	// Token: 0x060032C6 RID: 12998 RVA: 0x001215EC File Offset: 0x0011F7EC
	public void Move(float target_x_pos, RaceModel race)
	{
		this.targetPosition = target_x_pos;
		this._tmpRace = race;
		this.ifMove = true;
		this.Hide();
	}

	// Token: 0x060032C7 RID: 12999 RVA: 0x0012160C File Offset: 0x0011F80C
	public void OnTweenFinished()
	{
		if (this.ifMove)
		{
			this.ifMove = false;
			this.pTweener.from.x = this.targetPosition;
			this.pTweener.to.x = this.targetPosition;
			this.SetRace(this._tmpRace);
			this.targetPosition = 0f;
		}
	}

	// Token: 0x04003A46 RID: 14918
	public UILabel speciesLabel;

	// Token: 0x04003A47 RID: 14919
	public GameObject maleBtn;

	// Token: 0x04003A48 RID: 14920
	public GameObject femaleBtn;

	// Token: 0x04003A49 RID: 14921
	private TweenPosition pTweener;

	// Token: 0x04003A4A RID: 14922
	private TweenAlpha aTweener;

	// Token: 0x04003A4B RID: 14923
	private RaceModel _currentRace;

	// Token: 0x04003A4C RID: 14924
	private eGender _currentSelectedGender = eGender.Female;

	// Token: 0x04003A4D RID: 14925
	private bool ifMove;

	// Token: 0x04003A4E RID: 14926
	private bool triggerMove;

	// Token: 0x04003A4F RID: 14927
	private float targetPosition;

	// Token: 0x04003A50 RID: 14928
	private RaceModel _tmpRace;

	// Token: 0x02000B9F RID: 2975
	// (Invoke) Token: 0x060059B8 RID: 22968
	public delegate void OnGenderChanged(eGender gender);

	// Token: 0x02000BA0 RID: 2976
	// (Invoke) Token: 0x060059BC RID: 22972
	public delegate void OnRaceSelected(RaceModel ra);
}
