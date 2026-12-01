using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200032F RID: 815
[ExecuteInEditMode]
public class PlayerCameraComponent : MonoBehaviour
{
	// Token: 0x170003C8 RID: 968
	// (set) Token: 0x06001BB8 RID: 7096 RVA: 0x000BAF10 File Offset: 0x000B9110
	public Transform TargetNormal
	{
		set
		{
			this._targetNormal = value;
			if (null != this._targetNormal)
			{
				this.StartDefaultGameCamera();
			}
		}
	}

	// Token: 0x170003C9 RID: 969
	// (get) Token: 0x06001BB9 RID: 7097 RVA: 0x000BAF30 File Offset: 0x000B9130
	// (set) Token: 0x06001BBA RID: 7098 RVA: 0x000BAF38 File Offset: 0x000B9138
	public static PlayerCameraComponent Instance { get; private set; }

	// Token: 0x170003CA RID: 970
	// (get) Token: 0x06001BBB RID: 7099 RVA: 0x000BAF40 File Offset: 0x000B9140
	public Camera GetCamera
	{
		get
		{
			return this._mainCamera;
		}
	}

	// Token: 0x170003CB RID: 971
	// (get) Token: 0x06001BBC RID: 7100 RVA: 0x000BAF48 File Offset: 0x000B9148
	public bool IsCinematicActive
	{
		get
		{
			return this._isCinematicActive;
		}
	}

	// Token: 0x170003CC RID: 972
	// (get) Token: 0x06001BBD RID: 7101 RVA: 0x000BAF50 File Offset: 0x000B9150
	private Transform CachedTransform
	{
		get
		{
			if (null == this._cachedTransform)
			{
				this._cachedTransform = base.transform;
			}
			return this._cachedTransform;
		}
	}

	// Token: 0x06001BBE RID: 7102 RVA: 0x000BAF78 File Offset: 0x000B9178
	public void SetTargetParallaxEffectMagnifierForFrame(float magnifier)
	{
		this._targetParallaxEffectMagnifier = Mathf.Min(this._targetParallaxEffectMagnifier, magnifier);
	}

	// Token: 0x06001BBF RID: 7103 RVA: 0x000BAF8C File Offset: 0x000B918C
	public static PlayerCameraComponent GetPlayerCameraComponent()
	{
		PlayerCameraComponent result = null;
		if (Application.isPlaying)
		{
			Camera main = Camera.main;
			if (null != main && null != main.gameObject)
			{
				result = main.gameObject.GetComponent<PlayerCameraComponent>();
			}
		}
		else
		{
			result = (UnityEngine.Object.FindObjectOfType(typeof(PlayerCameraComponent)) as PlayerCameraComponent);
		}
		return result;
	}

	// Token: 0x06001BC0 RID: 7104 RVA: 0x000BAFF0 File Offset: 0x000B91F0
	public bool CalculateNormalizedCameraForwardXZ(ref Vector3 cameraForwardXZ)
	{
		Quaternion rotation = base.transform.rotation;
		cameraForwardXZ = GameUtils.CalculateForwardVector(rotation);
		return GameUtils.NormalizeXZ(ref cameraForwardXZ);
	}

	// Token: 0x06001BC1 RID: 7105 RVA: 0x000BB01C File Offset: 0x000B921C
	public void SetZoomDistance(float dist)
	{
		this._zoomDistance = GlobalCameraData.Instance.ClampZoom(dist);
		LightingUtils.SetZoomDistance(this._zoomDistance);
	}

	// Token: 0x06001BC2 RID: 7106 RVA: 0x000BB03C File Offset: 0x000B923C
	public float GetZoomDistance()
	{
		return this._zoomDistance;
	}

	// Token: 0x06001BC3 RID: 7107 RVA: 0x000BB044 File Offset: 0x000B9244
	private void Awake()
	{
		PlayerCameraComponent.Instance = this;
	}

	// Token: 0x06001BC4 RID: 7108 RVA: 0x000BB04C File Offset: 0x000B924C
	private void OnDestroy()
	{
		PlayerCameraComponent.Instance = null;
	}

	// Token: 0x06001BC5 RID: 7109 RVA: 0x000BB054 File Offset: 0x000B9254
	private void Start()
	{
		this._rayHitDistComparer = new PlayerCameraComponent.RayHitDistComparer();
		this._mainCamera = Camera.main;
		if (null != this._mainCamera)
		{
			this._mainCamera.useOcclusionCulling = false;
		}
	}

