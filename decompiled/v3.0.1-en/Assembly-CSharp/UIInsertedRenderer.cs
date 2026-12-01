using System;
using UnityEngine;

// Token: 0x02000AF5 RID: 2805
public class UIInsertedRenderer : UIWidget
{
	// Token: 0x17000DAA RID: 3498
	// (get) Token: 0x060055C7 RID: 21959 RVA: 0x001BA3F8 File Offset: 0x001B85F8
	// (set) Token: 0x060055C8 RID: 21960 RVA: 0x001BA400 File Offset: 0x001B8600
	public Renderer Target
	{
		get
		{
			return this._target;
		}
		set
		{
			if (value != this._target)
			{
				if (this._target != null && this.material.name.EndsWith("(Instance)"))
				{
					if (Application.isPlaying)
					{
						UnityEngine.Object.Destroy(this.material);
					}
					else
					{
						UnityEngine.Object.DestroyImmediate(this.material);
					}
					this._target.sharedMaterial = this._sharedInstance;
				}
				this._target = value;
				if (this._target != null)
				{
					this._sharedInstance = this._target.sharedMaterial;
				}
			}
		}
	}

	// Token: 0x17000DAB RID: 3499
	// (get) Token: 0x060055C9 RID: 21961 RVA: 0x001BA4A8 File Offset: 0x001B86A8
	public override bool canBeAnchored
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000DAC RID: 3500
	// (get) Token: 0x060055CA RID: 21962 RVA: 0x001BA4AC File Offset: 0x001B86AC
	// (set) Token: 0x060055CB RID: 21963 RVA: 0x001BA4F0 File Offset: 0x001B86F0
	public override Material material
	{
		get
		{
			if (this._target == null)
			{
				return null;
			}
			if (this.hasUniqueMaterialInstance)
			{
				return this.Target.material;
			}
			return this.Target.sharedMaterial;
		}
		set
		{
		}
	}

	// Token: 0x17000DAD RID: 3501
	// (get) Token: 0x060055CC RID: 21964 RVA: 0x001BA4F4 File Offset: 0x001B86F4
	// (set) Token: 0x060055CD RID: 21965 RVA: 0x001BA514 File Offset: 0x001B8714
	public override Texture mainTexture
	{
		get
		{
			if (this._target == null)
			{
				return null;
			}
			return this.material.mainTexture;
		}
		set
		{
		}
	}

	// Token: 0x17000DAE RID: 3502
	// (get) Token: 0x060055CE RID: 21966 RVA: 0x001BA518 File Offset: 0x001B8718
	// (set) Token: 0x060055CF RID: 21967 RVA: 0x001BA520 File Offset: 0x001B8720
	public override float alpha
	{
		get
		{
			return base.alpha;
		}
		set
		{
			base.alpha = value;
			this._target.enabled = (value > 0f);
		}
	}

	// Token: 0x17000DAF RID: 3503
	// (get) Token: 0x060055D0 RID: 21968 RVA: 0x001BA53C File Offset: 0x001B873C
	public override int minWidth
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x17000DB0 RID: 3504
	// (get) Token: 0x060055D1 RID: 21969 RVA: 0x001BA540 File Offset: 0x001B8740
	public override int minHeight
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x060055D2 RID: 21970 RVA: 0x001BA544 File Offset: 0x001B8744
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		Color32 item = Color.white;
		Vector4 drawingDimensions = this.drawingDimensions;
		Vector2 v;
		v.x = drawingDimensions.x;
		v.y = drawingDimensions.y;
		verts.Add(v);
		verts.Add(v);
		verts.Add(v);
		verts.Add(v);
		uvs.Add(Vector2.zero);
		uvs.Add(Vector2.zero);
		uvs.Add(Vector2.zero);
		uvs.Add(Vector2.zero);
		cols.Add(item);
		cols.Add(item);
		cols.Add(item);
		cols.Add(item);
	}

	// Token: 0x060055D3 RID: 21971 RVA: 0x001BA5F8 File Offset: 0x001B87F8
	protected override void Awake()
	{
		base.Awake();
		base.width = 0;
		base.height = 0;
		this.ignoreGeometry = true;
	}

	// Token: 0x060055D4 RID: 21972 RVA: 0x001BA618 File Offset: 0x001B8818
	private void LateUpdate()
	{
		if (this._target != null)
		{
			if ((!Application.isPlaying || this.drawCall != null) && base.isVisible)
			{
				if (!this._target.enabled && this._wasForceDisabled)
				{
					this._wasForceDisabled = false;
					this._target.enabled = true;
				}
			}
			else if (this._target.enabled)
			{
				this._wasForceDisabled = true;
				this._target.enabled = false;
			}
			if (this.drawCall != null && this.drawCall.renderQueue != this._lastRenderQueue)
			{
				this.material.renderQueue = this.drawCall.renderQueue;
				this._lastRenderQueue = this.drawCall.renderQueue;
			}
		}
	}

	// Token: 0x060055D5 RID: 21973 RVA: 0x001BA700 File Offset: 0x001B8900
	private void OnDestroy()
	{
		this.Target = null;
	}

	// Token: 0x04005AB4 RID: 23220
	[SerializeField]
	public bool hasUniqueMaterialInstance;

	// Token: 0x04005AB5 RID: 23221
	[HideInInspector]
	[SerializeField]
	private Renderer _target;

	// Token: 0x04005AB6 RID: 23222
	private int _lastRenderQueue;

	// Token: 0x04005AB7 RID: 23223
	private Material _sharedInstance;

	// Token: 0x04005AB8 RID: 23224
	private bool _wasForceDisabled;
}
