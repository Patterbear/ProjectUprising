using System;
using System.Collections;
using System.Collections.Generic;
using EB.Replication;
using EB.Sparx;
using Pathfinding;
using UnityEngine;

// Token: 0x0200048E RID: 1166
public class SelectionLogic : MonoBehaviour
{
	// Token: 0x17000530 RID: 1328
	// (get) Token: 0x0600258A RID: 9610 RVA: 0x000E1EC0 File Offset: 0x000E00C0
	public static int CharacterLayerMask
	{
		get
		{
			return SelectionLogic._characterLayers;
		}
	}

	// Token: 0x17000531 RID: 1329
	// (get) Token: 0x0600258B RID: 9611 RVA: 0x000E1EC8 File Offset: 0x000E00C8
	public static int GroundLayerMask
	{
		get
		{
			return SelectionLogic._groundLayer;
		}
	}

	// Token: 0x17000532 RID: 1330
	// (get) Token: 0x0600258C RID: 9612 RVA: 0x000E1ED0 File Offset: 0x000E00D0
	// (set) Token: 0x0600258D RID: 9613 RVA: 0x000E1ED8 File Offset: 0x000E00D8
	public static int MaxTouches
	{
		get
		{
			return SelectionLogic._maxTouches;
		}
		set
		{
			SelectionLogic._maxTouches = value;
		}
	}

	// Token: 0x0600258E RID: 9614 RVA: 0x000E1EE0 File Offset: 0x000E00E0
	public void DisablePlayerSelectionControls()
	{
		this._controlsEnableCounter--;
		if (!this.AreControlsCurrentlyEnabled())
		{
			SelectionLogic._characterLayers = 0;
			SelectionLogic._groundLayer = 0;
		}
	}

	// Token: 0x0600258F RID: 9615 RVA: 0x000E1F08 File Offset: 0x000E0108
	public void EnablePlayerSelectionControls()
	{
		this._controlsEnableCounter++;
		if (this.AreControlsCurrentlyEnabled())
		{
			SelectionLogic._characterLayers = SelectionLogic._defaultCharacterLayers;
			SelectionLogic._groundLayer = SelectionLogic._defaultGroundLayers;
		}
	}

	// Token: 0x06002590 RID: 9616 RVA: 0x000E1F38 File Offset: 0x000E0138
	private bool AreControlsCurrentlyEnabled()
	{
		return this._controlsEnableCounter >= 0;
	}

	// Token: 0x06002591 RID: 9617 RVA: 0x000E1F48 File Offset: 0x000E0148
	private void Awake()
	{
		SelectionLogic._defaultCharacterLayers = (1 << LayerMask.NameToLayer("Enemy") | 1 << LayerMask.NameToLayer("Player") | 1 << LayerMask.NameToLayer("Interactable"));
		SelectionLogic._defaultGroundLayers = 1 << LayerMask.NameToLayer("Ground");
		SelectionLogic._characterLayers = SelectionLogic._defaultCharacterLayers;
		SelectionLogic._groundLayer = SelectionLogic._defaultGroundLayers;
	}

	// Token: 0x06002592 RID: 9618 RVA: 0x000E1FB4 File Offset: 0x000E01B4
	private void Start()
	{
		ReplicationView component = base.GetComponent<ReplicationView>();
		this._owner = ((!(component != null)) ? null : component.instantiatorPlayer);
		this._playerController = base.GetComponent<PlayerController>();
		this._playerVitals = this._playerController.Stats;
		this._playerTransform = base.transform;
		this._muzzleTransform = GameUtils.SearchHierarchyForBone(this._playerTransform.GetComponent<Controller>().SkinnedRigPrefab.transform, "muzzle", false, false);
		if (this._muzzleTransform == null)
		{
			this._muzzleTransform = this._playerTransform;
		}
	}

	// Token: 0x06002593 RID: 9619 RVA: 0x000E2054 File Offset: 0x000E0254
	private void OnDestroy()
	{
	}

