using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002AA RID: 682
[ExecuteInEditMode]
public class Cinematic : MonoBehaviour
{
	// Token: 0x17000320 RID: 800
	// (get) Token: 0x06001679 RID: 5753 RVA: 0x000A1A4C File Offset: 0x0009FC4C
	public BezierSpline Spline
	{
		get
		{
			if (null == this._spline)
			{
				this._spline = base.gameObject.GetComponent<BezierSpline>();
				if (null == this._spline)
				{
					this._spline = base.gameObject.AddComponent<BezierSpline>();
				}
			}
			return this._spline;
		}
	}

	// Token: 0x17000321 RID: 801
	// (get) Token: 0x0600167A RID: 5754 RVA: 0x000A1AA4 File Offset: 0x0009FCA4
	public CinematicTiming TimingImplementation
	{
		get
		{
			if (this._timingImplementation != null)
			{
				return this._timingImplementation;
			}
			switch (this.cameraPositionTraversal)
			{
			case Cinematic.Traversal.TimedPointToPoint:
				this._timingImplementation = ((this._timingImplementation is CinematicLinearTiming) ? this._timingImplementation : new CinematicLinearTiming());
				break;
			case Cinematic.Traversal.TimedSpline:
				this._timingImplementation = ((this._timingImplementation is CinematicLinearTiming) ? this._timingImplementation : new CinematicLinearTiming());
				break;
			case Cinematic.Traversal.SpeedSpline:
				this._timingImplementation = ((this._timingImplementation is CinematicSpeedBasedTiming) ? this._timingImplementation : new CinematicSpeedBasedTiming());
				break;
			}
			return this._timingImplementation;
		}
	}

	// Token: 0x17000322 RID: 802
	// (get) Token: 0x0600167B RID: 5755 RVA: 0x000A1B70 File Offset: 0x0009FD70
	public CinematicPath PathImplementation
	{
		get
		{
			if (this._pathImplementation != null)
			{
				return this._pathImplementation;
			}
			switch (this.cameraPositionTraversal)
			{
			case Cinematic.Traversal.TimedPointToPoint:
				this._pathImplementation = ((this._pathImplementation is CinematicPointToPointPath) ? this._pathImplementation : new CinematicPointToPointPath());
				break;
			case Cinematic.Traversal.TimedSpline:
				this._pathImplementation = ((this._pathImplementation is CinematicSplinePath) ? this._pathImplementation : new CinematicSplinePath());
				break;
			case Cinematic.Traversal.SpeedSpline:
				this._pathImplementation = ((this._pathImplementation is CinematicSplinePath) ? this._pathImplementation : new CinematicSplinePath());
				break;
			}
			return this._pathImplementation;
		}
	}

	// Token: 0x0600167C RID: 5756 RVA: 0x000A1C3C File Offset: 0x0009FE3C
	public static Cinematic FindCinematic(string gameObjectRequired)
	{
		Cinematic result = null;
		Cinematic._allCinematics.TryGetValue(gameObjectRequired, out result);
		return result;
	}

	// Token: 0x0600167D RID: 5757 RVA: 0x000A1C5C File Offset: 0x0009FE5C
	public static void AddProgressPointCallback(Cinematic.ProgressPointDelegate callback)
	{
		Cinematic.RemoveProgressPointCallback(callback);
		Cinematic.onProgressPoint = (Cinematic.ProgressPointDelegate)Delegate.Combine(Cinematic.onProgressPoint, callback);
	}

	// Token: 0x0600167E RID: 5758 RVA: 0x000A1C7C File Offset: 0x0009FE7C
	public static void RemoveProgressPointCallback(Cinematic.ProgressPointDelegate callback)
	{
		Cinematic.onProgressPoint = (Cinematic.ProgressPointDelegate)Delegate.Remove(Cinematic.onProgressPoint, callback);
	}

