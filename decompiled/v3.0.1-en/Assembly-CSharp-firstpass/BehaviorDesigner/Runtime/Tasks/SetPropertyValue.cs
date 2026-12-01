using System;
using System.Reflection;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000047 RID: 71
	[TaskIcon("{SkinColor}ReflectionIcon.png")]
	[TaskDescription("Sets the property to the value specified. Returns success if the property was set.")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=150")]
	[TaskCategory("Reflection")]
	public class SetPropertyValue : Action
	{
		// Token: 0x0600024A RID: 586 RVA: 0x000095D4 File Offset: 0x000077D4
		public override TaskStatus OnUpdate()
		{
			if (this.propertyValue == null)
			{
				Debug.LogWarning("Unable to get field - field value is null");
				return TaskStatus.Failure;
			}
			if (this.targetGameObject == null || this.targetGameObject.Value == null)
			{
				Debug.LogWarning("Unable to set property");
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning("Unable to set property - type is null");
				return TaskStatus.Failure;
			}
			Component component = this.targetGameObject.Value.GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning("Unable to set the property with component " + this.componentName.Value);
				return TaskStatus.Failure;
			}
			PropertyInfo property = component.GetType().GetProperty(this.propertyName.Value);
			property.SetValue(component, this.propertyValue.GetValue(), null);
			return TaskStatus.Success;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x000096B0 File Offset: 0x000078B0
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.propertyName = null;
			this.propertyValue = null;
		}

		// Token: 0x040000CE RID: 206
		[Tooltip("The GameObject to set the property on")]
		public SharedGameObject targetGameObject;

		// Token: 0x040000CF RID: 207
		[Tooltip("The component to set the property on")]
		public SharedString componentName;

		// Token: 0x040000D0 RID: 208
		[Tooltip("The name of the property")]
		public SharedString propertyName;

		// Token: 0x040000D1 RID: 209
		[Tooltip("The value to set")]
		public SharedVariable propertyValue;
	}
}
