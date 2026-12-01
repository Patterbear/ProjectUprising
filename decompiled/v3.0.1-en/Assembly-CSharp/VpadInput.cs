using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000458 RID: 1112
public class VpadInput : MonoBehaviour
{
	// Token: 0x17000507 RID: 1287
	// (get) Token: 0x060023B6 RID: 9142 RVA: 0x000D8B9C File Offset: 0x000D6D9C
	public static bool CanUseVPad
	{
		get
		{
			return GameStateManager.Instance.State == eGameState.Dungeon && QuestManager.Instance().GetCurrentQuest() != null && QuestManager.Instance().GetCurrentQuest().QuestIndex > 0;
		}
	}

	// Token: 0x17000508 RID: 1288
	// (get) Token: 0x060023B7 RID: 9143 RVA: 0x000D8BE8 File Offset: 0x000D6DE8
	public Vector3? JoystickPosition
	{
		get
		{
			return (!this._isVPadActive) ? null : new Vector3?(this.joystickOffset / this.maxJoystickRadius);
		}
	}

	// Token: 0x17000509 RID: 1289
	// (get) Token: 0x060023B8 RID: 9144 RVA: 0x000D8C24 File Offset: 0x000D6E24
	public int CurrentTouchID
	{
		get
		{
			return this.currentTouchID;
		}
	}

	// Token: 0x060023B9 RID: 9145 RVA: 0x000D8C2C File Offset: 0x000D6E2C
	private void Awake()
	{
		UserData.onControlSchemeChanged += this.OnControlSchemeChanged;
		this.OnControlSchemeChanged();
		this._locomotion = (base.GetComponent(typeof(ILocomotionComponent)) as ILocomotionComponent);
	}

	// Token: 0x060023BA RID: 9146 RVA: 0x000D8C6C File Offset: 0x000D6E6C
	private void OnDestroy()
	{
		UserData.onControlSchemeChanged -= this.OnControlSchemeChanged;
		this.RemoveJoystickUI();
	}

	// Token: 0x060023BB RID: 9147 RVA: 0x000D8C88 File Offset: 0x000D6E88
	private void Update()
	{
		List<TouchWrapper> activeTouches = TouchController.Instance.ActiveTouches;
		int num = -1;
		for (int i = 0; i < activeTouches.Count; i++)
		{
			if (this.ProcessTouch(activeTouches[i]))
			{
				num = activeTouches[i].fingerId;
				break;
			}
		}
		this.currentTouchID = num;
	}

	// Token: 0x060023BC RID: 9148 RVA: 0x000D8CE8 File Offset: 0x000D6EE8
	private bool ProcessTouch(TouchWrapper t)
	{
		if (this.IsTouchOwnedByUI(t.fingerId))
		{
			if (t.fingerId == this.currentTouchID)
			{
				this.VPadEnd(true);
			}
			return false;
		}
		switch (this.GetControlScheme())
		{
		case VpadInput.eControlScheme.TouchOnly:
			return false;
		case VpadInput.eControlScheme.FixedVPad:
			return this.ProcessTouchStatic(t);
		case VpadInput.eControlScheme.FloatingVPad:
			return this.ProcessTouchFloating(t);
		default:
			return false;
		}
	}

	// Token: 0x060023BD RID: 9149 RVA: 0x000D8D54 File Offset: 0x000D6F54
	private bool ProcessTouchStatic(TouchWrapper t)
	{
		Vector3 localPosition = this.ScreenToLocalPosition(t.position);
		if (!this.IsInDetectionArea(localPosition))
		{
			if (t.fingerId == this.currentTouchID)
			{
				this.VPadEnd(false);
			}
			return this.IsInBlockedArea(localPosition) && this.currentTouchID == t.fingerId;
		}
		if (this.currentTouchID != t.fingerId && t.phase != TouchPhase.Began)
		{
			return false;
		}
		if (t.phase == TouchPhase.Canceled || t.phase == TouchPhase.Ended)
		{
			this.VPadEnd(true);
		}
		else
		{
			this.VPadUpdate(localPosition);
		}
		return true;
	}

