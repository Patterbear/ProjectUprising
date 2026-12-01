using System;

// Token: 0x02000244 RID: 580
public class CharacterStateHandlerAttribute : Attribute
{
	// Token: 0x06001317 RID: 4887 RVA: 0x0008FDAC File Offset: 0x0008DFAC
	public CharacterStateHandlerAttribute(eCharacterState stateToHandle)
	{
		this.handledState = stateToHandle;
	}

	// Token: 0x04001021 RID: 4129
	public eCharacterState handledState;
}
