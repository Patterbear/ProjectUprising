using System;
using System.Collections.Generic;
using System.Reflection;
using Pathfinding;
using Pathfinding.RVO;
using UnityEngine;

// Token: 0x02000319 RID: 793
public class LocomotionComponentAPP : BaseComponent, ILocomotionComponent
{
	// Token: 0x17000395 RID: 917
	// (get) Token: 0x06001A91 RID: 6801 RVA: 0x000B4EB0 File Offset: 0x000B30B0
	public bool HasWalkedOnNavmesh
	{
		get
		{
			return this._hasWalkedOnNavmesh;
		}
	}

	// Token: 0x17000396 RID: 918
	// (get) Token: 0x06001A92 RID: 6802 RVA: 0x000B4EB8 File Offset: 0x000B30B8
	public Simulator Simulator
	{
		get
		{
			return this._simulator;
		}
	}

	// Token: 0x17000397 RID: 919
	// (get) Token: 0x06001A93 RID: 6803 RVA: 0x000B4EC0 File Offset: 0x000B30C0
	public RVOController RVO
	{
		get
		{
			if (null == this._rvoController)
			{
				this._rvoController = base.GetComponent<RVOController>();
			}
			return this._rvoController;
		}
	}

	// Token: 0x17000398 RID: 920
	// (get) Token: 0x06001A94 RID: 6804 RVA: 0x000B4EE8 File Offset: 0x000B30E8
	// (set) Token: 0x06001A95 RID: 6805 RVA: 0x000B4EF0 File Offset: 0x000B30F0
	public Action OnStoppedMoving { get; set; }

	// Token: 0x17000399 RID: 921
	// (get) Token: 0x06001A96 RID: 6806 RVA: 0x000B4EFC File Offset: 0x000B30FC
	// (set) Token: 0x06001A97 RID: 6807 RVA: 0x000B4F04 File Offset: 0x000B3104
	public Action OnIsMoving { get; set; }

	// Token: 0x1700039A RID: 922
	// (get) Token: 0x06001A98 RID: 6808 RVA: 0x000B4F10 File Offset: 0x000B3110
	// (set) Token: 0x06001A99 RID: 6809 RVA: 0x000B4F18 File Offset: 0x000B3118
	public Action OnStartedMoving { get; set; }

	// Token: 0x1700039B RID: 923
	// (get) Token: 0x06001A9A RID: 6810 RVA: 0x000B4F24 File Offset: 0x000B3124
	// (set) Token: 0x06001A9B RID: 6811 RVA: 0x000B4F2C File Offset: 0x000B312C
	public float MaxSpeed
	{
		get
		{
			return this._speed;
		}
		set
		{
			this._speed = value;
			if (null != this._rvoController)
			{
				this._rvoController.maxSpeed = value;
			}
		}
	}

	// Token: 0x1700039C RID: 924
	// (get) Token: 0x06001A9C RID: 6812 RVA: 0x000B4F60 File Offset: 0x000B3160
	public float CurrentSpeed
	{
		get
		{
			return this.Velocity.magnitude;
		}
	}

	// Token: 0x1700039D RID: 925
	// (get) Token: 0x06001A9D RID: 6813 RVA: 0x000B4F7C File Offset: 0x000B317C
	public Vector3 TargetDirection
	{
		get
		{
			return this._targetDirection;
		}
	}

	// Token: 0x1700039E RID: 926
	// (get) Token: 0x06001A9E RID: 6814 RVA: 0x000B4F84 File Offset: 0x000B3184
	public float AngularSpeed
	{
		get
		{
			return this.RotationControl.AngularSpeed;
		}
	}

	// Token: 0x1700039F RID: 927
	// (get) Token: 0x06001A9F RID: 6815 RVA: 0x000B4F94 File Offset: 0x000B3194
	// (set) Token: 0x06001AA0 RID: 6816 RVA: 0x000B4F9C File Offset: 0x000B319C
	public bool ShouldIgnoreRotation { get; set; }

	// Token: 0x170003A0 RID: 928
	// (get) Token: 0x06001AA1 RID: 6817 RVA: 0x000B4FA8 File Offset: 0x000B31A8
	public bool PathPending
	{
		get
		{
			return this._canSearch || !this._canSearchAgain;
		}
	}

	// Token: 0x170003A1 RID: 929
	// (get) Token: 0x06001AA2 RID: 6818 RVA: 0x000B4FC4 File Offset: 0x000B31C4
	public bool TargetReached
	{
		get
		{
			return this._targetReached;
		}
	}

	// Token: 0x170003A2 RID: 930
	// (get) Token: 0x06001AA3 RID: 6819 RVA: 0x000B4FCC File Offset: 0x000B31CC
	// (set) Token: 0x06001AA4 RID: 6820 RVA: 0x000B4FD4 File Offset: 0x000B31D4
	public bool Enabled
	{
		get
		{
			return base.enabled;
		}
		set
		{
			base.enabled = value;
		}
	}

	// Token: 0x170003A3 RID: 931
	// (get) Token: 0x06001AA5 RID: 6821 RVA: 0x000B4FE0 File Offset: 0x000B31E0
	public Vector3 Velocity
	{
		get
		{
			if (!this.IsCurrentlyLocallyControlled() && this._networkLocomotion != null)
			{
				return this._networkLocomotion.CalculateHostVelocity();
			}
			return (!(null != this._rvoController)) ? Vector3.zero : this._rvoController.velocity;
		}
	}

	// Token: 0x170003A4 RID: 932
	// (get) Token: 0x06001AA6 RID: 6822 RVA: 0x000B503C File Offset: 0x000B323C
	public float RemainingDistance
	{
		get
		{
			if (!this._canMove)
			{
				return 0f;
			}
			if (this._doStraightLineMode)
			{
				return float.MaxValue;
			}
			return LocomotionComponentAPP.CalculateDistanceOnPath(this._path, this._currentWaypointIndex, base.transform.position);
		}
	}

