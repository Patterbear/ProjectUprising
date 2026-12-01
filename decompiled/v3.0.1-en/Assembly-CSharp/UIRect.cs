using System;
using UnityEngine;

// Token: 0x02000150 RID: 336
public abstract class UIRect : MonoBehaviour
{
	// Token: 0x1700014D RID: 333
	// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x0006AAC8 File Offset: 0x00068CC8
	public GameObject cachedGameObject
	{
		get
		{
			if (this.mGo == null)
			{
				this.mGo = base.gameObject;
			}
			return this.mGo;
		}
	}

	// Token: 0x1700014E RID: 334
	// (get) Token: 0x06000BFA RID: 3066 RVA: 0x0006AAF0 File Offset: 0x00068CF0
	public Transform cachedTransform
	{
		get
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			return this.mTrans;
		}
	}

	// Token: 0x1700014F RID: 335
	// (get) Token: 0x06000BFB RID: 3067 RVA: 0x0006AB18 File Offset: 0x00068D18
	public Camera anchorCamera
	{
		get
		{
			if (!this.mAnchorsCached)
			{
				this.ResetAnchors();
			}
			return this.mCam;
		}
	}

	// Token: 0x17000150 RID: 336
	// (get) Token: 0x06000BFC RID: 3068 RVA: 0x0006AB34 File Offset: 0x00068D34
	public bool isFullyAnchored
	{
		get
		{
			return this.leftAnchor.target && this.rightAnchor.target && this.topAnchor.target && this.bottomAnchor.target;
		}
	}

	// Token: 0x17000151 RID: 337
	// (get) Token: 0x06000BFD RID: 3069 RVA: 0x0006AB94 File Offset: 0x00068D94
	public virtual bool isAnchoredHorizontally
	{
		get
		{
			return this.leftAnchor.target || this.rightAnchor.target;
		}
	}

	// Token: 0x17000152 RID: 338
	// (get) Token: 0x06000BFE RID: 3070 RVA: 0x0006ABCC File Offset: 0x00068DCC
	public virtual bool isAnchoredVertically
	{
		get
		{
			return this.bottomAnchor.target || this.topAnchor.target;
		}
	}

	// Token: 0x17000153 RID: 339
	// (get) Token: 0x06000BFF RID: 3071 RVA: 0x0006AC04 File Offset: 0x00068E04
	public virtual bool canBeAnchored
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000154 RID: 340
	// (get) Token: 0x06000C00 RID: 3072 RVA: 0x0006AC08 File Offset: 0x00068E08
	public UIRect parent
	{
		get
		{
			if (!this.mParentFound)
			{
				this.mParentFound = true;
				this.mParent = NGUITools.FindInParents<UIRect>(this.cachedTransform.parent);
			}
			return this.mParent;
		}
	}

	// Token: 0x17000155 RID: 341
	// (get) Token: 0x06000C01 RID: 3073 RVA: 0x0006AC44 File Offset: 0x00068E44
	public UIRoot root
	{
		get
		{
			if (this.parent != null)
			{
				return this.mParent.root;
			}
			if (!this.mRootSet)
			{
				this.mRootSet = true;
				this.mRoot = NGUITools.FindInParents<UIRoot>(this.cachedTransform);
			}
			return this.mRoot;
		}
	}

	// Token: 0x17000156 RID: 342
	// (get) Token: 0x06000C02 RID: 3074 RVA: 0x0006AC98 File Offset: 0x00068E98
	public bool isAnchored
	{
		get
		{
			return (this.leftAnchor.target || this.rightAnchor.target || this.topAnchor.target || this.bottomAnchor.target) && this.canBeAnchored;
		}
	}

	// Token: 0x17000157 RID: 343
	// (get) Token: 0x06000C03 RID: 3075
	// (set) Token: 0x06000C04 RID: 3076
	public abstract float alpha { get; set; }

	// Token: 0x06000C05 RID: 3077
	public abstract float CalculateFinalAlpha(int frameID);

	// Token: 0x17000158 RID: 344
	// (get) Token: 0x06000C06 RID: 3078
	public abstract Vector3[] localCorners { get; }

	// Token: 0x17000159 RID: 345
	// (get) Token: 0x06000C07 RID: 3079
	public abstract Vector3[] worldCorners { get; }

	// Token: 0x1700015A RID: 346
	// (get) Token: 0x06000C08 RID: 3080 RVA: 0x0006AD04 File Offset: 0x00068F04
	protected float cameraRayDistance
	{
		get
		{
			if (this.anchorCamera == null)
			{
				return 0f;
			}
			if (!this.mCam.orthographic)
			{
				Transform cachedTransform = this.cachedTransform;
				Transform transform = this.mCam.transform;
				Plane plane = new Plane(cachedTransform.rotation * Vector3.back, cachedTransform.position);
				Ray ray = new Ray(transform.position, transform.rotation * Vector3.forward);
				float result;
				if (plane.Raycast(ray, out result))
				{
					return result;
				}
			}
			return Mathf.Lerp(this.mCam.nearClipPlane, this.mCam.farClipPlane, 0.5f);
		}
	}

	// Token: 0x06000C09 RID: 3081 RVA: 0x0006ADB8 File Offset: 0x00068FB8
	public virtual void Invalidate(bool includeChildren)
	{
		this.mChanged = true;
		if (includeChildren)
		{
			for (int i = 0; i < this.mChildren.size; i++)
			{
				this.mChildren.buffer[i].Invalidate(true);
			}
		}
	}

	// Token: 0x06000C0A RID: 3082 RVA: 0x0006AE04 File Offset: 0x00069004
	public virtual Vector3[] GetSides(Transform relativeTo)
	{
		if (this.anchorCamera != null)
		{
			return this.mCam.GetSides(this.cameraRayDistance, relativeTo);
		}
		Vector3 position = this.cachedTransform.position;
		for (int i = 0; i < 4; i++)
		{
			UIRect.mSides[i] = position;
		}
		if (relativeTo != null)
		{
			for (int j = 0; j < 4; j++)
			{
				UIRect.mSides[j] = relativeTo.InverseTransformPoint(UIRect.mSides[j]);
			}
		}
		return UIRect.mSides;
	}

	// Token: 0x06000C0B RID: 3083 RVA: 0x0006AEB0 File Offset: 0x000690B0
	protected Vector3 GetLocalPos(UIRect.AnchorPoint ac, Transform trans)
	{
		if (this.anchorCamera == null || ac.targetCam == null)
		{
			return this.cachedTransform.localPosition;
		}
		Vector3 vector = this.mCam.ViewportToWorldPoint(ac.targetCam.WorldToViewportPoint(ac.target.position));
		if (trans != null)
		{
			vector = trans.InverseTransformPoint(vector);
		}
		vector.x = Mathf.Floor(vector.x + 0.5f);
		vector.y = Mathf.Floor(vector.y + 0.5f);
		return vector;
	}

	// Token: 0x06000C0C RID: 3084 RVA: 0x0006AF54 File Offset: 0x00069154
	protected virtual void OnEnable()
	{
		this.mUpdateFrame = -1;
		if (this.updateAnchors == UIRect.AnchorUpdate.OnEnable)
		{
			this.mAnchorsCached = false;
			this.mUpdateAnchors = true;
		}
		if (this.mStarted)
		{
			this.OnInit();
		}
		this.mUpdateFrame = -1;
	}

	// Token: 0x06000C0D RID: 3085 RVA: 0x0006AF9C File Offset: 0x0006919C
	protected virtual void OnInit()
	{
		this.mChanged = true;
		this.mRootSet = false;
		this.mParentFound = false;
		if (this.parent != null)
		{
			this.mParent.mChildren.Add(this);
		}
	}

	// Token: 0x06000C0E RID: 3086 RVA: 0x0006AFD8 File Offset: 0x000691D8
	protected virtual void OnDisable()
	{
		if (this.mParent)
		{
			this.mParent.mChildren.Remove(this);
		}
		this.mParent = null;
		this.mRoot = null;
		this.mRootSet = false;
		this.mParentFound = false;
	}

	// Token: 0x06000C0F RID: 3087 RVA: 0x0006B024 File Offset: 0x00069224
	protected void Start()
	{
		this.mStarted = true;
		this.OnInit();
		this.OnStart();
	}

	// Token: 0x06000C10 RID: 3088 RVA: 0x0006B03C File Offset: 0x0006923C
	public void Update()
	{
		if (!this.mAnchorsCached)
		{
			this.ResetAnchors();
		}
		int frameCount = Time.frameCount;
		if (this.mUpdateFrame != frameCount)
		{
			if (this.updateAnchors == UIRect.AnchorUpdate.OnUpdate || this.mUpdateAnchors)
			{
				this.mUpdateFrame = frameCount;
				this.mUpdateAnchors = false;
				bool flag = false;
				if (this.leftAnchor.target)
				{
					flag = true;
					if (this.leftAnchor.rect != null && this.leftAnchor.rect.mUpdateFrame != frameCount)
					{
						this.leftAnchor.rect.Update();
					}
				}
				if (this.bottomAnchor.target)
				{
					flag = true;
					if (this.bottomAnchor.rect != null && this.bottomAnchor.rect.mUpdateFrame != frameCount)
					{
						this.bottomAnchor.rect.Update();
					}
				}
				if (this.rightAnchor.target)
				{
					flag = true;
					if (this.rightAnchor.rect != null && this.rightAnchor.rect.mUpdateFrame != frameCount)
					{
						this.rightAnchor.rect.Update();
					}
				}
				if (this.topAnchor.target)
				{
					flag = true;
					if (this.topAnchor.rect != null && this.topAnchor.rect.mUpdateFrame != frameCount)
					{
						this.topAnchor.rect.Update();
					}
				}
				if (flag)
				{
					this.OnAnchor();
				}
			}
			this.OnUpdate();
		}
	}

	// Token: 0x06000C11 RID: 3089 RVA: 0x0006B1F4 File Offset: 0x000693F4
	public void UpdateAnchors()
	{
		if (this.isAnchored && this.updateAnchors != UIRect.AnchorUpdate.OnStart)
		{
			this.OnAnchor();
		}
	}

	// Token: 0x06000C12 RID: 3090
	protected abstract void OnAnchor();

	// Token: 0x06000C13 RID: 3091 RVA: 0x0006B214 File Offset: 0x00069414
	public void SetAnchor(Transform t)
	{
		this.leftAnchor.target = t;
		this.rightAnchor.target = t;
		this.topAnchor.target = t;
		this.bottomAnchor.target = t;
		this.ResetAnchors();
		this.UpdateAnchors();
	}

	// Token: 0x06000C14 RID: 3092 RVA: 0x0006B260 File Offset: 0x00069460
	public void SetAnchor(GameObject go)
	{
		Transform target = (!(go != null)) ? null : go.transform;
		this.leftAnchor.target = target;
		this.rightAnchor.target = target;
		this.topAnchor.target = target;
		this.bottomAnchor.target = target;
		this.ResetAnchors();
		this.UpdateAnchors();
	}

	// Token: 0x06000C15 RID: 3093 RVA: 0x0006B2C4 File Offset: 0x000694C4
	public void SetAnchor(GameObject go, int left, int bottom, int right, int top)
	{
		Transform target = (!(go != null)) ? null : go.transform;
		this.leftAnchor.target = target;
		this.rightAnchor.target = target;
		this.topAnchor.target = target;
		this.bottomAnchor.target = target;
		this.leftAnchor.relative = 0f;
		this.rightAnchor.relative = 1f;
		this.bottomAnchor.relative = 0f;
		this.topAnchor.relative = 1f;
		this.leftAnchor.absolute = left;
		this.rightAnchor.absolute = right;
		this.bottomAnchor.absolute = bottom;
		this.topAnchor.absolute = top;
		this.ResetAnchors();
		this.UpdateAnchors();
	}

	// Token: 0x06000C16 RID: 3094 RVA: 0x0006B398 File Offset: 0x00069598
	public void ResetAnchors()
	{
		this.mAnchorsCached = true;
		this.leftAnchor.rect = ((!this.leftAnchor.target) ? null : this.leftAnchor.target.GetComponent<UIRect>());
		this.bottomAnchor.rect = ((!this.bottomAnchor.target) ? null : this.bottomAnchor.target.GetComponent<UIRect>());
		this.rightAnchor.rect = ((!this.rightAnchor.target) ? null : this.rightAnchor.target.GetComponent<UIRect>());
		this.topAnchor.rect = ((!this.topAnchor.target) ? null : this.topAnchor.target.GetComponent<UIRect>());
		this.mCam = NGUITools.FindCameraForLayer(this.cachedGameObject.layer);
		this.FindCameraFor(this.leftAnchor);
		this.FindCameraFor(this.bottomAnchor);
		this.FindCameraFor(this.rightAnchor);
		this.FindCameraFor(this.topAnchor);
		this.mUpdateAnchors = true;
	}

	// Token: 0x06000C17 RID: 3095 RVA: 0x0006B4D4 File Offset: 0x000696D4
	public void ResetAndUpdateAnchors()
	{
		this.ResetAnchors();
		this.UpdateAnchors();
	}

	// Token: 0x06000C18 RID: 3096
	public abstract void SetRect(float x, float y, float width, float height);

	// Token: 0x06000C19 RID: 3097 RVA: 0x0006B4E4 File Offset: 0x000696E4
	private void FindCameraFor(UIRect.AnchorPoint ap)
	{
		if (ap.target == null || ap.rect != null)
		{
			ap.targetCam = null;
		}
		else
		{
			ap.targetCam = NGUITools.FindCameraForLayer(ap.target.gameObject.layer);
		}
	}

	// Token: 0x06000C1A RID: 3098 RVA: 0x0006B53C File Offset: 0x0006973C
	public virtual void ParentHasChanged()
	{
		this.mParentFound = false;
		UIRect y = NGUITools.FindInParents<UIRect>(this.cachedTransform.parent);
		if (this.mParent != y)
		{
			if (this.mParent)
			{
				this.mParent.mChildren.Remove(this);
			}
			this.mParent = y;
			if (this.mParent)
			{
				this.mParent.mChildren.Add(this);
			}
			this.mRootSet = false;
		}
	}

	// Token: 0x06000C1B RID: 3099
	protected abstract void OnStart();

	// Token: 0x06000C1C RID: 3100 RVA: 0x0006B5C4 File Offset: 0x000697C4
	protected virtual void OnUpdate()
	{
	}

	// Token: 0x0400098F RID: 2447
	public UIRect.AnchorPoint leftAnchor = new UIRect.AnchorPoint();

	// Token: 0x04000990 RID: 2448
	public UIRect.AnchorPoint rightAnchor = new UIRect.AnchorPoint(1f);

	// Token: 0x04000991 RID: 2449
	public UIRect.AnchorPoint bottomAnchor = new UIRect.AnchorPoint();

	// Token: 0x04000992 RID: 2450
	public UIRect.AnchorPoint topAnchor = new UIRect.AnchorPoint(1f);

	// Token: 0x04000993 RID: 2451
	public UIRect.AnchorUpdate updateAnchors = UIRect.AnchorUpdate.OnUpdate;

	// Token: 0x04000994 RID: 2452
	protected GameObject mGo;

	// Token: 0x04000995 RID: 2453
	protected Transform mTrans;

	// Token: 0x04000996 RID: 2454
	protected BetterList<UIRect> mChildren = new BetterList<UIRect>();

	// Token: 0x04000997 RID: 2455
	protected bool mChanged = true;

	// Token: 0x04000998 RID: 2456
	protected bool mStarted;

	// Token: 0x04000999 RID: 2457
	protected bool mParentFound;

	// Token: 0x0400099A RID: 2458
	[NonSerialized]
	private bool mUpdateAnchors = true;

	// Token: 0x0400099B RID: 2459
	[NonSerialized]
	private int mUpdateFrame = -1;

	// Token: 0x0400099C RID: 2460
	[NonSerialized]
	private bool mAnchorsCached;

	// Token: 0x0400099D RID: 2461
	[NonSerialized]
	public float finalAlpha = 1f;

	// Token: 0x0400099E RID: 2462
	private UIRoot mRoot;

	// Token: 0x0400099F RID: 2463
	private UIRect mParent;

	// Token: 0x040009A0 RID: 2464
	private bool mRootSet;

	// Token: 0x040009A1 RID: 2465
	protected Camera mCam;

	// Token: 0x040009A2 RID: 2466
	protected static Vector3[] mSides = new Vector3[4];

	// Token: 0x02000151 RID: 337
	[Serializable]
	public class AnchorPoint
	{
		// Token: 0x06000C1D RID: 3101 RVA: 0x0006B5C8 File Offset: 0x000697C8
		public AnchorPoint()
		{
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x0006B5D0 File Offset: 0x000697D0
		public AnchorPoint(float relative)
		{
			this.relative = relative;
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x0006B5E0 File Offset: 0x000697E0
		public void Set(float relative, float absolute)
		{
			this.relative = relative;
			this.absolute = Mathf.FloorToInt(absolute + 0.5f);
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x0006B5FC File Offset: 0x000697FC
		public void Set(Transform target, float relative, float absolute)
		{
			this.target = target;
			this.relative = relative;
			this.absolute = Mathf.FloorToInt(absolute + 0.5f);
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x0006B62C File Offset: 0x0006982C
		public void SetToNearest(float abs0, float abs1, float abs2)
		{
			this.SetToNearest(0f, 0.5f, 1f, abs0, abs1, abs2);
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x0006B648 File Offset: 0x00069848
		public void SetToNearest(float rel0, float rel1, float rel2, float abs0, float abs1, float abs2)
		{
			float num = Mathf.Abs(abs0);
			float num2 = Mathf.Abs(abs1);
			float num3 = Mathf.Abs(abs2);
			if (num < num2 && num < num3)
			{
				this.Set(rel0, abs0);
			}
			else if (num2 < num && num2 < num3)
			{
				this.Set(rel1, abs1);
			}
			else
			{
				this.Set(rel2, abs2);
			}
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x0006B6B0 File Offset: 0x000698B0
		public void SetHorizontal(Transform parent, float localPos)
		{
			if (this.rect)
			{
				Vector3[] sides = this.rect.GetSides(parent);
				float num = Mathf.Lerp(sides[0].x, sides[2].x, this.relative);
				this.absolute = Mathf.FloorToInt(localPos - num + 0.5f);
			}
			else
			{
				Vector3 position = this.target.position;
				if (parent != null)
				{
					position = parent.InverseTransformPoint(position);
				}
				this.absolute = Mathf.FloorToInt(localPos - position.x + 0.5f);
			}
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x0006B754 File Offset: 0x00069954
		public void SetVertical(Transform parent, float localPos)
		{
			if (this.rect)
			{
				Vector3[] sides = this.rect.GetSides(parent);
				float num = Mathf.Lerp(sides[3].y, sides[1].y, this.relative);
				this.absolute = Mathf.FloorToInt(localPos - num + 0.5f);
			}
			else
			{
				Vector3 position = this.target.position;
				if (parent != null)
				{
					position = parent.InverseTransformPoint(position);
				}
				this.absolute = Mathf.FloorToInt(localPos - position.y + 0.5f);
			}
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x0006B7F8 File Offset: 0x000699F8
		public Vector3[] GetSides(Transform relativeTo)
		{
			if (this.target != null)
			{
				if (this.rect != null)
				{
					return this.rect.GetSides(relativeTo);
				}
				if (this.target.GetComponent<Camera>() != null)
				{
					return this.target.GetComponent<Camera>().GetSides(relativeTo);
				}
			}
			return null;
		}

		// Token: 0x040009A3 RID: 2467
		public Transform target;

		// Token: 0x040009A4 RID: 2468
		public float relative;

		// Token: 0x040009A5 RID: 2469
		public int absolute;

		// Token: 0x040009A6 RID: 2470
		[NonSerialized]
		public UIRect rect;

		// Token: 0x040009A7 RID: 2471
		[NonSerialized]
		public Camera targetCam;
	}

	// Token: 0x02000152 RID: 338
	public enum AnchorUpdate
	{
		// Token: 0x040009A9 RID: 2473
		OnEnable,
		// Token: 0x040009AA RID: 2474
		OnUpdate,
		// Token: 0x040009AB RID: 2475
		OnStart
	}
}
