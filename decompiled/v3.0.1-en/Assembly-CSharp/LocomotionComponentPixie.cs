using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200031A RID: 794
[ExecuteInEditMode]
public class LocomotionComponentPixie : MonoBehaviour
{
	// Token: 0x170003A8 RID: 936
	// (get) Token: 0x06001ADC RID: 6876 RVA: 0x000B6B14 File Offset: 0x000B4D14
	public GameObject Follow
	{
		get
		{
			return (!(null != this._follow)) ? null : this._follow.gameObject;
		}
	}

	// Token: 0x170003A9 RID: 937
	// (set) Token: 0x06001ADD RID: 6877 RVA: 0x000B6B44 File Offset: 0x000B4D44
	public float LerpSpeed
	{
		set
		{
			this._lerpSpeed = value;
		}
	}

	// Token: 0x170003AA RID: 938
	// (get) Token: 0x06001ADE RID: 6878 RVA: 0x000B6B50 File Offset: 0x000B4D50
	private RotationController RotationControl
	{
		get
		{
			GameUtils.CheckCreateInGame<RotationController>(base.gameObject, ref this._rotationController);
			return this._rotationController;
		}
	}

	// Token: 0x170003AB RID: 939
	// (set) Token: 0x06001ADF RID: 6879 RVA: 0x000B6B6C File Offset: 0x000B4D6C
	private LocomotionComponentPixie.PixieLocomotionStyle LocomotionStyle
	{
		set
		{
			if (this._locomotionStyle != value)
			{
				this._targetPositionChanged = true;
			}
			this._locomotionStyle = value;
		}
	}

	// Token: 0x06001AE0 RID: 6880 RVA: 0x000B6B88 File Offset: 0x000B4D88
	public void SetObjectTofollow(GameObject toFollow)
	{
		if (null == toFollow)
		{
			return;
		}
		this._follow = toFollow.transform;
		this.TrySetHUDAnchor();
		GameUtils.CalculateRenderBounds(toFollow, ref this._followObjectRenderBounds);
		base.transform.position = toFollow.transform.position;
	}

	// Token: 0x06001AE1 RID: 6881 RVA: 0x000B6BD8 File Offset: 0x000B4DD8
	public bool IsLocomotionStyle(LocomotionComponentPixie.PixieLocomotionStyle style)
	{
		return this._locomotionStyle == style;
	}

	// Token: 0x06001AE2 RID: 6882 RVA: 0x000B6BE4 File Offset: 0x000B4DE4
	public void SetCameraRelativeLocomotion()
	{
		this.LocomotionStyle = LocomotionComponentPixie.PixieLocomotionStyle.cameraRelative;
		this._overrideParams = null;
	}

	// Token: 0x06001AE3 RID: 6883 RVA: 0x000B6BF4 File Offset: 0x000B4DF4
	public void SetPointAtLocomotion(GameObject pointAt)
	{
		if (null == pointAt)
		{
			return;
		}
		this._overrideParams = null;
		this.LocomotionStyle = LocomotionComponentPixie.PixieLocomotionStyle.pointAt;
		if (this._pointAt != pointAt)
		{
			this._pointAt = pointAt;
			this._targetPositionChanged = true;
		}
	}

	// Token: 0x06001AE4 RID: 6884 RVA: 0x000B6C3C File Offset: 0x000B4E3C
	public void SetExternalControlLocomotion(LocomotionComponentPixie.ExternalOverride externalParams)
	{
		if (externalParams == null)
		{
			return;
		}
		if (this._overrideParams != externalParams)
		{
			this._overrideParams = externalParams;
			this._targetPositionChanged = true;
		}
		this.LocomotionStyle = LocomotionComponentPixie.PixieLocomotionStyle.externalControl;
	}

	// Token: 0x06001AE5 RID: 6885 RVA: 0x000B6C74 File Offset: 0x000B4E74
	public bool SetFollowPathLocomotion(ref List<Vector3> inPath)
	{
		this._overrideParams = null;
		this._path.Clear();
		if (inPath != null && inPath.Count > 0)
		{
			this._positionOnPath = Mathf.Min(1, inPath.Count - 1);
			for (int i = 0; i < inPath.Count; i++)
			{
				this._path.Add(inPath[i]);
			}
			this.LocomotionStyle = LocomotionComponentPixie.PixieLocomotionStyle.leading;
			this._animController.SetDesiredState(eCharacterStateCommand.Locomotion);
			return true;
		}
		return false;
	}

