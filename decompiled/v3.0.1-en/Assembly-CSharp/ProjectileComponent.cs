using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000337 RID: 823
public class ProjectileComponent : MonoBehaviour
{
	// Token: 0x170003DE RID: 990
	// (get) Token: 0x06001C6F RID: 7279 RVA: 0x000BF9B4 File Offset: 0x000BDBB4
	public GameObject Source
	{
		get
		{
			return this._source;
		}
	}

	// Token: 0x170003DF RID: 991
	// (get) Token: 0x06001C70 RID: 7280 RVA: 0x000BF9BC File Offset: 0x000BDBBC
	// (set) Token: 0x06001C71 RID: 7281 RVA: 0x000BF9C4 File Offset: 0x000BDBC4
	public ProjectileComponent.eCollisionType CollisionType
	{
		get
		{
			return this._collisionType;
		}
		set
		{
			this._collisionType = value;
		}
	}

	// Token: 0x170003E0 RID: 992
	// (get) Token: 0x06001C72 RID: 7282 RVA: 0x000BF9D0 File Offset: 0x000BDBD0
	// (set) Token: 0x06001C73 RID: 7283 RVA: 0x000BF9D8 File Offset: 0x000BDBD8
	public ProjectileComponent.eShotType ShotType
	{
		get
		{
			return this._shotType;
		}
		set
		{
			this._shotType = value;
		}
	}

	// Token: 0x170003E1 RID: 993
	// (get) Token: 0x06001C74 RID: 7284 RVA: 0x000BF9E4 File Offset: 0x000BDBE4
	// (set) Token: 0x06001C75 RID: 7285 RVA: 0x000BF9EC File Offset: 0x000BDBEC
	public float MaxRange
	{
		get
		{
			return this._maxRange;
		}
		set
		{
			this._maxRange = value;
		}
	}

	// Token: 0x170003E2 RID: 994
	// (get) Token: 0x06001C76 RID: 7286 RVA: 0x000BF9F8 File Offset: 0x000BDBF8
	// (set) Token: 0x06001C77 RID: 7287 RVA: 0x000BFA00 File Offset: 0x000BDC00
	public bool DontCastFromLifetime { get; set; }

	// Token: 0x170003E3 RID: 995
	// (get) Token: 0x06001C78 RID: 7288 RVA: 0x000BFA0C File Offset: 0x000BDC0C
	// (set) Token: 0x06001C79 RID: 7289 RVA: 0x000BFA14 File Offset: 0x000BDC14
	public bool DontHitOnCollision
	{
		get
		{
			return this._dontHitOnCollision;
		}
		set
		{
			this._dontHitOnCollision = value;
		}
	}

	// Token: 0x170003E4 RID: 996
	// (get) Token: 0x06001C7A RID: 7290 RVA: 0x000BFA20 File Offset: 0x000BDC20
	// (set) Token: 0x06001C7B RID: 7291 RVA: 0x000BFA28 File Offset: 0x000BDC28
	public bool HitAtTargetPosition
	{
		get
		{
			return this._hitAtTargetPosition;
		}
		set
		{
			this._hitAtTargetPosition = value;
		}
	}

	// Token: 0x170003E5 RID: 997
	// (get) Token: 0x06001C7C RID: 7292 RVA: 0x000BFA34 File Offset: 0x000BDC34
	// (set) Token: 0x06001C7D RID: 7293 RVA: 0x000BFA3C File Offset: 0x000BDC3C
	public Vector3 TargetPosition
	{
		get
		{
			return this._targetPosition;
		}
		set
		{
			this._targetPosition = value;
		}
	}

	// Token: 0x170003E6 RID: 998
	// (get) Token: 0x06001C7E RID: 7294 RVA: 0x000BFA48 File Offset: 0x000BDC48
	// (set) Token: 0x06001C7F RID: 7295 RVA: 0x000BFA50 File Offset: 0x000BDC50
	public Vector3 Velocity
	{
		get
		{
			return this._velocity;
		}
		set
		{
			this._velocity = value;
		}
	}

