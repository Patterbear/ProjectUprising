using System;
using System.Collections.Generic;
using Pathfinding;
using Pathfinding.RVO;
using UnityEngine;

// Token: 0x020000C1 RID: 193
[AddComponentMenu("Pathfinding/Local Avoidance/RVO Controller")]
public class RVOController : MonoBehaviour
{
	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x06000715 RID: 1813 RVA: 0x00042D54 File Offset: 0x00040F54
	// (set) Token: 0x06000716 RID: 1814 RVA: 0x00042D5C File Offset: 0x00040F5C
	public bool ShouldSnapToGround { get; set; }

	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x06000717 RID: 1815 RVA: 0x00042D68 File Offset: 0x00040F68
	public Vector3 position
	{
		get
		{
			return this.rvoAgent.InterpolatedPosition;
		}
	}

	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x06000718 RID: 1816 RVA: 0x00042D78 File Offset: 0x00040F78
	public Vector3 velocity
	{
		get
		{
			if (this.rvoAgent != null)
			{
				return this.rvoAgent.Velocity;
			}
			return Vector3.zero;
		}
	}

	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x06000719 RID: 1817 RVA: 0x00042D98 File Offset: 0x00040F98
	public Vector3 newVelocity
	{
		get
		{
			return this.rvoAgent.NewVelocity;
		}
	}

	// Token: 0x170000B5 RID: 181
	// (get) Token: 0x0600071A RID: 1818 RVA: 0x00042DA8 File Offset: 0x00040FA8
	public IAgent RvoAgent
	{
		get
		{
			return this.rvoAgent;
		}
	}

	// Token: 0x0600071B RID: 1819 RVA: 0x00042DB0 File Offset: 0x00040FB0
	public void RemoveAgentFromSimulation()
	{
		Agent agent = this.rvoAgent as Agent;
		if (agent != null && agent.simulator == this.simulator)
		{
			this.simulator.RemoveAgent(this.rvoAgent);
		}
	}

	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x0600071C RID: 1820 RVA: 0x00042DF4 File Offset: 0x00040FF4
	public static int DefaultGroundCollision
	{
		get
		{
			return 1 << GameEngine.Instance.groundLayer;
		}
	}

	// Token: 0x0600071D RID: 1821 RVA: 0x00042E08 File Offset: 0x00041008
	public void OnDisable()
	{
		this.RemoveAgentFromSimulation();
	}

	// Token: 0x0600071E RID: 1822 RVA: 0x00042E10 File Offset: 0x00041010
	public void Awake()
	{
		this._validLastHeightCheck = false;
		this.tr = base.transform;
		this.mask = RVOController.DefaultGroundCollision;
		if (RVOSimulator.main == null)
		{
			Debug.LogWarning("No RVOSimulator component found in the scene. Please add one.");
			return;
		}
		this.simulator = RVOSimulator.main.GetSimulator();
		this.ShouldSnapToGround = true;
	}

	// Token: 0x0600071F RID: 1823 RVA: 0x00042E74 File Offset: 0x00041074
	public void OnEnable()
	{
		this._validLastHeightCheck = false;
		if (this.rvoAgent != null)
		{
			this.simulator.AddAgent(this.rvoAgent);
		}
		else if (this.simulator != null)
		{
			this.rvoAgent = this.simulator.AddAgent(base.transform.position);
		}
		this.UpdateAgentProperties();
		if (this.rvoAgent != null)
		{
			this.rvoAgent.Position = base.transform.position;
			this.adjustedY = this.rvoAgent.Position.y;
		}
	}

	// Token: 0x06000720 RID: 1824 RVA: 0x00042F14 File Offset: 0x00041114
	public void AddPreUpdateCallback(RVOController.PreUpdateDelegate callback)
	{
		this._preUpdate = (RVOController.PreUpdateDelegate)Delegate.Combine(this._preUpdate, callback);
	}

	// Token: 0x06000721 RID: 1825 RVA: 0x00042F30 File Offset: 0x00041130
	public void RemovePreUpdateCallback(RVOController.PreUpdateDelegate callback)
	{
		this._preUpdate = (RVOController.PreUpdateDelegate)Delegate.Remove(this._preUpdate, callback);
	}