	// Token: 0x0600167F RID: 5759 RVA: 0x000A1C94 File Offset: 0x0009FE94
	public static bool Play(Cinematic cinematicComp, GameObject localTo)
	{
		if (Application.isPlaying && Cinematic._isPlayFunctionBlocked)
		{
			Debug.Log("Cinematic.Play() : _isPlayFunctionBlocked is true");
			return false;
		}
		if (null == cinematicComp)
		{
			Debug.Log("Cinematic.Play() : null == cinematicComp");
			return false;
		}
		if (!cinematicComp.PathImplementation.IsCinematicAuthoredCorrectly(cinematicComp))
		{
			return false;
		}
		Cinematic._isPlayFunctionBlocked = true;
		if (null != Cinematic._activeCinematic)
		{
			Cinematic._activeCinematic.Stop();
		}
		Cinematic._activeCinematic = cinematicComp;
		cinematicComp.Play(localTo);
		Cinematic._isPlayFunctionBlocked = false;
		return true;
	}

	// Token: 0x06001680 RID: 5760 RVA: 0x000A1D20 File Offset: 0x0009FF20
	public static void PauseActiveCinematic()
	{
		if (null != Cinematic._activeCinematic)
		{
			Cinematic._activeCinematic.Pause();
		}
	}

	// Token: 0x06001681 RID: 5761 RVA: 0x000A1D3C File Offset: 0x0009FF3C
	public static void PauseSpecifiedCinematic(Cinematic cinematicComp)
	{
		if (Cinematic._activeCinematic == cinematicComp)
		{
			Cinematic.PauseActiveCinematic();
		}
	}

	// Token: 0x06001682 RID: 5762 RVA: 0x000A1D54 File Offset: 0x0009FF54
	public static void UnpauseActiveCinematic()
	{
		if (null != Cinematic._activeCinematic)
		{
			Cinematic._activeCinematic.Unpause();
		}
	}

	// Token: 0x06001683 RID: 5763 RVA: 0x000A1D70 File Offset: 0x0009FF70
	public static void SearchActiveCinematic(float time)
	{
		if (null != Cinematic._activeCinematic)
		{
			Cinematic._activeCinematic.Search(time);
		}
	}

	// Token: 0x06001684 RID: 5764 RVA: 0x000A1D90 File Offset: 0x0009FF90
	public static void UnpauseSpecifiedCinematic(Cinematic cinematicComp)
	{
		if (Cinematic._activeCinematic == cinematicComp)
		{
			Cinematic.UnpauseActiveCinematic();
		}
	}

	// Token: 0x06001685 RID: 5765 RVA: 0x000A1DA8 File Offset: 0x0009FFA8
	public static bool IsActiveCinematicPaused()
	{
		return null != Cinematic._activeCinematic && Cinematic._activeCinematic.IsPaused();
	}

	// Token: 0x06001686 RID: 5766 RVA: 0x000A1DC8 File Offset: 0x0009FFC8
	public static void GetCurrentCinematicTransform(ref Vector3 position, ref Quaternion rotation, ref float fieldOfView)
	{
		if (null != Cinematic._activeCinematic)
		{
			Cinematic._activeCinematic.GetTransform(ref position, ref rotation, ref fieldOfView);
		}
	}

	// Token: 0x06001687 RID: 5767 RVA: 0x000A1DE8 File Offset: 0x0009FFE8
	public static Cinematic.Switches GetCurrentCinematicSwitches()
	{
		if (null != Cinematic._activeCinematic)
		{
			return Cinematic._activeCinematic.switches;
		}
		return null;
	}

	// Token: 0x06001688 RID: 5768 RVA: 0x000A1E08 File Offset: 0x000A0008
	public static float Smooth(float x, CameraLerp.LerpSmoothing smoothing)
	{
		return GameUtils.SmoothMovement.CalculateMovement(x, smoothing);
	}

