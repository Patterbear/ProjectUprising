using System;
using UnityEngine;

// Token: 0x0200031D RID: 797
public class LocomotionComponentUnity : MonoBehaviour, ILocomotionComponent
{
	// Token: 0x170003AC RID: 940
	// (get) Token: 0x06001B00 RID: 6912 RVA: 0x000B7700 File Offset: 0x000B5900
	// (set) Token: 0x06001B01 RID: 6913 RVA: 0x000B7710 File Offset: 0x000B5910
	public float MaxSpeed
	{
		get
		{
			return this._navMeshAgent.speed;
		}
		set
		{
			this._navMeshAgent.speed = value;
		}
	}

	// Token: 0x170003AD RID: 941
	// (get) Token: 0x06001B02 RID: 6914 RVA: 0x000B7720 File Offset: 0x000B5920
	public float CurrentSpeed
	{
		get
		{
			return this._navMeshAgent.speed;
		}
	}

	// Token: 0x170003AE RID: 942
	// (get) Token: 0x06001B04 RID: 6916 RVA: 0x000B7740 File Offset: 0x000B5940
	// (set) Token: 0x06001B03 RID: 6915 RVA: 0x000B7730 File Offset: 0x000B5930
	public float AngularSpeed
	{
		get
		{
			return this._navMeshAgent.angularSpeed;
		}
		set
		{
			this._navMeshAgent.angularSpeed = value;
		}
	}

	// Token: 0x170003AF RID: 943
	// (get) Token: 0x06001B05 RID: 6917 RVA: 0x000B7750 File Offset: 0x000B5950
	// (set) Token: 0x06001B06 RID: 6918 RVA: 0x000B7758 File Offset: 0x000B5958
	public bool ShouldIgnoreRotation { get; set; }

	// Token: 0x170003B0 RID: 944
	// (get) Token: 0x06001B07 RID: 6919 RVA: 0x000B7764 File Offset: 0x000B5964
	// (set) Token: 0x06001B08 RID: 6920 RVA: 0x000B776C File Offset: 0x000B596C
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

	// Token: 0x170003B1 RID: 945
	// (get) Token: 0x06001B09 RID: 6921 RVA: 0x000B7778 File Offset: 0x000B5978
	public bool PathPending
	{
		get
		{
			return this._navMeshAgent.pathPending;
		}
	}

	// Token: 0x170003B2 RID: 946
	// (get) Token: 0x06001B0A RID: 6922 RVA: 0x000B7788 File Offset: 0x000B5988
	public Vector3 Velocity
	{
		get
		{
			return this._navMeshAgent.velocity;
		}
	}

	// Token: 0x170003B3 RID: 947
	// (get) Token: 0x06001B0B RID: 6923 RVA: 0x000B7798 File Offset: 0x000B5998
	public float ArrivalThreshold
	{
		get
		{
			return this._arrivalThreshold;
		}
	}

	// Token: 0x170003B4 RID: 948
	// (get) Token: 0x06001B0C RID: 6924 RVA: 0x000B77A0 File Offset: 0x000B59A0
	public float RemainingDistance
	{
		get
		{
			return this._navMeshAgent.remainingDistance;
		}
	}

	// Token: 0x170003B5 RID: 949
	// (get) Token: 0x06001B0D RID: 6925 RVA: 0x000B77B0 File Offset: 0x000B59B0
	// (set) Token: 0x06001B0E RID: 6926 RVA: 0x000B77C0 File Offset: 0x000B59C0
	public Vector3 Destination
	{
		get
		{
			return this._navMeshAgent.destination;
		}
		set
		{
			this._navMeshAgent.SetDestination(value);
		}
	}

	// Token: 0x06001B0F RID: 6927 RVA: 0x000B77D0 File Offset: 0x000B59D0
	public void TouchTap()
	{
	}

	// Token: 0x06001B10 RID: 6928 RVA: 0x000B77D4 File Offset: 0x000B59D4
	public void TouchStarted()
	{
	}

	// Token: 0x06001B11 RID: 6929 RVA: 0x000B77D8 File Offset: 0x000B59D8
	public void TouchEnded()
	{
	}

	// Token: 0x06001B12 RID: 6930 RVA: 0x000B77DC File Offset: 0x000B59DC
	public void OnSpawn(CharacterModel model)
	{
	}

	// Token: 0x06001B13 RID: 6931 RVA: 0x000B77E0 File Offset: 0x000B59E0
	public bool HasLineOfSight(Vector3 target, GameObject ignore)
	{
		NavMeshHit navMeshHit;
		return !this._navMeshAgent.Raycast(target, out navMeshHit);
	}

	// Token: 0x06001B14 RID: 6932 RVA: 0x000B7800 File Offset: 0x000B5A00
	public void Stop()
	{
		this._navMeshAgent.Stop();
	}

	// Token: 0x06001B15 RID: 6933 RVA: 0x000B7810 File Offset: 0x000B5A10
	public void Initialize()
	{
		this._navMeshAgent = base.gameObject.GetComponent<NavMeshAgent>();
		if (this._navMeshAgent == null)
		{
			this._navMeshAgent = base.gameObject.AddComponent<NavMeshAgent>();
		}
		this._navMeshAgent.angularSpeed = 1000f;
		this._navMeshAgent.radius = 1f;
		this._navMeshAgent.acceleration = 1000f;
		this._navMeshAgent.height = 2f;
		this._navMeshAgent.autoBraking = true;
		this._navMeshAgent.autoRepath = true;
		this._navMeshAgent.autoTraverseOffMeshLink = true;
		this._navMeshAgent.baseOffset = 0f;
		this._navMeshAgent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
		this._navMeshAgent.areaMask = 16777215;
	}

	// Token: 0x06001B16 RID: 6934 RVA: 0x000B78E0 File Offset: 0x000B5AE0
	private void Start()
	{
	}

	// Token: 0x06001B17 RID: 6935 RVA: 0x000B78E4 File Offset: 0x000B5AE4
	private void Update()
	{
	}

	// Token: 0x04001563 RID: 5475
	private float _arrivalThreshold = 0.3f;

	// Token: 0x04001564 RID: 5476
	private NavMeshAgent _navMeshAgent;
}