	// Token: 0x06001BC6 RID: 7110 RVA: 0x000BB08C File Offset: 0x000B928C
	private void OnEnable()
	{
		this._gameCameraPosition = base.transform.position;
		this._gameCameraRotation = base.transform.rotation;
		this._gameCameraFieldOfView = this.GetFieldOfView();
		EventManager.instance.AddListener<CinematicEvent>(new EventManager.EventDelegate<CinematicEvent>(this.OnCinematicEvent), 0);
		EventManager.instance.AddListener<TwoFingerTouchStartEvent>(new EventManager.EventDelegate<TwoFingerTouchStartEvent>(this.OnTwoFingerTouchStartEvent), 0);
		EventManager.instance.AddListener<TwoFingerTouchUpdateEvent>(new EventManager.EventDelegate<TwoFingerTouchUpdateEvent>(this.OnTwoFingerTouchUpdateEvent), 0);
		this._updateVisibilityIncludeLayers = (1 << LayerMask.NameToLayer("Obstacle") | 1 << LayerMask.NameToLayer("Default") | 1 << LayerMask.NameToLayer("Player"));
		this._updateVisibilityPlayerLayer = LayerMask.NameToLayer("Player");
	}

	// Token: 0x06001BC7 RID: 7111 RVA: 0x000BB154 File Offset: 0x000B9354
	private void OnDisable()
	{
		EventManager.instance.RemoveListener<CinematicEvent>(new EventManager.EventDelegate<CinematicEvent>(this.OnCinematicEvent));
		EventManager.instance.RemoveListener<TwoFingerTouchStartEvent>(new EventManager.EventDelegate<TwoFingerTouchStartEvent>(this.OnTwoFingerTouchStartEvent));
		EventManager.instance.RemoveListener<TwoFingerTouchUpdateEvent>(new EventManager.EventDelegate<TwoFingerTouchUpdateEvent>(this.OnTwoFingerTouchUpdateEvent));
	}

	// Token: 0x06001BC8 RID: 7112 RVA: 0x000BB1A4 File Offset: 0x000B93A4
	public void SetFieldOfViewDefault()
	{
		this.SetFieldOfView(GlobalCameraData.Instance.gameCameraFOV);
	}

	// Token: 0x06001BC9 RID: 7113 RVA: 0x000BB1B8 File Offset: 0x000B93B8
	private void CacheCamera()
	{
		if (null == this._camComp)
		{
			this._camComp = base.GetComponent<Camera>();
		}
	}

	// Token: 0x06001BCA RID: 7114 RVA: 0x000BB1D8 File Offset: 0x000B93D8
	private void SetFieldOfView(float FOV)
	{
		this.CacheCamera();
		this._camComp.fieldOfView = FOV;
	}

	// Token: 0x06001BCB RID: 7115 RVA: 0x000BB1EC File Offset: 0x000B93EC
	public void SetNearClippingPlaneDefault()
	{
		this.CacheCamera();
		if (null != this._camComp && null != GlobalCameraData.Instance)
		{
			this._camComp.nearClipPlane = GlobalCameraData.Instance.nearClippingPlane;
		}
	}

	// Token: 0x06001BCC RID: 7116 RVA: 0x000BB238 File Offset: 0x000B9438
	private float GetFieldOfView()
	{
		this.CacheCamera();
		return this._camComp.fieldOfView;
	}

	// Token: 0x06001BCD RID: 7117 RVA: 0x000BB24C File Offset: 0x000B944C
	private void TiltCamera(float tiltDeg)
	{
		base.transform.rotation *= Quaternion.AngleAxis(tiltDeg, Vector3.right);
	}

	// Token: 0x06001BCE RID: 7118 RVA: 0x000BB27C File Offset: 0x000B947C
	public void EnterGameCamera(ref List<GameObject> targets, ref GameCameraParams gameCamParams, CameraLerp lerp)
	{
		GameCameraBehavior newGameCamera = new GameCameraBehavior(ref targets, gameCamParams, this);
		this.AddNewBehavior(newGameCamera, lerp);
	}

	// Token: 0x06001BCF RID: 7119 RVA: 0x000BB29C File Offset: 0x000B949C
	public void EnterWorldCamera(WorldCameraParams worldCamParams, CameraLerp lerp)
	{
		WorldCameraBehavior newGameCamera = new WorldCameraBehavior(worldCamParams);
		this.AddNewBehavior(newGameCamera, lerp);
	}

	// Token: 0x06001BD0 RID: 7120 RVA: 0x000BB2B8 File Offset: 0x000B94B8
	public void EnterAttachedCamera(GameObject from, GameObject to, float fieldOfView, CameraLerp lerp)
	{
		AttachedCameraBehavior newGameCamera = new AttachedCameraBehavior(from, to, fieldOfView);
		this.AddNewBehavior(newGameCamera, lerp);
	}

	// Token: 0x06001BD1 RID: 7121 RVA: 0x000BB2D8 File Offset: 0x000B94D8
	public void EnterFixedOffsetGameCamera(CameraLerp lerp)
	{
		this.AddNewBehavior(this.SetUpDefaultGameCamera(), lerp);
	}

	// Token: 0x06001BD2 RID: 7122 RVA: 0x000BB2E8 File Offset: 0x000B94E8
	public void EnterStillCamera()
	{
		this._stillCameraPosition = base.transform.position;
		this._stillCameraRotation = base.transform.rotation;
		this._isStillCamActive = true;
	}