	// Token: 0x060023BE RID: 9150 RVA: 0x000D8E08 File Offset: 0x000D7008
	private bool ProcessTouchFloating(TouchWrapper t)
	{
		if (this.currentTouchID < 0)
		{
			if (this.potentialTouchID < 0)
			{
				if (Camera.main == null)
				{
					return false;
				}
				if (t.phase != TouchPhase.Began)
				{
					return false;
				}
				this.initialVPadPosition = Vector3.zero;
				Vector3 vector = this.ScreenToLocalPosition(t.position);
				if (vector.x >= 0f || vector.y >= 0f)
				{
					return false;
				}
				Ray ray = Camera.main.ScreenPointToRay(new Vector3(t.position.x, t.position.y));
				RaycastHit raycastHit;
				if (Physics.Raycast(ray, out raycastHit, 200f, SelectionLogic.CharacterLayerMask | SelectionLogic.GroundLayerMask) && PlayerManager.IsLocalPlayer(raycastHit.transform.gameObject))
				{
					return false;
				}
				this.initialVPadPosition = vector;
				this.joystickBase.transform.position = UIHierarchyHelper.Instance.transform.TransformPoint(this.initialVPadPosition);
				this.potentialTouchID = t.fingerId;
			}
			else if (this.potentialTouchID == t.fingerId)
			{
				if (t.phase == TouchPhase.Moved)
				{
					this.potentialTouchID = -1;
					return true;
				}
				if (t.phase == TouchPhase.Canceled || t.phase == TouchPhase.Ended)
				{
					this.potentialTouchID = -1;
				}
			}
		}
		else if (t.fingerId == this.currentTouchID)
		{
			if (t.phase == TouchPhase.Canceled || t.phase == TouchPhase.Ended)
			{
				this.VPadEnd(true);
			}
			else
			{
				this.VPadUpdate(this.ScreenToLocalPosition(t.position));
			}
			return true;
		}
		return false;
	}

	// Token: 0x060023BF RID: 9151 RVA: 0x000D8FCC File Offset: 0x000D71CC
	private void OnControlSchemeChanged()
	{
		VpadInput.eControlScheme controlScheme = this.GetControlScheme();
		this.currentTouchID = -1;
		this.potentialTouchID = -1;
		if (controlScheme != VpadInput.eControlScheme.TouchOnly)
		{
			if (this.joystickBase == null)
			{
				GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/MainHudUI_Elements/UI_VPad_Container", UIHierarchyHelper.eUIType.HUD_Dynamic, new UIAnchor.Side?(UIAnchor.Side.BottomLeft), true);
				this.joystickBase = gameObject.transform.GetChild(0).gameObject;
				this.joystickIcon = this.joystickBase.transform.GetChild(0).gameObject;
				this.prefabVPadPosition = this.joystickBase.transform.position;
			}
			this.joystickOffset = Vector3.zero;
			this.joystickBase.transform.position = this.prefabVPadPosition;
			this.initialVPadPosition = UIHierarchyHelper.Instance.transform.InverseTransformPoint(this.prefabVPadPosition);
			this.joystickBase.GetComponent<UIWidget>().alpha = ((controlScheme != VpadInput.eControlScheme.FloatingVPad) ? 1f : 0f);
		}
		else
		{
			this.RemoveJoystickUI();
		}
	}

	// Token: 0x060023C0 RID: 9152 RVA: 0x000D90D4 File Offset: 0x000D72D4
	private void RemoveJoystickUI()
	{
		if (this.joystickBase != null)
		{
			UnityEngine.Object.Destroy(this.joystickBase.transform.parent.gameObject);
		}
	}

	// Token: 0x060023C1 RID: 9153 RVA: 0x000D910C File Offset: 0x000D730C
	public Vector3 GetFacingDirection()
	{
		if (!this._isVPadActive)
		{
			return Vector3.zero;
		}
		Vector3 a = Camera.main.transform.forward * this.JoystickPosition.Value.y;
		a.y = 0f;
		Vector3 b = Camera.main.transform.right * this.JoystickPosition.Value.x;
		b.y = 0f;
		return (a + b).normalized;
	}

	// Token: 0x060023C2 RID: 9154 RVA: 0x000D91AC File Offset: 0x000D73AC
	private void VPadUpdate(Vector3 localPosition)
	{
		if (!this._isVPadActive)
		{
			this._isVPadActive = true;
			this._locomotion.TouchStarted();
			if (UserData.ControlScheme == VpadInput.eControlScheme.FloatingVPad)
			{
				this.joystickBase.GetComponent<UIWidget>().alpha = 1f;
			}
		}
		float magnitude = localPosition.magnitude;
		this.joystickOffset = ((magnitude != 0f) ? (localPosition / magnitude * Mathf.Clamp(magnitude, 0f, this.maxJoystickRadius)) : Vector3.zero);
		if (this.joystickIcon != null)
		{
			this.joystickIcon.transform.localPosition = this.joystickOffset;
		}
		EventManager.instance.Raise(new JoystickAxisEvent(this.joystickOffset.x / this.maxJoystickRadius, this.joystickOffset.y / this.maxJoystickRadius));
	}

