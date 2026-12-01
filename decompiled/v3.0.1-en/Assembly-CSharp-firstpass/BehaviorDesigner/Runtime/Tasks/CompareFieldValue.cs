using System;
using System.Reflection;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000224 RID: 548
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=151")]
	[TaskCategory("Reflection")]
	[TaskDescription("Compares the field value to the value specified. Returns success if the values are the same.")]
	[TaskIcon("{SkinColor}ReflectionIcon.png")]
	public class CompareFieldValue : Conditional
	{
		// Token: 0x060009D7 RID: 2519 RVA: 0x00020EA4 File Offset: 0x0001F0A4
		public override TaskStatus OnUpdate()
		{
			if (this.compareValue == null)
			{
				Debug.LogWarning("Unable to compare field - compare value is null");
				return TaskStatus.Failure;
			}
			if (this.targetGameObject == null || this.targetGameObject.Value == null)
			{
				Debug.LogWarning("Unable to compare field");
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning("Unable to compare field - type is null");
				return TaskStatus.Failure;
			}
			Component component = this.targetGameObject.Value.GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning("Unable to compare the field with component " + this.componentName.Value);
				return TaskStatus.Failure;
			}
			FieldInfo field = component.GetType().GetField(this.fieldName.Value);
			object value = field.GetValue(component);
			if (value == null && this.compareValue.GetValue() == null)
			{
				return TaskStatus.Success;
			}
			return (!value.Equals(this.compareValue.GetValue())) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00020FA8 File Offset: 0x0001F1A8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.fieldName = null;
			this.compareValue = null;
		}

		// Token: 0x04000782 RID: 1922
		[Tooltip("The GameObject to compare the field on")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000783 RID: 1923
		[Tooltip("The component to compare the field on")]
		public SharedString componentName;

		// Token: 0x04000784 RID: 1924
		[Tooltip("The name of the field")]
		public SharedString fieldName;

		// Token: 0x04000785 RID: 1925
		[Tooltip("The value to compare to")]
		public SharedVariable compareValue;
	}
}