	// Token: 0x06001BD3 RID: 7123 RVA: 0x000BB320 File Offset: 0x000B9520
	public void GetGameCameraTransform(ref Vector3 position, ref Quaternion rotation, ref float FOV)
	{
		position = this._gameCameraPosition;
		this.GetGameCameraOrientation(ref rotation);
		FOV = this._gameCameraFieldOfView;
	}

	// Token: 0x06001BD4 RID: 7124 RVA: 0x000BB340 File Offset: 0x000B9540
	public void GetGameCameraOrientation(ref Quaternion rotation)
	{
		rotation = this._gameCameraRotation;
	}

	// Token: 0x06001BD5 RID: 7125 RVA: 0x000BB350 File Offset: 0x000B9550
	public void GetNewestCameraBehaviorTransform(ref Vector3 position, ref Quaternion rotation, ref float fieldOfView)
	{
		if (this.GetNewestRunningBehaviorIndex() >= 0)
		{
			BaseCameraBehavior behavior = this._runningBehaviors[this.GetNewestRunningBehaviorIndex()].behavior;
			behavior.GetPosition(ref position);
			behavior.GetRotation(ref rotation);
			fieldOfView = behavior.GetFieldOfView();
		}
	}

	// Token: 0x06001BD6 RID: 7126 RVA: 0x000BB398 File Offset: 0x000B9598
	public bool IsCameraTransitioning()
	{
		return this._runningBehaviors != null && this._runningBehaviors.Count > 1;
	}

	// Token: 0x06001BD7 RID: 7127 RVA: 0x000BB3B8 File Offset: 0x000B95B8
	public void Update()
	{
		if (Application.isPlaying)
		{
			this.InternalUpdate();
		}
	}

	// Token: 0x06001BD8 RID: 7128 RVA: 0x000BB3CC File Offset: 0x000B95CC
	private void InternalUpdate()
	{
		Vector3 targetPosition = this.GetTargetPosition();
		this.UpdateCameraBehaviors(targetPosition);
		if (!this._isCinematicActive)
		{
			this.CachedTransform.position = this._gameCameraPosition;
			this.CachedTransform.rotation = this._gameCameraRotation;
			this.SetFieldOfView(this._gameCameraFieldOfView);
			if (null != this._targetNormal)
			{
				this.UpdateObstacleVisibility(this._targetNormal.position);
			}
		}
		if (this._isCinematicActive)
		{
			Vector3 zero = Vector3.zero;
			Quaternion identity = Quaternion.identity;
			float fieldOfView = 0f;
			Cinematic.GetCurrentCinematicTransform(ref zero, ref identity, ref fieldOfView);
			this.CachedTransform.position = zero;
			this.CachedTransform.rotation = identity;
			this.SetFieldOfView(fieldOfView);
		}
		if (this._shaking)
		{
			this.CachedTransform.localPosition += this._shakeTransform.position;
		}
		if (this._isStillCamActive)
		{
			this.CachedTransform.position = this._stillCameraPosition;
			this.CachedTransform.rotation = this._stillCameraRotation;
		}
		if (Application.isPlaying)
		{
			if (this._isCinematicActive || !this.IsNewestRunningBehaviorDefaultCamera())
			{
				this.SetTargetParallaxEffectMagnifierForFrame(0f);
			}
			this.UpdateGyros();
			this.CachedTransform.rotation = this.ApplyGyros(this.CachedTransform.rotation);
		}
	}

	// Token: 0x06001BD9 RID: 7129 RVA: 0x000BB530 File Offset: 0x000B9730
	public void UpdateObstacleVisibility(Vector3 targetPos)
	{
		if (!this.useTransparency)
		{
			return;
		}
		if (this._mainCamera == null)
		{
			return;
		}
		if (Time.time >= this._lastObstacleUpdate + 0.25f)
		{
			Vector3 position = this._mainCamera.WorldToScreenPoint(targetPos);
			Ray ray = this._mainCamera.ScreenPointToRay(position);
			this.rayHits = null;
			this.rayHits = Physics.SphereCastAll(ray, 1.1f, 200f, this._updateVisibilityIncludeLayers);
			this._lastObstacleUpdate = Time.time;
			if (this.rayHits != null && this.rayHits.Length > 0)
			{
				Array.Sort<RaycastHit>(this.rayHits, this._rayHitDistComparer);
			}
		}
		if (this.rayHits != null && this.rayHits.Length > 0)
		{
			for (int i = 0; i < this.rayHits.Length; i++)
			{
				Transform transform = this.rayHits[i].transform;
				if (null != transform && transform.gameObject.layer == this._updateVisibilityPlayerLayer)
				{
					break;
				}
				DynamicVisibilityComponent dynamicVisibilityComponent = (!(null != transform)) ? null : transform.GetComponentInChildren<DynamicVisibilityComponent>();
				if (dynamicVisibilityComponent != null)
				{
					if (!this._fadingComponents.Contains(dynamicVisibilityComponent))
					{
						this._fadingComponents.Add(dynamicVisibilityComponent);
					}
					dynamicVisibilityComponent.FadeOut();
				}
			}
		}
		for (int j = this._fadingComponents.Count - 1; j >= 0; j--)
		{
			DynamicVisibilityComponent dynamicVisibilityComponent2 = this._fadingComponents[j];
			if (dynamicVisibilityComponent2 == null)
			{
				this._fadingComponents.RemoveAt(j);
			}
			else if (dynamicVisibilityComponent2.FadeOutFrameCount != Time.frameCount && dynamicVisibilityComponent2.FadeIn())
			{
				this._fadingComponents.RemoveAt(j);
			}
		}
	}