	// Token: 0x170003E7 RID: 999
	// (get) Token: 0x06001C80 RID: 7296 RVA: 0x000BFA5C File Offset: 0x000BDC5C
	// (set) Token: 0x06001C81 RID: 7297 RVA: 0x000BFA64 File Offset: 0x000BDC64
	public bool Piercing
	{
		get
		{
			return this._piercing;
		}
		set
		{
			this._piercing = value;
		}
	}

	// Token: 0x170003E8 RID: 1000
	// (get) Token: 0x06001C82 RID: 7298 RVA: 0x000BFA70 File Offset: 0x000BDC70
	// (set) Token: 0x06001C83 RID: 7299 RVA: 0x000BFA78 File Offset: 0x000BDC78
	public bool NoRepeatTargets { get; set; }

	// Token: 0x170003E9 RID: 1001
	// (get) Token: 0x06001C84 RID: 7300 RVA: 0x000BFA84 File Offset: 0x000BDC84
	// (set) Token: 0x06001C85 RID: 7301 RVA: 0x000BFA8C File Offset: 0x000BDC8C
	public HashSet<GameObject> TargetsHit { get; set; }

	// Token: 0x170003EA RID: 1002
	// (get) Token: 0x06001C86 RID: 7302 RVA: 0x000BFA98 File Offset: 0x000BDC98
	// (set) Token: 0x06001C87 RID: 7303 RVA: 0x000BFAA0 File Offset: 0x000BDCA0
	public int CollisionLayerMask
	{
		get
		{
			return this._collistionlayerMask;
		}
		set
		{
			this._collistionlayerMask = value;
		}
	}

	// Token: 0x170003EB RID: 1003
	// (get) Token: 0x06001C88 RID: 7304 RVA: 0x000BFAAC File Offset: 0x000BDCAC
	// (set) Token: 0x06001C89 RID: 7305 RVA: 0x000BFAB4 File Offset: 0x000BDCB4
	public EffectContext Context
	{
		get
		{
			return this._context;
		}
		set
		{
			if (this._context == value)
			{
				if (this._context != null)
				{
					DebugSystem.LogError("Trying to set context on projectile to the same thing it is already set to!");
				}
				return;
			}
			if (this._context != null)
			{
				this._context.ReleaseReference();
			}
			this._context = value;
			if (this._context != null)
			{
				this._context.RetainReference();
			}
		}
	}

	// Token: 0x06001C8A RID: 7306 RVA: 0x000BFB18 File Offset: 0x000BDD18
	public void Launch(GameObject source, EffectModel model, float speed, float lifeTime, GameObject target, Vector3 normalizedDirection, Vector3 startPosition, ProjectileComponent.eTravelType travelType, float gravity, Vector3? targetPosition, Vector3 relativeOffset)
	{
		this.Launch();
		this._source = source;
		this._lifeTime = lifeTime;
		this._model = model;
		this._speed = speed;
		this._target = target;
		this._hasHit = false;
		this._distanceTraveled = 0f;
		this._gravity = gravity;
		this._travelType = travelType;
		Vector3? vector = this.UpdateTargetBasedOnOffset(startPosition, targetPosition, ref normalizedDirection, relativeOffset);
		if (this._travelType == ProjectileComponent.eTravelType.Lobbed)
		{
			float num = Vector3.Dot(vector.Value - startPosition, normalizedDirection);
			this._verticalSpeed = -num * this._gravity / (2f * this._speed);
		}
		base.transform.position = startPosition;
		this._prevPosition = startPosition;
		this._direction = normalizedDirection;
		this._velocity = normalizedDirection * speed;
		base.transform.rotation = Quaternion.LookRotation(normalizedDirection);
	}