	// Token: 0x06002594 RID: 9620 RVA: 0x000E2058 File Offset: 0x000E0258
	private void Update()
	{
		if (GameStateManager.HasSparxGame && !EB.Replication.Manager.IsLocalGame && this._owner != EB.Replication.Manager.LocalPlayer)
		{
			return;
		}
		if (GameVars.paused || TouchController.Instance == null || !this._playerVitals.IsAlive)
		{
			return;
		}
		this._validTouches.Clear();
		VpadInput vpad = this._playerController.VpadInput;
		if (vpad != null)
		{
			TouchController.Instance.ActiveTouches.ForEach(delegate(TouchWrapper tw)
			{
				if (tw.fingerId != vpad.CurrentTouchID)
				{
					this._validTouches.Add(tw);
				}
			});
		}
		else
		{
			this._validTouches.AddRange(TouchController.Instance.ActiveTouches);
		}
		int num = Math.Min(this._validTouches.Count, SelectionLogic.MaxTouches);
		if (this._touchOverUI)
		{
			this._touchOverUI = (num > 0);
			return;
		}
		if (UICamera.hoveredObject != null)
		{
			for (int i = 0; i < num; i++)
			{
				if (this._validTouches[i].phase == TouchPhase.Began)
				{
					this._touchOverUI = true;
					return;
				}
			}
		}
		if (!this.AreControlsCurrentlyEnabled())
		{
			return;
		}
		if (num == 1)
		{
			TouchWrapper touch = this._validTouches[0];
			if (touch.phase == TouchPhase.Began)
			{
				this._firstFingerID = touch.fingerId;
				this.StartSingleTouch(touch);
			}
			if (touch.phase == TouchPhase.Began || (touch.fingerId == this._firstFingerID && touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled))
			{
				this.UpdateSingleTouch(touch);
			}
			if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
			{
				this.EndSingleTouch(touch);
				this._touchOverUI = false;
			}
		}
		else if (num > 1)
		{
			TouchWrapper firstTouch = this._validTouches[0];
			TouchWrapper secondTouch = this._validTouches[1];
			if (firstTouch.phase == TouchPhase.Began || secondTouch.phase == TouchPhase.Began)
			{
				this.StartDoubleTouch(firstTouch, secondTouch);
			}
			if (firstTouch.phase != TouchPhase.Ended && firstTouch.phase != TouchPhase.Canceled && secondTouch.phase != TouchPhase.Ended && secondTouch.phase != TouchPhase.Canceled)
			{
				this.UpdateDoubleTouch(firstTouch, secondTouch);
			}
			if (firstTouch.phase == TouchPhase.Ended || secondTouch.phase == TouchPhase.Ended || firstTouch.phase == TouchPhase.Canceled || secondTouch.phase == TouchPhase.Canceled)
			{
				this.EndDoubleTouch(firstTouch, secondTouch);
				this._touchOverUI = false;
			}
		}
	}

	// Token: 0x06002595 RID: 9621 RVA: 0x000E230C File Offset: 0x000E050C
	public int SortCameras(Camera cam1, Camera cam2)
	{
		return (!(cam1 == Camera.main)) ? -1 : 1;
	}

	// Token: 0x06002596 RID: 9622 RVA: 0x000E2328 File Offset: 0x000E0528
	private void OnEnable()
	{
		Cinematic.Switches currentCinematicSwitches = Cinematic.GetCurrentCinematicSwitches();
		if (currentCinematicSwitches != null)
		{
			this.OnCinematicEvent(currentCinematicSwitches, CinematicEvent.CinematicEventType.starting);
		}
		EventManager.instance.AddListener<CinematicEvent>(new EventManager.EventDelegate<CinematicEvent>(this.OnCinematicEvent), 0);
	}

	// Token: 0x06002597 RID: 9623 RVA: 0x000E2360 File Offset: 0x000E0560
	private void OnDisable()
	{
		EventManager.instance.RemoveListener<CinematicEvent>(new EventManager.EventDelegate<CinematicEvent>(this.OnCinematicEvent));
	}

