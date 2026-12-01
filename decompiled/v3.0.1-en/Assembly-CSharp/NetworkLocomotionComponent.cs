using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000325 RID: 805
public class NetworkLocomotionComponent : BaseComponent
{
	// Token: 0x06001B57 RID: 6999 RVA: 0x000B8324 File Offset: 0x000B6524
	public bool AmILocal()
	{
		return this._networkLocomotionComponentViewRPC == null || this._networkLocomotionComponentViewRPC.isMine;
	}

	// Token: 0x06001B58 RID: 7000 RVA: 0x000B8344 File Offset: 0x000B6544
	public void EnableNetworkSynchronization(bool enable)
	{
		if (this._networkLocomotionComponentViewRPC == null)
		{
			return;
		}
		this._networkLocomotionComponentViewRPC.stateSynchronization = ((!enable) ? NetworkStateSynchronization.Off : NetworkStateSynchronization.Unreliable);
	}

	// Token: 0x06001B59 RID: 7001 RVA: 0x000B837C File Offset: 0x000B657C
	public void Awake()
	{
		this.allowNetworkUpdates = true;
		this.drawDebugLocal = false;
		this.loopMode = false;
		this.fakeLocalDebugging = false;
		this.drawDebugNonLocal = false;
		this._networkLocomotionComponentViewRPC = base.FindReplicationViewForComponent<NetworkLocomotionComponent>();
		this._locomotion = base.GetComponent<LocomotionComponentAPP>();
		this._rvoController = base.GetComponent<RVOController>();
		this.ClearNetworkTransforms();
		this._previousHostPosition = (this._hostPosition = base.transform.position);
		this._isCurrentlyLocal = this.AmILocal();
		if (this._networkLocomotionComponentViewRPC != null)
		{
			this._currentOwnerId = this._networkLocomotionComponentViewRPC.ownerId;
		}
	}

	// Token: 0x06001B5A RID: 7002 RVA: 0x000B8420 File Offset: 0x000B6620
	public void CalculatePositionAndVelocityToSend(ref Vector2 position, ref Vector2 velocity, ref float distToDestination)
	{
		position.x = base.transform.position.x;
		position.y = base.transform.position.z;
		Vector3 b = new Vector3(this._rvoController.newVelocity.x, 0f, this._rvoController.newVelocity.z);
		Vector3 vector = GameUtils.SubXZ(this._locomotion.Destination, base.transform.position);
		distToDestination = Mathf.Max(vector.magnitude - this._locomotion.ArrivalThreshold, 0f);
		if (b.magnitude * this.GetNetworkUpdateInterval() > distToDestination)
		{
			b = b.normalized * (distToDestination / this.GetNetworkUpdateInterval());
		}
		if (GameUtils.DotXZ(b.normalized, vector.normalized) < 0.819f || distToDestination > b.magnitude * this.GetNetworkUpdateInterval() * 4f)
		{
			distToDestination = -10f;
		}
		Vector3 position2 = base.transform.position;
		Vector3 vector2 = AStarPathfindingUtils.CalculateExitPoint(ref position2, position2 + b, this._locomotion.Simulator, true);
		float distSqXZ = GameUtils.GetDistSqXZ(position2, position2 + b);
		float distSqXZ2 = GameUtils.GetDistSqXZ(position2, vector2);
		if (distSqXZ2 < distSqXZ)
		{
			if (distSqXZ2 > 0.010000001f)
			{
				float num = Mathf.Sqrt(distSqXZ2);
				vector2 = position2 + (vector2 - position2) / num * (num - 0.1f);
			}
			else
			{
				vector2 = position2;
			}
			b = vector2 - base.transform.position;
		}
		velocity.x = b.x;
		velocity.y = b.z;
		if (!NetworkLocomotionComponent.NetworkTransform.IsMovement(new Vector3(b.x, 0f, b.z)))
		{
			distToDestination = -10f;
		}
	}

