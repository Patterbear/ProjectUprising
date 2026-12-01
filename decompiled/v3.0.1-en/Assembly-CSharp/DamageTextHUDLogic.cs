using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000969 RID: 2409
public class DamageTextHUDLogic : MonoBehaviour
{
	// Token: 0x06004886 RID: 18566 RVA: 0x00175AD0 File Offset: 0x00173CD0
	private void Start()
	{
		this.playerDamageColor = ((!(this.playerDamageColor == new Color32(189, 7, 7, byte.MaxValue))) ? this.playerDamageColor : GlobalUIData.Instance.playerDamageColor);
		this._statsComponent = base.transform.parent.gameObject.GetComponent<StatsComponent>();
		this._statsComponent.onTakeDamage += this.OnTakeDamage;
		this._statsComponent.onHeal += this.OnHeal;
		this._conditionComponent = base.transform.parent.gameObject.GetComponent<ConditionComponent>();
		this._conditionComponent.onImmuneCondition += this.OnImmuneCondition;
		this._conditionComponent.onImmuneDoT += this.OnImmuneDoT;
		this._conditionComponent.onImmuneShove += this.OnImmuneShove;
		this._conditionComponent.onImmunePull += this.OnImmunePull;
		this._conditionComponent.onImmuneBuff += this.OnImmuneBuff;
	}

	// Token: 0x06004887 RID: 18567 RVA: 0x00175BF8 File Offset: 0x00173DF8
	private void OnTakeDamage(DamageComputation damage)
	{
		GameObject y = PlayerManager.LocalPlayerGameObject();
		if ((damage.Attacker == y || base.transform.parent.gameObject == y || damage.Attacker.GetComponent<TrapComponent>() != null) && UserData.DamageTextEnabled)
		{
			float num = damage.FinalAmount;
			if (num < 1f)
			{
				if (num == 0f)
				{
					return;
				}
				num = 1f;
			}
			this.ShowDamage((int)num, this.isPlayer, damage.DidCrit, damage.DidDeflect, damage.WasWeak, damage.WasStrong, false, false, damage.DamageType, null);
		}
	}

	// Token: 0x06004888 RID: 18568 RVA: 0x00175CAC File Offset: 0x00173EAC
	private void OnHeal(float amount)
	{
		if (UserData.DamageTextEnabled)
		{
			int amount2 = (int)amount;
			this.ShowDamage(amount2, this.isPlayer, false, false, false, false, true, false, eDamageType.None, null);
		}
	}

	// Token: 0x06004889 RID: 18569 RVA: 0x00175CDC File Offset: 0x00173EDC
	private void OnImmuneBuff(EffectBuff.eEditorBuffType? buff)
	{
		if (buff == null)
		{
			return;
		}
		string immuneText = string.Empty;
		if (buff != null)
		{
			switch (buff.Value)
			{
			case EffectBuff.eEditorBuffType.Weaken:
				immuneText = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_WEAKEN");
				break;
			case EffectBuff.eEditorBuffType.Slow:
				immuneText = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_SLOW");
				break;
			case EffectBuff.eEditorBuffType.Imperil:
				immuneText = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_SUNDER");
				break;
			case EffectBuff.eEditorBuffType.Chilled:
				immuneText = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_CHILLED");
				break;
			case EffectBuff.eEditorBuffType.Marked:
				immuneText = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_MARKED");
				break;
			}
		}
		this.ShowImmuneText(immuneText);
	}

