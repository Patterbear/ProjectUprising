using System;
using UnityEngine;

// Token: 0x02000141 RID: 321
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Internal/Property Binding")]
public class PropertyBinding : MonoBehaviour
{
	// Token: 0x06000B7A RID: 2938 RVA: 0x00065F6C File Offset: 0x0006416C
	private void Start()
	{
		this.UpdateTarget();
		if (this.update == PropertyBinding.UpdateCondition.OnStart)
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000B7B RID: 2939 RVA: 0x00065F88 File Offset: 0x00064188
	private void Update()
	{
		if (this.update == PropertyBinding.UpdateCondition.OnUpdate)
		{
			this.UpdateTarget();
		}
	}

	// Token: 0x06000B7C RID: 2940 RVA: 0x00065F9C File Offset: 0x0006419C
	private void LateUpdate()
	{
		if (this.update == PropertyBinding.UpdateCondition.OnLateUpdate)
		{
			this.UpdateTarget();
		}
	}

	// Token: 0x06000B7D RID: 2941 RVA: 0x00065FB0 File Offset: 0x000641B0
	private void FixedUpdate()
	{
		if (this.update == PropertyBinding.UpdateCondition.OnFixedUpdate)
		{
			this.UpdateTarget();
		}
	}

	// Token: 0x06000B7E RID: 2942 RVA: 0x00065FC4 File Offset: 0x000641C4
	private void OnValidate()
	{
		if (this.source != null)
		{
			this.source.Reset();
		}
		if (this.target != null)
		{
			this.target.Reset();
		}
	}

	// Token: 0x06000B7F RID: 2943 RVA: 0x00066000 File Offset: 0x00064200
	[ContextMenu("Update Now")]
	public void UpdateTarget()
	{
		if (this.source != null && this.target != null && this.source.isValid && this.target.isValid)
		{
			if (this.direction == PropertyBinding.Direction.SourceUpdatesTarget)
			{
				this.target.Set(this.source.Get());
			}
			else if (this.direction == PropertyBinding.Direction.TargetUpdatesSource)
			{
				this.source.Set(this.target.Get());
			}
			else if (this.source.GetPropertyType() == this.target.GetPropertyType())
			{
				object obj = this.source.Get();
				if (this.mLastValue == null || !this.mLastValue.Equals(obj))
				{
					this.mLastValue = obj;
					this.target.Set(obj);
				}
				else
				{
					obj = this.target.Get();
					if (!this.mLastValue.Equals(obj))
					{
						this.mLastValue = obj;
						this.source.Set(obj);
					}
				}
			}
		}
	}

	// Token: 0x0400091A RID: 2330
	public PropertyReference source;

	// Token: 0x0400091B RID: 2331
	public PropertyReference target;

	// Token: 0x0400091C RID: 2332
	public PropertyBinding.Direction direction;

	// Token: 0x0400091D RID: 2333
	public PropertyBinding.UpdateCondition update = PropertyBinding.UpdateCondition.OnUpdate;

	// Token: 0x0400091E RID: 2334
	public bool editMode = true;

	// Token: 0x0400091F RID: 2335
	private object mLastValue;

	// Token: 0x02000142 RID: 322
	public enum UpdateCondition
	{
		// Token: 0x04000921 RID: 2337
		OnStart,
		// Token: 0x04000922 RID: 2338
		OnUpdate,
		// Token: 0x04000923 RID: 2339
		OnLateUpdate,
		// Token: 0x04000924 RID: 2340
		OnFixedUpdate
	}

	// Token: 0x02000143 RID: 323
	public enum Direction
	{
		// Token: 0x04000926 RID: 2342
		SourceUpdatesTarget,
		// Token: 0x04000927 RID: 2343
		TargetUpdatesSource,
		// Token: 0x04000928 RID: 2344
		BiDirectional
	}
}