	// Token: 0x06001B5B RID: 7003 RVA: 0x000B8624 File Offset: 0x000B6824
	public void Update()
	{
		int num = (int)(1f / this.GetNetworkUpdateInterval() + 1f);
		this._numNetworkTransformHistory = Mathf.Max(8, 8 * num);
		this._isCurrentlyLocal = this.AmILocal();
		if (this._networkLocomotionComponentViewRPC != null)
		{
			this._currentOwnerId = this._networkLocomotionComponentViewRPC.ownerId;
		}
	}

	// Token: 0x06001B5C RID: 7004 RVA: 0x000B8684 File Offset: 0x000B6884
	public void OnSpawn()
	{
		this.ClearNetworkTransforms();
		this._previousHostPosition = (this._hostPosition = base.transform.position);
	}

	// Token: 0x06001B5D RID: 7005 RVA: 0x000B86B4 File Offset: 0x000B68B4
	public void Reset()
	{
		this._previousHostPosition = (this._hostPosition = base.transform.position);
		this.ClearNetworkTransforms();
		Vector2 position = new Vector2(base.transform.position.x, base.transform.position.z);
		this.SetTransformInterpolated(position, new Vector2(0f, 0f), base.transform.rotation, 0f, double.MinValue, false);
		this.EnableNetworkSynchronization(true);
	}

	// Token: 0x06001B5E RID: 7006 RVA: 0x000B8748 File Offset: 0x000B6948
	public Vector3 GetHostPosition()
	{
		Vector3 result = new Vector3(this._hostPosition.x, base.transform.position.y, this._hostPosition.z);
		return result;
	}

	// Token: 0x06001B5F RID: 7007 RVA: 0x000B8788 File Offset: 0x000B6988
	public Vector3 CalculateHostVelocity()
	{
		Vector3 result = Vector3.zero;
		if (UnityEngine.Time.deltaTime > 0f)
		{
			result = (this._hostPosition - this._previousHostPosition) / UnityEngine.Time.deltaTime;
		}
		return result;
	}

	// Token: 0x06001B60 RID: 7008 RVA: 0x000B87C8 File Offset: 0x000B69C8
	public void SetTransformInterpolated(Vector2 position, Vector2 velocity, Quaternion rotation, float distToDestination, double networkTime, bool remote = false)
	{
		if (!this.allowNetworkUpdates || this.loopMode)
		{
			return;
		}
		if (this._networkTransforms.Count > 0 && this.GetMostRecentUpdate().networkTime > networkTime)
		{
			return;
		}
		NetworkLocomotionComponent.NetworkTransform networkTransform;
		if (this._networkTransforms.Count >= this._numNetworkTransformHistory)
		{
			networkTransform = this._networkTransforms[0];
			networkTransform.isFirstUsage = true;
			networkTransform.hasTransformBeenFullyBlendedIn = false;
			networkTransform.havePredictionsBeenFullyCorrected = false;
			networkTransform.isTransitionToNextReady = false;
			networkTransform.hasDestinationBeenReached = false;
			networkTransform.actualNextUpdateTime = -1f;
			networkTransform.angleError = -999f;
			networkTransform.positionalError = -1f;
		}
		else
		{
			networkTransform = new NetworkLocomotionComponent.NetworkTransform();
		}
		networkTransform.remote = remote;
		networkTransform.time = UnityEngine.Time.time;
		NetworkLocomotionComponent.NetworkTransform networkTransform2 = networkTransform;
		networkTransform.correctedDistToDestination = distToDestination;
		networkTransform2.predictedDistToDestination = distToDestination;
		networkTransform.position = new Vector3(position.x, 0f, position.y);
		networkTransform.predictedVelocity = (networkTransform.correctVelocity = new Vector3(velocity.x, 0f, velocity.y));
		networkTransform.rotation = rotation;
		if (!this._locomotion.ShouldIgnoreRotation)
		{
			networkTransform.correctedRotation = (networkTransform.predictedRotation = ((!NetworkLocomotionComponent.NetworkTransform.IsMovement(networkTransform.predictedVelocity)) ? rotation : Quaternion.LookRotation(networkTransform.predictedVelocity.normalized)));
		}
		else
		{
			NetworkLocomotionComponent.NetworkTransform networkTransform3 = networkTransform;
			networkTransform.predictedRotation = rotation;
			networkTransform3.correctedRotation = rotation;
		}
		networkTransform.networkTime = networkTime;
		networkTransform.rotationPeriod = this.GetNetworkUpdateInterval();
		float num = 0f;
		float positionBlendInTime = 0f;
		float rotationBlendInTime = 0f;
		this.CalculateBlendTimes(ref num, ref positionBlendInTime, ref rotationBlendInTime);
		networkTransform.positionBlendInTime = positionBlendInTime;
		networkTransform.rotationBlendInTime = rotationBlendInTime;
		networkTransform.extrapolatedPosition = networkTransform.position;
		networkTransform.expectedNextUpdateTime = networkTransform.time + this.GetNetworkUpdateInterval();
		if (this._networkTransforms.Count > 0)
		{
			this._networkTransforms[this._networkTransforms.Count - 1].actualNextUpdateTime = UnityEngine.Time.time;
			Vector3 v = this._networkTransforms[this._networkTransforms.Count - 1].position + this._networkTransforms[this._networkTransforms.Count - 1].predictedVelocity;
			this._networkTransforms[this._networkTransforms.Count - 1].positionalError = GameUtils.GetDistXZ(v, networkTransform.position);
			float f = GameUtils.DotXZ((networkTransform.position - this._networkTransforms[this._networkTransforms.Count - 1].position).normalized, this._networkTransforms[this._networkTransforms.Count - 1].predictedVelocity.normalized);
			this._networkTransforms[this._networkTransforms.Count - 1].angleError = 57.29578f * Mathf.Acos(f);
		}
		int count = this._networkTransforms.Count;
		if (count >= this._numNetworkTransformHistory)
		{
			for (int i = 0; i < count - 1; i++)
			{
				this._networkTransforms[i] = this._networkTransforms[i + 1];
			}
			this._networkTransforms[count - 1] = networkTransform;
		}
		else
		{
			this._networkTransforms.Add(networkTransform);
		}
	}