	// Token: 0x06001BDA RID: 7130 RVA: 0x000BB718 File Offset: 0x000B9918
	public void StartShake(Vector3 intensity, float duration)
	{
		if (GameUtils.ContainsNaNs(intensity))
		{
			return;
		}
		float sqrMagnitude = intensity.sqrMagnitude;
		if (sqrMagnitude > 400f)
		{
			return;
		}
		if (this._shaking && sqrMagnitude > this._lastShakeSqrMagnitude)
		{
			this.EndShake();
		}
		if (!this._shaking)
		{
			this._shaking = true;
			if (this._shakeTransform == null)
			{
				this._shakeTransform = new GameObject
				{
					name = "Camera Shaker"
				}.transform;
			}
			this._shakeTransform.localPosition = Vector3.zero;
			this._shakeTransform.localEulerAngles = Vector3.zero;
			this._shakeTransform.localScale = Vector3.one;
			this._lastShakeSqrMagnitude = intensity.sqrMagnitude;
			this._activeShakeName = "cameraShake" + Time.time;
			intensity *= 3f;
			iTween.ShakePosition(this._shakeTransform.gameObject, iTween.Hash(new object[]
			{
				"name",
				this._activeShakeName,
				"isLocal",
				true,
				"amount",
				intensity,
				"time",
				duration,
				"oncompletetarget",
				base.gameObject,
				"oncomplete",
				"OnShakeComplete"
			}));
		}
	}

	// Token: 0x06001BDB RID: 7131 RVA: 0x000BB88C File Offset: 0x000B9A8C
	public void OnShakeComplete()
	{
		this._shaking = false;
		if (this._shakeTransform != null)
		{
			this._shakeTransform.localPosition = Vector3.zero;
			this._shakeTransform.localEulerAngles = Vector3.zero;
			this._shakeTransform.localScale = Vector3.one;
		}
	}

	// Token: 0x06001BDC RID: 7132 RVA: 0x000BB8E4 File Offset: 0x000B9AE4
	public void EndShake()
	{
		if (this._shaking)
		{
			this._shaking = false;
			iTween.StopByName(this._shakeTransform.gameObject, this._activeShakeName);
		}
	}

	// Token: 0x06001BDD RID: 7133 RVA: 0x000BB91C File Offset: 0x000B9B1C
	public void SetInitialCameraPosition()
	{
		if (this._targetNormal == null)
		{
			return;
		}
		this.StartDefaultGameCamera();
	}

	// Token: 0x06001BDE RID: 7134 RVA: 0x000BB938 File Offset: 0x000B9B38
	private string DisplayCameraInformation()
	{
		string empty = string.Empty;
		Camera[] array = (Camera[])UnityEngine.Object.FindObjectsOfType(typeof(Camera));
		for (int i = 0; i < array.Length; i++)
		{
			bool enabled = array[i].enabled;
			string text = (!enabled) ? ("Enable: " + array[i].name) : ("Disable: " + array[i].name);
			array[i].enabled = GUILayout.Toggle(enabled, text, "Button", new GUILayoutOption[0]);
		}
		return empty;
	}