	// Token: 0x06001AE6 RID: 6886 RVA: 0x000B6D00 File Offset: 0x000B4F00
	public bool HasArrivedOnPath()
	{
		return this._path != null && this._path.Count > 0 && this._positionOnPath == this._path.Count - 1 && GameUtils.GetDistSqXZ(this._path[this._positionOnPath], base.transform.position) < 0.0025000002f;
	}

	// Token: 0x06001AE7 RID: 6887 RVA: 0x000B6D6C File Offset: 0x000B4F6C
	public void ResetLocomotion()
	{
		switch (this._locomotionStyle)
		{
		case LocomotionComponentPixie.PixieLocomotionStyle.cameraRelative:
		case LocomotionComponentPixie.PixieLocomotionStyle.pointAt:
		case LocomotionComponentPixie.PixieLocomotionStyle.externalControl:
			base.transform.position = (this._lastLerpPosition = (this._realLastLerpPosition = this.OffsetCollisionDetection(this.CalculateTargetOffset())));
			break;
		}
	}

	// Token: 0x06001AE8 RID: 6888 RVA: 0x000B6DD0 File Offset: 0x000B4FD0
	private void Awake()
	{
		GameUtils.CheckCreateInGame<RotationController>(base.gameObject, ref this._rotationController);
		this._animController = base.gameObject.GetComponent<AnimationController>();
		this._pixieLogicComponent = base.gameObject.GetComponent<PixieLogicComponent>();
	}

	// Token: 0x06001AE9 RID: 6889 RVA: 0x000B6E10 File Offset: 0x000B5010
	private void OnEnable()
	{
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
		this._layerMask = (1 << GameEngine.Instance.obstacleLayer | 1 << GameEngine.Instance.groundLayer);
	}

	// Token: 0x06001AEA RID: 6890 RVA: 0x000B6E5C File Offset: 0x000B505C
	private void OnDisable()
	{
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
	}

	// Token: 0x06001AEB RID: 6891 RVA: 0x000B6E74 File Offset: 0x000B5074
	private void OnLevelStart(LevelStartEvent e)
	{
		this.ResetLocomotion();
	}

	// Token: 0x06001AEC RID: 6892 RVA: 0x000B6E7C File Offset: 0x000B507C
	private void Update()
	{
		switch (this._locomotionStyle)
		{
		case LocomotionComponentPixie.PixieLocomotionStyle.cameraRelative:
		case LocomotionComponentPixie.PixieLocomotionStyle.pointAt:
		case LocomotionComponentPixie.PixieLocomotionStyle.externalControl:
			if (this.LerpToTargetPosition(ref this._lastLerpPosition, this.OffsetCollisionDetection(this.CalculateTargetOffset()), !this._targetPositionChanged))
			{
				if (this._moving)
				{
					this._moving = false;
					this._animController.SetDesiredState(this._pixieLogicComponent.RestingAnimationState());
				}
			}
			else if (!this._moving)
			{
				this._moving = true;
				this._animController.SetDesiredState(eCharacterStateCommand.Locomotion);
			}
			this.SpringToTargetPosition(this._lastLerpPosition);
			break;
		case LocomotionComponentPixie.PixieLocomotionStyle.leading:
		{
			Vector3 vector = Vector3.zero;
			this.CalculateTargetPositionOnPath(ref vector);
			if (this.GroundCollisionDetection(ref vector))
			{
				vector = this.CalculateGroundClearencePosition(vector);
			}
			else
			{
				vector.y = this._lastLerpPosition.y;
			}
			if (this.LerpToTargetPosition(ref this._lastLerpPosition, vector, false))
			{
				if (this._moving)
				{
					this._moving = false;
					this._animController.SetDesiredState(this._pixieLogicComponent.RestingAnimationState());
				}
			}
			else if (!this._moving)
			{
				this._moving = true;
				this._animController.SetDesiredState(eCharacterStateCommand.Locomotion);
			}
			this.SpringToTargetPosition(this._lastLerpPosition);
			break;
		}
		}
		this.SetFacing(this._lastLerpPosition);
		this._targetPositionChanged = false;
	}