	// Token: 0x06002598 RID: 9624 RVA: 0x000E2378 File Offset: 0x000E0578
	private void OnCinematicEvent(CinematicEvent evt)
	{
		this.OnCinematicEvent(evt.GetSwitches(), evt.GetCinematicEventType());
	}

	// Token: 0x06002599 RID: 9625 RVA: 0x000E238C File Offset: 0x000E058C
	private void OnCinematicEvent(Cinematic.Switches switches, CinematicEvent.CinematicEventType eventType)
	{
		if (!switches.IsPlayerNavigationAllowedDuringCinematic())
		{
			if (eventType == CinematicEvent.CinematicEventType.starting)
			{
				this.DisablePlayerSelectionControls();
			}
			else if (eventType == CinematicEvent.CinematicEventType.ending)
			{
				this.EnablePlayerSelectionControls();
			}
		}
	}

	// Token: 0x0600259A RID: 9626 RVA: 0x000E23B8 File Offset: 0x000E05B8
	private void StartSingleTouch(TouchWrapper touch)
	{
		this._singleTouchStartTime = Time.time;
		this._longPressStarted = false;
		this._playerLongPressStarted = false;
		this._touchStartedOnPlayer = false;
		float num = GlobalBalanceData.Instance.GetSelfSelectionRadius();
		num *= num;
		Transform transform;
		Vector3 vector;
		Vector3 v;
		Vector3 vector2;
		if (this.FindTargetAndLocation(touch, out transform, out vector, out v, out vector2, true))
		{
			bool flag = transform != null && global::PlayerManager.IsLocalPlayer(transform.gameObject);
			if (GameUtils.GetDistSqXZ(v, this._playerTransform.position) < num || flag)
			{
				this._touchStartedOnPlayer = true;
				this._playerStartingTouch = touch;
			}
		}
	}

	// Token: 0x0600259B RID: 9627 RVA: 0x000E245C File Offset: 0x000E065C
	private void UpdateSingleTouch(TouchWrapper touch)
	{
		float num = Time.time - this._singleTouchStartTime;
		Transform transform;
		Vector3 vector;
		Vector3 vector2;
		Vector3 direction;
		bool hasValidNavPoint = this.FindTargetAndLocation(touch, out transform, out vector, out vector2, out direction, false);
		float num2 = GlobalBalanceData.Instance.GetSelfSelectionRadius();
		num2 *= num2;
		if (num >= this.TapLength)
		{
			if (!this._longPressStarted)
			{
				this._longPressStarted = true;
				TouchStartEvent touchStartEvent = (TouchStartEvent)CodeObjectManager.GetEventManager(typeof(TouchStartEvent)).GetNext();
				if (transform)
				{
					touchStartEvent.Initialize(touch.position, transform, vector);
				}
				else
				{
					touchStartEvent.Initialize(touch.position, vector);
				}
				touchStartEvent.direction = direction;
				touchStartEvent.groundPosition = vector2;
				EventManager.instance.Raise(touchStartEvent);
				CodeObjectManager.GetEventManager(typeof(TouchStartEvent)).Destroy(touchStartEvent);
			}
			else if (this._touchStartedOnPlayer)
			{
				if (!this._playerLongPressStarted)
				{
					if (this.GetScreenDistanceInches(touch.position, this._playerStartingTouch.position) > GlobalBalanceData.Instance.dragDistance)
					{
						DragFromPlayerGestureStartEvent dragFromPlayerGestureStartEvent;
						if (transform)
						{
							dragFromPlayerGestureStartEvent = new DragFromPlayerGestureStartEvent(touch.position, transform);
						}
						else
						{
							dragFromPlayerGestureStartEvent = new DragFromPlayerGestureStartEvent(touch.position, vector);
						}
						dragFromPlayerGestureStartEvent.direction = direction;
						dragFromPlayerGestureStartEvent.groundPosition = vector2;
						EventManager.instance.Raise(dragFromPlayerGestureStartEvent);
						this._playerLongPressStarted = true;
					}
				}
				else
				{
					DragFromPlayerGestureUpdateEvent dragFromPlayerGestureUpdateEvent;
					if (transform)
					{
						dragFromPlayerGestureUpdateEvent = new DragFromPlayerGestureUpdateEvent(touch.position, transform);
					}
					else
					{
						dragFromPlayerGestureUpdateEvent = new DragFromPlayerGestureUpdateEvent(touch.position, vector);
					}
					dragFromPlayerGestureUpdateEvent.direction = direction;
					dragFromPlayerGestureUpdateEvent.groundPosition = vector2;
					EventManager.instance.Raise(dragFromPlayerGestureUpdateEvent);
				}
			}
			else if (GameUtils.GetDistSqXZ(vector2, this._playerTransform.position) < num2 && num < GlobalBalanceData.Instance.maxTimeForDragGesture)
			{
				this.EndSingleTouch(touch);
				this.StartSingleTouch(touch);
			}
			else
			{
				TouchUpdateEvent touchUpdateEvent = (TouchUpdateEvent)CodeObjectManager.GetEventManager(typeof(TouchUpdateEvent)).GetNext();
				if (transform != null)
				{
					touchUpdateEvent.Initialize(touch.position, transform, vector);
				}
				else
				{
					touchUpdateEvent.Initialize(touch.position, vector);
				}
				touchUpdateEvent.direction = direction;
				touchUpdateEvent.groundPosition = vector2;
				touchUpdateEvent.hasValidNavPoint = hasValidNavPoint;
				EventManager.instance.Raise(touchUpdateEvent);
				CodeObjectManager.GetEventManager(typeof(TouchUpdateEvent)).Destroy(touchUpdateEvent);
			}
		}
	}