	// Token: 0x06001BDF RID: 7135 RVA: 0x000BB9D0 File Offset: 0x000B9BD0
	private void UpdateCameraBehaviors(Vector3 cameraTargetPos)
	{
		if (Application.isPlaying && this._runningBehaviors.Count > 0)
		{
			for (int i = this.GetOldestRunningBehaviorIndex(); i <= this.GetNewestRunningBehaviorIndex(); i++)
			{
				if (this.IsDefaultGameCamera(this._runningBehaviors[i].behavior))
				{
					(this._runningBehaviors[i].behavior as GameCameraBehavior).LerpGameCameraToPositionAndRotation(cameraTargetPos, this);
				}
				else
				{
					this._runningBehaviors[i].behavior.Update(this);
				}
				if (!this._runningBehaviors[i].HasLerpStyleBeenSet())
				{
					BaseCameraBehavior from = (this.GetOldestRunningBehaviorIndex() != i) ? this._runningBehaviors[i - 1].behavior : null;
					this._runningBehaviors[i].lerpStyle = CameraLerp.DetermineBestLerpStyle(from, this._runningBehaviors[i].behavior);
				}
				this._runningBehaviors[i].behavior.GetLookAt(ref this._runningBehaviorResult.lookAt);
				this._runningBehaviors[i].behavior.GetRotation(ref this._runningBehaviorResult.rotation);
				this._runningBehaviorResult.distFromLookAt = this._runningBehaviors[i].behavior.GetDistFromLookAt();
				this._runningBehaviorResult.fieldOfView = this._runningBehaviors[i].behavior.GetFieldOfView();
				float x = (this.GetOldestRunningBehaviorIndex() != i) ? Mathf.Clamp01(this._runningBehaviors[i].CalculateLerpValue()) : 1f;
				float interpolate = 1f;
				if (this.GetOldestRunningBehaviorIndex() != i && !this._runningBehaviors[i].IsFullyBlendedIn())
				{
					interpolate = Cinematic.Smooth(x, this._runningBehaviors[i].lerp.dialogueCameraLerpSmoothing);
				}
				PlayerCameraComponent.BlendedCameraBehavior.BlendedCameraOutput.Lerp(ref this._blendedResult, ref this._blendedResult, ref this._runningBehaviorResult, this._runningBehaviors[i].lerpStyle, interpolate);
			}
			this._gameCameraPosition = this._blendedResult.CalculatePosition();
			this._gameCameraRotation = this._blendedResult.CalculateRotation();
			this._gameCameraFieldOfView = this._blendedResult.fieldOfView;
		}
		this.RemoveRunningBehaviors();
	}

	// Token: 0x06001BE0 RID: 7136 RVA: 0x000BBC28 File Offset: 0x000B9E28
	private bool IsDefaultGameCamera(BaseCameraBehavior baseBehavior)
	{
		GameCameraBehavior gameCameraBehavior = baseBehavior as GameCameraBehavior;
		return gameCameraBehavior != null && gameCameraBehavior.IsGameCamera() && gameCameraBehavior.HasSingleTarget((!(null != this._targetNormal)) ? null : this._targetNormal.gameObject);
	}

	// Token: 0x06001BE1 RID: 7137 RVA: 0x000BBC78 File Offset: 0x000B9E78
	private void RemoveRunningBehaviors()
	{
		for (int i = this.GetNewestRunningBehaviorIndex(); i > this.GetOldestRunningBehaviorIndex(); i--)
		{
			if (this._runningBehaviors[i].IsFullyBlendedIn())
			{
				this._runningBehaviors.RemoveRange(0, i);
				break;
			}
		}
	}

	// Token: 0x06001BE2 RID: 7138 RVA: 0x000BBCCC File Offset: 0x000B9ECC
	private int GetNewestRunningBehaviorIndex()
	{
		return this._runningBehaviors.Count - 1;
	}

	// Token: 0x06001BE3 RID: 7139 RVA: 0x000BBCDC File Offset: 0x000B9EDC
	private int GetOldestRunningBehaviorIndex()
	{
		return 0;
	}

	// Token: 0x06001BE4 RID: 7140 RVA: 0x000BBCE0 File Offset: 0x000B9EE0
	private bool IsNewestRunningBehaviorDefaultCamera()
	{
		return Application.isPlaying && this._runningBehaviors.Count > 0 && this.IsDefaultGameCamera(this._runningBehaviors[this.GetNewestRunningBehaviorIndex()].behavior);
	}

	// Token: 0x06001BE5 RID: 7141 RVA: 0x000BBD28 File Offset: 0x000B9F28
	private void OnTweenViewport(float f)
	{
	}

	// Token: 0x06001BE6 RID: 7142 RVA: 0x000BBD2C File Offset: 0x000B9F2C
	private void OnCinematicEvent(CinematicEvent evt)
	{
		if (evt.GetCinematicEventType() == CinematicEvent.CinematicEventType.starting)
		{
			this._isCinematicActive = true;
		}
		else if (evt.GetCinematicEventType() == CinematicEvent.CinematicEventType.ending)
		{
			this._isCinematicActive = false;
			if (evt.GetSwitches().IsTransitionToStillCameraRequired())
			{
				this.EnterStillCamera();
			}
		}
	}

	// Token: 0x06001BE7 RID: 7143 RVA: 0x000BBD7C File Offset: 0x000B9F7C
	private void AddNewBehavior(BaseCameraBehavior newGameCamera, CameraLerp lerp)
	{
		this.SetNearClippingPlaneDefault();
		if (this.GetNewestRunningBehaviorIndex() >= 0)
		{
			if (PlayerCameraComponent.BlendedCameraBehavior.IsCut(lerp))
			{
				this._runningBehaviors.Clear();
			}
			else if (this._runningBehaviors[this.GetNewestRunningBehaviorIndex()].behavior.IsEqualTo(newGameCamera))
			{
				return;
			}
		}
		PlayerCameraComponent.BlendedCameraBehavior item = new PlayerCameraComponent.BlendedCameraBehavior(lerp, newGameCamera);
		this._runningBehaviors.Add(item);
	}

