using System;
using System.Reflection;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000225 RID: 549
	[TaskCategory("Reflection")]
	[TaskDescription("Compares the property value to the value specified. Returns success if the values are the same.")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=152")]
	[TaskIcon("{SkinColor}ReflectionIcon.png")]
	public class ComparePropertyValue : Conditional
	{
		// Token: 0x060009DA RID: 2522 RVA: 0x00020FD0 File Offset: 0x0001F1D0
		public override TaskStatus OnUpdate()
		{
			if (this.compareValue == null)
			{
				Debug.LogWarning("Unable to compare field - compare value is null");
				return TaskStatus.Failure;
			}
			if (this.targetGameObject == null || this.targetGameObject.Value == null)
			{
				Debug.LogWarning("Unable to compare the property");
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning("Unable to compare property - type is null");
				return TaskStatus.Failure;
			}
			Component component = this.targetGameObject.Value.GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning("Unable to compare the property with component " + this.componentName.Value);
				return TaskStatus.Failure;
			}
			PropertyInfo property = component.GetType().GetProperty(this.propertyName.Value);
			object value = property.GetValue(component, null);
			if (value == null && this.compareValue.GetValue() == null)
			{
				return TaskStatus.Success;
			}
			return (!value.Equals(this.compareValue.GetValue())) ? TaskStatus.Failure : TaskStatus.Success;
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x000210D4 File Offset: 0x0001F2D4
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.propertyName = null;
			this.compareValue = null;
		}

		// Token: 0x04000786 RID: 1926
		[Tooltip("The GameObject to compare the property of")]
		public SharedGameObject targetGameObject;

		// Token: 0x04000787 RID: 1927
		[Tooltip("The component to compare the property of")]
		public SharedString componentName;

		// Token: 0x04000788 RID: 1928
		[Tooltip("The name of the property")]
		public SharedString propertyName;

		// Token: 0x04000789 RID: 1929
		[Tooltip("The value to compare to")]
		public SharedVariable compareValue;
	}
}