	// Token: 0x060023C3 RID: 9155 RVA: 0x000D9290 File Offset: 0x000D7490
	private void VPadEnd(bool stopMovement)
	{
		this._isVPadActive = false;
		this._locomotion.TouchEnded();
		this.joystickOffset = Vector3.zero;
		if (UserData.ControlScheme == VpadInput.eControlScheme.FloatingVPad)
		{
			this.joystickBase.GetComponent<UIWidget>().alpha = 0f;
		}
		if (this.joystickIcon != null)
		{
			this.joystickIcon.transform.localPosition = Vector3.zero;
		}
		if (stopMovement)
		{
			PlayerManager.LocalPlayerController().Targeting.SetMovementTarget(null, true, false);
		}
	}

	// Token: 0x060023C4 RID: 9156 RVA: 0x000D9320 File Offset: 0x000D7520
	private bool IsInBlockedArea(Vector3 localPosition)
	{
		return Mathf.Abs(localPosition.x) < this.joystickBase.transform.localPosition.x && Mathf.Abs(localPosition.y) < this.joystickBase.transform.localPosition.y;
	}

	// Token: 0x060023C5 RID: 9157 RVA: 0x000D9380 File Offset: 0x000D7580
	private bool IsInDetectionArea(Vector3 localPosition)
	{
		return localPosition.sqrMagnitude <= (this.maxJoystickRadius + this.deadZoneExtraRadius) * (this.maxJoystickRadius + this.deadZoneExtraRadius);
	}

	// Token: 0x060023C6 RID: 9158 RVA: 0x000D93B8 File Offset: 0x000D75B8
	private Vector3 ScreenToLocalPosition(Vector3 screenPosition)
	{
		return UIHierarchyHelper.Instance.transform.InverseTransformPoint(UICamera.currentCamera.ScreenToWorldPoint(screenPosition)) - this.initialVPadPosition;
	}

	// Token: 0x060023C7 RID: 9159 RVA: 0x000D93EC File Offset: 0x000D75EC
	private bool IsTouchOwnedByUI(int fingerId)
	{
		return !UIWindowingSystem.Instance.HudOnTop() || UICamera.reliableCurrentTouchID == fingerId;
	}

	// Token: 0x060023C8 RID: 9160 RVA: 0x000D9408 File Offset: 0x000D7608
	private VpadInput.eControlScheme GetControlScheme()
	{
		return (!VpadInput.CanUseVPad) ? VpadInput.eControlScheme.TouchOnly : UserData.ControlScheme;
	}

	// Token: 0x04002FD5 RID: 12245
	public const string vpadPrefabPath = "UIPrefabs/MainHudUI_Elements/UI_VPad_Container";

	// Token: 0x04002FD6 RID: 12246
	private Vector3 joystickOffset = Vector3.zero;

	// Token: 0x04002FD7 RID: 12247
	private float maxJoystickRadius = 200f;

	// Token: 0x04002FD8 RID: 12248
	private float deadZoneExtraRadius = 100f;

	// Token: 0x04002FD9 RID: 12249
	private GameObject joystickBase;

	// Token: 0x04002FDA RID: 12250
	private GameObject joystickIcon;

	// Token: 0x04002FDB RID: 12251
	private bool _isVPadActive;

	// Token: 0x04002FDC RID: 12252
	private Vector3 initialVPadPosition;

	// Token: 0x04002FDD RID: 12253
	private int currentTouchID = -1;

	// Token: 0x04002FDE RID: 12254
	private int potentialTouchID = -1;

	// Token: 0x04002FDF RID: 12255
	private Vector3 prefabVPadPosition;

	// Token: 0x04002FE0 RID: 12256
	private ILocomotionComponent _locomotion;

	// Token: 0x02000459 RID: 1113
	public enum eControlScheme
	{
		// Token: 0x04002FE2 RID: 12258
		TouchOnly,
		// Token: 0x04002FE3 RID: 12259
		FixedVPad,
		// Token: 0x04002FE4 RID: 12260
		FloatingVPad
	}
}