	// Token: 0x06001689 RID: 5769 RVA: 0x000A1E14 File Offset: 0x000A0014
	public static bool IsCinematicActive()
	{
		return null != Cinematic._activeCinematic;
	}

	// Token: 0x0600168A RID: 5770 RVA: 0x000A1E24 File Offset: 0x000A0024
	public static Cinematic GetActiveCinematic()
	{
		return Cinematic._activeCinematic;
	}

	// Token: 0x0600168B RID: 5771 RVA: 0x000A1E2C File Offset: 0x000A002C
	public static void StopActiveCinematic()
	{
		if (Cinematic._activeCinematic != null)
		{
			Cinematic._activeCinematic.Stop();
		}
	}

	// Token: 0x0600168C RID: 5772 RVA: 0x000A1E48 File Offset: 0x000A0048
	public void Stop()
	{
		if (this == Cinematic._activeCinematic)
		{
			if (this._skipButton != null)
			{
				UnityEngine.Object.Destroy(this._skipButton);
			}
			Cinematic._activeCinematic = null;
			this.Unpause();
			this._cinematicStartTime = -1f;
			EventManager.instance.Raise(new CinematicEvent(CinematicEvent.CinematicEventType.ending, this.switches));
			if (Cinematic.onProgressPoint != null)
			{
				Cinematic.onProgressPoint();
			}
		}
	}

	// Token: 0x0600168D RID: 5773 RVA: 0x000A1EC4 File Offset: 0x000A00C4
	public float CalculateCinematicTotalTime()
	{
		return this.TimingImplementation.CalculateCinematicTotalTime(this);
	}

	// Token: 0x0600168E RID: 5774 RVA: 0x000A1ED4 File Offset: 0x000A00D4
	public float GetCinematicCurrentTime()
	{
		float num = this.GetTime() - this._cinematicStartTime;
		return (!this.IsPaused()) ? num : Mathf.Min(num, this._pauseTime);
	}

	// Token: 0x0600168F RID: 5775 RVA: 0x000A1F0C File Offset: 0x000A010C
	public PlayerCameraComponent CacheCamera()
	{
		if (!this._cameraComponent)
		{
			this._cameraComponent = PlayerCameraComponent.GetPlayerCameraComponent();
		}
		return this._cameraComponent;
	}

	// Token: 0x06001690 RID: 5776 RVA: 0x000A1F30 File Offset: 0x000A0130
	public void SetCamera(PlayerCameraComponent newCamera)
	{
		this._cameraComponent = newCamera;
	}

	// Token: 0x06001691 RID: 5777 RVA: 0x000A1F3C File Offset: 0x000A013C
	private void OnEnable()
	{
		if (Application.isPlaying)
		{
			if (Cinematic._allCinematics.ContainsKey(base.name))
			{
				DebugSystem.LogError("Cinematic.OnEnable() : _allCinematics already contains a Cinematic named " + base.name);
			}
			else
			{
				Cinematic._allCinematics.Add(base.name, this);
			}
		}
		this.CacheCamera();
	}

	// Token: 0x06001692 RID: 5778 RVA: 0x000A1F9C File Offset: 0x000A019C
	private void Search(float time)
	{
		if (this.HasCinematicStarted() && time >= 0f && time <= this.CalculateCinematicTotalTime())
		{
			if (this.IsPaused())
			{
				this._pauseTime = time;
			}
			this._cinematicStartTime = this.GetTime() - time;
		}
	}

	// Token: 0x06001693 RID: 5779 RVA: 0x000A1FEC File Offset: 0x000A01EC
	private void OnDisable()
	{
		this.Stop();
		if (Application.isPlaying)
		{
			Cinematic._allCinematics.Remove(base.name);
		}
	}

	// Token: 0x06001694 RID: 5780 RVA: 0x000A2010 File Offset: 0x000A0210
	private void Update()
	{
		if (this.IsCinematicPlaying())
		{
			this.SnapToGameCamera();
			this.CalculateCinematicTotalTime();
			this.CalculateCameraTransform();
		}
		else
		{
			this.Stop();
		}
	}