	// Token: 0x06001B61 RID: 7009 RVA: 0x000B8B48 File Offset: 0x000B6D48
	public void NetworkUpdate()
	{
		this._previousHostPosition = this._hostPosition;
		this._hostRotation = Quaternion.identity;
		this.NetworkInterpolationAndExtrapolation(ref this._hostPosition, ref this._hostRotation);
		base.transform.rotation = this._hostRotation;
	}

	// Token: 0x06001B62 RID: 7010 RVA: 0x000B8B90 File Offset: 0x000B6D90
	public void OnSerializeView(EB.BitStream bs)
	{
		Vector2 position = default(Vector2);
		Vector2 velocity = default(Vector2);
		float distToDestination = -10f;
		if (bs.isWriting)
		{
			this.CalculatePositionAndVelocityToSend(ref position, ref velocity, ref distToDestination);
		}
		float y = base.transform.rotation.eulerAngles.y;
		double time = Network.time;
		bs.Serialize(ref position.x);
		bs.Serialize(ref position.y);
		bs.Serialize(ref velocity.x);
		bs.Serialize(ref velocity.y);
		bs.Serialize(ref y);
		bs.Serialize(ref distToDestination);
		bs.Serialize(ref time);
		if (bs.isReading)
		{
			Quaternion rotation = Quaternion.Euler(0f, y, 0f);
			this.SetTransformInterpolated(position, velocity, rotation, distToDestination, time, true);
		}
	}