	// Token: 0x170003A5 RID: 933
	// (get) Token: 0x06001AA7 RID: 6823 RVA: 0x000B5088 File Offset: 0x000B3288
	public float ArrivalThreshold
	{
		get
		{
			return this._endReachedDistance;
		}
	}

	// Token: 0x170003A6 RID: 934
	// (get) Token: 0x06001AA8 RID: 6824 RVA: 0x000B5090 File Offset: 0x000B3290
	// (set) Token: 0x06001AA9 RID: 6825 RVA: 0x000B5098 File Offset: 0x000B3298
	public Vector3 Destination
	{
		get
		{
			return this._destination;
		}
		set
		{
			this.SetDestination(value, true, 0.2f);
		}
	}

	// Token: 0x170003A7 RID: 935
	// (get) Token: 0x06001AAA RID: 6826 RVA: 0x000B50A8 File Offset: 0x000B32A8
	private RotationController RotationControl
	{
		get
		{
			GameUtils.CheckCreateInGame<RotationController>(base.gameObject, ref this._rotationController);
			return this._rotationController;
		}
	}

	// Token: 0x06001AAB RID: 6827 RVA: 0x000B50C4 File Offset: 0x000B32C4
	public void SetDestination(Vector3 dest, bool smoothUserInput, float arrivalThreshold = 0.2f)
	{
		if (this._movementOverrideEffect != null)
		{
			return;
		}
		if (this.onNewDestination != null)
		{
			this.onNewDestination();
		}
		if (null == AstarPath.active || AstarPath.active.graphs == null || AstarPath.active.graphs.Length == 0)
		{
			Debug.LogError("LocomotionComponentAPP::Destination No nav msh exists!");
			this.Stop();
			return;
		}
		if (PlayerManager.IsLocalPlayer(base.gameObject) && this._didTouchBegin)
		{
			this._didTouchBegin = false;
			this._touchDistance = -1f;
			this._doStraightLineMode = false;
		}
		this._endReachedDistance = arrivalThreshold;
		this._destinationIsProcedurallyGenerated = !smoothUserInput;
		float num = Mathf.Max(this._endReachedDistance, 0.5f) + 0.1f;
		Vector3 vector = dest;
		this._unmodifiedDestination = dest;
		Vector3 vector2 = GameUtils.SubXZ(vector, base.transform.position);
		if (smoothUserInput && vector2.sqrMagnitude <= GameUtils.Square(num))
		{
			vector = base.transform.position + this._destinationOffset * num;
		}
		this._destination = AStarPathfindingUtils.CalculatePointOnNavMeshOptimized(vector, 0.1f, null);
		this.UpdateDestinationOffset();
		this._canSearch = true;
		this._ignorePendingPaths = false;
		if (!this._hasWalkedOnNavmesh && !PlayerManager.IsPlayer(base.gameObject))
		{
			this._hasWalkedOnNavmesh = AStarPathfindingUtils.IsPointOnNavMeshOptimized(base.transform.position, null);
			if (!this._hasWalkedOnNavmesh)
			{
				this.GoStraightLineToDestination(this._unmodifiedDestination);
			}
		}
	}

	// Token: 0x06001AAC RID: 6828 RVA: 0x000B5264 File Offset: 0x000B3464
	public void OverrideHostControl(bool doOverride)
	{
		this._overrideHostControl = doOverride;
	}

	// Token: 0x06001AAD RID: 6829 RVA: 0x000B5270 File Offset: 0x000B3470
	public void GoStraightLineToDestination(Vector3 destination)
	{
		this._canMove = true;
		this._destination = destination;
		this.UpdateDestinationOffset();
		this._doStraightLineMode = true;
		this._checkforArrivalInStraightLineMode = false;
		this._ignorePendingPaths = true;
		this._targetReached = false;
	}

	// Token: 0x06001AAE RID: 6830 RVA: 0x000B52B0 File Offset: 0x000B34B0
	public void ClearStraightLineMode()
	{
		this._doStraightLineMode = false;
	}

	// Token: 0x06001AAF RID: 6831 RVA: 0x000B52BC File Offset: 0x000B34BC
	public void TurnOnAvoidance(bool on)
	{
		if (null != this._rvoController && on != this._isAvoiding)
		{
			this._isAvoiding = on;
			if (on)
			{
				this._rvoController.neighbourDist = this._RVONeighbourDist;
				this._rvoController.obstacleTimeHorizon = this._RVOObstacleTimeHorizon;
				this._rvoController.radiusAgainstObstacles = this._RVORadiusAgainstObstacles;
			}
			else
			{
				this._rvoController.neighbourDist = 0f;
				this._rvoController.obstacleTimeHorizon = 0f;
				this._rvoController.radiusAgainstObstacles = 0f;
			}
		}
	}

	// Token: 0x06001AB0 RID: 6832 RVA: 0x000B535C File Offset: 0x000B355C
	private void TrySearchPath()
	{
		if (this._canMove && !this._hasWalkedOnNavmesh && !PlayerManager.IsPlayer(base.gameObject) && AStarPathfindingUtils.IsPointOnNavMeshOptimized(base.transform.position, null))
		{
			this._hasWalkedOnNavmesh = true;
			this._doStraightLineMode = false;
			this._checkforArrivalInStraightLineMode = false;
			this._ignorePendingPaths = false;
			this._targetReached = false;
			this.SetDestinationImediately(this._unmodifiedDestination);
			return;
		}
		if (Time.time - this._lastRepath >= this._repathRate && this._canSearchAgain && this._canSearch)
		{
			this.SearchPath(false);
		}
	}