	// Token: 0x0600488A RID: 18570 RVA: 0x00175D98 File Offset: 0x00173F98
	private void OnImmuneCondition(ConditionComponent.eCondition? condition)
	{
		if (condition == null)
		{
			return;
		}
		string immuneText = string.Empty;
		if (condition != null)
		{
			switch (condition.Value)
			{
			case ConditionComponent.eCondition.Stun:
				immuneText = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_STUN");
				break;
			case ConditionComponent.eCondition.Root:
				immuneText = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_ROOT");
				break;
			case ConditionComponent.eCondition.Fear:
				immuneText = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_FEAR");
				break;
			case ConditionComponent.eCondition.Silence:
				immuneText = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_SILENCE");
				break;
			case ConditionComponent.eCondition.Immune:
				immuneText = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_IMMUNE");
				break;
			case ConditionComponent.eCondition.Interrupt:
				immuneText = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_INTERRUPT");
				break;
			case ConditionComponent.eCondition.Frozen:
				immuneText = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_FROZEN");
				break;
			case ConditionComponent.eCondition.Stealthy:
				immuneText = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_STEALTHY");
				break;
			case ConditionComponent.eCondition.Taunted:
				immuneText = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_TAUNTED");
				break;
			}
		}
		this.ShowImmuneText(immuneText);
	}

	// Token: 0x0600488B RID: 18571 RVA: 0x00175E9C File Offset: 0x0017409C
	private void OnImmuneDoT(EffectDoT.eType? dotType)
	{
		if (dotType == null)
		{
			return;
		}
		string immuneText = string.Empty;
		if (dotType != null)
		{
			switch (dotType.Value)
			{
			case EffectDoT.eType.Burn:
				immuneText = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_BURN");
				break;
			case EffectDoT.eType.Bleed:
				immuneText = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_BLEED");
				break;
			case EffectDoT.eType.Poison:
				immuneText = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_POISON");
				break;
			}
		}
		this.ShowImmuneText(immuneText);
	}

	// Token: 0x0600488C RID: 18572 RVA: 0x00175F28 File Offset: 0x00174128
	private void OnImmuneShove()
	{
		string localized = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_SHOVE");
		this.ShowImmuneText(localized);
	}

	// Token: 0x0600488D RID: 18573 RVA: 0x00175F48 File Offset: 0x00174148
	private void OnImmunePull()
	{
		string localized = StringUtils.GetLocalized("ID_UI_DAMAGE_IMMUNE_PULL");
		this.ShowImmuneText(localized);
	}

	// Token: 0x0600488E RID: 18574 RVA: 0x00175F68 File Offset: 0x00174168
	private void ShowImmuneText(string immuneText)
	{
		if (string.IsNullOrEmpty(immuneText))
		{
			return;
		}
		if (UserData.DamageTextEnabled)
		{
			this.ShowDamage(0, this.isPlayer, false, false, false, false, false, true, eDamageType.None, immuneText);
		}
	}