	// Token: 0x06001B63 RID: 7011 RVA: 0x000B8C68 File Offset: 0x000B6E68
	private void NetworkInterpolationAndExtrapolation(ref Vector3 setPosition, ref Quaternion setRotation)
	{
		if (this._networkTransforms.Count == 0)
		{
			return;
		}
		if (this._networkTransforms[this._networkTransforms.Count - 1].remote && this._networkTransforms[this._networkTransforms.Count - 1].time + 1f > UnityEngine.Time.time)
		{
			this.SetTransformInterpolated(new Vector2(base.transform.position.x, base.transform.position.z), new Vector2(0f, 0f), base.transform.rotation, 0f, double.MinValue, false);
		}
		float num = this.CalculateLoopModeTime();
		float num2 = 0f;
		float positionBlendInTime = 0f;
		float rotationBlendInTime = 0f;
		this.CalculateBlendTimes(ref num2, ref positionBlendInTime, ref rotationBlendInTime);
		float num3 = num + this.networkDisplayTime;
		for (int i = 0; i < this._networkTransforms.Count - 1; i++)
		{
			if (!this._networkTransforms[i].havePredictionsBeenFullyCorrected)
			{
				float distXZ = GameUtils.GetDistXZ(this._networkTransforms[i].position, this._networkTransforms[i + 1].position);
				float num4 = this._networkTransforms[i + 1].time - this._networkTransforms[i].time;
				Vector3 vector = this._networkTransforms[i + 1].position - this._networkTransforms[i].position;
				if (num4 > 0f)
				{
					vector = vector.normalized * (distXZ / num4);
				}
				if (num3 <= this._networkTransforms[i].time)
				{
					this._networkTransforms[i].correctedRotation = this._networkTransforms[i + 1].rotation;
					this._networkTransforms[i].correctVelocity = vector;
					this._networkTransforms[i].rotationPeriod = num4;
					this._networkTransforms[i].havePredictionsBeenFullyCorrected = true;
				}
				else
				{
					float num5 = (num - this._networkTransforms[i + 1].time) / num2;
					this._networkTransforms[i].correctVelocity = Vector3.Lerp(this._networkTransforms[i].predictedVelocity, vector, Mathf.Min(num5, 1f));
					if (num5 >= 1f)
					{
						this._networkTransforms[i].havePredictionsBeenFullyCorrected = true;
					}
					this._networkTransforms[i].correctedRotation = Quaternion.Slerp(this._networkTransforms[i].predictedRotation, this._networkTransforms[i + 1].rotation, Mathf.Min(num5, 1f));
					if (num4 < this._networkTransforms[i].rotationPeriod)
					{
						this._networkTransforms[i].rotationPeriod = Mathf.Lerp(this.GetNetworkUpdateInterval(), num4, Mathf.Min(num5, 1f));
					}
				}
			}
		}
		if (num3 > this.GetOldestUpdate().time)
		{
			Vector3 vector2 = default(Vector3);
			Quaternion quaternion = default(Quaternion);
			this._networkTransforms[0].hasTransformBeenFullyBlendedIn = true;
			for (int j = 0; j < this._networkTransforms.Count; j++)
			{
				if (num3 < this._networkTransforms[j].time)
				{
					break;
				}
				if (this._networkTransforms[j].isFirstUsage)
				{
					this._networkTransforms[j].isFirstUsage = false;
					if (this._networkTransforms[j].havePredictionsBeenFullyCorrected)
					{
						this._networkTransforms[j].positionBlendInTime = (this._networkTransforms[j].rotationBlendInTime = (this._networkTransforms[j + 1].time - this._networkTransforms[j].time) * 0.85f);
					}
					else
					{
						this._networkTransforms[j].positionBlendInTime = positionBlendInTime;
						this._networkTransforms[j].rotationBlendInTime = rotationBlendInTime;
					}
				}
				float num6 = num3 - this._networkTransforms[j].time;
				float num7 = Mathf.Min(this._networkTransforms[j].rotationPeriod * 0.85f, this._networkTransforms[j].rotationBlendInTime);
				Quaternion b = Quaternion.Slerp(this._networkTransforms[j].rotation, this._networkTransforms[j].correctedRotation, Mathf.Min(num6 / num7, 1f));
				float a = (!this._networkTransforms[j].hasTransformBeenFullyBlendedIn) ? (num6 / this._networkTransforms[j].rotationBlendInTime) : 1f;
				quaternion = Quaternion.Slerp(quaternion, b, Mathf.Min(a, 1f));
				float num8 = (!this._networkTransforms[j].hasTransformBeenFullyBlendedIn) ? (num6 / this._networkTransforms[j].positionBlendInTime) : 1f;
				if (num8 >= 1f)
				{
					this._networkTransforms[j].hasTransformBeenFullyBlendedIn = true;
				}
				if (j + 1 < this._networkTransforms.Count && this._networkTransforms[j + 1].isFirstUsage && num3 >= this._networkTransforms[j + 1].time && this._networkTransforms[j].havePredictionsBeenFullyCorrected && this._networkTransforms[j].hasTransformBeenFullyBlendedIn && !this._networkTransforms[j].hasDestinationBeenReached)
				{
					this._networkTransforms[j + 1].hasTransformBeenFullyBlendedIn = true;
					this._networkTransforms[j].isTransitionToNextReady = true;
					this._networkTransforms[j].correctedDistToDestination = -10f;
				}
				num6 = ((!this._networkTransforms[j].isTransitionToNextReady) ? num6 : (this._networkTransforms[j + 1].time - this._networkTransforms[j].time));
				Vector3 b2 = this._networkTransforms[j].correctVelocity * num6;
				if (!NetworkLocomotionComponent.NetworkTransform.IsDistanceUnlimited(this._networkTransforms[j].correctedDistToDestination) && GameUtils.Square(this._networkTransforms[j].correctedDistToDestination) < b2.sqrMagnitude)
				{
					b2 = b2.normalized * this._networkTransforms[j].correctedDistToDestination;
					this._networkTransforms[j].hasDestinationBeenReached = true;
				}
				if (!this._networkTransforms[j].isTransitionToNextReady && this.IsStopAhead(j + 1, num3))
				{
					this._networkTransforms[j].hasDestinationBeenReached = true;
					this._networkTransforms[j].correctedDistToDestination = b2.magnitude;
				}
				Vector3 b3 = this._networkTransforms[j].extrapolatedPosition = this._networkTransforms[j].position + b2;
				vector2 = Vector3.Lerp(vector2, b3, Mathf.Min(num8, 1f));
			}
			setPosition = vector2;
			setRotation = quaternion;
		}
		else
		{
			setPosition = this.GetOldestUpdate().position;
			setRotation = this.GetOldestUpdate().rotation;
		}
	}