	// Token: 0x06001695 RID: 5781 RVA: 0x000A2048 File Offset: 0x000A0248
	private void GetTransform(ref Vector3 position, ref Quaternion rotation, ref float fieldOfView)
	{
		position = this._currentCameraTransform.position;
		rotation = this._currentCameraTransform.rotation;
		fieldOfView = this._currentCameraTransform.fieldOfView;
	}

	// Token: 0x06001696 RID: 5782 RVA: 0x000A207C File Offset: 0x000A027C
	private void CalculateCameraTransform()
	{
		Cinematic.PosQuatFOV identity = Cinematic.PosQuatFOV.identity;
		float fromTime = 0f;
		Cinematic.CameraWayPoint fromWayPoint = null;
		Cinematic.PosQuatFOV identity2 = Cinematic.PosQuatFOV.identity;
		float toTime = 0f;
		Cinematic.CameraWayPoint toWayPoint = null;
		this.CalculateFromAndToWayPointTransformAndTime(ref fromWayPoint, ref identity, ref fromTime, ref toWayPoint, ref identity2, ref toTime);
		this._currentCameraTransform = this.TimingImplementation.InterpolateBetween(identity, fromTime, fromWayPoint, identity2, toTime, toWayPoint, this);
	}

	// Token: 0x06001697 RID: 5783 RVA: 0x000A20D4 File Offset: 0x000A02D4
	private void Play(GameObject localTo)
	{
		if (this.switches.ShouldShowSkipButton())
		{
			this._skipButton = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/GlobalUI_Elements/UI_SkipButton", UIHierarchyHelper.eUIType.Dynamic, new UIAnchor.Side?(UIAnchor.Side.Bottom), false);
		}
		this.Unpause();
		this.PositionRigOnStart(localTo);
		this.CacheCamera();
		this._cinematicStartTime = this.GetTime();
		this.SnapToGameCamera();
		this.CalculateCinematicTotalTime();
		this.CalculateCameraTransform();
		EventManager.instance.Raise(new CinematicEvent(CinematicEvent.CinematicEventType.starting, this.switches));
	}

	// Token: 0x06001698 RID: 5784 RVA: 0x000A2158 File Offset: 0x000A0358
	private void Pause()
	{
		if (!this.IsPaused())
		{
			this._pauseTime = this.GetCinematicCurrentTime();
		}
	}

	// Token: 0x06001699 RID: 5785 RVA: 0x000A2174 File Offset: 0x000A0374
	private void Unpause()
	{
		if (this.IsPaused())
		{
			this.Search(this._pauseTime);
			this._pauseTime = -1f;
		}
	}

	// Token: 0x0600169A RID: 5786 RVA: 0x000A21A4 File Offset: 0x000A03A4
	private bool IsPaused()
	{
		return this._pauseTime >= 0f;
	}

	// Token: 0x0600169B RID: 5787 RVA: 0x000A21B8 File Offset: 0x000A03B8
	private void PositionRigOnStart(GameObject localTo)
	{
		if (null != localTo)
		{
			Cinematic.Space space = this.cameraSpace;
			if (space != Cinematic.Space.objectPositionSpace)
			{
				if (space == Cinematic.Space.objectPositionOrientationSpace)
				{
					base.gameObject.transform.position = localTo.transform.position;
					base.gameObject.transform.rotation = localTo.transform.rotation;
				}
			}
			else
			{
				base.gameObject.transform.position = localTo.transform.position;
			}
		}
	}

	// Token: 0x0600169C RID: 5788 RVA: 0x000A224C File Offset: 0x000A044C
	private bool IsCinematicPlaying()
	{
		return this.HasCinematicStarted() && !this.HasCinematicEnded();
	}