	// Token: 0x06001AED RID: 6893 RVA: 0x000B6FF8 File Offset: 0x000B51F8
	private void CalculateTargetPositionOnPath(ref Vector3 targetPosition)
	{
		if (this._path == null || this._path.Count == 0)
		{
			targetPosition = Vector3.zero;
			return;
		}
		if (this._positionOnPath >= this._path.Count)
		{
			targetPosition = this._path[this._path.Count - 1];
			return;
		}
		float num = GameUtils.Square(this.pathFollowDistance);
		while (this._positionOnPath < this._path.Count)
		{
			if (GameUtils.GetDistSqXZ(base.transform.position, this._path[this._positionOnPath]) > num)
			{
				targetPosition = this._path[this._positionOnPath];
				return;
			}
			this._positionOnPath++;
		}
		this._positionOnPath = this._path.Count - 1;
		targetPosition = this._path[this._positionOnPath];
	}

	// Token: 0x06001AEE RID: 6894 RVA: 0x000B7100 File Offset: 0x000B5300
	private void CalculateGameCameraGroundLeftVector()
	{
		if (null == this._cameraComponent)
		{
			if (null != Camera.main)
			{
				this._cameraComponent = Camera.main.gameObject.GetComponent<PlayerCameraComponent>();
			}
			if (null == this._cameraComponent)
			{
				return;
			}
		}
		this._cameraComponent.GetGameCameraOrientation(ref this._cameraOrientation);
		this._cameraMatrix.SetTRS(Vector3.zero, this._cameraOrientation, Vector3.one);
		this._vectorGroundPlane = -this._cameraMatrix.inverse.GetRow(0);
		GameUtils.NormalizeXZ(ref this._vectorGroundPlane);
		this._vectorGroundPlane = Quaternion.Euler(0f, this.CameraRelativeAngle(), 0f) * this._vectorGroundPlane;
	}

	// Token: 0x06001AEF RID: 6895 RVA: 0x000B71D8 File Offset: 0x000B53D8
	private Vector3 CalculateTargetOffset()
	{
		if (null == this._follow)
		{
			return Vector3.zero;
		}
		switch (this._locomotionStyle)
		{
		case LocomotionComponentPixie.PixieLocomotionStyle.cameraRelative:
		case LocomotionComponentPixie.PixieLocomotionStyle.externalControl:
			this.CalculateGameCameraGroundLeftVector();
			return this._vectorGroundPlane * this.GroundPlaneDistance();
		case LocomotionComponentPixie.PixieLocomotionStyle.pointAt:
			if (null != this._pointAt)
			{
				this._vectorGroundPlane = GameUtils.SubXZ(this._pointAt.transform.position, this._follow.position);
				float magnitude = this._vectorGroundPlane.magnitude;
				GameUtils.NormalizeXZ(ref this._vectorGroundPlane);
				return this._vectorGroundPlane * Mathf.Min(magnitude, this.groundPlaneDistanceNormal);
			}
			break;
		}
		return Vector3.zero;
	}

	// Token: 0x06001AF0 RID: 6896 RVA: 0x000B72AC File Offset: 0x000B54AC
	private bool LerpToTargetPosition(ref Vector3 from, Vector3 target, bool reduceDistance)
	{
		bool flag = (target - this._realLastLerpPosition).magnitude > 0.0001f;
		this._realLastLerpPosition = target;
		float num = (target - from).magnitude;
		if (reduceDistance && num > this._lastLerpDistance)
		{
			from = target + (from - target) * (this._lastLerpDistance / num);
			num = this._lastLerpDistance;
		}
		float num2 = this._lerpSpeed * Time.deltaTime;
		if (num2 >= num)
		{
			from = target;
			this._lastLerpDistance = 0f;
		}
		else
		{
			float d = Mathf.Clamp01(num2 / num);
			from += (target - from) * d;
			this._lastLerpDistance = num - num2;
		}
		return num <= 0.0001f && !flag;
	}

	// Token: 0x06001AF1 RID: 6897 RVA: 0x000B73A4 File Offset: 0x000B55A4
	private Vector3 CalculatePositionAboveFollowHead()
	{
		if (null == this._follow)
		{
			return Vector3.zero;
		}
		return this.CalculateGroundClearencePosition(this._follow.position);
	}