	// Token: 0x0600259C RID: 9628 RVA: 0x000E2714 File Offset: 0x000E0914
	private void EndSingleTouch(TouchWrapper touch)
	{
		float num = Time.time - this._singleTouchStartTime;
		Transform transform;
		Vector3 vector;
		Vector3 groundPosition;
		Vector3 direction;
		bool hasValidNavPoint = this.FindTargetAndLocation(touch, out transform, out vector, out groundPosition, out direction, true);
		bool flag = num < this.TapLength;
		if (flag || !this._touchStartedOnPlayer)
		{
			if (Time.time - this._lastTapTime > this.DoubleTapLength || this.GetScreenDistanceInches(touch.position, this._lastTapPosition) > GlobalBalanceData.Instance.maxDoubleTapDistance)
			{
				TapEvent tapEvent = (!(null != transform)) ? new TapEvent(touch.position, vector) : new TapEvent(touch.position, transform, vector);
				tapEvent.direction = direction;
				tapEvent.groundPosition = groundPosition;
				tapEvent.hasValidNavPoint = hasValidNavPoint;
				this._didDoubleTap = false;
				if (flag)
				{
					this._lastTapTime = Time.time;
					this._lastTapPosition = touch.position;
				}
				EventManager.instance.Raise(tapEvent);
			}
			else
			{
				DoubleTapEvent doubleTapEvent = (!(null != transform)) ? new DoubleTapEvent(touch.position, vector) : new DoubleTapEvent(touch.position, transform, vector);
				doubleTapEvent.direction = direction;
				this.DoDoubleTap(doubleTapEvent);
			}
		}
		else if (this._touchStartedOnPlayer)
		{
			DragFromPlayerGestureEndEvent dragFromPlayerGestureEndEvent;
			if (transform)
			{
				dragFromPlayerGestureEndEvent = new DragFromPlayerGestureEndEvent(touch.position, transform);
			}
			else
			{
				dragFromPlayerGestureEndEvent = new DragFromPlayerGestureEndEvent(touch.position, vector);
			}
			dragFromPlayerGestureEndEvent.direction = direction;
			dragFromPlayerGestureEndEvent.groundPosition = groundPosition;
			EventManager.instance.Raise(dragFromPlayerGestureEndEvent);
			this._touchStartedOnPlayer = false;
		}
		TouchEndEvent touchEndEvent = (TouchEndEvent)CodeObjectManager.GetEventManager(typeof(TouchEndEvent)).GetNext();
		if (transform != null)
		{
			touchEndEvent.Initialize(touch.position, transform, vector);
		}
		else
		{
			touchEndEvent.Initialize(touch.position, vector);
		}
		touchEndEvent.direction = direction;
		touchEndEvent.groundPosition = groundPosition;
		EventManager.instance.Raise(touchEndEvent);
		CodeObjectManager.GetEventManager(typeof(TouchEndEvent)).Destroy(touchEndEvent);
	}