	// Token: 0x06001BE8 RID: 7144 RVA: 0x000BBDEC File Offset: 0x000B9FEC
	private void OnTwoFingerTouchStartEvent(TwoFingerTouchStartEvent evt)
	{
		this._initialPinch = evt.screenPosition2 - evt.screenPosition1;
		this.StartPinch();
	}

	// Token: 0x06001BE9 RID: 7145 RVA: 0x000BBE0C File Offset: 0x000BA00C
	private void OnTwoFingerTouchUpdateEvent(TwoFingerTouchUpdateEvent evt)
	{
		float pinchRatio = (evt.screenPosition2 - evt.screenPosition1).magnitude / this._initialPinch.magnitude;
		this.UpdatePinch(pinchRatio);
	}

	// Token: 0x06001BEA RID: 7146 RVA: 0x000BBE48 File Offset: 0x000BA048
	private void StartPinch()
	{
		this._pinchStartDistance = this._zoomDistance;
	}

	// Token: 0x06001BEB RID: 7147 RVA: 0x000BBE58 File Offset: 0x000BA058
	private void UpdatePinch(float pinchRatio)
	{
		this.SetZoomDistance(this._pinchStartDistance + this.zoomSpeed * (1f - pinchRatio));
	}

	// Token: 0x06001BEC RID: 7148 RVA: 0x000BBE78 File Offset: 0x000BA078
	public void OnDrawDebug()
	{
	}

	// Token: 0x06001BED RID: 7149 RVA: 0x000BBE7C File Offset: 0x000BA07C
	public void OnDebugGUI()
	{
	}

	// Token: 0x06001BEE RID: 7150 RVA: 0x000BBE80 File Offset: 0x000BA080
	private void UpdateGyros()
	{
		if (this._parallaxMonitor == null)
		{
			this._parallaxMonitor = new ParallaxGyroMonitor();
		}
		this._parallaxMonitor.Update();
		this.UpdateGyroMagnifier();
	}

	// Token: 0x06001BEF RID: 7151 RVA: 0x000BBEAC File Offset: 0x000BA0AC
	private void UpdateGyroMagnifier()
	{
		float num = Time.deltaTime / 2f;
		float num2 = this._targetParallaxEffectMagnifier - this._currentParallaxEffectMagnifier;
		num = Mathf.Clamp(num, -Mathf.Abs(num2), Mathf.Abs(num2));
		num = ((num2 >= 0f) ? num : (-num));
		this._currentParallaxEffectMagnifier += num;
		this._targetParallaxEffectMagnifier = 1f;
	}

	// Token: 0x06001BF0 RID: 7152 RVA: 0x000BBF14 File Offset: 0x000BA114
	private Quaternion ApplyGyros(Quaternion initialRotation)
	{
		Quaternion identity = Quaternion.identity;
		identity.eulerAngles = this._parallaxMonitor.RotationValue * this._currentParallaxEffectMagnifier;
		return initialRotation * identity;
	}

	// Token: 0x06001BF1 RID: 7153 RVA: 0x000BBF4C File Offset: 0x000BA14C
	private GameCameraBehavior SetUpDefaultGameCamera()
	{
		GameCameraBehavior gameCameraBehavior = new GameCameraBehavior();
		List<GameObject> list = new List<GameObject>();
		if (Application.isPlaying && null != this._targetNormal)
		{
			list.Add(this._targetNormal.gameObject);
		}
		gameCameraBehavior.SetTargets(ref list);
		if (null != this._targetNormal)
		{
			gameCameraBehavior.SetGameCameraPositionAndRotation(this._targetNormal.position, this);
		}
		return gameCameraBehavior;
	}

	// Token: 0x06001BF2 RID: 7154 RVA: 0x000BBFC0 File Offset: 0x000BA1C0
	private void StartDefaultGameCamera()
	{
		GameCameraBehavior gameCameraBehavior = null;
		if (Application.isPlaying)
		{
			this.EnterFixedOffsetGameCamera(null);
			gameCameraBehavior = (GameCameraBehavior)this._runningBehaviors[0].behavior;
		}
		if (gameCameraBehavior != null)
		{
			gameCameraBehavior.GetPosition(ref this._gameCameraPosition);
			gameCameraBehavior.GetRotation(ref this._gameCameraRotation);
			this._gameCameraFieldOfView = gameCameraBehavior.GetFieldOfView();
			base.transform.position = this._gameCameraPosition;
			base.transform.rotation = this._gameCameraRotation;
			this.SetFieldOfView(this._gameCameraFieldOfView);
		}
	}

	// Token: 0x06001BF3 RID: 7155 RVA: 0x000BC050 File Offset: 0x000BA250
	private Vector3 GetTargetPosition()
	{
		if (null != this._targetNormal)
		{
			return this._targetNormal.position;
		}
		return Vector3.zero;
	}

	// Token: 0x040015E1 RID: 5601
	public const float TransitionImmediate = -1f;

	// Token: 0x040015E2 RID: 5602
	private const float GlobalShakeIntensityScale = 3f;

	// Token: 0x040015E3 RID: 5603
	private const float DefaultGyroMagnifier = 1f;