	// Token: 0x06001AF2 RID: 6898 RVA: 0x000B73DC File Offset: 0x000B55DC
	private Vector3 CalculateGroundClearencePosition(Vector3 startingPosition)
	{
		return startingPosition + Vector3.up * this.CalculateGroundClearence();
	}

	// Token: 0x06001AF3 RID: 6899 RVA: 0x000B73F4 File Offset: 0x000B55F4
	private Vector3 CalculatefollowCharacterHeadPosition()
	{
		return this._follow.position + Vector3.up * this.CalculateCharacterHeadHeight();
	}

	// Token: 0x06001AF4 RID: 6900 RVA: 0x000B7424 File Offset: 0x000B5624
	private float CalculateCharacterHeadHeight()
	{
		if (null == this._HUDAnchor)
		{
			this.TrySetHUDAnchor();
		}
		if (null != this._HUDAnchor)
		{
			return this._HUDAnchor.transform.position.y - this._follow.position.y;
		}
		GameUtils.CalculateRenderBounds(this._follow.gameObject, ref this._followObjectRenderBounds);
		return this._followObjectRenderBounds.extents.y;
	}

	// Token: 0x06001AF5 RID: 6901 RVA: 0x000B74B0 File Offset: 0x000B56B0
	private float CalculateGroundClearence()
	{
		return this.CalculateCharacterHeadHeight() + this.AboveHeadHeight();
	}

	// Token: 0x06001AF6 RID: 6902 RVA: 0x000B74C0 File Offset: 0x000B56C0
	private void TrySetHUDAnchor()
	{
		this._HUDAnchor = this._follow.Find("HUDAnchor");
	}

	// Token: 0x06001AF7 RID: 6903 RVA: 0x000B74D8 File Offset: 0x000B56D8
	private Vector3 OffsetCollisionDetection(Vector3 offset)
	{
		Vector3 vector = this.CalculatePositionAboveFollowHead();
		float magnitude = offset.magnitude;
		offset.Normalize();
		RaycastHit raycastHit;
		if (Physics.SphereCast(vector, 0.4f, offset, out raycastHit, magnitude, this._layerMask))
		{
			offset *= Mathf.Clamp(raycastHit.distance, 0f, magnitude);
		}
		else
		{
			offset *= magnitude;
		}
		return vector + offset;
	}

	// Token: 0x06001AF8 RID: 6904 RVA: 0x000B7544 File Offset: 0x000B5744
	private bool GroundCollisionDetection(ref Vector3 startingPosition)
	{
		float y = 0f;
		RaycastHit raycastHit;
		if (GameUtils.CalculateGroundHeightHit(startingPosition, this._layerMask, 1f, out raycastHit, ref y))
		{
			startingPosition.y = y;
			return true;
		}
		return false;
	}

	// Token: 0x06001AF9 RID: 6905 RVA: 0x000B7580 File Offset: 0x000B5780
	private void SpringToTargetPosition(Vector3 targetPosition)
	{
		if (null == this._follow)
		{
			return;
		}
		base.transform.position += (targetPosition - base.transform.position) * Mathf.Min(this.springStrength * Time.deltaTime, 1f);
	}

	// Token: 0x06001AFA RID: 6906 RVA: 0x000B75E4 File Offset: 0x000B57E4
	private void SetFacing(Vector3 targetPosition)
	{
		if (GameUtils.GetDistSqXZ(targetPosition, base.transform.position) > 0.25f && this.RotationControl != null)
		{
			this.RotationControl.StartLookingAtPosition(new Vector3?(targetPosition), RotationController.eRemovalStratagy.OnAlignment);
		}
	}

	// Token: 0x06001AFB RID: 6907 RVA: 0x000B7630 File Offset: 0x000B5830
	private float GroundPlaneDistance()
	{
		return (this._overrideParams == null || !this.IsLocomotionStyle(LocomotionComponentPixie.PixieLocomotionStyle.externalControl)) ? this.groundPlaneDistanceNormal : this._overrideParams.groundPlaneDistance;
	}

	// Token: 0x06001AFC RID: 6908 RVA: 0x000B7660 File Offset: 0x000B5860
	private float CameraRelativeAngle()
	{
		return (this._overrideParams == null || !this.IsLocomotionStyle(LocomotionComponentPixie.PixieLocomotionStyle.externalControl)) ? this.cameraRelativeAngle : this._overrideParams.cameraRelativeAngle;
	}