	// Token: 0x0600259D RID: 9629 RVA: 0x000E2960 File Offset: 0x000E0B60
	private void StartDoubleTouch(TouchWrapper firstTouch, TouchWrapper secondTouch)
	{
		TwoFingerTouchStartEvent twoFingerTouchStartEvent = new TwoFingerTouchStartEvent(firstTouch.position, secondTouch.position);
		Transform transform;
		Vector3 position;
		Vector3 groundPosition;
		Vector3 direction;
		if (this.FindTargetAndLocation(firstTouch, out transform, out position, out groundPosition, out direction, true))
		{
			if (transform != null)
			{
				twoFingerTouchStartEvent.target1 = transform;
				twoFingerTouchStartEvent.position1 = transform.position;
			}
			else
			{
				twoFingerTouchStartEvent.position1 = position;
			}
		}
		Transform transform2;
		Vector3 position2;
		Vector3 groundPosition2;
		Vector3 direction2;
		if (this.FindTargetAndLocation(new TouchWrapper(0, TouchPhase.Began, twoFingerTouchStartEvent.screenPositionCenter), out transform2, out position2, out groundPosition2, out direction2, true))
		{
			if (transform2 != null)
			{
				twoFingerTouchStartEvent.target2 = transform2;
				twoFingerTouchStartEvent.position2 = transform2.position;
			}
			else
			{
				twoFingerTouchStartEvent.position2 = position2;
			}
		}
		twoFingerTouchStartEvent.direction1 = direction;
		twoFingerTouchStartEvent.direction2 = direction2;
		twoFingerTouchStartEvent.groundPosition1 = groundPosition;
		twoFingerTouchStartEvent.groundPosition2 = groundPosition2;
		EventManager.instance.Raise(twoFingerTouchStartEvent);
	}

	// Token: 0x0600259E RID: 9630 RVA: 0x000E2A58 File Offset: 0x000E0C58
	private void UpdateDoubleTouch(TouchWrapper firstTouch, TouchWrapper secondTouch)
	{
		TwoFingerTouchUpdateEvent twoFingerTouchUpdateEvent = new TwoFingerTouchUpdateEvent(firstTouch.position, secondTouch.position);
		Transform transform;
		Vector3 position;
		Vector3 groundPosition;
		Vector3 direction;
		if (this.FindTargetAndLocation(firstTouch, out transform, out position, out groundPosition, out direction, true))
		{
			if (transform != null)
			{
				twoFingerTouchUpdateEvent.target1 = transform;
				twoFingerTouchUpdateEvent.position1 = transform.position;
			}
			else
			{
				twoFingerTouchUpdateEvent.position1 = position;
			}
		}
		twoFingerTouchUpdateEvent.direction1 = direction;
		twoFingerTouchUpdateEvent.groundPosition1 = groundPosition;
		Transform transform2;
		Vector3 position2;
		Vector3 groundPosition2;
		Vector3 direction2;
		if (this.FindTargetAndLocation(secondTouch, out transform2, out position2, out groundPosition2, out direction2, true))
		{
			if (transform2 != null)
			{
				twoFingerTouchUpdateEvent.target2 = transform2;
				twoFingerTouchUpdateEvent.position2 = transform2.position;
			}
			else
			{
				twoFingerTouchUpdateEvent.position2 = position2;
			}
		}
		twoFingerTouchUpdateEvent.direction2 = direction2;
		twoFingerTouchUpdateEvent.groundPosition2 = groundPosition2;
		Transform transform3;
		Vector3 positionCenter;
		Vector3 groundPositionCenter;
		Vector3 directionCenter;
		if (this.FindTargetAndLocation(new TouchWrapper(0, TouchPhase.Moved, twoFingerTouchUpdateEvent.screenPositionCenter), out transform3, out positionCenter, out groundPositionCenter, out directionCenter, true))
		{
			if (transform3 != null)
			{
				twoFingerTouchUpdateEvent.targetCenter = transform3;
				twoFingerTouchUpdateEvent.positionCenter = transform3.position;
			}
			else
			{
				twoFingerTouchUpdateEvent.positionCenter = positionCenter;
			}
		}
		twoFingerTouchUpdateEvent.directionCenter = directionCenter;
		twoFingerTouchUpdateEvent.groundPositionCenter = groundPositionCenter;
		EventManager.instance.Raise(twoFingerTouchUpdateEvent);
	}