	// Token: 0x06001B64 RID: 7012 RVA: 0x000B948C File Offset: 0x000B768C
	protected void OnEnable()
	{
		this.ClearNetworkTransforms();
		this._previousHostPosition = (this._hostPosition = base.transform.position);
		this._isCurrentlyLocal = this.AmILocal();
		if (this._networkLocomotionComponentViewRPC != null)
		{
			this._currentOwnerId = this._networkLocomotionComponentViewRPC.ownerId;
		}
	}

	// Token: 0x06001B65 RID: 7013 RVA: 0x000B94E8 File Offset: 0x000B76E8
	protected void OnDisable()
	{
	}

	// Token: 0x06001B66 RID: 7014 RVA: 0x000B94EC File Offset: 0x000B76EC
	private void OnTransferedOwnership()
	{
		if (this._networkLocomotionComponentViewRPC == null)
		{
			return;
		}
		if (this._currentOwnerId == this._networkLocomotionComponentViewRPC.ownerId)
		{
			return;
		}
		bool flag = this.AmILocal();
		if (this._isCurrentlyLocal && !flag)
		{
			this._previousHostPosition = (this._hostPosition = base.transform.position);
			Vector2 position = default(Vector2);
			Vector2 velocity = default(Vector2);
			float distToDestination = 0f;
			this.CalculatePositionAndVelocityToSend(ref position, ref velocity, ref distToDestination);
			this.ClearNetworkTransforms();
			this.SetTransformInterpolated(position, velocity, base.transform.rotation, distToDestination, double.MinValue, false);
		}
		else if (!flag && this._networkTransforms.Count > 0)
		{
			this.GetMostRecentUpdate().networkTime = double.MinValue;
		}
		this._isCurrentlyLocal = flag;
		if (this._networkLocomotionComponentViewRPC != null)
		{
			this._currentOwnerId = this._networkLocomotionComponentViewRPC.ownerId;
		}
	}