	// Token: 0x06001AB1 RID: 6833 RVA: 0x000B5414 File Offset: 0x000B3614
	private void SearchPath(bool imediate)
	{
		this._canSearch = false;
		if (!this._destinationIsProcedurallyGenerated)
		{
			float num = GameUtils.Square(this.searchAgainTol);
			if (GameUtils.GetDistSqXZ(this._lastSearchFromPosition, base.transform.position) < num && GameUtils.GetDistSqXZ(this._lastSearchTargetPosition, this._destination) < num)
			{
				return;
			}
		}
		this._lastSearchFromPosition = base.transform.position;
		this._lastSearchTargetPosition = this._destination;
		this._lastRepath = Time.time;
		this._canSearchAgain = false;
		if (imediate)
		{
			Path path = this._seeker.StartPath(this.GetFeetPosition(), this._destination);
			if (path != null && path.GetState() != PathState.Created)
			{
				AstarPath.WaitForPath(path);
			}
			else
			{
				Debug.LogError("LocomotionComponentAPP.SearchPath() : " + ((path != null) ? ("Path state is " + path.GetState().ToString()) : "Path is null"));
			}
		}
		else
		{
			this._seeker.StartPath(this.GetFeetPosition(), this._destination);
		}
	}

	// Token: 0x06001AB2 RID: 6834 RVA: 0x000B5534 File Offset: 0x000B3734
	public void OnPathComplete(Path _p)
	{
		if (this._ignorePendingPaths)
		{
			this._canSearchAgain = true;
			return;
		}
		ABPath abpath = _p as ABPath;
		if (abpath == null)
		{
			throw new Exception("This function only handles ABPaths, do not use special _path types");
		}
		if (this.tryToAddToExistingPaths && !this._doStraightLineMode && this._touchDistance >= 0f && _p.vectorPath.Count > 0)
		{
			Vector3 vector = this._path.vectorPath[this._path.vectorPath.Count - 1];
			Vector3 vector2 = _p.vectorPath[_p.vectorPath.Count - 1];
			Vector3 normalized = GameUtils.SubXZ(_p.vectorPath[(_p.vectorPath.Count <= 1) ? 0 : 1], base.transform.position).normalized;
			if (normalized.sqrMagnitude > GameUtils.Square(0.5f) && GameUtils.DotXZ(normalized, base.transform.forward) < Mathf.Cos(this.pathChangeDirectionDegrees))
			{
				float num = GameUtils.SubXZ(vector, vector2).magnitude + LocomotionComponentAPP.CalculateDistanceOnPath(this._path, (this._path.vectorPath.Count <= 1) ? 0 : 1, base.transform.position);
				float num2 = LocomotionComponentAPP.CalculateDistanceOnPath(_p, (_p.vectorPath.Count <= 1) ? 0 : 1, base.transform.position);
				if (num > 0f && num2 / num > this.pathChangeDirectionDistancePercent && AStarPathfindingUtils.IsVisibleOnNavMeshOptimized(vector, vector2))
				{
					this._path.vectorPath.Add(vector2);
					this._canSearchAgain = true;
					return;
				}
			}
		}
		if (this._path != null)
		{
			this._path.Release(this);
		}
		abpath.Claim(this);
		this._path = abpath;
		this._currentWaypointIndex = 0;
		this._targetReached = false;
		this._canSearchAgain = true;
		if (PlayerManager.IsLocalPlayer(base.gameObject) && !this._isTouchInProgress && this._doStraightLineMode)
		{
			return;
		}
		if (!this._canMove && this._networkLocomotion != null && this._networkLocomotion.AmILocal())
		{
			this._sendExtraordinaryNetworkUpdateOnNextMovement = true;
		}
		this._canMove = true;
		if (this._path.vectorPath.Count > 1)
		{
			this._currentWaypointIndex = 1;
		}
		this._doStraightLineMode = false;
		if (PlayerManager.IsLocalPlayer(base.gameObject))
		{
			float remainingDistance = this.RemainingDistance;
			if (this._touchDistance < 0f)
			{
				this._touchDistance = remainingDistance;
			}
			else if (remainingDistance - this._touchDistance > this.maxPathIncrease)
			{
				this._doStraightLineMode = true;
				this._checkforArrivalInStraightLineMode = true;
			}
			else
			{
				this._touchDistance = remainingDistance;
			}
		}
	}

	// Token: 0x06001AB3 RID: 6835 RVA: 0x000B5828 File Offset: 0x000B3A28
	private void OnTargetReached()
	{
		if (!this._targetReached)
		{
			this._targetReached = true;
			this.Stop(false);
			EventManager.instance.Raise(new PathTargetReachedEvent(base.gameObject, this._targetPoint));
		}
	}

	// Token: 0x06001AB4 RID: 6836 RVA: 0x000B586C File Offset: 0x000B3A6C
	public void TouchTap()
	{
		this._didTouchBegin = true;
	}

	// Token: 0x06001AB5 RID: 6837 RVA: 0x000B5878 File Offset: 0x000B3A78
	public void TouchStarted()
	{
		this._didTouchBegin = true;
		this._isTouchInProgress = true;
	}

	// Token: 0x06001AB6 RID: 6838 RVA: 0x000B5888 File Offset: 0x000B3A88
	public void TouchEnded()
	{
		this._isTouchInProgress = false;
		if (this._doStraightLineMode)
		{
			this.Stop();
		}
	}

	// Token: 0x06001AB7 RID: 6839 RVA: 0x000B58A4 File Offset: 0x000B3AA4
	public void Stop()
	{
		this.Stop(true);
	}

