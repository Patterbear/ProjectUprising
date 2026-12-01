using System;
using System.Reflection;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000046 RID: 70
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=149")]
	[TaskIcon("{SkinColor}ReflectionIcon.png")]
	[TaskCategory("Reflection")]
	[TaskDescription("Sets the field to the value specified. Returns success if the field was set.")]
	public class SetFieldValue : Action
	{
		// Token: 0x06000247 RID: 583 RVA: 0x000094D4 File Offset: 0x000076D4
		public override TaskStatus OnUpdate()
		{
			if (this.fieldValue == null)
			{
				Debug.LogWarning("Unable to get field - field value is null");
				return TaskStatus.Failure;
			}
			if (this.targetGameObject == null || this.targetGameObject.Value == null)
			{
				Debug.LogWarning("Unable to set field");
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning("Unable to set field - type is null");
				return TaskStatus.Failure;
			}
			Component component = this.targetGameObject.Value.GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning("Unable to set the field with component " + this.componentName.Value);
				return TaskStatus.Failure;
			}
			FieldInfo field = component.GetType().GetField(this.fieldName.Value);
			field.SetValue(component, this.fieldValue.GetValue());
			return TaskStatus.Success;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x000095AC File Offset: 0x000077AC
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.fieldName = null;
			this.fieldValue = null;
		}

		// Token: 0x040000CA RID: 202
		[Tooltip("The GameObject to set the field on")]
		public SharedGameObject targetGameObject;

		// Token: 0x040000CB RID: 203
		[Tooltip("The component to set the field on")]
		public SharedString componentName;

		// Token: 0x040000CC RID: 204
		[Tooltip("The name of the field")]
		public SharedString fieldName;

		// Token: 0x040000CD RID: 205
		[Tooltip("The value to set")]
		public SharedVariable fieldValue;
	}
}
