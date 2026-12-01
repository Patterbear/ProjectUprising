using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000995 RID: 2453
public class GestureFeedbackHUDLogic : MonoBehaviour
{
	// Token: 0x06004A48 RID: 19016 RVA: 0x0017F188 File Offset: 0x0017D388
	private void Start()
	{
		GestureFeedbackHUDLogic._instance = this;
		this._label = this.UILabelGameObject.GetComponent<UILabel>();
	}

	// Token: 0x06004A49 RID: 19017 RVA: 0x0017F1A4 File Offset: 0x0017D3A4
	private void OnDestroy()
	{
		Assets.Unload("UIPrefabs/General/UI_GestureFeedback");
	}

	// Token: 0x06004A4A RID: 19018 RVA: 0x0017F1B4 File Offset: 0x0017D3B4
	public static GameObject CreateGestureFeedback()
	{
		GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/General/UI_GestureFeedback");
		if (null != gameObject)
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject);
			gameObject2.name = "GestureFeedback";
			return gameObject2;
		}
		return null;
	}

	// Token: 0x06004A4B RID: 19019 RVA: 0x0017F1F0 File Offset: 0x0017D3F0
	public static void DestroyGestureFeedback(ref GameObject gestureFeedback)
	{
		if (null != gestureFeedback)
		{
			UnityEngine.Object.Destroy(gestureFeedback);
			gestureFeedback = null;
			GestureFeedbackHUDLogic._instance = null;
		}
	}

	// Token: 0x06004A4C RID: 19020 RVA: 0x0017F210 File Offset: 0x0017D410
	public static GestureFeedbackHUDLogic Instance()
	{
		return GestureFeedbackHUDLogic._instance;
	}

	// Token: 0x06004A4D RID: 19021 RVA: 0x0017F218 File Offset: 0x0017D418
	public void Show(Ability.eCastResult castResult, GameEvent evt, Ability ability)
	{
		Vector3 zero = Vector3.zero;
		if (!this.TryGetCastPosition(evt, ref zero))
		{
			return;
		}
		switch (castResult)
		{
		case Ability.eCastResult.OnCooldown:
			this._lastCooldownAbility = ability;
			if (this._lastCooldownAbility != null)
			{
				this._lastCooldownAbility.HighlightCooldown();
			}
			this.Show(zero, "ID_GESTURE_NOT_READY");
			base.StartCoroutine(this.HideOnAnimationFinished(zero, this._floatWidget));
			break;
		case Ability.eCastResult.ResourcesWrongMana:
			this.Show(zero, "ID_GESTURE_LOW_MANA");
			base.StartCoroutine(this.HideOnAnimationFinished(zero, this._floatWidget));
			break;
		case Ability.eCastResult.ResourcesWrongHealth:
			this.Show(zero, "ID_GESTURE_LOW_HEALTH");
			base.StartCoroutine(this.HideOnAnimationFinished(zero, this._floatWidget));
			break;
		}
	}

	// Token: 0x06004A4E RID: 19022 RVA: 0x0017F2F0 File Offset: 0x0017D4F0
	private bool TryGetCastPosition(GameEvent evt, ref Vector3 castPosition)
	{
		if (evt is DoubleTapEvent)
		{
			castPosition = (evt as DoubleTapEvent).position;
			return true;
		}
		if (evt is TouchEndEvent)
		{
			castPosition = (evt as TouchEndEvent).position;
			return true;
		}
		if (evt is TouchUpdateEvent)
		{
			castPosition = (evt as TouchUpdateEvent).position;
			return true;
		}
		if (evt is TapEvent)
		{
			castPosition = (evt as TapEvent).position;
			return true;
		}
		if (evt is DragFromPlayerGestureStartEvent)
		{
			castPosition = (evt as DragFromPlayerGestureStartEvent).position;
			return true;
		}
		if (evt is DragFromPlayerGestureUpdateEvent)
		{
			castPosition = (evt as DragFromPlayerGestureUpdateEvent).position;
			return true;
		}
		if (evt is DragFromPlayerGestureEndEvent)
		{
			castPosition = (evt as DragFromPlayerGestureEndEvent).position;
			return true;
		}
		if (evt is TwoFingerTouchUpdateEvent)
		{
			castPosition = (evt as TwoFingerTouchUpdateEvent).positionCenter;
			return true;
		}
		if (evt is TwoFingerTouchEndEvent)
		{
			castPosition = (evt as TwoFingerTouchEndEvent).groundPositionCenter;
			return true;
		}
		return false;
	}

	// Token: 0x06004A4F RID: 19023 RVA: 0x0017F40C File Offset: 0x0017D60C
	private void Show(Vector3 pos, string text)
	{
		if (null == this._floatTransform)
		{
			this._floatTransform = base.gameObject.transform.Find("FloatTransform");
			this._floatWidget = this._floatTransform.GetComponent<UIWidget>();
		}
		if (HUDContainer.instance != null)
		{
			base.gameObject.transform.parent = HUDContainer.instance.transform;
			this._floatTransform.gameObject.SetActive(true);
			base.gameObject.transform.localRotation = Quaternion.identity;
			base.gameObject.transform.localScale = Vector3.one;
			this.SetPosition(pos);
			if (null == this._animator)
			{
				this._animator = base.gameObject.GetComponent<Animator>();
			}
			this._animator.Play("SCT");
			this._animator.SetFloat("anim_variety", 3f);
			this.UILabelGameObject.SetActive(true);
			this._label.text = text;
			this._floatWidget.alpha = 1f;
		}
	}

	// Token: 0x06004A50 RID: 19024 RVA: 0x0017F534 File Offset: 0x0017D734
	private void SetPosition(Vector3 pos)
	{
		Camera mainCamera = UICamera.mainCamera;
		Camera main = Camera.main;
		if (mainCamera != null && main != null)
		{
			pos = mainCamera.ViewportToWorldPoint(main.WorldToViewportPoint(pos));
			pos.z = 0f;
			base.gameObject.transform.position = pos;
		}
	}

	// Token: 0x06004A51 RID: 19025 RVA: 0x0017F594 File Offset: 0x0017D794
	private IEnumerator HideOnAnimationFinished(Vector3 pos, UIWidget widget)
	{
		yield return null;
		while (widget.alpha > 0f)
		{
			this.SetPosition(pos);
			yield return null;
		}
		yield break;
	}

	// Token: 0x04004F61 RID: 20321
	private const string GesturePrefab = "UIPrefabs/General/UI_GestureFeedback";

	// Token: 0x04004F62 RID: 20322
	private const string _playAnimationStateName = "SCT";

	// Token: 0x04004F63 RID: 20323
	private const string _animVarietyParam = "anim_variety";

	// Token: 0x04004F64 RID: 20324
	private const string _lowManaWarning = "ID_GESTURE_LOW_MANA";

	// Token: 0x04004F65 RID: 20325
	private const string _lowHealthWarning = "ID_GESTURE_LOW_HEALTH";

	// Token: 0x04004F66 RID: 20326
	private const string _cooldownWarning = "ID_GESTURE_NOT_READY";

	// Token: 0x04004F67 RID: 20327
	public GameObject UILabelGameObject;

	// Token: 0x04004F68 RID: 20328
	private UILabel _label;

	// Token: 0x04004F69 RID: 20329
	private Transform _floatTransform;

	// Token: 0x04004F6A RID: 20330
	private UIWidget _floatWidget;

	// Token: 0x04004F6B RID: 20331
	private Animator _animator;

	// Token: 0x04004F6C RID: 20332
	private Ability _lastCooldownAbility;

	// Token: 0x04004F6D RID: 20333
	private static GestureFeedbackHUDLogic _instance;
}