	// Token: 0x0600259F RID: 9631 RVA: 0x000E2B98 File Offset: 0x000E0D98
	private void EndDoubleTouch(TouchWrapper firstTouch, TouchWrapper secondTouch)
	{
		TwoFingerTouchEndEvent twoFingerTouchEndEvent = new TwoFingerTouchEndEvent(firstTouch.position, secondTouch.position);
		Transform transform;
		Vector3 position;
		Vector3 groundPosition;
		Vector3 direction;
		if (this.FindTargetAndLocation(firstTouch, out transform, out position, out groundPosition, out direction, true))
		{
			if (transform != null)
			{
				twoFingerTouchEndEvent.target1 = transform;
				twoFingerTouchEndEvent.position1 = transform.position;
			}
			else
			{
				twoFingerTouchEndEvent.position1 = position;
			}
		}
		twoFingerTouchEndEvent.direction1 = direction;
		twoFingerTouchEndEvent.groundPosition1 = groundPosition;
		Transform transform2;
		Vector3 position2;
		Vector3 groundPosition2;
		Vector3 direction2;
		if (this.FindTargetAndLocation(secondTouch, out transform2, out position2, out groundPosition2, out direction2, true))
		{
			if (transform2 != null)
			{
				twoFingerTouchEndEvent.target2 = transform2;
				twoFingerTouchEndEvent.position2 = transform2.position;
			}
			else
			{
				twoFingerTouchEndEvent.position2 = position2;
			}
		}
		twoFingerTouchEndEvent.direction2 = direction2;
		twoFingerTouchEndEvent.groundPosition2 = groundPosition2;
		Transform transform3;
		Vector3 positionCenter;
		Vector3 vector;
		Vector3 vector2;
		if (this.FindTargetAndLocation(new TouchWrapper(0, TouchPhase.Ended, twoFingerTouchEndEvent.screenPositionCenter), out transform3, out positionCenter, out vector, out vector2, true))
		{
			if (transform3 != null)
			{
				twoFingerTouchEndEvent.targetCenter = transform3;
				twoFingerTouchEndEvent.positionCenter = transform3.position;
			}
			else
			{
				twoFingerTouchEndEvent.positionCenter = positionCenter;
			}
		}
		twoFingerTouchEndEvent.direction2 = direction2;
		twoFingerTouchEndEvent.groundPosition2 = groundPosition2;
		EventManager.instance.Raise(twoFingerTouchEndEvent);
	}