	// Token: 0x06000722 RID: 1826 RVA: 0x00042F4C File Offset: 0x0004114C
	public void AddPositionChangedCallback(RVOController.OnPositionChangedDelegate callback)
	{
		this._onPositionChanged = (RVOController.OnPositionChangedDelegate)Delegate.Combine(this._onPositionChanged, callback);
	}

	// Token: 0x06000723 RID: 1827 RVA: 0x00042F68 File Offset: 0x00041168
	public void RemovePositionChangedCallback(RVOController.OnPositionChangedDelegate callback)
	{
		this._onPositionChanged = (RVOController.OnPositionChangedDelegate)Delegate.Remove(this._onPositionChanged, callback);
	}

	// Token: 0x06000724 RID: 1828 RVA: 0x00042F84 File Offset: 0x00041184
	public bool IsThereAColliderToStandOn(Vector3 pos)
	{
		bool result = false;
		this.PlacePositionOnTheGround(pos, ref result);
		return result;
	}

	// Token: 0x06000725 RID: 1829 RVA: 0x00042FA0 File Offset: 0x000411A0
	public Vector3 PlacePositionOnTheGround(Vector3 pos)
	{
		bool flag = false;
		return this.PlacePositionOnTheGround(pos, ref flag);
	}

	// Token: 0x06000726 RID: 1830 RVA: 0x00042FB8 File Offset: 0x000411B8
	protected void UpdateAgentProperties()
	{
		if (this.rvoAgent == null)
		{
			return;
		}
		this.rvoAgent.Radius = this.radius;
		this.rvoAgent.AgentsToCollideWith = this.agentsToCollideWith;
		this.rvoAgent.AgentCollisionType = this.agentCollisionType;
		this.rvoAgent.RadiusAgainstObstacles = this.radiusAgainstObstacles;
		this.rvoAgent.MaxSpeed = this.maxSpeed;
		this.rvoAgent.Height = this.height;
		this.rvoAgent.AgentTimeHorizon = this.agentTimeHorizon;
		this.rvoAgent.ObstacleTimeHorizon = this.obstacleTimeHorizon;
		this.rvoAgent.Locked = this.locked;
		this.rvoAgent.MaxNeighbours = this.maxNeighbours;
		this.rvoAgent.NeighbourDist = this.neighbourDist;
	}

	// Token: 0x06000727 RID: 1831 RVA: 0x0004308C File Offset: 0x0004128C
	public void Move(Vector3 vel)
	{
		this.desiredVelocity = vel;
		if (this.rvoAgent != null)
		{
			this.rvoAgent.DesiredVelocity = this.desiredVelocity;
		}
		if (vel.sqrMagnitude > 0f)
		{
			this._waitOnMoveAction = false;
		}
	}

	// Token: 0x06000728 RID: 1832 RVA: 0x000430CC File Offset: 0x000412CC
	public void Teleport(Vector3 pos, bool doResetVelocity = true)
	{
		if (this.ShouldSnapToGround)
		{
			bool flag = false;
			pos.y = this.CalculateGroundHeight(pos, ref flag);
		}
		this.tr.position = pos;
		this.lastPosition = pos;
		if (this.rvoAgent != null)
		{
			this.rvoAgent.Teleport(pos, doResetVelocity);
		}
		this.adjustedY = pos.y;
		this.didTeleport = true;
	}