	// Token: 0x0600169D RID: 5789 RVA: 0x000A2268 File Offset: 0x000A0468
	private bool HasCinematicStarted()
	{
		return this._cinematicStartTime > 0f && this == Cinematic._activeCinematic;
	}

	// Token: 0x0600169E RID: 5790 RVA: 0x000A2290 File Offset: 0x000A0490
	private bool HasCinematicEnded()
	{
		return this.HasCinematicStarted() && this.GetCinematicCurrentTime() > this.CalculateCinematicTotalTime();
	}

	// Token: 0x0600169F RID: 5791 RVA: 0x000A22B4 File Offset: 0x000A04B4
	private float GetTime()
	{
		if (Application.isPlaying)
		{
			return Time.time;
		}
		return Time.realtimeSinceStartup;
	}

	// Token: 0x060016A0 RID: 5792 RVA: 0x000A22CC File Offset: 0x000A04CC
	private void CalculateFromAndToWayPoint(ref Cinematic.CameraWayPoint fromWayPoint, ref Cinematic.CameraWayPoint toWayPoint)
	{
		Cinematic.PosQuatFOV identity = Cinematic.PosQuatFOV.identity;
		float num = 0f;
		Cinematic.PosQuatFOV identity2 = Cinematic.PosQuatFOV.identity;
		float num2 = 0f;
		this.CalculateFromAndToWayPointTransformAndTime(ref fromWayPoint, ref identity, ref num, ref toWayPoint, ref identity2, ref num2);
	}

	// Token: 0x060016A1 RID: 5793 RVA: 0x000A2304 File Offset: 0x000A0504
	private void CalculateFromAndToWayPointTransformAndTime(ref Cinematic.CameraWayPoint fromWayPoint, ref Cinematic.PosQuatFOV fromTransform, ref float fromTime, ref Cinematic.CameraWayPoint toWayPoint, ref Cinematic.PosQuatFOV toTransform, ref float toTime)
	{
		float cinematicCurrentTime = this.GetCinematicCurrentTime();
		if (null != this._cameraComponent)
		{
			this._cameraComponent.GetGameCameraTransform(ref fromTransform.position, ref fromTransform.rotation, ref fromTransform.fieldOfView);
		}
		toTransform = fromTransform;
		fromWayPoint = null;
		toWayPoint = fromWayPoint;
		fromTime = 0f;
		for (int i = 0; i < this.cameraWayPoints.Count; i++)
		{
			Cinematic.CameraWayPoint cameraWayPoint = this.cameraWayPoints[i];
			fromTime += cameraWayPoint.lerpInTime;
			if (cinematicCurrentTime < fromTime)
			{
				toTime = fromTime;
				toTransform = cameraWayPoint.CalculateTransform(this);
				toWayPoint = cameraWayPoint;
				fromTime -= cameraWayPoint.lerpInTime;
				return;
			}
			fromTransform = cameraWayPoint.CalculateTransform(this);
			fromWayPoint = cameraWayPoint;
			fromTime += cameraWayPoint.holdTime;
			if (cinematicCurrentTime < fromTime)
			{
				toTime = fromTime;
				toTransform = fromTransform;
				toWayPoint = fromWayPoint;
				fromTime -= cameraWayPoint.holdTime;
				return;
			}
			if (this.cameraWayPoints.Count - 1 == i)
			{
				toTime = fromTime + cameraWayPoint.lerpOutTime;
			}
		}
	}

	// Token: 0x060016A2 RID: 5794 RVA: 0x000A2428 File Offset: 0x000A0628
	public void SnapToGameCamera()
	{
		this.PathImplementation.SnapToGameCamera(this);
	}

	// Token: 0x04001276 RID: 4726
	private const float CinematicInactive = -1f;

	// Token: 0x04001277 RID: 4727
	private const float UnpauseTime = -1f;

	// Token: 0x04001278 RID: 4728
	public Cinematic.Switches switches = new Cinematic.Switches();