	// Token: 0x060025A0 RID: 9632 RVA: 0x000E2CD8 File Offset: 0x000E0ED8
	private bool FindTargetAndLocation(TouchWrapper touch, out Transform target, out Vector3 location, out Vector3 groundPosition, out Vector3 direction, bool lookForSelectables = true)
	{
		target = null;
		location = default(Vector3);
		groundPosition = default(Vector3);
		direction = default(Vector3);
		bool result;
		try
		{
			if (GameVars.MainCamera == null)
			{
				result = false;
			}
			else
			{
				Ray ray = GameVars.MainCamera.ScreenPointToRay(new Vector3(touch.position.x, touch.position.y));
				Vector3 vector = default(Vector3);
				if (this._playerTransform != null)
				{
					GameUtils.RaycastAgainstGroundPlane(ray, this._playerTransform.position, out vector);
				}
				bool flag = false;
				float num = 200f;
				RaycastHit raycastHit;
				if (Physics.Raycast(ray, out raycastHit, num, SelectionLogic._groundLayer))
				{
					flag = true;
					groundPosition = raycastHit.point;
					num = (ray.origin - groundPosition).magnitude;
					num += 5f;
				}
				else
				{
					groundPosition = vector;
				}
				if (lookForSelectables)
				{
					RaycastHit[] array = Physics.RaycastAll(ray, num, SelectionLogic._characterLayers);
					if (array.Length > 0)
					{
						flag = true;
						bool flag2 = false;
						float num2 = float.MaxValue;
						foreach (RaycastHit raycastHit in array)
						{
							Selectable component = raycastHit.transform.GetComponent<Selectable>();
							if (null != component && component.IsCurrentlySelectable())
							{
								bool flag3 = StoryQuestGiverManager.Instance.Indicator.HasQuestGiverIndicator(component.gameObject);
								if ((raycastHit.distance < num2 && flag3 == flag2) || (!flag2 && flag3))
								{
									target = component.transform;
									flag2 = flag3;
									num2 = raycastHit.distance;
								}
							}
						}
					}
				}
				if (null == target && lookForSelectables)
				{
					target = this.FindBroadPhaseTarget(ray, num);
					flag = (flag || null != target);
				}
				if (flag)
				{
					if (target != null)
					{
						location = target.transform.position;
					}
					else
					{
						location = groundPosition;
					}
					if (this._playerTransform != null && this._muzzleTransform != null)
					{
						Vector3 b = new Vector3(0f, this._muzzleTransform.position.y - this._playerTransform.position.y, 0f);
						location += b;
						direction = (vector - this._playerTransform.position).normalized;
					}
					result = (null != target || AStarPathfindingUtils.CalculateDistanceToNavMeshOptimized(groundPosition, true) < GlobalBalanceData.Instance.offNavMeshClickDistanceTolerance);
				}
				else
				{
					if (this._playerTransform != null)
					{
						Vector3 zero = Vector3.zero;
						if (GameUtils.RaycastAgainstGroundPlane(ray, this._playerTransform.position, out zero))
						{
							direction = (zero - this._playerTransform.position).normalized;
							location = (groundPosition = zero);
							target = null;
							return false;
						}
					}
					target = null;
					location = default(Vector3);
					result = false;
				}
			}
		}
		finally
		{
		}
		return result;
	}

	// Token: 0x060025A1 RID: 9633 RVA: 0x000E3094 File Offset: 0x000E1294
	private Transform FindBroadPhaseTarget(Ray ray, float CastLength)
	{
		RaycastHit[] array = Physics.SphereCastAll(ray, GlobalBalanceData.Instance.fingerRadius, CastLength, SelectionLogic._characterLayers | SelectionLogic._groundLayer);
		if (array == null || array.Length == 0)
		{
			return null;
		}
		Selectable selectable = null;
		int num = -1;
		float num2 = -1f;
		for (int i = 0; i < array.Length; i++)
		{
			Selectable component = array[i].transform.GetComponent<Selectable>();
			int num3;
			if (null != component && component.IsCurrentlyBroadPhaseSelectable(out num3))
			{
				if (null == selectable)
				{
					selectable = component;
					num = num3;
				}
				else if (num3 > num)
				{
					selectable = component;
					num = num3;
				}
				else if (num3 == num)
				{
					if (num2 < 0f)
					{
						num2 = AstarMath.DistancePointSegment(ray.origin, ray.origin + ray.direction, selectable.transform.position);
					}
					float num4 = AstarMath.DistancePointSegment(ray.origin, ray.origin + ray.direction, component.transform.position);
					if (num4 < num2)
					{
						num2 = num4;
						selectable = component;
						num = num3;
					}
				}
			}
		}
		return (!(null != selectable)) ? null : selectable.transform;
	}