	// Token: 0x06000729 RID: 1833 RVA: 0x00043138 File Offset: 0x00041338
	public void Update()
	{
		this.didTeleport = false;
		if (this._preUpdate != null)
		{
			this._preUpdate();
		}
		if (this.lastPosition != this.tr.position)
		{
			this.Teleport(this.tr.position, true);
		}
		if (this.bubbleOutWhenNotMoving)
		{
			if (this.desiredVelocity == Vector3.zero)
			{
				if (!this._waitOnMoveAction)
				{
					this._waitOnMoveAction = true;
					this.agentsToCollideWith |= this.bubbleOutLayer;
					this._frameDelay = 1;
				}
				else if (this.rvoAgent.Velocity == Vector3.zero && (this.agentsToCollideWith & this.bubbleOutLayer) != 0 && this._frameDelay <= 0)
				{
					this.agentsToCollideWith &= ~this.bubbleOutLayer;
					if (this.lockWhenNotMoving)
					{
						this.locked = true;
					}
				}
				else
				{
					this._frameDelay--;
				}
			}
			else
			{
				this.locked = false;
			}
		}
		else if (this.lockWhenNotMoving)
		{
			this.locked = (this.velocity == Vector3.zero && this.desiredVelocity == Vector3.zero);
		}
		if (this.rvoAgent == null)
		{
			return;
		}
		this.UpdateAgentProperties();
		Vector3 interpolatedPosition = this.rvoAgent.InterpolatedPosition;
		if (this.ShouldSnapToGround)
		{
			interpolatedPosition.y = this.adjustedY;
			if (!this.didTeleport)
			{
				bool flag = false;
				float num;
				if (this._validLastHeightCheck && interpolatedPosition == this._lastHeightCheckPosition)
				{
					num = this._lastHeightCheckY;
				}
				else
				{
					num = (this._lastHeightCheckY = this.CalculateGroundHeight(interpolatedPosition, ref flag));
					this._lastHeightCheckPosition = interpolatedPosition;
					this._validLastHeightCheck = true;
				}
				float num2 = num - this.adjustedY;
				this.adjustedY = Mathf.Lerp(this.adjustedY, num, Time.deltaTime * ((num2 < 0f) ? 12.8f : 19.8f));
			}
			this.rvoAgent.Position = new Vector3(this.rvoAgent.Position.x, this.adjustedY, this.rvoAgent.Position.z);
		}
		Vector3 a = Vector3.zero;
		if (this.wallAvoidFalloff > 0f && this.wallAvoidForce > 0f)
		{
			List<ObstacleVertex> neighbourObstacles = this.rvoAgent.NeighbourObstacles;
			for (int i = 0; i < neighbourObstacles.Count; i++)
			{
				Vector3 position = neighbourObstacles[i].position;
				Vector3 position2 = neighbourObstacles[i].next.position;
				Vector3 vector = this.position - AstarMath.NearestPointStrict(position, position2, this.position);
				if (!(vector == position) && !(vector == position2))
				{
					float sqrMagnitude = vector.sqrMagnitude;
					vector /= sqrMagnitude * this.wallAvoidFalloff;
					a += vector;
				}
			}
		}
		this.rvoAgent.DesiredVelocity = this.desiredVelocity + a * this.wallAvoidForce;
		this.tr.position = new Vector3(this.rvoAgent.InterpolatedPosition.x, this.adjustedY, this.rvoAgent.InterpolatedPosition.z);
		this.lastPosition = this.tr.position;
		if (this._onPositionChanged != null)
		{
			this._onPositionChanged();
		}
	}

	// Token: 0x0600072A RID: 1834 RVA: 0x00043518 File Offset: 0x00041718
	public void OnDrawGizmos()
	{
		Gizmos.color = RVOController.GizmoColor;
		Gizmos.DrawWireSphere(base.transform.position + this.center - Vector3.up * this.height * 0.5f + Vector3.up * this.radius * 0.5f, this.radius);
		Gizmos.DrawLine(base.transform.position + this.center - Vector3.up * this.height * 0.5f, base.transform.position + this.center + Vector3.up * this.height * 0.5f);
		Gizmos.DrawWireSphere(base.transform.position + this.center + Vector3.up * this.height * 0.5f - Vector3.up * this.radius * 0.5f, this.radius);
	}

	// Token: 0x0600072B RID: 1835 RVA: 0x0004365C File Offset: 0x0004185C
	private float CalculateGroundHeight(Vector3 pos, ref bool groundFound)
	{
		return this.CalculateGroundHeight(pos, 1f, ref groundFound);
	}

	// Token: 0x0600072C RID: 1836 RVA: 0x0004366C File Offset: 0x0004186C
	private float CalculateGroundHeight(Vector3 pos, float startingRayCastOffset, ref bool groundFound)
	{
		groundFound = false;
		float result = 0f;
		RaycastHit hit;
		if (GameUtils.CalculateGroundHeightHit(pos, this.mask, startingRayCastOffset, out hit, ref result))
		{
			groundFound = true;
			if (this.positionMonitor == null)
			{
				this.positionMonitor = new CharacterPositionMonitor(base.gameObject);
			}
			this.positionMonitor.CheckForGroundChanges(hit, pos);
			return result;
		}
		return 0f;
	}

