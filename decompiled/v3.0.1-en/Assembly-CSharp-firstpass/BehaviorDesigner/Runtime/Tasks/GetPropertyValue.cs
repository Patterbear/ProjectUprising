using System;
using System.Reflection;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000044 RID: 68
	[TaskIcon("{SkinColor}ReflectionIcon.png")]
	[TaskDescription("Gets the value from the property specified. Returns success if the property was retrieved.")]
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=148")]
	[TaskCategory("Reflection")]
	public class GetPropertyValue : Action
	{
		// Token: 0x06000241 RID: 577 RVA: 0x000091E0 File Offset: 0x000073E0
		public override TaskStatus OnUpdate()
		{
			if (this.propertyValue == null)
			{
				Debug.LogWarning("Unable to get property - property value is null");
				return TaskStatus.Failure;
			}
			if (this.targetGameObject == null || this.targetGameObject.Value == null)
			{
				Debug.LogWarning("Unable to get property - target GameObject is null");
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning("Unable to get property - type is null");
				return TaskStatus.Failure;
			}
			Component component = this.targetGameObject.Value.GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning("Unable to get the property with component " + this.componentName.Value);
				return TaskStatus.Failure;
			}
			PropertyInfo property = component.GetType().GetProperty(this.propertyName.Value);
			this.propertyValue.SetValue(property.GetValue(component, null));
			return TaskStatus.Success;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x000092BC File Offset: 0x000074BC
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.propertyName = null;
			this.propertyValue = null;
		}

		// Token: 0x040000BE RID: 190
		[Tooltip("The GameObject to get the property of")]
		public SharedGameObject targetGameObject;

		// Token: 0x040000BF RID: 191
		[Tooltip("The component to get the property of")]
		public SharedString componentName;

		// Token: 0x040000C0 RID: 192
		[Tooltip("The name of the property")]
		public SharedString propertyName;

		// Token: 0x040000C1 RID: 193
		[RequiredField]
		[Tooltip("The value of the property")]
		public SharedVariable propertyValue;
	}
}