	// Token: 0x06001B67 RID: 7015 RVA: 0x000B95F8 File Offset: 0x000B77F8
	private bool IsStopAhead(int update, float displayTime)
	{
		while (update < this._networkTransforms.Count)
		{
			NetworkLocomotionComponent.NetworkTransform networkTransform = this._networkTransforms[update];
			if (displayTime < networkTransform.time)
			{
				break;
			}
			if (networkTransform.hasDestinationBeenReached || !NetworkLocomotionComponent.NetworkTransform.IsMovement(networkTransform.correctVelocity))
			{
				return true;
			}
			update++;
		}
		return false;
	}

	// Token: 0x06001B68 RID: 7016 RVA: 0x000B965C File Offset: 0x000B785C
	private void ClearNetworkTransforms()
	{
		this._networkTransforms.Clear();
	}

	// Token: 0x06001B69 RID: 7017 RVA: 0x000B966C File Offset: 0x000B786C
	private NetworkLocomotionComponent.NetworkTransform GetMostRecentUpdate()
	{
		return this._networkTransforms[this._networkTransforms.Count - 1];
	}

	// Token: 0x06001B6A RID: 7018 RVA: 0x000B9688 File Offset: 0x000B7888
	private NetworkLocomotionComponent.NetworkTransform GetOldestUpdate()
	{
		return this._networkTransforms[0];
	}

	// Token: 0x06001B6B RID: 7019 RVA: 0x000B9698 File Offset: 0x000B7898
	private float CalculateLoopModeTime()
	{
		return UnityEngine.Time.time;
	}

	// Token: 0x06001B6C RID: 7020 RVA: 0x000B96AC File Offset: 0x000B78AC
	private void CalculateBlendTimes(ref float velocityBlendTime, ref float positionBlendTime, ref float rotationBlendTime)
	{
		velocityBlendTime = 0.5f;
		positionBlendTime = 0.5f;
		rotationBlendTime = 0.5f;
		if (this.velocityBlendMult > 0f)
		{
			velocityBlendTime = this.velocityBlendMult * this.GetNetworkUpdateInterval();
		}
		if (this.positionBlendMult > 0f)
		{
			positionBlendTime = this.positionBlendMult * this.GetNetworkUpdateInterval();
		}
		if (this.rotationBlendMult > 0f)
		{
			rotationBlendTime = this.rotationBlendMult * this.GetNetworkUpdateInterval();
		}
		rotationBlendTime = Mathf.Min(rotationBlendTime, positionBlendTime);
	}

	// Token: 0x06001B6D RID: 7021 RVA: 0x000B9738 File Offset: 0x000B7938
	private float GetNetworkUpdateInterval()
	{
		if (this._networkLocomotionComponentViewRPC == null)
		{
			return 10f;
		}
		return Mathf.Max(0.05f, this._networkLocomotionComponentViewRPC.updateInterval);
	}

	// Token: 0x06001B6E RID: 7022 RVA: 0x000B9774 File Offset: 0x000B7974
	public void ClearViewRPC()
	{
		this._networkLocomotionComponentViewRPC = null;
	}

	// Token: 0x04001584 RID: 5508
	private const int NumNetworkTransforms = 40;

	// Token: 0x04001585 RID: 5509
	private const int MinNetworkTransformHistoryTime = 8;

	// Token: 0x04001586 RID: 5510
	public int maxNetworkTransformsToDraw = 8;

	// Token: 0x04001587 RID: 5511
	public bool allowNetworkUpdates = true;

	// Token: 0x04001588 RID: 5512
	public bool loopMode;

	// Token: 0x04001589 RID: 5513
	public bool drawFutureUpdatesInLoopMode;

	// Token: 0x0400158A RID: 5514
	public bool fakeLocalDebugging;

	// Token: 0x0400158B RID: 5515
	public float networkDisplayTime;

	// Token: 0x0400158C RID: 5516
	public float velocityBlendMult = -1f;

	// Token: 0x0400158D RID: 5517
	public float positionBlendMult = -1f;

	// Token: 0x0400158E RID: 5518
	public float rotationBlendMult = -1f;

	// Token: 0x0400158F RID: 5519
	public bool drawDebugNonLocal;