	// Token: 0x0600072D RID: 1837 RVA: 0x000436D0 File Offset: 0x000418D0
	private Vector3 PlacePositionOnTheGround(Vector3 pos, ref bool isGroundFound)
	{
		float y = this.CalculateGroundHeight(pos, 1f, ref isGroundFound);
		if (isGroundFound)
		{
			pos.y = y;
		}
		else
		{
			pos.y = this.CalculateGroundHeight(pos, 5f, ref isGroundFound);
		}
		return pos;
	}

	// Token: 0x04000572 RID: 1394
	public const float smoothDownTime = 12.8f;

	// Token: 0x04000573 RID: 1395
	public const float smoothUpTime = 19.8f;

	// Token: 0x04000574 RID: 1396
	public CharacterPositionMonitor positionMonitor;

	// Token: 0x04000575 RID: 1397
	public float radius = 5f;

	// Token: 0x04000576 RID: 1398
	public LayerMask agentsToCollideWith = -1;

	// Token: 0x04000577 RID: 1399
	public LayerMask agentCollisionType = -1;

	// Token: 0x04000578 RID: 1400
	public float radiusAgainstObstacles = 5f;

	// Token: 0x04000579 RID: 1401
	public float maxSpeed = 2f;

	// Token: 0x0400057A RID: 1402
	public float height = 1f;

	// Token: 0x0400057B RID: 1403
	public bool locked;

	// Token: 0x0400057C RID: 1404
	public bool lockWhenNotMoving;

	// Token: 0x0400057D RID: 1405
	public bool bubbleOutWhenNotMoving;

	// Token: 0x0400057E RID: 1406
	public int bubbleOutLayer;

	// Token: 0x0400057F RID: 1407
	private bool _waitOnMoveAction;

	// Token: 0x04000580 RID: 1408
	private int _frameDelay;

	// Token: 0x04000581 RID: 1409
	public float agentTimeHorizon = 2f;

	// Token: 0x04000582 RID: 1410
	public float obstacleTimeHorizon = 2f;

	// Token: 0x04000583 RID: 1411
	public float neighbourDist = 10f;

	// Token: 0x04000584 RID: 1412
	public int maxNeighbours = 10;

	// Token: 0x04000585 RID: 1413
	public LayerMask mask = -1;

	// Token: 0x04000586 RID: 1414
	public float wallAvoidForce = 1f;

	// Token: 0x04000587 RID: 1415
	public float wallAvoidFalloff = 1f;

	// Token: 0x04000588 RID: 1416
	public Vector3 center;

	// Token: 0x04000589 RID: 1417
	private IAgent rvoAgent;

	// Token: 0x0400058A RID: 1418
	private Simulator simulator;

	// Token: 0x0400058B RID: 1419
	private float adjustedY;

	// Token: 0x0400058C RID: 1420
	private Transform tr;

	// Token: 0x0400058D RID: 1421
	private Vector3 desiredVelocity;

	// Token: 0x0400058E RID: 1422
	private RVOController.OnPositionChangedDelegate _onPositionChanged;

	// Token: 0x0400058F RID: 1423
	private RVOController.PreUpdateDelegate _preUpdate;

	// Token: 0x04000590 RID: 1424
	private bool didTeleport;

	// Token: 0x04000591 RID: 1425
	[HideInInspector]
	public bool debug;

	// Token: 0x04000592 RID: 1426
	private Vector3 lastPosition;

	// Token: 0x04000593 RID: 1427
	private Vector3 _lastHeightCheckPosition;

	// Token: 0x04000594 RID: 1428
	private float _lastHeightCheckY;

	// Token: 0x04000595 RID: 1429
	private bool _validLastHeightCheck;

	// Token: 0x04000596 RID: 1430
	private static readonly Color GizmoColor = new Color(0.9411765f, 0.8352941f, 0.11764706f);

	// Token: 0x02000B2F RID: 2863
	// (Invoke) Token: 0x060057F8 RID: 22520
	public delegate void PreUpdateDelegate();

	// Token: 0x02000B30 RID: 2864
	// (Invoke) Token: 0x060057FC RID: 22524
	public delegate void OnPositionChangedDelegate();
}
