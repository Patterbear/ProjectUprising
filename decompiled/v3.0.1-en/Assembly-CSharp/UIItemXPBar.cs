using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000772 RID: 1906
public class UIItemXPBar : MonoBehaviour
{
	// Token: 0x060037D9 RID: 14297 RVA: 0x0013B784 File Offset: 0x00139984
	public void SetItem(ItemInstance item)
	{
		this._item = item;
		if (item == null)
		{
			return;
		}
		this.SetPowerUpXP(0L);
		if (item.PowerUpLevel == item.Model.maxPowerUpLevel)
		{
			this.xpSlider.value = 1f;
			this.currentXPLabel.LiteralText = string.Empty;
		}
		else
		{
			float num = (float)item.Model.xpCurve.XPForLevel(item.PowerUpLevel + 1);
			float num2 = (float)item.Model.xpCurve.XPForLevel(item.PowerUpLevel);
			this.xpSlider.value = ((float)item.XP - num2) / (num - num2);
		}
	}

	// Token: 0x060037DA RID: 14298 RVA: 0x0013B830 File Offset: 0x00139A30
	public void SetPowerUpXP(long additionalXP)
	{
		if (additionalXP < 0L)
		{
			additionalXP = 0L;
		}
		long num = additionalXP + this._item.XP;
		int num2 = Mathf.Min(this._item.Model.xpCurve.LevelForXP(num), this._item.Model.maxPowerUpLevel);
		bool flag = num2 == this._item.Model.maxPowerUpLevel;
		long num3 = this._item.Model.xpCurve.XPForLevel(num2);
		long num4 = (!flag) ? (this._item.Model.xpCurve.XPForLevel(num2 + 1) - num3) : (num3 - this._item.Model.xpCurve.XPForLevel(num2 - 1));
		if (this.currentXPLabel != null)
		{
			this.currentXPLabel.LiteralText = (num - num3).ToString();
			this.currentXPLabel.color = ((additionalXP <= 0L) ? GlobalUIData.Instance.whiteTextColor : GlobalUIData.Instance.genericGreen);
		}
		if (this.currentLevelLabel != null && this.maxLevelLabel != null)
		{
			int num5 = Mathf.Min(this._item.Model.xpCurve.LevelForXP(num), this._item.Model.maxPowerUpLevel);
			UIItemXPBar.SetupLevelLabel(this.currentLevelLabel, this.maxLevelLabel, this._item.PowerUpLevel, this._item.Model.maxPowerUpLevel, num5 - this._item.PowerUpLevel);
		}
		if (this.powerUpXPBar != null)
		{
			this.powerUpXPBar.gameObject.SetActive(additionalXP > 0L);
			if (additionalXP > 0L)
			{
				this.powerUpXPBar.fillAmount = ((!flag) ? Mathf.Clamp01((float)(num - num3) / (float)num4) : 1f);
			}
		}
		this.nextLevelXPLabel.LiteralText = "/" + num4.ToString();
	}

	// Token: 0x060037DB RID: 14299 RVA: 0x0013BA40 File Offset: 0x00139C40
	public static void SetupLevelLabel(UILabel currentLevelLabel, UILabel maxLevelLabel, int currentLevel, int maxLevel, int extraLevels = 0)
	{
		if (currentLevel + extraLevels == maxLevel)
		{
			currentLevelLabel.LiteralText = GlobalStringData.GetLocalizedString("ID_UIPREFAB_Maxed", true);
			currentLevelLabel.color = GlobalUIData.Instance.levelTextColor;
			maxLevelLabel.LiteralText = string.Empty;
		}
		else
		{
			currentLevelLabel.LiteralText = string.Format("[{0}]{1}[-]", NGUIText.EncodeColor((extraLevels != 0) ? GlobalUIData.Instance.genericGreen : GlobalUIData.Instance.levelTextColor), currentLevel + extraLevels);
			currentLevelLabel.color = Color.white;
			maxLevelLabel.LiteralText = string.Format("[{0}]/{1}[-]", NGUIText.EncodeColor(GlobalUIData.Instance.genericGrey), maxLevel);
		}
	}

	// Token: 0x060037DC RID: 14300 RVA: 0x0013BAF8 File Offset: 0x00139CF8
	public IEnumerator AnimateBar(ItemInstance toItem, ItemInstance fromItem, float speedUpRate)
	{
		long xp = fromItem.XP;
		long xpNextLevel = toItem.Model.xpCurve.XPForLevel(fromItem.PowerUpLevel + 1);
		long xpLastLevel = fromItem.Model.xpCurve.XPForLevel(fromItem.PowerUpLevel);
		long barLength = xpNextLevel - xpLastLevel;
		float counter = 0f;
		while (xp < toItem.XP && !this._interrupt)
		{
			counter += this.barFillRate * Time.deltaTime * (float)barLength * speedUpRate;
			if (counter >= 1f)
			{
				int diff = Mathf.FloorToInt(counter);
				xp += (long)diff;
				xp = ((xp >= toItem.XP) ? toItem.XP : xp);
				this.SetXP((float)(xp - xpLastLevel), (float)barLength);
				counter -= (float)diff;
			}
			yield return null;
		}
		if (this._interrupt)
		{
			this.SetXP((float)(toItem.XP - xpLastLevel), (float)barLength);
			this._interrupt = false;
		}
		yield break;
	}

	// Token: 0x060037DD RID: 14301 RVA: 0x0013BB40 File Offset: 0x00139D40
	public void Pulse()
	{
		GameUtils.PulseUI(this.currentLevelLabel.gameObject, 0.5f);
	}

	// Token: 0x060037DE RID: 14302 RVA: 0x0013BB58 File Offset: 0x00139D58
	public void InterruptAnimation()
	{
		this._interrupt = true;
	}

	// Token: 0x060037DF RID: 14303 RVA: 0x0013BB64 File Offset: 0x00139D64
	private void SetXP(float currentAmount, float totalAmount)
	{
		if (totalAmount == 0f)
		{
			this.xpSlider.value = 1f;
			this.currentXPLabel.LiteralText = string.Empty;
			this.nextLevelXPLabel.LiteralText = string.Empty;
		}
		else
		{
			this.xpSlider.value = currentAmount / totalAmount;
			this.currentXPLabel.LiteralText = Math.Floor((double)currentAmount).ToString();
			this.nextLevelXPLabel.LiteralText = "/" + totalAmount.ToString();
		}
	}

	// Token: 0x040040BF RID: 16575
	public UILabel currentLevelLabel;

	// Token: 0x040040C0 RID: 16576
	public UILabel maxLevelLabel;

	// Token: 0x040040C1 RID: 16577
	public UILabel currentXPLabel;

	// Token: 0x040040C2 RID: 16578
	public UILabel nextLevelXPLabel;

	// Token: 0x040040C3 RID: 16579
	public UISlider xpSlider;

	// Token: 0x040040C4 RID: 16580
	public UISprite powerUpXPBar;

	// Token: 0x040040C5 RID: 16581
	public float barFillRate = 1f;

	// Token: 0x040040C6 RID: 16582
	private ItemInstance _item;

	// Token: 0x040040C7 RID: 16583
	private bool _interrupt;
}