	// Token: 0x06001AB8 RID: 6840 RVA: 0x000B58B0 File Offset: 0x000B3AB0
	public void HardStop()
	{
		this.Stop();
		if (null != this._rvoController)
		{
			this._rvoController.Move(Vector3.zero);
			this._rvoController.Teleport(base.transform.position, true);
		}
	}

	// Token: 0x06001AB9 RID: 6841 RVA: 0x000B58FC File Offset: 0x000B3AFC
	public bool IsMoving()
	{
		return this._canMove;
	}

	// Token: 0x06001ABA RID: 6842 RVA: 0x000B5904 File Offset: 0x000B3B04
	private void Stop(bool throwAwayPendingPaths)
	{
		if (this._movementOverrideEffect != null)
		{
			return;
		}
		if (this.onStop != null)
		{
			this.onStop();
		}
		this._ignorePendingPaths = throwAwayPendingPaths;
		this._canSearch = false;
		this._canMove = false;
		this._lastSearchFromPosition = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		this._lastSearchTargetPosition = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
	}

	// Token: 0x06001ABB RID: 6843 RVA: 0x000B597C File Offset: 0x000B3B7C
	private void UpdatePathfinding()
	{
		this.TrySearchPath();
		Vector3 vector = Vector3.zero;
		this._targetDirection = Vector3.zero;
		if (this._canMove)
		{
			vector = this.CalculateVelocity(this.GetFeetPosition());
			if (!this.ShouldIgnoreRotation && this._targetDirection != Vector3.zero && this._distanceToTargetSqr > GameUtils.Square(0.5f))
			{
				this.RotationControl.StartLookingAtPosition(new Vector3?(base.transform.position + this._targetDirection), RotationController.eRemovalStratagy.OneFrame);
			}
			if (vector == Vector3.zero)
			{
				this.Stop(false);
			}
		}
		if (this._rvoController != null)
		{
			this._rvoController.Move(vector);
		}
		else
		{
			base.transform.Translate(vector * Time.deltaTime, Space.World);
		}
		this._previousPosition = base.transform.position;
		if (null == this._rvoController)
		{
			this.OnPositionChanged();
		}
		if (!this.IsCurrentlyLocallyControlled() && this._networkLocomotion != null)
		{
			this._networkLocomotion.NetworkUpdate();
		}
	}

	// Token: 0x06001ABC RID: 6844 RVA: 0x000B5AB4 File Offset: 0x000B3CB4
	public void Initialize()
	{
		if (AstarPath.active == null)
		{
			Debug.LogWarning("LocomotionComponentAPP::Initialize AstarPath was null!");
			return;
		}
		FunnelModifier component = base.gameObject.GetComponent<FunnelModifier>();
		if (null != component)
		{
			component.obstaclePadding = 1f;
		}
		this._previousPosition = (this._destination = base.transform.position);
		this._destination += Vector3.right;
		this.UpdateDestinationOffset();
		this.Stop();
	}

	// Token: 0x06001ABD RID: 6845 RVA: 0x000B5B3C File Offset: 0x000B3D3C
	public void OnDestroy()
	{
		if (this._path != null)
		{
			this._path.Release(this);
		}
	}

	// Token: 0x06001ABE RID: 6846 RVA: 0x000B5B58 File Offset: 0x000B3D58
	public bool HasLineOfSight(Vector3 to, GameObject ignore)
	{
		Vector3 b = new Vector3(0f, 0.5f, 0f);
		RaycastHit raycastHit;
		return !Physics.Linecast(base.transform.position + b, to + b, out raycastHit, 16777215) || raycastHit.collider.gameObject == ignore;
	}

	// Token: 0x06001ABF RID: 6847 RVA: 0x000B5BBC File Offset: 0x000B3DBC
	public bool IsCurrentlyLocallyControlled()
	{
		return this._overrideHostControl || (this._networkLocomotion != null && this._networkLocomotion.AmILocal());
	}

	// Token: 0x06001AC0 RID: 6848 RVA: 0x000B5BEC File Offset: 0x000B3DEC
	public void OnPreviousValuesLoaded()
	{
	}

	// Token: 0x06001AC1 RID: 6849 RVA: 0x000B5BF0 File Offset: 0x000B3DF0
	public void OnValueChanged(FieldInfo field, object oldValue, object newValue)
	{
	}

	// Token: 0x06001AC2 RID: 6850 RVA: 0x000B5BF4 File Offset: 0x000B3DF4
	public void OnDrawDebug()
	{
	}

	// Token: 0x06001AC3 RID: 6851 RVA: 0x000B5BF8 File Offset: 0x000B3DF8
	public bool CanPathTo(Vector3 dest)
	{
		return this.CanPathTo(this.GetFeetPosition(), dest);
	}

	// Token: 0x06001AC4 RID: 6852 RVA: 0x000B5C08 File Offset: 0x000B3E08
	public bool CanPathTo(Vector3 start, Vector3 dest)
	{
		NNInfo nearest = AStarPathfindingUtils.GetNearest(start);
		NNInfo nearest2 = AStarPathfindingUtils.GetNearest(dest);
		if (nearest.node == null || nearest2.node == null || !nearest.node.Walkable || !nearest2.node.Walkable)
		{
			return false;
		}
		Vector3 v = AStarPathfindingUtils.CalculatePointOnNavMeshOptimized(dest, 0f, new NNInfo?(nearest2));
		return GameUtils.GetDistSqXZ(dest, v) <= GameUtils.Square(1.5f) && (nearest.node.Area == nearest2.node.Area || AStarPathfindingAbilityBridge.IsLinked(nearest.node.Area, nearest2.node.Area));
	}