	// Token: 0x06001C8B RID: 7307 RVA: 0x000BFBFC File Offset: 0x000BDDFC
	public void Launch(GameObject source, EffectModel model, float speed, float lifeTime, Vector3 normalizedDirection, Vector3 startPosition, ProjectileComponent.eTravelType travelType, float gravity, Vector3? targetPosition, Vector3 relativeOffset)
	{
		this.Launch();
		this._source = source;
		this._lifeTime = lifeTime;
		this._model = model;
		this._speed = speed;
		this._hasHit = false;
		this._distanceTraveled = 0f;
		this._gravity = gravity;
		Vector3? vector = this.UpdateTargetBasedOnOffset(startPosition, targetPosition, ref normalizedDirection, relativeOffset);
		if (travelType == ProjectileComponent.eTravelType.Lobbed)
		{
			this._travelType = travelType;
			float num = (vector == null) ? this._maxRange : Vector3.Dot(vector.Value - startPosition, normalizedDirection);
			this._verticalSpeed = -num * this._gravity / (2f * this._speed);
		}
		else
		{
			this._travelType = ProjectileComponent.eTravelType.Straight;
		}
		this._direction = normalizedDirection;
		base.transform.position = startPosition;
		this._prevPosition = base.transform.position;
		base.transform.rotation = Quaternion.LookRotation(normalizedDirection);
		this._velocity = normalizedDirection * speed;
	}

	// Token: 0x06001C8C RID: 7308 RVA: 0x000BFD00 File Offset: 0x000BDF00
	public void CastEffectOn(GameObject target)
	{
		if (this._source != null)
		{
			EffectContext effectContext = EffectContext.Create();
			effectContext.Initialize(this._source, target, null);
			effectContext.LinkContextValues(this.Context);
			effectContext.OriginPosition = effectContext.TargetPosition - this._direction;
			this._model.CreateAndCast(this._source, target, effectContext);
		}
		else
		{
			Debug.LogWarning("Trying to cast projectile effects from a null source.");
		}
	}

	// Token: 0x06001C8D RID: 7309 RVA: 0x000BFD78 File Offset: 0x000BDF78
	public void CastEffectAt(Vector3 position)
	{
		if (this._source != null)
		{
			EffectContext effectContext = EffectContext.Create();
			effectContext.Initialize(this._source, position, null);
			effectContext.LinkContextValues(this.Context);
			effectContext.OriginPosition = effectContext.TargetPosition - this._direction;
			this._model.CreateAndCast(this._source, position, effectContext);
		}
		else
		{
			Debug.LogWarning("Trying to cast projectile effects from a null source.");
		}
	}

	// Token: 0x06001C8E RID: 7310 RVA: 0x000BFDF0 File Offset: 0x000BDFF0
	private void Update()
	{
		if (this._lifeTime > 0f && Time.time >= this._launchTime + this._lifeTime)
		{
			if (!this.DontCastFromLifetime)
			{
				this.CastEffectAt(base.transform.position);
			}
			this.Destroy();
			return;
		}
		if (this._maxRange > 0f && this._distanceTraveled > this._maxRange && this._lifeTime == 0f)
		{
			this.CastEffectAt(base.transform.position);
			this.Destroy();
			return;
		}
		if (this._hitAtTargetPosition && GameUtils.GetDistSqXZ(base.transform.position, this._targetPosition) < 0.2f)
		{
			this.CastEffectAt(base.transform.position);
			this.Destroy();
			return;
		}
		if (this._shotType == ProjectileComponent.eShotType.Seeking)
		{
			if (this._target == null || !this._target.FusionGetComponent<BaseStatsComponent>().IsAlive)
			{
				this.Destroy();
				return;
			}
			Vector3 center = this._target.FusionGetComponent<Collider>().bounds.center;
			Vector3 a = center - base.transform.position;
			if (a.sqrMagnitude >= 1f)
			{
				a = a.normalized;
				this._velocity = a * this._speed;
				base.transform.rotation = Quaternion.LookRotation(center - base.transform.position);
			}
		}
		this.UpdatePosition();
		this.RaycastCheckCollision();
	}

