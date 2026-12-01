using System;
using System.Reflection;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000043 RID: 67
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=147")]
	[TaskIcon("{SkinColor}ReflectionIcon.png")]
	[TaskCategory("Reflection")]
	[TaskDescription("Gets the value from the field specified. Returns success if the field was retrieved.")]
	public class GetFieldValue : Action
	{
		// Token: 0x0600023E RID: 574 RVA: 0x000090E0 File Offset: 0x000072E0
		public override TaskStatus OnUpdate()
		{
			if (this.fieldValue == null)
			{
				Debug.LogWarning("Unable to get field - field value is null");
				return TaskStatus.Failure;
			}
			if (this.targetGameObject == null || this.targetGameObject.Value == null)
			{
				Debug.LogWarning("Unable to get field - target GameObject is null");
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning("Unable to get field - type is null");
				return TaskStatus.Failure;
			}
			Component component = this.targetGameObject.Value.GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning("Unable to get the field with component " + this.componentName.Value);
				return TaskStatus.Failure;
			}
			FieldInfo field = component.GetType().GetField(this.fieldName.Value);
			this.fieldValue.SetValue(field.GetValue(component));
			return TaskStatus.Success;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x000091B8 File Offset: 0x000073B8
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.fieldName = null;
			this.fieldValue = null;
		}

		// Token: 0x040000BA RID: 186
		[Tooltip("The GameObject to get the field on")]
		public SharedGameObject targetGameObject;

		// Token: 0x040000BB RID: 187
		[Tooltip("The component to get the field on")]
		public SharedString componentName;

		// Token: 0x040000BC RID: 188
		[Tooltip("The name of the field")]
		public SharedString fieldName;

		// Token: 0x040000BD RID: 189
		[RequiredField]
		[Tooltip("The value of the field")]
		public SharedVariable fieldValue;
	}
}
