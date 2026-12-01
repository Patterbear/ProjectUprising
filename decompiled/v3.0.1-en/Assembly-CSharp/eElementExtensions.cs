using System;
using UnityEngine;

// Token: 0x020008CE RID: 2254
public static class eElementExtensions
{
	// Token: 0x06004341 RID: 17217 RVA: 0x00160824 File Offset: 0x0015EA24
	public static string GetSpriteName(this eElement element)
	{
		switch (element)
		{
		case eElement.Explosive:
			return "Icon_Element_Explosive";
		case eElement.Chemical:
			return "Icon_Element_Chemical";
		case eElement.Disruption:
			return "Icon_Element_Disruption";
		case eElement.Toxic:
			return "Icon_Element_Toxic";
		case eElement.Omni:
			return "Icon_Element_Omni";
		default:
			return string.Empty;
		}
	}

	// Token: 0x06004342 RID: 17218 RVA: 0x00160878 File Offset: 0x0015EA78
	public static string GetVFXPath(this eElement element)
	{
		string elementVFXBasePath = GlobalUIData.Instance.elementVFXBasePath;
		switch (element)
		{
		case eElement.Explosive:
			return string.Format("{0}{1}", elementVFXBasePath, "Explosive");
		case eElement.Chemical:
			return string.Format("{0}{1}", elementVFXBasePath, "Chemical");
		case eElement.Disruption:
			return string.Format("{0}{1}", elementVFXBasePath, "Disruption");
		case eElement.Toxic:
			return string.Format("{0}{1}", elementVFXBasePath, "Toxic");
		case eElement.Omni:
			return string.Format("{0}{1}", elementVFXBasePath, "Omni");
		default:
			return string.Empty;
		}
	}

	// Token: 0x06004343 RID: 17219 RVA: 0x00160910 File Offset: 0x0015EB10
	public static Color GetColor(this eElement element)
	{
		switch (element)
		{
		case eElement.Explosive:
			return GlobalUIData.Instance.explosiveElementColor;
		case eElement.Chemical:
			return GlobalUIData.Instance.chemicalElementColor;
		case eElement.Disruption:
			return GlobalUIData.Instance.disruptionElementColor;
		case eElement.Toxic:
			return GlobalUIData.Instance.toxicElementColor;
		case eElement.Omni:
			return GlobalUIData.Instance.omniElementColor;
		case eElement.Kinetic:
			return GlobalUIData.Instance.kineticElementColor;
		case eElement.Energy:
			return GlobalUIData.Instance.energyElementColor;
		}
		return Color.white;
	}

	// Token: 0x06004344 RID: 17220 RVA: 0x001609A8 File Offset: 0x0015EBA8
	public static string GetLocalizedLabelForElement(this eElement element)
	{
		return "ID_ELEMENT_" + element;
	}

	// Token: 0x06004345 RID: 17221 RVA: 0x001609BC File Offset: 0x0015EBBC
	public static string GetLocalizedStringForElement(this eElement element)
	{
		return StringUtils.GetLocalized(element.GetLocalizedLabelForElement());
	}

	// Token: 0x06004346 RID: 17222 RVA: 0x001609CC File Offset: 0x0015EBCC
	public static string GetLocalizedDescriptionForElement(this eElement element)
	{
		return "ID_UI_ELEMENT_DESCRIPTION_" + element;
	}

	// Token: 0x06004347 RID: 17223 RVA: 0x001609E0 File Offset: 0x0015EBE0
	public static eDamageType GetDamageType(this eElement element)
	{
		switch (element)
		{
		case eElement.Explosive:
			return eDamageType.Explosive;
		case eElement.Chemical:
			return eDamageType.Chemical;
		case eElement.Disruption:
			return eDamageType.Disruption;
		case eElement.Toxic:
			return eDamageType.Toxic;
		case eElement.Kinetic:
			return eDamageType.Kinetic;
		case eElement.Energy:
			return eDamageType.Energy;
		}
		return eDamageType.None;
	}

	// Token: 0x06004348 RID: 17224 RVA: 0x00160A34 File Offset: 0x0015EC34
	public static eElement? StrongAgainst(this eElement element)
	{
		switch (element)
		{
		case eElement.Explosive:
			return new eElement?(eElement.Toxic);
		case eElement.Chemical:
			return new eElement?(eElement.Explosive);
		case eElement.Disruption:
			return new eElement?(eElement.Chemical);
		case eElement.Toxic:
			return new eElement?(eElement.Chemical);
		default:
			return null;
		}
	}

	// Token: 0x06004349 RID: 17225 RVA: 0x00160A88 File Offset: 0x0015EC88
	public static eElement? WeakTo(this eElement element)
	{
		switch (element)
		{
		case eElement.Explosive:
			return new eElement?(eElement.Chemical);
		case eElement.Chemical:
			return new eElement?(eElement.Toxic);
		case eElement.Disruption:
			return new eElement?(eElement.Explosive);
		case eElement.Toxic:
			return new eElement?(eElement.Explosive);
		default:
			return null;
		}
	}

	// Token: 0x0600434A RID: 17226 RVA: 0x00160ADC File Offset: 0x0015ECDC
	public static bool IsBaseElement(this eElement element)
	{
		return element == eElement.Disruption || element == eElement.Explosive || element == eElement.Chemical || element == eElement.Toxic || element == eElement.Omni;
	}

	// Token: 0x0600434B RID: 17227 RVA: 0x00160B04 File Offset: 0x0015ED04
	public static void GetSFX(this eElement element, ref FusionAudio.eEvent audioEvent, ref FusionAudio.eEvent audioEventL1)
	{
		switch (element)
		{
		case eElement.Explosive:
			audioEvent = FusionAudio.eEvent.SFX_UI_Inventory_Spirit_Drop_Fire;
			audioEventL1 = FusionAudio.eEvent.SFX_UI_Inventory_Spirit_Drop_FireLayer1;
			break;
		case eElement.Chemical:
			audioEvent = FusionAudio.eEvent.SFX_UI_Inventory_Spirit_Drop_Ice;
			audioEventL1 = FusionAudio.eEvent.SFX_UI_Inventory_Spirit_Drop_IceLayer1;
			break;
		case eElement.Disruption:
			audioEvent = FusionAudio.eEvent.SFX_UI_Inventory_Spirit_Drop_Arcane;
			audioEventL1 = FusionAudio.eEvent.SFX_UI_Inventory_Spirit_Drop_ArcaneLayer1;
			break;
		case eElement.Toxic:
			audioEvent = FusionAudio.eEvent.SFX_UI_Inventory_Spirit_Drop_Nature;
			audioEventL1 = FusionAudio.eEvent.SFX_UI_Inventory_Spirit_Drop_NatureLayer1;
			break;
		}
	}
}
