using System;
using UnityEngine;

// Token: 0x02000A70 RID: 2672
public class SpiritMissionWeaknessUIComponent : MonoBehaviour
{
	// Token: 0x17000D19 RID: 3353
	// (get) Token: 0x06005204 RID: 20996 RVA: 0x001A62C8 File Offset: 0x001A44C8
	// (set) Token: 0x06005205 RID: 20997 RVA: 0x001A62D0 File Offset: 0x001A44D0
	public Enum Weakness { get; protected set; }

	// Token: 0x06005206 RID: 20998 RVA: 0x001A62DC File Offset: 0x001A44DC
	public void SetElementWeakness(eElement element)
	{
		this.iconSprite.spriteName = element.GetSpriteName();
		this.Weakness = (this._element = new eElement?(element));
	}

	// Token: 0x06005207 RID: 20999 RVA: 0x001A6314 File Offset: 0x001A4514
	public void SetTypeWeakness(SpiritModel.eType type)
	{
		this.iconSprite.spriteName = SpiritModel.GetTypeIconString(type);
		this.iconSprite.color = SpiritModel.GetAlternativeSpiritTypeColor(type);
		this.Weakness = (this._type = new SpiritModel.eType?(type));
	}

	// Token: 0x06005208 RID: 21000 RVA: 0x001A6360 File Offset: 0x001A4560
	public void SetGenderWeakness(SpiritModel.eGender gender)
	{
		this.Weakness = (this._gender = new SpiritModel.eGender?(gender));
	}

	// Token: 0x06005209 RID: 21001 RVA: 0x001A6388 File Offset: 0x001A4588
	public void SetBackgroundWeakness(SpiritModel.eBackground background)
	{
		this.iconSprite.spriteName = background.GetIcon();
		this.iconSprite.color = Color.white;
		this.Weakness = (this._background = new SpiritModel.eBackground?(background));
	}

	// Token: 0x0600520A RID: 21002 RVA: 0x001A63D0 File Offset: 0x001A45D0
	public bool CheckAgainstSpirit(SpiritInstance spirit)
	{
		eElement? element = this._element;
		if (element != null)
		{
			eElement element2 = spirit.Model.element;
			eElement? element3 = this._element;
			return element2 == element3.Value;
		}
		SpiritModel.eType? type = this._type;
		if (type != null)
		{
			SpiritModel.eType spiritType = spirit.Model.spiritType;
			SpiritModel.eType? type2 = this._type;
			return spiritType == type2.Value;
		}
		SpiritModel.eGender? gender = this._gender;
		if (gender != null)
		{
			SpiritModel.eGender gender2 = spirit.Model.gender;
			SpiritModel.eGender? gender3 = this._gender;
			return gender2 == gender3.Value;
		}
		SpiritModel.eBackground? background = this._background;
		if (background != null)
		{
			SpiritModel.eBackground background2 = spirit.Model.background;
			SpiritModel.eBackground? background3 = this._background;
			return background2 == background3.Value;
		}
		return false;
	}

	// Token: 0x0600520B RID: 21003 RVA: 0x001A64A0 File Offset: 0x001A46A0
	public void SetCountered(bool isCountered)
	{
		this.checkmark.SetActive(isCountered);
	}

	// Token: 0x04005683 RID: 22147
	public UISprite iconSprite;

	// Token: 0x04005684 RID: 22148
	public GameObject checkmark;

	// Token: 0x04005685 RID: 22149
	private eElement? _element;

	// Token: 0x04005686 RID: 22150
	private SpiritModel.eType? _type;

	// Token: 0x04005687 RID: 22151
	private SpiritModel.eGender? _gender;

	// Token: 0x04005688 RID: 22152
	private SpiritModel.eBackground? _background;
}