	// Token: 0x06001AC5 RID: 6853 RVA: 0x000B5CCC File Offset: 0x000B3ECC
	public void SetDestinationImediately(Vector3 to)
	{
		this.Destination = to;
		this.SearchPath(true);
	}

	// Token: 0x06001AC6 RID: 6854 RVA: 0x000B5CDC File Offset: 0x000B3EDC
	public void GetPathRef(ref List<Vector3> outPath)
	{
		if (this._path == null || this._path.vectorPath == null)
		{
			return;
		}
		outPath = this._path.vectorPath;
	}

	// Token: 0x06001AC7 RID: 6855 RVA: 0x000B5D08 File Offset: 0x000B3F08
	public void AddMovementOverride(Effect e)
	{
		if (this._movementOverrideEffect != null)
		{
			this._movementOverrideEffect.Remove();
		}
		this._movementOverrideEffect = e;
	}

	// Token: 0x06001AC8 RID: 6856 RVA: 0x000B5D28 File Offset: 0x000B3F28
	public void RemoveMovementOverride(Effect e)
	{
		if (this._movementOverrideEffect == e)
		{
			this._movementOverrideEffect = null;
		}
	}

	// Token: 0x06001AC9 RID: 6857 RVA: 0x000B5D40 File Offset: 0x000B3F40
	public void OnSpawn(CharacterModel model)
	{
		if (null != this.RVO)
		{
			if (model.isPlayer)
			{
				this.RVO.lockWhenNotMoving = true;
				this.RVO.agentCollisionType = 1 << GameEngine.Instance.playerLayer;
				this.RVO.agentsToCollideWith = (1 << GameEngine.Instance.interactableLayer | 1 << GameEngine.Instance.enemyLayer);
				this.RVO.bubbleOutWhenNotMoving = false;
			}
			else if (model.disableRVOWhenStopped)
			{
				this.RVO.lockWhenNotMoving = true;
				this.RVO.bubbleOutWhenNotMoving = false;
				this.RVO.agentCollisionType = 1 << GameEngine.Instance.interactableLayer;
				this.RVO.agentsToCollideWith = (1 << GameEngine.Instance.interactableLayer | 1 << GameEngine.Instance.enemyLayer | 1 << GameEngine.Instance.playerLayer);
			}
			else
			{
				this.RVO.lockWhenNotMoving = true;
				CombatController component = base.gameObject.GetComponent<CombatController>();
				this.RVO.bubbleOutWhenNotMoving = (component != null && component.IsRanged);
				this.RVO.agentCollisionType = 1 << GameEngine.Instance.enemyLayer;
				this.RVO.bubbleOutLayer = this.RVO.agentCollisionType;
				this.RVO.agentsToCollideWith = (1 << GameEngine.Instance.interactableLayer | 1 << GameEngine.Instance.playerLayer);
			}
			if (model.team == eTeamId.Player || model.isNPC)
			{
				RVOController rvo = this.RVO;
				rvo.agentsToCollideWith &= ~(1 << GameEngine.Instance.playerLayer);
				this.RVO.agentCollisionType = 1 << GameEngine.Instance.playerLayer;
			}
		}
	}

	// Token: 0x06001ACA RID: 6858 RVA: 0x000B5F60 File Offset: 0x000B4160
	protected void Awake()
	{
		this._hasWalkedOnNavmesh = false;
		GameUtils.CheckCreateInGame<RotationController>(base.gameObject, ref this._rotationController);
		this._viewRPC = base.FindReplicationViewForComponent<LocomotionComponentAPP>();
		this._networkLocomotion = base.GetComponent<NetworkLocomotionComponent>();
		this._seeker = base.GetComponent<Seeker>();
		Seeker seeker = this._seeker;
		seeker.pathCallback = (OnPathDelegate)Delegate.Combine(seeker.pathCallback, new OnPathDelegate(this.OnPathComplete));
		this._rvoController = base.GetComponent<RVOController>();
		if (null != this._rvoController && this._isAvoiding)
		{
			this._RVONeighbourDist = this._rvoController.neighbourDist;
			this._RVOObstacleTimeHorizon = this._rvoController.obstacleTimeHorizon;
			this._RVORadiusAgainstObstacles = this._rvoController.radiusAgainstObstacles;
		}
		if (!PlayerManager.IsPlayer(base.gameObject))
		{
			this._repathRate = 0.3f;
		}
		else
		{
			this._repathRate = 0f;
		}
		if (null != this._rvoController)
		{
			this.TurnOnAvoidance(true);
			this._rvoController.wallAvoidForce = 0f;
		}
		this.MaxSpeed = this._speed;
		this.Stop();
		this._simulator = AStarPathfindingUtils.GetSimulator();
	}

	// Token: 0x06001ACB RID: 6859 RVA: 0x000B609C File Offset: 0x000B429C
	protected void OnEnable()
	{
		this._hasWalkedOnNavmesh = AStarPathfindingUtils.IsPointOnNavMeshOptimized(base.transform.position, null);
		this.Stop();
		this._canSearchAgain = true;
		if (null != this._rvoController)
		{
			this._rvoController.enabled = true;
			this._rvoController.AddPreUpdateCallback(new RVOController.PreUpdateDelegate(this.PreRVOUpdate));
			this._rvoController.AddPositionChangedCallback(new RVOController.OnPositionChangedDelegate(this.OnPositionChanged));
		}
		EventManager.instance.AddListener<CinematicEvent>(new EventManager.EventDelegate<CinematicEvent>(this.OnCinematicEvent), 0);
	}