	// Token: 0x0600488F RID: 18575 RVA: 0x00175FA0 File Offset: 0x001741A0
	private void ShowDamage(int amount, bool isPlayer, bool wasCrit, bool wasDeflect, bool wasWeak, bool wasStrong, bool isHeal, bool isImmune, eDamageType damageType, string immuneText = null)
	{
		GameObject instanceFromObjectManager = this.GetInstanceFromObjectManager();
		if (instanceFromObjectManager != null && HUDContainer.instance != null)
		{
			instanceFromObjectManager.transform.parent = HUDContainer.instance.transform;
			instanceFromObjectManager.transform.localRotation = Quaternion.identity;
			instanceFromObjectManager.transform.localScale = Vector3.one;
			this.AlignWithCharacter(instanceFromObjectManager, 0);
			DamageTextUI damageTextUI = instanceFromObjectManager.FusionGetComponent<DamageTextUI>();
			damageTextUI.HideChildren();
			Transform floatTransform = damageTextUI.FloatTransform;
			floatTransform.gameObject.SetActive(true);
			UIWidget uiwidget = floatTransform.gameObject.FusionGetComponent<UIWidget>();
			uiwidget.Invalidate(true);
			uiwidget.alpha = 1f;
			float value = 0f;
			string literalText = amount.ToString();
			Color color = damageType.GetColor();
			Color black = Color.black;
			if (isHeal)
			{
				literalText = string.Format("+{0}", amount);
				color = GlobalUIData.Instance.healingTextColor;
			}
			else if (isImmune)
			{
				if (string.IsNullOrEmpty(immuneText) || this._immuneTextList.Contains(immuneText))
				{
					return;
				}
				this._immuneTextList.Add(immuneText);
				literalText = immuneText;
			}
			else if (isPlayer)
			{
				literalText = string.Format("-{0}", amount);
				color = this.playerDamageColor;
			}
			else
			{
				float numPlayersPlayerDamageMultiplier = GlobalBalanceData.Instance.GetNumPlayersPlayerDamageMultiplier();
				if (numPlayersPlayerDamageMultiplier > 0f)
				{
					literalText = ((int)((float)amount / numPlayersPlayerDamageMultiplier)).ToString();
				}
			}
			GameObject gameObject;
			UISprite uisprite;
			if (wasStrong)
			{
				gameObject = damageTextUI.DamageStrong;
				uisprite = damageTextUI.DamageStrongWidget;
			}
			else
			{
				gameObject = damageTextUI.DamageNeutral;
				uisprite = damageTextUI.DamageNeutralWidget;
			}
			gameObject.gameObject.SetActive(true);
			if (!isHeal && ((wasCrit ^ wasDeflect) || isImmune) && uisprite != null)
			{
				uisprite.gameObject.SetActive(true);
				uisprite.depth = 10 * this._currentWidgetDepth + 1;
				uisprite.color = color;
				if (wasCrit)
				{
					value = 1f;
					uisprite.spriteName = "SWK_Icon_Stat_Damage";
				}
				else if (wasDeflect)
				{
					value = 2f;
					uisprite.spriteName = "SWK_Icon_Stat_Defense";
				}
				else if (isImmune)
				{
					value = 3f;
					uisprite.spriteName = "SWK_Icon_Stat_Immune";
				}
			}
			UILabel uilabel = gameObject.FusionGetComponent<UILabel>();
			uilabel.depth = 10 * this._currentWidgetDepth;
			uilabel.color = color;
			uilabel.effectColor = black;
			uilabel.SetLiteralText(literalText);
			Animator component = instanceFromObjectManager.GetComponent<Animator>();
			component.Play("SCT");
			component.SetFloat("anim_variety", value);
			this._damageTextRefCount++;
			this._currentWidgetDepth++;
			int damageTextRefIndex = this._damageTextRefCount - 1;
			base.StartCoroutine(this.HideOnAnimationFinished(instanceFromObjectManager, uiwidget, damageTextRefIndex, immuneText));
		}
	}

	// Token: 0x06004890 RID: 18576 RVA: 0x00176290 File Offset: 0x00174490
	private void AlignWithCharacter(GameObject damageNumber, int damageTextRefIndex = 0)
	{
		Camera mainCamera = UICamera.mainCamera;
		Camera main = Camera.main;
		if (mainCamera != null && main != null && damageNumber != null)
		{
			Vector3 position = mainCamera.ViewportToWorldPoint(main.WorldToViewportPoint(base.transform.position + Vector3.up * 0.5f));
			position.z = 0f;
			position.y += (float)damageTextRefIndex * this._damageTextLineSpace;
			damageNumber.transform.position = position;
		}
	}