	// Token: 0x04001279 RID: 4729
	public CameraLerp.LerpSmoothing cameraLerpSmoothing = CameraLerp.LerpSmoothing.slowFastSlow;

	// Token: 0x0400127A RID: 4730
	public Cinematic.Space cameraSpace;

	// Token: 0x0400127B RID: 4731
	public Cinematic.Traversal cameraPositionTraversal;

	// Token: 0x0400127C RID: 4732
	[SerializeField]
	[HideInInspector]
	public bool attachStartPointToGameCamera;

	// Token: 0x0400127D RID: 4733
	[HideInInspector]
	[SerializeField]
	public bool attachEndPointToGameCamera;

	// Token: 0x0400127E RID: 4734
	[HideInInspector]
	public List<Cinematic.CameraWayPoint> cameraWayPoints = new List<Cinematic.CameraWayPoint>();

	// Token: 0x0400127F RID: 4735
	private static Cinematic.ProgressPointDelegate onProgressPoint = null;

	// Token: 0x04001280 RID: 4736
	private PlayerCameraComponent _cameraComponent;

	// Token: 0x04001281 RID: 4737
	private Cinematic.PosQuatFOV _currentCameraTransform = Cinematic.PosQuatFOV.identity;

	// Token: 0x04001282 RID: 4738
	private float _cinematicStartTime = -1f;

	// Token: 0x04001283 RID: 4739
	private float _pauseTime = -1f;

	// Token: 0x04001284 RID: 4740
	private GameObject _skipButton;

	// Token: 0x04001285 RID: 4741
	private BezierSpline _spline;

	// Token: 0x04001286 RID: 4742
	private CinematicTiming _timingImplementation;

	// Token: 0x04001287 RID: 4743
	private CinematicPath _pathImplementation;

	// Token: 0x04001288 RID: 4744
	private static Cinematic _activeCinematic = null;

	// Token: 0x04001289 RID: 4745
	private static bool _isPlayFunctionBlocked = false;

	// Token: 0x0400128A RID: 4746
	private static Dictionary<string, Cinematic> _allCinematics = new Dictionary<string, Cinematic>();

	// Token: 0x020002AB RID: 683
	public enum Space
	{
		// Token: 0x0400128C RID: 4748
		worldSpace,
		// Token: 0x0400128D RID: 4749
		objectPositionSpace,
		// Token: 0x0400128E RID: 4750
		objectPositionOrientationSpace
	}

	// Token: 0x020002AC RID: 684
	public enum Traversal
	{
		// Token: 0x04001290 RID: 4752
		TimedPointToPoint,
		// Token: 0x04001291 RID: 4753
		TimedSpline,
		// Token: 0x04001292 RID: 4754
		SpeedSpline
	}

	// Token: 0x020002AD RID: 685
	[Serializable]
	public class Switches
	{
		// Token: 0x060016A4 RID: 5796 RVA: 0x000A2450 File Offset: 0x000A0650
		public bool IsPlayerNavigationAllowedDuringCinematic()
		{
			return this.AllowPlayerNavigation;
		}

		// Token: 0x060016A5 RID: 5797 RVA: 0x000A2458 File Offset: 0x000A0658
		public bool IsNormalNPCBehaviourAllowed()
		{
			return this.AllowNormalNPCBehaviour;
		}

		// Token: 0x060016A6 RID: 5798 RVA: 0x000A2460 File Offset: 0x000A0660
		public bool ShouldHideUIDuringCinematic()
		{
			return this.HideUI;
		}

		// Token: 0x060016A7 RID: 5799 RVA: 0x000A2468 File Offset: 0x000A0668
		public bool AreLetterBoxBarsRequired()
		{
			return this.displayLetterBoxBars;
		}

		// Token: 0x060016A8 RID: 5800 RVA: 0x000A2470 File Offset: 0x000A0670
		public bool IsTransitionToStillCameraRequired()
		{
			return this._transitionToStillCamera;
		}