	// Token: 0x04001590 RID: 5520
	public bool drawDebugLocal;

	// Token: 0x04001591 RID: 5521
	private ReplicationView _networkLocomotionComponentViewRPC;

	// Token: 0x04001592 RID: 5522
	private LocomotionComponentAPP _locomotion;

	// Token: 0x04001593 RID: 5523
	private Vector3 _previousHostPosition = default(Vector3);

	// Token: 0x04001594 RID: 5524
	private Vector3 _hostPosition = default(Vector3);

	// Token: 0x04001595 RID: 5525
	private Quaternion _hostRotation = Quaternion.identity;

	// Token: 0x04001596 RID: 5526
	private RVOController _rvoController;

	// Token: 0x04001597 RID: 5527
	private List<NetworkLocomotionComponent.NetworkTransform> _networkTransforms = new List<NetworkLocomotionComponent.NetworkTransform>(40);

	// Token: 0x04001598 RID: 5528
	private int _numNetworkTransformHistory = 8;

	// Token: 0x04001599 RID: 5529
	private bool _isCurrentlyLocal;

	// Token: 0x0400159A RID: 5530
	private uint _currentOwnerId;

	// Token: 0x02000326 RID: 806
	private class NetworkTransform
	{
		// Token: 0x06001B70 RID: 7024 RVA: 0x000B9874 File Offset: 0x000B7A74
		public static bool IsDistanceUnlimited(float distance)
		{
			return Mathf.Abs(distance - -10f) < 0.1f;
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x000B9894 File Offset: 0x000B7A94
		public static bool IsMovement(Vector3 veloc)
		{
			return veloc.sqrMagnitude > 1.0000001E-06f;
		}

		// Token: 0x0400159B RID: 5531
		public const float DistanceUnlimited = -10f;

		// Token: 0x0400159C RID: 5532
		public float time = -1f;

		// Token: 0x0400159D RID: 5533
		public Vector3 position = default(Vector3);

		// Token: 0x0400159E RID: 5534
		public Vector3 predictedVelocity = default(Vector3);

		// Token: 0x0400159F RID: 5535
		public Vector3 correctVelocity = default(Vector3);

		// Token: 0x040015A0 RID: 5536
		public float predictedDistToDestination = -10f;

		// Token: 0x040015A1 RID: 5537
		public float correctedDistToDestination = -10f;

		// Token: 0x040015A2 RID: 5538
		public bool hasDestinationBeenReached;

		// Token: 0x040015A3 RID: 5539
		public Quaternion rotation = default(Quaternion);

		// Token: 0x040015A4 RID: 5540
		public Quaternion predictedRotation = default(Quaternion);

		// Token: 0x040015A5 RID: 5541
		public Quaternion correctedRotation = default(Quaternion);

		// Token: 0x040015A6 RID: 5542
		public bool isFirstUsage = true;

		// Token: 0x040015A7 RID: 5543
		public bool hasTransformBeenFullyBlendedIn;

		// Token: 0x040015A8 RID: 5544
		public bool havePredictionsBeenFullyCorrected;

		// Token: 0x040015A9 RID: 5545
		public bool isTransitionToNextReady;

		// Token: 0x040015AA RID: 5546
		public double networkTime;

		// Token: 0x040015AB RID: 5547
		public float rotationPeriod = 0.5f;

		// Token: 0x040015AC RID: 5548
		public float rotationBlendInTime = 0.5f;

		// Token: 0x040015AD RID: 5549
		public float positionBlendInTime = 0.5f;

		// Token: 0x040015AE RID: 5550
		public bool remote;

		// Token: 0x040015AF RID: 5551
		public Vector3 extrapolatedPosition = default(Vector3);

		// Token: 0x040015B0 RID: 5552
		public float expectedNextUpdateTime = -1f;

		// Token: 0x040015B1 RID: 5553
		public float actualNextUpdateTime = -1f;

		// Token: 0x040015B2 RID: 5554
		public float angleError = -999f;

		// Token: 0x040015B3 RID: 5555
		public float positionalError = -1f;
	}
}