	// Token: 0x06001C8F RID: 7311 RVA: 0x000BFF90 File Offset: 0x000BE190
	private void OnTriggerEnter(Collider collider)
	{
		this._isTriggered = this.CheckCollision(collider.gameObject, null);
	}

	// Token: 0x06001C90 RID: 7312 RVA: 0x000BFFB8 File Offset: 0x000BE1B8
	private void RaycastCheckCollision()
	{
		RaycastHit raycastHit;
		if (!this._isTriggered && this._distanceTraveled > this._maxRange - this._speed && Physics.Linecast(this._prevPosition, base.transform.position, out raycastHit, this._collistionlayerMask))
		{
			this.CheckCollision(raycastHit.collider.gameObject, new Vector3?(raycastHit.point));
		}
		this._prevPosition = base.transform.position;
		this._isTriggered = false;
	}

	// Token: 0x06001C91 RID: 7313 RVA: 0x000C0044 File Offset: 0x000BE244
	private bool CheckCollision(GameObject collisionObj, Vector3? rayCastPosition = null)
	{
		int layer = collisionObj.layer;
		if (!this._piercing && this._hasHit)
		{
			return false;
		}
		if (this._collisionType == ProjectileComponent.eCollisionType.OnlyHitTargets && collisionObj != this._target)
		{
			return false;
		}
		if (this._collisionType == ProjectileComponent.eCollisionType.IgnoreTargets && (layer == LayerMask.NameToLayer("Player") || layer == LayerMask.NameToLayer("Enemy")))
		{
			return false;
		}
		if (this._collisionType == ProjectileComponent.eCollisionType.OnlyHitGround && layer != LayerMask.NameToLayer("Ground"))
		{
			return false;
		}
		if (layer == LayerMask.NameToLayer("Enemy") || layer == LayerMask.NameToLayer("Player"))
		{
			if (this.NoRepeatTargets && this.TargetsHit != null)
			{
				if (this.TargetsHit.Contains(collisionObj))
				{
					return false;
				}
				this.TargetsHit.Add(collisionObj);
			}
			this.CastEffectOn(collisionObj);
		}
		else
		{
			if (layer != LayerMask.NameToLayer("Ground") && layer != LayerMask.NameToLayer("Obstacle"))
			{
				return false;
			}
			if (!this.DontHitOnCollision)
			{
				this.CastEffectAt((rayCastPosition == null) ? base.transform.position : rayCastPosition.Value);
			}
		}
		if (!this._piercing)
		{
			this.Destroy();
			this._hasHit = true;
		}
		return true;
	}

	// Token: 0x06001C92 RID: 7314 RVA: 0x000C01B0 File Offset: 0x000BE3B0
	private void Launch()
	{
		this._launchTime = Time.time;
		if (base.gameObject.FusionGetComponent<Rigidbody>() == null)
		{
			Rigidbody rigidbody = base.gameObject.AddComponent<Rigidbody>();
			rigidbody.isKinematic = true;
			rigidbody.useGravity = false;
		}
		SphereCollider sphereCollider = base.gameObject.FusionGetComponent<SphereCollider>();
		if (sphereCollider != null)
		{
			sphereCollider.radius = 1f;
		}
		base.gameObject.SetActive(true);
	}

	// Token: 0x06001C93 RID: 7315 RVA: 0x000C0228 File Offset: 0x000BE428
	private void UpdatePosition()
	{
		this._distanceTraveled += Time.deltaTime * this._speed;
		base.transform.position += this._velocity * Time.deltaTime;
		if (this._travelType == ProjectileComponent.eTravelType.Lobbed)
		{
			base.transform.position += Time.deltaTime * (this._verticalSpeed + this._gravity * Time.deltaTime / 2f) * Vector3.up;
			this._verticalSpeed += this._gravity * Time.deltaTime;
		}
	}