	// Token: 0x06004891 RID: 18577 RVA: 0x00176328 File Offset: 0x00174528
	private IEnumerator HideOnAnimationFinished(GameObject damageNumber, UIWidget panel, int damageTextRefIndex = 0, string immuneText = null)
	{
		if (this == null)
		{
			yield break;
		}
		Animator animator = damageNumber.GetComponent<Animator>();
		while (animator != null && animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
		{
			this.AlignWithCharacter(damageNumber, damageTextRefIndex);
			yield return null;
			if (this == null)
			{
				yield break;
			}
			if (!this._activeDamageTexts.Contains(damageNumber))
			{
				break;
			}
		}
		if (animator == null)
		{
			DebugSystem.LogWarning("DamageTextHUDLogic::HideOnAnimationFinished - Damage Text animator is null! This is probably not intended");
		}
		this.ReturnInstanceToObjectManager(damageNumber);
		this._damageTextRefCount--;
		if (this._damageTextRefCount <= 0)
		{
			this._currentWidgetDepth = 0;
			this._damageTextRefCount = 0;
		}
		if (!string.IsNullOrEmpty(immuneText) && this._immuneTextList.Contains(immuneText))
		{
			this._immuneTextList.Remove(immuneText);
		}
		yield break;
	}

	// Token: 0x06004892 RID: 18578 RVA: 0x00176370 File Offset: 0x00174570
	private GameObject GetInstanceFromObjectManager()
	{
		GameObject gameObject = (GameObject)ObjectManager.instance.GetNext("UIPrefabs/General/UI_DamageNumber", Vector3.zero, Quaternion.identity, string.Empty);
		this._activeDamageTexts.Add(gameObject);
		ObjectManager.instance.AddLevelCleanupCallback(new Action(this.CleanupActiveDamageTexts));
		return gameObject;
	}

	// Token: 0x06004893 RID: 18579 RVA: 0x001763C8 File Offset: 0x001745C8
	private void RemoveActiveDamageText(GameObject inst)
	{
		if (null != inst && this._activeDamageTexts.Remove(inst))
		{
			this.ReturnInstanceToObjectManager(inst);
		}
		if (this._activeDamageTexts.Count == 0)
		{
			ObjectManager.instance.RemoveLevelCleanupCallback(new Action(this.CleanupActiveDamageTexts));
		}
	}

	// Token: 0x06004894 RID: 18580 RVA: 0x00176420 File Offset: 0x00174620
	private void ReturnInstanceToObjectManager(GameObject inst)
	{
		if (inst != null)
		{
			inst.transform.GetChild(0).gameObject.SetActive(false);
			ObjectManager.SafeDestroyManagedObject(inst, 0f, false);
		}
	}

	// Token: 0x06004895 RID: 18581 RVA: 0x0017645C File Offset: 0x0017465C
	private void CleanupActiveDamageTexts()
	{
		foreach (GameObject inst in this._activeDamageTexts)
		{
			this.ReturnInstanceToObjectManager(inst);
		}
		this._activeDamageTexts.Clear();
		if (ObjectManager.Exists())
		{
			ObjectManager.instance.RemoveLevelCleanupCallback(new Action(this.CleanupActiveDamageTexts));
		}
	}

	// Token: 0x06004896 RID: 18582 RVA: 0x001764F0 File Offset: 0x001746F0
	private void OnDestroy()
	{
		if (ObjectManager.Exists())
		{
			ObjectManager.instance.RemoveLevelCleanupCallback(new Action(this.CleanupActiveDamageTexts));
		}
		this.CleanupActiveDamageTexts();
		this._immuneTextList.Clear();
	}

	// Token: 0x04004DCE RID: 19918
	public bool isPlayer;

	// Token: 0x04004DCF RID: 19919
	public Color playerDamageColor = new Color32(189, 7, 7, byte.MaxValue);

	// Token: 0x04004DD0 RID: 19920
	private StatsComponent _statsComponent;

	// Token: 0x04004DD1 RID: 19921
	private ConditionComponent _conditionComponent;

	// Token: 0x04004DD2 RID: 19922
	private int _currentWidgetDepth;

	// Token: 0x04004DD3 RID: 19923
	private int _damageTextRefCount;

	// Token: 0x04004DD4 RID: 19924
	private float _damageTextLineSpace = 0.08f;

	// Token: 0x04004DD5 RID: 19925
	private HashSet<GameObject> _activeDamageTexts = new HashSet<GameObject>();

	// Token: 0x04004DD6 RID: 19926
	private List<string> _immuneTextList = new List<string>();
}