	// Token: 0x06001ACC RID: 6860 RVA: 0x000B6138 File Offset: 0x000B4338
	private void OnDisable()
	{
		this._hasWalkedOnNavmesh = false;
		if (null != this._rvoController)
		{
			this._rvoController.RemovePositionChangedCallback(new RVOController.OnPositionChangedDelegate(this.OnPositionChanged));
			this._rvoController.RemovePreUpdateCallback(new RVOController.PreUpdateDelegate(this.PreRVOUpdate));
			this._rvoController.Teleport(base.transform.position, true);
			this._rvoController.enabled = false;
		}
		EventManager.instance.RemoveListener<CinematicEvent>(new EventManager.EventDelegate<CinematicEvent>(this.OnCinematicEvent));
	}

	// Token: 0x06001ACD RID: 6861 RVA: 0x000B61C4 File Offset: 0x000B43C4
	private void OnCinematicEvent(CinematicEvent evt)
	{
		if (evt.GetCinematicEventType() == CinematicEvent.CinematicEventType.starting)
		{
			if (PlayerManager.IsPlayer(base.gameObject))
			{
				if (!evt.GetSwitches().IsPlayerNavigationAllowedDuringCinematic())
				{
					this.Stop();
				}
			}
			else if (!evt.GetSwitches().IsNormalNPCBehaviourAllowed())
			{
				this.Stop();
			}
		}
	}

	// Token: 0x06001ACE RID: 6862 RVA: 0x000B6220 File Offset: 0x000B4420
	private void UpdateDestinationOffset()
	{
		Vector3 destinationOffset = GameUtils.SubXZ(this._destination, base.transform.position);
		destinationOffset.Normalize();
		if (destinationOffset.sqrMagnitude > GameUtils.Square(0.5f))
		{
			this._destinationOffset = destinationOffset;
		}
	}

	// Token: 0x06001ACF RID: 6863 RVA: 0x000B6268 File Offset: 0x000B4468
	private static float CalculateDistanceOnPath(Path inputPath, int wayPoint, Vector3 position)
	{
		if (inputPath == null || inputPath.vectorPath.Count == 0 || wayPoint >= inputPath.vectorPath.Count)
		{
			return 0f;
		}
		Vector3 v = position;
		float num = 0f;
		for (int i = wayPoint; i < inputPath.vectorPath.Count; i++)
		{
			num += GameUtils.GetDistXZ(v, inputPath.vectorPath[i]);
			v = inputPath.vectorPath[i];
		}
		return num;
	}

	// Token: 0x06001AD0 RID: 6864 RVA: 0x000B62EC File Offset: 0x000B44EC
	private Vector3 CalculateStraightLineVelocity(Vector3 currentPosition)
	{
		this._targetPoint = this._destination;
		this._targetDirection = this._targetPoint - currentPosition;
		this._targetDirection.y = 0f;
		this._distanceToTargetSqr = this._targetDirection.sqrMagnitude;
		if (this._checkforArrivalInStraightLineMode)
		{
			bool flag = this.HasArrivedOnSightOnly(currentPosition, default(Vector3), this._targetPoint);
			if (flag)
			{
				this.OnTargetReached();
				return Vector3.zero;
			}
		}
		this._targetDirection.Normalize();
		return this._targetDirection * this.MaxSpeed;
	}

	// Token: 0x06001AD1 RID: 6865 RVA: 0x000B6388 File Offset: 0x000B4588
	private Vector3 CalculateVelocity(Vector3 currentPosition)
	{
		if (this._doStraightLineMode)
		{
			return this.CalculateStraightLineVelocity(currentPosition);
		}
		if (this._path == null || this._currentWaypointIndex >= this._path.vectorPath.Count)
		{
			return Vector3.zero;
		}
		this._targetPoint = new Vector3(this._path.vectorPath[this._currentWaypointIndex].x, currentPosition.y, this._path.vectorPath[this._currentWaypointIndex].z);
		this._targetDirection = this._targetPoint - currentPosition;
		this._distanceToTargetSqr = this._targetDirection.sqrMagnitude;
		Vector3 nextTargetPoint = default(Vector3);
		if (this._currentWaypointIndex < this._path.vectorPath.Count - 1)
		{
			nextTargetPoint = new Vector3(this._path.vectorPath[this._currentWaypointIndex + 1].x, currentPosition.y, this._path.vectorPath[this._currentWaypointIndex + 1].z);
		}
		if (this.HasArrivedOnSightOnly(currentPosition, nextTargetPoint, this._targetPoint))
		{
			if (this._currentWaypointIndex >= this._path.vectorPath.Count - 1)
			{
				this.OnTargetReached();
				return Vector3.zero;
			}
			this._currentWaypointIndex++;
			this._targetPoint.x = this._path.vectorPath[this._currentWaypointIndex].x;
			this._targetPoint.z = this._path.vectorPath[this._currentWaypointIndex].z;
			this._targetDirection = this._targetPoint - currentPosition;
			this._distanceToTargetSqr = this._targetDirection.sqrMagnitude;
		}
		this._targetDirection.Normalize();
		return this._targetDirection * this.MaxSpeed * Mathf.Clamp01(this.RemainingDistance / this._slowdownDistance);
	}

