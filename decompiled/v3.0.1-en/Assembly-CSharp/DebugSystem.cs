using System;
using UnityEngine;

// Token: 0x0200039A RID: 922
public class DebugSystem
{
	// Token: 0x06002052 RID: 8274 RVA: 0x000CF060 File Offset: 0x000CD260
	public static void Log(IDebuggable system, object message, LogType importance = LogType.Log)
	{
	}

	// Token: 0x06002053 RID: 8275 RVA: 0x000CF064 File Offset: 0x000CD264
	public static void Log(string message, string systemName, LogType importance = LogType.Log)
	{
	}

	// Token: 0x06002054 RID: 8276 RVA: 0x000CF068 File Offset: 0x000CD268
	public static void Log(object message, LogType importance = LogType.Log)
	{
	}

	// Token: 0x06002055 RID: 8277 RVA: 0x000CF06C File Offset: 0x000CD26C
	public static void LogWarning(string message)
	{
	}

	// Token: 0x06002056 RID: 8278 RVA: 0x000CF070 File Offset: 0x000CD270
	public static void LogWarning(string message, params object[] args)
	{
	}

	// Token: 0x06002057 RID: 8279 RVA: 0x000CF074 File Offset: 0x000CD274
	public static void LogError(string message)
	{
	}

	// Token: 0x06002058 RID: 8280 RVA: 0x000CF078 File Offset: 0x000CD278
	public static void LogError(string message, params object[] args)
	{
	}

	// Token: 0x06002059 RID: 8281 RVA: 0x000CF07C File Offset: 0x000CD27C
	public static void LogException(string message)
	{
	}

	// Token: 0x0600205A RID: 8282 RVA: 0x000CF080 File Offset: 0x000CD280
	public static void LogException(string message, params object[] args)
	{
	}
}