	// Token: 0x06001C94 RID: 7316 RVA: 0x000C02D8 File Offset: 0x000BE4D8
	private Vector3? UpdateTargetBasedOnOffset(Vector3 startPos, Vector3? endPos, ref Vector3 direction, Vector3 relativeOffset)
	{
		endPos = new Vector3?((endPos == null) ? (startPos + direction * this._speed) : endPos.Value);
		if (relativeOffset == Vector3.zero)
		{
			return endPos;
		}
		Vector3? vector = endPos;
		endPos = ((vector == null) ? null : new Vector3?(vector.Value + GameUtils.CalculateOffsetVectorWRTForward(direction, relativeOffset)));
		direction = (endPos.Value - startPos).normalized;
		return endPos;
	}

	// Token: 0x06001C95 RID: 7317 RVA: 0x000C0384 File Offset: 0x000BE584
	private void Destroy()
	{
		this._velocity = Vector3.zero;
		this.Context = null;
		ObjectManager.instance.DestroyManagedObject(base.gameObject, 0f, false);
	}

	// Token: 0x04001645 RID: 5701
	private GameObject _source;

	// Token: 0x04001646 RID: 5702
	private float _launchTime;

	// Token: 0x04001647 RID: 5703
	private float _lifeTime;

	// Token: 0x04001648 RID: 5704
	private float _speed;

	// Token: 0x04001649 RID: 5705
	private ProjectileComponent.eShotType _shotType;

	// Token: 0x0400164A RID: 5706
	private ProjectileComponent.eTravelType _travelType;

	// Token: 0x0400164B RID: 5707
	private ProjectileComponent.eCollisionType _collisionType = ProjectileComponent.eCollisionType.All;

	// Token: 0x0400164C RID: 5708
	private EffectModel _model;

	// Token: 0x0400164D RID: 5709
	private GameObject _target;

	// Token: 0x0400164E RID: 5710
	private float _verticalSpeed;

	// Token: 0x0400164F RID: 5711
	private Vector3 _velocity;

	// Token: 0x04001650 RID: 5712
	private bool _hasHit;

	// Token: 0x04001651 RID: 5713
	private float _distanceTraveled;

	// Token: 0x04001652 RID: 5714
	private float _maxRange;

	// Token: 0x04001653 RID: 5715
	private bool _hitAtTargetPosition;

	// Token: 0x04001654 RID: 5716
	private bool _dontHitOnCollision;

	// Token: 0x04001655 RID: 5717
	private Vector3 _targetPosition;

	// Token: 0x04001656 RID: 5718
	private bool _piercing;

	// Token: 0x04001657 RID: 5719
	private Vector3 _prevPosition;

	// Token: 0x04001658 RID: 5720
	private bool _isTriggered;

	// Token: 0x04001659 RID: 5721
	private Vector3 _direction;

	// Token: 0x0400165A RID: 5722
	private float _gravity = -50f;

	// Token: 0x0400165B RID: 5723
	private int _collistionlayerMask;

	// Token: 0x0400165C RID: 5724
	private EffectContext _context;

	// Token: 0x02000338 RID: 824
	public enum eShotType
	{
		// Token: 0x04001661 RID: 5729
		Straight,
		// Token: 0x04001662 RID: 5730
		Seeking
	}

	// Token: 0x02000339 RID: 825
	public enum eTravelType
	{
		// Token: 0x04001664 RID: 5732
		Straight,
		// Token: 0x04001665 RID: 5733
		Lobbed
	}

	// Token: 0x0200033A RID: 826
	public enum eCollisionType
	{
		// Token: 0x04001667 RID: 5735
		IgnoreTargets,
		// Token: 0x04001668 RID: 5736
		OnlyHitTargets,
		// Token: 0x04001669 RID: 5737
		All,
		// Token: 0x0400166A RID: 5738
		OnlyHitGround,
		// Token: 0x0400166B RID: 5739
		Character
	}
}