	// Token: 0x06001AFD RID: 6909 RVA: 0x000B7690 File Offset: 0x000B5890
	private float AboveHeadHeight()
	{
		return (this._overrideParams == null || !this.IsLocomotionStyle(LocomotionComponentPixie.PixieLocomotionStyle.externalControl)) ? this.aboveHeadHeight : this._overrideParams.aboveHeadHeight;
	}

	// Token: 0x0400153C RID: 5436
	private const string HUDAnchor = "HUDAnchor";

	// Token: 0x0400153D RID: 5437
	private const float DebugSphereRadius = 0.2f;

	// Token: 0x0400153E RID: 5438
	public bool drawDebug;

	// Token: 0x0400153F RID: 5439
	public float groundPlaneDistanceNormal = 3.5f;

	// Token: 0x04001540 RID: 5440
	[Range(-360f, 360f)]
	public float cameraRelativeAngle = -45f;

	// Token: 0x04001541 RID: 5441
	public float groundPlaneDistanceLeading = 6f;

	// Token: 0x04001542 RID: 5442
	public float aboveHeadHeight = -1f;

	// Token: 0x04001543 RID: 5443
	public float springStrength = 2.5f;

	// Token: 0x04001544 RID: 5444
	public float pathFollowDistance = 4f;

	// Token: 0x04001545 RID: 5445
	private Transform _follow;

	// Token: 0x04001546 RID: 5446
	private GameObject _pointAt;

	// Token: 0x04001547 RID: 5447
	private Bounds _followObjectRenderBounds = default(Bounds);

	// Token: 0x04001548 RID: 5448
	private Transform _HUDAnchor;

	// Token: 0x04001549 RID: 5449
	private PlayerCameraComponent _cameraComponent;

	// Token: 0x0400154A RID: 5450
	private Quaternion _cameraOrientation = default(Quaternion);

	// Token: 0x0400154B RID: 5451
	private Matrix4x4 _cameraMatrix = default(Matrix4x4);

	// Token: 0x0400154C RID: 5452
	private Vector3 _vectorGroundPlane = new Vector3(1f, 0f, 0f);

	// Token: 0x0400154D RID: 5453
	private LocomotionComponentPixie.PixieLocomotionStyle _locomotionStyle;

	// Token: 0x0400154E RID: 5454
	private List<Vector3> _path = new List<Vector3>();

	// Token: 0x0400154F RID: 5455
	private int _positionOnPath;

	// Token: 0x04001550 RID: 5456
	private float _lerpSpeed = 5f;

	// Token: 0x04001551 RID: 5457
	private float _lastLerpDistance;

	// Token: 0x04001552 RID: 5458
	private bool _targetPositionChanged;

	// Token: 0x04001553 RID: 5459
	private LocomotionComponentPixie.ExternalOverride _overrideParams;

	// Token: 0x04001554 RID: 5460
	private Vector3 _lastLerpPosition = default(Vector3);

	// Token: 0x04001555 RID: 5461
	private Vector3 _realLastLerpPosition = default(Vector3);

	// Token: 0x04001556 RID: 5462
	private int _layerMask;

	// Token: 0x04001557 RID: 5463
	private RotationController _rotationController;

	// Token: 0x04001558 RID: 5464
	private AnimationController _animController;

	// Token: 0x04001559 RID: 5465
	private PixieLogicComponent _pixieLogicComponent;

	// Token: 0x0400155A RID: 5466
	private bool _moving;

	// Token: 0x0200031B RID: 795
	public enum PixieLocomotionStyle
	{
		// Token: 0x0400155C RID: 5468
		cameraRelative,
		// Token: 0x0400155D RID: 5469
		pointAt,
		// Token: 0x0400155E RID: 5470
		leading,
		// Token: 0x0400155F RID: 5471
		externalControl
	}

	// Token: 0x0200031C RID: 796
	[Serializable]
	public class ExternalOverride
	{
		// Token: 0x04001560 RID: 5472
		public float groundPlaneDistance = 3.5f;

		// Token: 0x04001561 RID: 5473
		public float cameraRelativeAngle = -45f;

		// Token: 0x04001562 RID: 5474
		public float aboveHeadHeight = -1f;
	}
}