	// Token: 0x040015E4 RID: 5604
	public PlayerCameraComponent.eDebugCameraType debugCamera = PlayerCameraComponent.eDebugCameraType.None;

	// Token: 0x040015E5 RID: 5605
	public bool drawDebug;

	// Token: 0x040015E6 RID: 5606
	public float zoomSpeed = 0.5f;

	// Token: 0x040015E7 RID: 5607
	private float _pinchStartDistance;

	// Token: 0x040015E8 RID: 5608
	private Vector3 _initialPinch;

	// Token: 0x040015E9 RID: 5609
	private bool _shaking;

	// Token: 0x040015EA RID: 5610
	private Transform _shakeTransform;

	// Token: 0x040015EB RID: 5611
	private float _lastShakeSqrMagnitude;

	// Token: 0x040015EC RID: 5612
	private string _activeShakeName;

	// Token: 0x040015ED RID: 5613
	private float _zoomDistance = 1f;

	// Token: 0x040015EE RID: 5614
	[SerializeField]
	private Transform _targetNormal;

	// Token: 0x040015EF RID: 5615
	private Camera _mainCamera;

	// Token: 0x040015F0 RID: 5616
	private List<DynamicVisibilityComponent> _fadingComponents = new List<DynamicVisibilityComponent>();

	// Token: 0x040015F1 RID: 5617
	public bool useTransparency = true;

	// Token: 0x040015F2 RID: 5618
	private Vector3 _gameCameraPosition = default(Vector3);

	// Token: 0x040015F3 RID: 5619
	private Quaternion _gameCameraRotation = default(Quaternion);

	// Token: 0x040015F4 RID: 5620
	private float _gameCameraFieldOfView;

	// Token: 0x040015F5 RID: 5621
	private Vector3 _stillCameraPosition = default(Vector3);

	// Token: 0x040015F6 RID: 5622
	private Quaternion _stillCameraRotation = default(Quaternion);

	// Token: 0x040015F7 RID: 5623
	private Camera _camComp;

	// Token: 0x040015F8 RID: 5624
	private List<PlayerCameraComponent.BlendedCameraBehavior> _runningBehaviors = new List<PlayerCameraComponent.BlendedCameraBehavior>();

	// Token: 0x040015F9 RID: 5625
	private PlayerCameraComponent.RayHitDistComparer _rayHitDistComparer;

	// Token: 0x040015FA RID: 5626
	private Hashtable _viewportTweenOptions;

	// Token: 0x040015FB RID: 5627
	private bool _isCinematicActive;

	// Token: 0x040015FC RID: 5628
	private bool _isStillCamActive;

	// Token: 0x040015FD RID: 5629
	private ParallaxGyroMonitor _parallaxMonitor;

	// Token: 0x040015FE RID: 5630
	private float _currentParallaxEffectMagnifier = 1f;

	// Token: 0x040015FF RID: 5631
	private float _targetParallaxEffectMagnifier = 1f;

	// Token: 0x04001600 RID: 5632
	private Transform _cachedTransform;

	// Token: 0x04001601 RID: 5633
	private float _lastObstacleUpdate;

	// Token: 0x04001602 RID: 5634
	private int _updateVisibilityIncludeLayers;

	// Token: 0x04001603 RID: 5635
	private int _updateVisibilityPlayerLayer;

	// Token: 0x04001604 RID: 5636
	private RaycastHit[] rayHits;

	// Token: 0x04001605 RID: 5637
	private PlayerCameraComponent.BlendedCameraBehavior.BlendedCameraOutput _blendedResult = PlayerCameraComponent.BlendedCameraBehavior.BlendedCameraOutput.identity;

	// Token: 0x04001606 RID: 5638
	private PlayerCameraComponent.BlendedCameraBehavior.BlendedCameraOutput _runningBehaviorResult = PlayerCameraComponent.BlendedCameraBehavior.BlendedCameraOutput.identity;

	// Token: 0x02000330 RID: 816
	public enum eDebugCameraType
	{
		// Token: 0x04001609 RID: 5641
		SceneCamera,
		// Token: 0x0400160A RID: 5642
		FlyCamera,
		// Token: 0x0400160B RID: 5643
		None
	}

	// Token: 0x02000331 RID: 817
	private class BlendedCameraBehavior
	{
		// Token: 0x06001BF4 RID: 7156 RVA: 0x000BC080 File Offset: 0x000BA280
		public BlendedCameraBehavior(CameraLerp lerp, BaseCameraBehavior behavior)
		{
			this.transitionStartTime = Time.time;
			this.lerp = lerp;
			if (null != lerp)
			{
				this.lerpStyle = lerp.lerpStyle;
			}
			else
			{
				this.lerpStyle = CameraLerp.LerpStyle.positionToPosition;
			}
			this.behavior = behavior;
		}

		// Token: 0x06001BF5 RID: 7157 RVA: 0x000BC0D0 File Offset: 0x000BA2D0
		public static bool IsCut(CameraLerp lerp)
		{
			return CameraLerp.IsCut(lerp);
		}

