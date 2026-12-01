using System;
using System.Collections.Generic;
using System.Reflection;

// Token: 0x0200045A RID: 1114
public class InputHandlerAttribute : Attribute
{
	// Token: 0x060023C9 RID: 9161 RVA: 0x000D9420 File Offset: 0x000D7620
	public InputHandlerAttribute(Type handlerType, AbilityModel.eInputMode inputMode)
	{
		this.HandlerType = handlerType;
		this.InputMode = inputMode;
	}

	// Token: 0x1700050A RID: 1290
	// (get) Token: 0x060023CA RID: 9162 RVA: 0x000D9438 File Offset: 0x000D7638
	// (set) Token: 0x060023CB RID: 9163 RVA: 0x000D9440 File Offset: 0x000D7640
	public AbilityModel.eInputMode InputMode { get; set; }

	// Token: 0x1700050B RID: 1291
	// (get) Token: 0x060023CC RID: 9164 RVA: 0x000D944C File Offset: 0x000D764C
	// (set) Token: 0x060023CD RID: 9165 RVA: 0x000D9454 File Offset: 0x000D7654
	public Type HandlerType { get; set; }

	// Token: 0x1700050C RID: 1292
	// (get) Token: 0x060023CE RID: 9166 RVA: 0x000D9460 File Offset: 0x000D7660
	// (set) Token: 0x060023CF RID: 9167 RVA: 0x000D9468 File Offset: 0x000D7668
	public bool DoesIgnoreHitEvent { get; set; }

	// Token: 0x1700050D RID: 1293
	// (get) Token: 0x060023D0 RID: 9168 RVA: 0x000D9474 File Offset: 0x000D7674
	// (set) Token: 0x060023D1 RID: 9169 RVA: 0x000D947C File Offset: 0x000D767C
	public bool DoesHandleTargetValidation { get; set; }

	// Token: 0x1700050E RID: 1294
	// (get) Token: 0x060023D2 RID: 9170 RVA: 0x000D9488 File Offset: 0x000D7688
	// (set) Token: 0x060023D3 RID: 9171 RVA: 0x000D9490 File Offset: 0x000D7690
	public bool DoesStartOnButtonPress { get; set; }

	// Token: 0x060023D4 RID: 9172 RVA: 0x000D949C File Offset: 0x000D769C
	public static InputHandlerAttribute Get(AbilityModel.eInputMode mode)
	{
		if (InputHandlerAttribute._attributes == null)
		{
			InputHandlerAttribute.LoadInputHandlers();
		}
		return InputHandlerAttribute._attributes[mode];
	}

	// Token: 0x060023D5 RID: 9173 RVA: 0x000D94B8 File Offset: 0x000D76B8
	public static void LoadInputHandlers()
	{
		if (InputHandlerAttribute._attributes != null)
		{
			return;
		}
		InputHandlerAttribute._attributes = new Dictionary<AbilityModel.eInputMode, InputHandlerAttribute>();
		InputHandlerAttribute._attributes[AbilityModel.eInputMode.None] = new InputHandlerAttribute(null, AbilityModel.eInputMode.None);
		Assembly assembly = Assembly.GetAssembly(typeof(IPlayerInputHandler));
		foreach (Type type in assembly.GetTypes())
		{
			object[] customAttributes = type.GetCustomAttributes(typeof(InputHandlerAttribute), false);
			if (customAttributes.Length > 0)
			{
				InputHandlerAttribute inputHandlerAttribute = customAttributes[0] as InputHandlerAttribute;
				InputHandlerAttribute._attributes.Add(inputHandlerAttribute.InputMode, inputHandlerAttribute);
			}
		}
	}

	// Token: 0x04002FE5 RID: 12261
	private static Dictionary<AbilityModel.eInputMode, InputHandlerAttribute> _attributes;
}