	// Token: 0x060025A2 RID: 9634 RVA: 0x000E31E0 File Offset: 0x000E13E0
	private IEnumerator QueueSingleTap(TapEvent tapEvent)
	{
		do
		{
			yield return null;
		}
		while (Time.time - this._lastTapTime < this.DoubleTapLength);
		if (!this._didDoubleTap)
		{
			EventManager.instance.Raise(tapEvent);
		}
		yield break;
	}

	// Token: 0x060025A3 RID: 9635 RVA: 0x000E320C File Offset: 0x000E140C
	private void DoDoubleTap(DoubleTapEvent doubleTapEvent)
	{
		base.StopCoroutine("QueueSingleTap");
		this._didDoubleTap = true;
		EventManager.instance.Raise(doubleTapEvent);
	}

	// Token: 0x060025A4 RID: 9636 RVA: 0x000E322C File Offset: 0x000E142C
	private float GetScreenDistanceInches(Vector2 from, Vector2 to)
	{
		float num = (Screen.dpi <= 0f) ? 200f : Screen.dpi;
		if (Application.platform == RuntimePlatform.Android && global::PerformanceManager.ResolutionScale < 0.99f)
		{
			num *= global::PerformanceManager.ResolutionScale;
		}
		return Vector2.Distance(from, to) / num;
	}

	// Token: 0x040030A7 RID: 12455
	public const int DEFAULT_MAX_TOUCHES = 2;

	// Token: 0x040030A8 RID: 12456
	private static int _characterLayers;

	// Token: 0x040030A9 RID: 12457
	private static int _groundLayer;

	// Token: 0x040030AA RID: 12458
	private int _firstFingerID;

	// Token: 0x040030AB RID: 12459
	private Player _owner;

	// Token: 0x040030AC RID: 12460
	private PlayerController _playerController;

	// Token: 0x040030AD RID: 12461
	private StatsComponent _playerVitals;

	// Token: 0x040030AE RID: 12462
	private bool _touchStartedOnPlayer;

	// Token: 0x040030AF RID: 12463
	private TouchWrapper _playerStartingTouch;

	// Token: 0x040030B0 RID: 12464
	private bool _playerLongPressStarted;

	// Token: 0x040030B1 RID: 12465
	private float _singleTouchStartTime;

	// Token: 0x040030B2 RID: 12466
	private bool _touchOverUI;

	// Token: 0x040030B3 RID: 12467
	private bool _longPressStarted;

	// Token: 0x040030B4 RID: 12468
	private float _lastTapTime;

	// Token: 0x040030B5 RID: 12469
	private Vector2 _lastTapPosition;

	// Token: 0x040030B6 RID: 12470
	private bool _didDoubleTap;

	// Token: 0x040030B7 RID: 12471
	private float TapLength = 0.15f;

	// Token: 0x040030B8 RID: 12472
	private float DoubleTapLength = 0.35f;

	// Token: 0x040030B9 RID: 12473
	private Transform _playerTransform;

	// Token: 0x040030BA RID: 12474
	private Transform _muzzleTransform;

	// Token: 0x040030BB RID: 12475
	private int _controlsEnableCounter;

	// Token: 0x040030BC RID: 12476
	private List<TouchWrapper> _validTouches = new List<TouchWrapper>();

	// Token: 0x040030BD RID: 12477
	private static int _maxTouches = 2;

	// Token: 0x040030BE RID: 12478
	private static int _defaultCharacterLayers;

	// Token: 0x040030BF RID: 12479
	private static int _defaultGroundLayers;
}
