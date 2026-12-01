using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tasks
{
	// Token: 0x02000045 RID: 69
	[HelpURL("http://www.opsive.com/assets/BehaviorDesigner/documentation.php?id=145")]
	[TaskDescription("Invokes the specified method with the specified parameters. Can optionally store the return value. Returns success if the method was invoked.")]
	[TaskIcon("{SkinColor}ReflectionIcon.png")]
	[TaskCategory("Reflection")]
	public class InvokeMethod : Action
	{
		// Token: 0x06000244 RID: 580 RVA: 0x000092E4 File Offset: 0x000074E4
		public override TaskStatus OnUpdate()
		{
			if (this.targetGameObject == null || this.targetGameObject.Value == null)
			{
				Debug.LogWarning("Unable to invoke method");
				return TaskStatus.Failure;
			}
			Type typeWithinAssembly = TaskUtility.GetTypeWithinAssembly(this.componentName.Value);
			if (typeWithinAssembly == null)
			{
				Debug.LogWarning("Unable to invoke - type is null");
				return TaskStatus.Failure;
			}
			Component component = this.targetGameObject.Value.GetComponent(typeWithinAssembly);
			if (component == null)
			{
				Debug.LogWarning("Unable to invoke method with component " + this.componentName.Value);
				return TaskStatus.Failure;
			}
			List<object> list = new List<object>();
			List<Type> list2 = new List<Type>();
			for (int i = 0; i < 4; i++)
			{
				FieldInfo field = base.GetType().GetField("parameter" + (i + 1));
				SharedVariable sharedVariable;
				if ((sharedVariable = (field.GetValue(this) as SharedVariable)) == null)
				{
					break;
				}
				list.Add(sharedVariable.GetValue());
				list2.Add(sharedVariable.GetType().GetProperty("Value").PropertyType);
			}
			MethodInfo method = component.GetType().GetMethod(this.methodName.Value, list2.ToArray());
			if (method == null)
			{
				Debug.LogWarning("Unable to invoke method " + this.methodName.Value + " on component " + this.componentName.Value);
				return TaskStatus.Failure;
			}
			object value = method.Invoke(component, list.ToArray());
			if (this.storeResult != null)
			{
				this.storeResult.SetValue(value);
			}
			return TaskStatus.Success;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00009484 File Offset: 0x00007684
		public override void OnReset()
		{
			this.targetGameObject = null;
			this.componentName = null;
			this.methodName = null;
			this.parameter1 = null;
			this.parameter2 = null;
			this.parameter3 = null;
			this.parameter4 = null;
			this.storeResult = null;
		}

		// Token: 0x040000C2 RID: 194
		[Tooltip("The GameObject to invoke the method on")]
		public SharedGameObject targetGameObject;

		// Token: 0x040000C3 RID: 195
		[Tooltip("The component to invoke the method on")]
		public SharedString componentName;

		// Token: 0x040000C4 RID: 196
		[Tooltip("The name of the method")]
		public SharedString methodName;

		// Token: 0x040000C5 RID: 197
		[Tooltip("The first parameter of the method")]
		public SharedVariable parameter1;

		// Token: 0x040000C6 RID: 198
		[Tooltip("The second parameter of the method")]
		public SharedVariable parameter2;

		// Token: 0x040000C7 RID: 199
		[Tooltip("The third parameter of the method")]
		public SharedVariable parameter3;

		// Token: 0x040000C8 RID: 200
		[Tooltip("The fourth parameter of the method")]
		public SharedVariable parameter4;

		// Token: 0x040000C9 RID: 201
		[Tooltip("Store the result of the invoke call")]
		public SharedVariable storeResult;
	}
}