		// Token: 0x06001BF6 RID: 7158 RVA: 0x000BC0D8 File Offset: 0x000BA2D8
		public bool HasLerpStyleBeenSet()
		{
			return CameraLerp.LerpStyle.determineAtRunTime != this.lerpStyle;
		}

		// Token: 0x06001BF7 RID: 7159 RVA: 0x000BC0E8 File Offset: 0x000BA2E8
		public float CalculateLerpValue()
		{
			if (PlayerCameraComponent.BlendedCameraBehavior.IsCut(this.lerp))
			{
				return 1f;
			}
			return (Time.time - this.transitionStartTime) / this.lerp.LerpTime;
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x000BC124 File Offset: 0x000BA324
		public bool IsFullyBlendedIn()
		{
			return this.CalculateLerpValue() >= 1f;
		}

		// Token: 0x0400160C RID: 5644
		public float transitionStartTime;

		// Token: 0x0400160D RID: 5645
		public CameraLerp lerp;

		// Token: 0x0400160E RID: 5646
		public BaseCameraBehavior behavior;

		// Token: 0x0400160F RID: 5647
		public CameraLerp.LerpStyle lerpStyle;

		// Token: 0x02000332 RID: 818
		public struct BlendedCameraOutput
		{
			// Token: 0x170003CD RID: 973
			// (get) Token: 0x06001BF9 RID: 7161 RVA: 0x000BC138 File Offset: 0x000BA338
			public static PlayerCameraComponent.BlendedCameraBehavior.BlendedCameraOutput identity
			{
				get
				{
					return new PlayerCameraComponent.BlendedCameraBehavior.BlendedCameraOutput
					{
						lookAt = Vector3.zero,
						rotation = Quaternion.identity,
						distFromLookAt = 1f,
						fieldOfView = 45f
					};
				}
			}

			// Token: 0x06001BFA RID: 7162 RVA: 0x000BC180 File Offset: 0x000BA380
			public static void Lerp(ref PlayerCameraComponent.BlendedCameraBehavior.BlendedCameraOutput result, ref PlayerCameraComponent.BlendedCameraBehavior.BlendedCameraOutput from, ref PlayerCameraComponent.BlendedCameraBehavior.BlendedCameraOutput to, CameraLerp.LerpStyle style, float interpolate)
			{
				if (interpolate >= 1f)
				{
					result = to;
					return;
				}
				if (style != CameraLerp.LerpStyle.keepTargetOnScreen)
				{
					if (style != CameraLerp.LerpStyle.positionToPosition)
					{
						result = to;
					}
					else
					{
						Vector3 vector = from.CalculatePosition();
						Vector3 a = to.CalculatePosition();
						Vector3 a2 = vector + (a - vector) * interpolate;
						result.distFromLookAt = from.distFromLookAt + (to.distFromLookAt - from.distFromLookAt) * interpolate;
						result.rotation = Quaternion.Slerp(from.rotation, to.rotation, interpolate);
						result.lookAt = a2 + GameUtils.CalculateForwardVector(result.rotation) * result.distFromLookAt;
						result.fieldOfView = Mathf.Lerp(from.fieldOfView, to.fieldOfView, interpolate);
					}
				}
				else
				{
					result.distFromLookAt = from.distFromLookAt + (to.distFromLookAt - from.distFromLookAt) * interpolate;
					result.rotation = Quaternion.Slerp(from.rotation, to.rotation, interpolate);
					result.lookAt = from.lookAt + (to.lookAt - from.lookAt) * interpolate;
					result.fieldOfView = Mathf.Lerp(from.fieldOfView, to.fieldOfView, interpolate);
				}
			}

			// Token: 0x06001BFB RID: 7163 RVA: 0x000BC2E4 File Offset: 0x000BA4E4
			public Vector3 CalculatePosition()
			{
				return GameUtils.SanitizeNaNs(this.lookAt - GameUtils.CalculateForwardVector(this.rotation) * this.distFromLookAt);
			}

			// Token: 0x06001BFC RID: 7164 RVA: 0x000BC318 File Offset: 0x000BA518
			public Quaternion CalculateRotation()
			{
				return GameUtils.SanitizeNaNs(this.rotation);
			}

			// Token: 0x04001610 RID: 5648
			public Vector3 lookAt;

			// Token: 0x04001611 RID: 5649
			public Quaternion rotation;

			// Token: 0x04001612 RID: 5650
			public float distFromLookAt;

			// Token: 0x04001613 RID: 5651
			public float fieldOfView;
		}
	}

	// Token: 0x02000333 RID: 819
	private class RayHitDistComparer : IComparer<RaycastHit>
	{
		// Token: 0x06001BFE RID: 7166 RVA: 0x000BC330 File Offset: 0x000BA530
		public int Compare(RaycastHit x, RaycastHit y)
		{
			return x.distance.CompareTo(y.distance);
		}
	}
}