	// Token: 0x06001AD2 RID: 6866 RVA: 0x000B65B4 File Offset: 0x000B47B4
	private bool HasArrivedOnSightOnly(Vector3 currentPosition, Vector3 nextTargetPoint, Vector3 currentTarget)
	{
		if (this._currentWaypointIndex < this._path.vectorPath.Count - 1 && !this._doStraightLineMode)
		{
			Vector3 zero = Vector3.zero;
			NNInfo nearest = AstarPath.active.GetNearest(nextTargetPoint);
			if (AStarPathfindingUtils.IsVisibleOnNavMeshOptimized(ref nextTargetPoint, currentPosition, false, new NNInfo?(nearest), ref zero, null) || (this._distanceToTargetSqr < this._pickNextWaypointDist * this._pickNextWaypointDist && !AStarPathfindingUtils.IsVisibleOnNavMeshOptimized(ref nextTargetPoint, this._targetPoint, false, new NNInfo?(nearest), ref zero, null)))
			{
				return true;
			}
		}
		else
		{
			Vector3 v = AstarMath.NearestPointStrictXZ(this._previousPosition, currentPosition, currentTarget);
			float distSqXZ = GameUtils.GetDistSqXZ(v, currentTarget);
			if (distSqXZ <= this.ArrivalThreshold * this.ArrivalThreshold)
			{
				return true;
			}
			if (this._doStraightLineMode || !PlayerManager.IsPlayer(base.gameObject))
			{
				return this._distanceToTargetSqr < this._pickNextWaypointDist * this._pickNextWaypointDist && !AStarPathfindingUtils.IsVisibleOnNavMeshOptimized(currentTarget, currentPosition);
			}
			float num = (!this._destinationIsProcedurallyGenerated) ? Mathf.Max(this._rvoController.radiusAgainstObstacles, this._rvoController.radius) : this._rvoController.radiusAgainstObstacles;
			Vector3 vector = GameUtils.SubXZ(currentTarget, currentPosition);
			if (null != this._rvoController && vector.magnitude <= this._rvoController.obstacleTimeHorizon + num)
			{
				return !AStarPathfindingUtils.IsPointOnNavMeshOptimized(currentPosition + vector.normalized * (this._rvoController.obstacleTimeHorizon + num), null);
			}
		}
		return false;
	}

	// Token: 0x06001AD3 RID: 6867 RVA: 0x000B6760 File Offset: 0x000B4960
	private Vector3 GetFeetPosition()
	{
		if (this._rvoController != null)
		{
			return base.transform.position - Vector3.up * this._rvoController.height * 0.5f;
		}
		return base.transform.position;
	}

	// Token: 0x06001AD4 RID: 6868 RVA: 0x000B67BC File Offset: 0x000B49BC
	public void OnDebugGUI()
	{
	}

	// Token: 0x06001AD5 RID: 6869 RVA: 0x000B67C0 File Offset: 0x000B49C0
	public void OnDebugPanelGUI()
	{
	}

	// Token: 0x06001AD6 RID: 6870 RVA: 0x000B67C4 File Offset: 0x000B49C4
	private void PreRVOUpdate()
	{
		if (!this.IsCurrentlyLocallyControlled() && this._networkLocomotion != null)
		{
			this._rvoController.Teleport(this._networkLocomotion.GetHostPosition(), false);
		}
		this.ProcessMovementProcEvents();
	}

	// Token: 0x06001AD7 RID: 6871 RVA: 0x000B680C File Offset: 0x000B4A0C
	private void OnPositionChanged()
	{
		if (this.IsCurrentlyLocallyControlled() && this._sendExtraordinaryNetworkUpdateOnNextMovement && this._networkLocomotion != null && GameUtils.GetDistSqXZ(this._previousPosition, base.transform.position) > 1.0000001E-06f)
		{
			this._sendExtraordinaryNetworkUpdateOnNextMovement = false;
			Vector2 vector = default(Vector2);
			Vector2 vector2 = default(Vector2);
			float num = 0f;
			this._networkLocomotion.CalculatePositionAndVelocityToSend(ref vector, ref vector2, ref num);
			if (this._viewRPC != null)
			{
				this._viewRPC.RPC("SetExtraordinaryTransformRPC", RPCMode.Others, new object[]
				{
					vector,
					vector2,
					base.transform.rotation,
					num,
					Network.time
				});
			}
		}
		this.UpdatePathfinding();
	}

	// Token: 0x06001AD8 RID: 6872 RVA: 0x000B68F8 File Offset: 0x000B4AF8
	[FusionRPC]
	private void SetExtraordinaryTransformRPC(Vector2 position, Vector2 velocity, Quaternion rotation, float distToDestination, double networkTime)
	{
		this._networkLocomotion.SetTransformInterpolated(position, velocity, rotation, distToDestination, networkTime, true);
	}

	// Token: 0x06001AD9 RID: 6873 RVA: 0x000B6910 File Offset: 0x000B4B10
	public void ClearViewRPC()
	{
		this._viewRPC = null;
	}

	// Token: 0x06001ADA RID: 6874 RVA: 0x000B691C File Offset: 0x000B4B1C
	private void ProcessMovementProcEvents()
	{
		if (this._lastVelocityMagSq > 0.001f && this.RVO.velocity.sqrMagnitude <= 0.001f)
		{
			if (this.OnStoppedMoving != null)
			{
				this.OnStoppedMoving();
			}
			this._isMovingTimeElapsed = 0f;
		}
		else if (this._lastVelocityMagSq <= 0.001f && this.RVO.velocity.sqrMagnitude > 0.001f)
		{
			if (this.OnStartedMoving != null)
			{
				this.OnStartedMoving();
			}
		}
		else if (this.RVO.velocity.sqrMagnitude > 0.001f)
		{
			this._isMovingTimeElapsed += Time.deltaTime;
			if (this._isMovingTimeElapsed > 0.1f)
			{
				if (this.OnIsMoving != null)
				{
					this.OnIsMoving();
				}
				this._isMovingTimeElapsed = 0f;
			}
		}
		this._lastVelocityMagSq = this.RVO.velocity.sqrMagnitude;
	}

	// Token: 0x040014FB RID: 5371
	private const float _isMovingProcTickRate = 0.1f;

	// Token: 0x040014FC RID: 5372
	private const float DefaultEndReachedDistance = 0.2f;