		// Token: 0x060016A9 RID: 5801 RVA: 0x000A2478 File Offset: 0x000A0678
		public void SetTransitionToStillCameraRequired(bool transitionToStill)
		{
			this._transitionToStillCamera = transitionToStill;
		}

		// Token: 0x060016AA RID: 5802 RVA: 0x000A2484 File Offset: 0x000A0684
		public bool ShouldShowSkipButton()
		{
			return this.ShowSkipButton;
		}

		// Token: 0x04001293 RID: 4755
		public bool AllowPlayerNavigation;

		// Token: 0x04001294 RID: 4756
		public bool AllowNormalNPCBehaviour;

		// Token: 0x04001295 RID: 4757
		public bool HideUI = true;

		// Token: 0x04001296 RID: 4758
		public bool displayLetterBoxBars = true;

		// Token: 0x04001297 RID: 4759
		public bool ShowSkipButton;

		// Token: 0x04001298 RID: 4760
		private bool _transitionToStillCamera;
	}

	// Token: 0x020002AE RID: 686
	[Serializable]
	public class FieldOfViewOverride
	{
		// Token: 0x060016AC RID: 5804 RVA: 0x000A24A0 File Offset: 0x000A06A0
		public bool IsValidOverride()
		{
			return this.fieldOfView > 0f;
		}

		// Token: 0x060016AD RID: 5805 RVA: 0x000A24B0 File Offset: 0x000A06B0
		public void RemoveOverride()
		{
			this.fieldOfView = -1f;
		}

		// Token: 0x060016AE RID: 5806 RVA: 0x000A24C0 File Offset: 0x000A06C0
		public float GetFieldOfView()
		{
			if (this.IsValidOverride())
			{
				return this.fieldOfView;
			}
			return GlobalCameraData.Instance.gameCameraFOV;
		}

		// Token: 0x04001299 RID: 4761
		private const float DoNotOverride = -1f;

		// Token: 0x0400129A RID: 4762
		public float fieldOfView = -1f;
	}

	// Token: 0x020002AF RID: 687
	[Serializable]
	public class CameraWayPoint
	{
		// Token: 0x060016B0 RID: 5808 RVA: 0x000A2538 File Offset: 0x000A0738
		public Cinematic.PosQuatFOV CalculateTransform(Cinematic cinematic)
		{
			Cinematic.PosQuatFOV identity = Cinematic.PosQuatFOV.identity;
			identity.fieldOfView = this.fieldOfView.GetFieldOfView();
			identity.position = cinematic.PathImplementation.CalculateWayPointPosition(this, cinematic);
			identity.rotation = this.CalculateRotationAtPosition(identity.position, cinematic.CacheCamera());
			return identity;
		}

		// Token: 0x060016B1 RID: 5809 RVA: 0x000A258C File Offset: 0x000A078C
		public Quaternion CalculateRotationAtPosition(Vector3 position, PlayerCameraComponent cameraComponent)
		{
			Quaternion result = Quaternion.identity;
			if (this.rotationMode == Cinematic.CameraWayPoint.RotationMode.LookAtGameObject)
			{
				if (null == this.wayPointTarget)
				{
					float num = 0f;
					Vector3 zero = Vector3.zero;
					if (null != cameraComponent)
					{
						cameraComponent.GetGameCameraTransform(ref zero, ref result, ref num);
					}
				}
				else
				{
					result = Quaternion.LookRotation(Vector3.Normalize(this.wayPointTarget.transform.position - position));
				}
			}
			else if (this.rotationMode == Cinematic.CameraWayPoint.RotationMode.RotationTool)
			{
				result = this.wayPointRotation;
			}
			return result;
		}