	// Token: 0x040014FD RID: 5373
	private const float MaxDistanceForRotation = 0.5f;

	// Token: 0x040014FE RID: 5374
	private const float PATH_END_THRESHOLD_SQ = 4f;

	// Token: 0x040014FF RID: 5375
	public LocomotionComponentAPP.OnNewDestinationDelegate onNewDestination;

	// Token: 0x04001500 RID: 5376
	public LocomotionComponentAPP.OnStopDelegate onStop;

	// Token: 0x04001501 RID: 5377
	public float maxPathIncrease = 40f;

	// Token: 0x04001502 RID: 5378
	public float searchAgainTol = 1.5f;

	// Token: 0x04001503 RID: 5379
	public bool tryToAddToExistingPaths;

	// Token: 0x04001504 RID: 5380
	public float pathChangeDirectionDegrees = 180f;

	// Token: 0x04001505 RID: 5381
	public float pathChangeDirectionDistancePercent = 100000f;

	// Token: 0x04001506 RID: 5382
	public bool drawDebug;

	// Token: 0x04001507 RID: 5383
	public bool recordPositionHistory;

	// Token: 0x04001508 RID: 5384
	public bool drawPositionHistory;

	// Token: 0x04001509 RID: 5385
	public float positionHistoryDrawScale = 1f;

	// Token: 0x0400150A RID: 5386
	public bool alwaysStraightLine;

	// Token: 0x0400150B RID: 5387
	public int maxPositionHistory = 150;

	// Token: 0x0400150C RID: 5388
	private Vector3 _unmodifiedDestination;

	// Token: 0x0400150D RID: 5389
	private float _distanceToTargetSqr;

	// Token: 0x0400150E RID: 5390
	private Vector3 _destination;

	// Token: 0x0400150F RID: 5391
	private Vector3 _destinationOffset;

	// Token: 0x04001510 RID: 5392
	private bool _didTouchBegin;

	// Token: 0x04001511 RID: 5393
	private bool _isTouchInProgress;

	// Token: 0x04001512 RID: 5394
	private float _touchDistance = -1f;

	// Token: 0x04001513 RID: 5395
	private Vector3 _previousPosition;

	// Token: 0x04001514 RID: 5396
	private bool _doStraightLineMode;

	// Token: 0x04001515 RID: 5397
	private bool _ignorePendingPaths;

	// Token: 0x04001516 RID: 5398
	private Vector3 _lastSearchFromPosition = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);

	// Token: 0x04001517 RID: 5399
	private Vector3 _lastSearchTargetPosition = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);

	// Token: 0x04001518 RID: 5400
	private float _isMovingTimeElapsed;

	// Token: 0x04001519 RID: 5401
	private float _lastVelocityMagSq;

	// Token: 0x0400151A RID: 5402
	private float _RVONeighbourDist = 3f;

	// Token: 0x0400151B RID: 5403
	private float _RVOObstacleTimeHorizon = 0.2f;

	// Token: 0x0400151C RID: 5404
	private float _RVORadiusAgainstObstacles = 0.2f;

	// Token: 0x0400151D RID: 5405
	private bool _isAvoiding = true;

	// Token: 0x0400151E RID: 5406
	private bool _hasWalkedOnNavmesh;

	// Token: 0x0400151F RID: 5407
	private Simulator _simulator;

	// Token: 0x04001520 RID: 5408
	private float _repathRate = 0.5f;

	// Token: 0x04001521 RID: 5409
	private bool _canSearch = true;

	// Token: 0x04001522 RID: 5410
	private bool _canMove;

	// Token: 0x04001523 RID: 5411
	private float _slowdownDistance = 1.5f;

	// Token: 0x04001524 RID: 5412
	private float _pickNextWaypointDist = 2f;

	// Token: 0x04001525 RID: 5413
	private float _endReachedDistance = 0.2f;

	// Token: 0x04001526 RID: 5414
	private Seeker _seeker;

	// Token: 0x04001527 RID: 5415
	private float _lastRepath = -9999f;

	// Token: 0x04001528 RID: 5416
	private Path _path;

	// Token: 0x04001529 RID: 5417
	private RVOController _rvoController;

	// Token: 0x0400152A RID: 5418
	private int _currentWaypointIndex;

	// Token: 0x0400152B RID: 5419
	private bool _targetReached;

	// Token: 0x0400152C RID: 5420
	private bool _canSearchAgain = true;

	// Token: 0x0400152D RID: 5421
	private Vector3 _targetPoint;

	// Token: 0x0400152E RID: 5422
	private Vector3 _targetDirection;

	// Token: 0x0400152F RID: 5423
	private RotationController _rotationController;

	// Token: 0x04001530 RID: 5424
	private float _speed = 3f;

	// Token: 0x04001531 RID: 5425
	private ReplicationView _viewRPC;

	// Token: 0x04001532 RID: 5426
	private NetworkLocomotionComponent _networkLocomotion;

	// Token: 0x04001533 RID: 5427
	private bool _overrideHostControl;

	// Token: 0x04001534 RID: 5428
	private bool _sendExtraordinaryNetworkUpdateOnNextMovement;

	// Token: 0x04001535 RID: 5429
	private bool _checkforArrivalInStraightLineMode = true;

	// Token: 0x04001536 RID: 5430
	private bool _destinationIsProcedurallyGenerated = true;

	// Token: 0x04001537 RID: 5431
	private Effect _movementOverrideEffect;

	// Token: 0x02000B69 RID: 2921
	// (Invoke) Token: 0x060058E0 RID: 22752
	public delegate void OnNewDestinationDelegate();

	// Token: 0x02000B6A RID: 2922
	// (Invoke) Token: 0x060058E4 RID: 22756
	public delegate void OnStopDelegate();
}