		// Token: 0x060016B2 RID: 5810 RVA: 0x000A2620 File Offset: 0x000A0820
		public static Quaternion LerpRotation(Cinematic.PosQuatFOV fromTransform, Cinematic.CameraWayPoint fromWayPoint, Cinematic.PosQuatFOV toTransform, Cinematic.CameraWayPoint toWayPoint, Vector3 lerpedPosition, Cinematic cinematic, float interpolationValue)
		{
			Quaternion quaternion = (fromWayPoint == null) ? fromTransform.rotation : fromWayPoint.CalculateRotationAtPosition(lerpedPosition, cinematic.CacheCamera());
			if (Cinematic.CameraWayPoint.DoRotationsRequireInterpolation(fromWayPoint, toWayPoint))
			{
				Quaternion b = (toWayPoint == null) ? toTransform.rotation : toWayPoint.CalculateRotationAtPosition(lerpedPosition, cinematic.CacheCamera());
				return Quaternion.Slerp(quaternion, b, interpolationValue);
			}
			return quaternion;
		}

		// Token: 0x060016B3 RID: 5811 RVA: 0x000A2688 File Offset: 0x000A0888
		private static bool DoRotationsRequireInterpolation(Cinematic.CameraWayPoint lhs, Cinematic.CameraWayPoint rhs)
		{
			return lhs != rhs && (lhs == null || rhs == null || lhs.rotationMode != Cinematic.CameraWayPoint.RotationMode.LookAtGameObject || rhs.rotationMode != Cinematic.CameraWayPoint.RotationMode.LookAtGameObject || ((!(null == lhs.wayPointTarget) || !(null == rhs.wayPointTarget)) && (null == lhs.wayPointTarget || null == rhs.wayPointTarget || lhs.wayPointTarget != rhs.wayPointTarget)));
		}

		// Token: 0x0400129B RID: 4763
		[NonSerialized]
		public bool isExpanded;

		// Token: 0x0400129C RID: 4764
		public GameObject wayPointObject;

		// Token: 0x0400129D RID: 4765
		public GameObject wayPointTarget;

		// Token: 0x0400129E RID: 4766
		public Cinematic.FieldOfViewOverride fieldOfView = new Cinematic.FieldOfViewOverride();

		// Token: 0x0400129F RID: 4767
		public float lerpInTime = 1f;

		// Token: 0x040012A0 RID: 4768
		public float holdTime;

		// Token: 0x040012A1 RID: 4769
		public float lerpOutTime = 1f;

		// Token: 0x040012A2 RID: 4770
		public float inSpeed = 10f;

		// Token: 0x040012A3 RID: 4771
		public float outSpeed = 10f;

		// Token: 0x040012A4 RID: 4772
		public float wayPointSplineTime;

		// Token: 0x040012A5 RID: 4773
		public Quaternion wayPointRotation = Quaternion.identity;

		// Token: 0x040012A6 RID: 4774
		public Cinematic.CameraWayPoint.RotationMode rotationMode;

		// Token: 0x020002B0 RID: 688
		public enum RotationMode
		{
			// Token: 0x040012A8 RID: 4776
			LookAtGameObject,
			// Token: 0x040012A9 RID: 4777
			RotationTool
		}
	}

	// Token: 0x020002B1 RID: 689
	public struct PosQuatFOV
	{
		// Token: 0x17000323 RID: 803
		// (get) Token: 0x060016B4 RID: 5812 RVA: 0x000A2720 File Offset: 0x000A0920
		public static Cinematic.PosQuatFOV identity
		{
			get
			{
				return new Cinematic.PosQuatFOV
				{
					position = Vector3.zero,
					rotation = Quaternion.identity,
					fieldOfView = 0f
				};
			}
		}

		// Token: 0x040012AA RID: 4778
		public Vector3 position;

		// Token: 0x040012AB RID: 4779
		public Quaternion rotation;

		// Token: 0x040012AC RID: 4780
		public float fieldOfView;
	}

	// Token: 0x02000B59 RID: 2905
	// (Invoke) Token: 0x060058A0 RID: 22688
	public delegate void ProgressPointDelegate();
}
