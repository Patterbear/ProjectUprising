using System;
using UnityEngine;

// Token: 0x02000732 RID: 1842
public class ServerController : IDebuggable
{
	// Token: 0x17000746 RID: 1862
	// (get) Token: 0x060035CF RID: 13775 RVA: 0x0012F744 File Offset: 0x0012D944
	public static ServerController Instance
	{
		get
		{
			ServerController._instance = (ServerController._instance ?? new ServerController());
			return ServerController._instance;
		}
	}

	// Token: 0x060035D0 RID: 13776 RVA: 0x0012F764 File Offset: 0x0012D964
	public void OnDebugGUI()
	{
	}

	// Token: 0x060035D1 RID: 13777 RVA: 0x0012F768 File Offset: 0x0012D968
	public void OnDrawDebug()
	{
	}

	// Token: 0x060035D2 RID: 13778 RVA: 0x0012F76C File Offset: 0x0012D96C
	public void OnDebugPanelGUI()
	{
		GUILayout.BeginVertical(new GUILayoutOption[0]);
		GUILayout.Space(10f);
		GUILayout.Label("Server: " + ServerController.CurrentServer.ToString(), new GUILayoutOption[0]);
		GUILayout.Label("URL: " + ServerController.ServerURL, new GUILayoutOption[0]);
		GUILayout.Space(5f);
		if (ServerController.CurrentServer == Server.Custom)
		{
			ServerController.CustomServerURL = GUILayout.TextField(ServerController.CustomServerURL, new GUILayoutOption[0]);
			GUILayout.Space(5f);
		}
		GUILayout.Label("Change Server: ", new GUILayoutOption[0]);
		foreach (object obj in Enum.GetValues(typeof(Server)))
		{
			Server server = (Server)((int)obj);
			if (server != ServerController.CurrentServer && GUILayout.Button(server.ToString(), new GUILayoutOption[0]))
			{
				this.ChangeToServer(server);
			}
		}
		GUILayout.EndVertical();
	}

	// Token: 0x060035D3 RID: 13779 RVA: 0x0012F8A8 File Offset: 0x0012DAA8
	public void ChangeToServer(Server server)
	{
		DebugSystem.LogWarning("Changing server to: " + server + ". Please restart client for it to take effect!");
		if (UIHierarchyHelper.Instance != null)
		{
			UIModalModel uimodalModel = new UIModalModel();
			uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
			uimodalModel.textTitle = "Server Changed";
			uimodalModel.textBody = "In order for the server change to take effect, please restart the client.";
			if (server == Server.Custom && string.IsNullOrEmpty(ServerController.CustomServerURL))
			{
				UIModalModel uimodalModel2 = uimodalModel;
				uimodalModel2.textBody += "\n\n Currently you have chosen Custom Server but the Custom Server URL is empty. Make sure to set one before restart!";
			}
			uimodalModel.hasTextBodyBeenPreLocalized = true;
			uimodalModel.hasTextTitleBeenPreLocalized = true;
			uimodalModel.CreateAndShow();
		}
		ServerController.CurrentServer = server;
	}

	// Token: 0x17000747 RID: 1863
	// (get) Token: 0x060035D4 RID: 13780 RVA: 0x0012F94C File Offset: 0x0012DB4C
	// (set) Token: 0x060035D5 RID: 13781 RVA: 0x0012F950 File Offset: 0x0012DB50
	public static Server CurrentServer
	{
		get
		{
			return Server.Production;
		}
		set
		{
			PlayerPrefs.SetString("_currentServer", value.ToString());
		}
	}

	// Token: 0x060035D6 RID: 13782 RVA: 0x0012F968 File Offset: 0x0012DB68
	private static string ServerToURL(Server server)
	{
		switch (server)
		{
		case Server.Develop:
			return "https://api.dev.swat.fusion.sparx.io";
		case Server.AppReview:
			return "https://api.swat-appreview.fusion.sparx.io";
		case Server.Production:
			return "https://swat.rpg.kabam.com";
		case Server.Staging:
			return "https://api.staging.swat.fusion.sparx.io";
		case Server.Hoth:
			return "https://api.hoth.swat.fusion.sparx.io";
		case Server.Local:
			return "https://localhost";
		case Server.Custom:
			return ServerController.CustomServerURL;
		case Server.BurninKonn:
			return "https://api.burninkonn.swat.fusion.sparx.io";
		case Server.SpiritRealm:
			return "https://api.spiritrealm.swat.fusion.sparx.io";
		}
		return ServerConstants.ServerURL;
	}

	// Token: 0x17000748 RID: 1864
	// (get) Token: 0x060035D7 RID: 13783 RVA: 0x0012F9E8 File Offset: 0x0012DBE8
	// (set) Token: 0x060035D8 RID: 13784 RVA: 0x0012FA20 File Offset: 0x0012DC20
	public static string CustomServerURL
	{
		get
		{
			if (!PlayerPrefs.HasKey("_customServer"))
			{
				DebugSystem.LogError("No custom server URL is set, switching to default!");
				return ServerController.ServerToURL(Server.Default);
			}
			return PlayerPrefs.GetString("_customServer");
		}
		set
		{
			PlayerPrefs.SetString("_customServer", value.ToString());
		}
	}

	// Token: 0x17000749 RID: 1865
	// (get) Token: 0x060035D9 RID: 13785 RVA: 0x0012FA34 File Offset: 0x0012DC34
	public static string AdminServerURL
	{
		get
		{
			string @string = PlayerPrefs.GetString("_lastServerConnectedTo");
			if (!string.IsNullOrEmpty(@string))
			{
				return @string + ":8090";
			}
			return null;
		}
	}

	// Token: 0x1700074A RID: 1866
	// (get) Token: 0x060035DA RID: 13786 RVA: 0x0012FA64 File Offset: 0x0012DC64
	public static string ServerURL
	{
		get
		{
			return ServerController.ServerToURL(ServerController.CurrentServer);
		}
	}

	// Token: 0x04003E96 RID: 16022
	private const string CustomURLKey = "_customServer";

	// Token: 0x04003E97 RID: 16023
	private const string ServerKey = "_currentServer";

	// Token: 0x04003E98 RID: 16024
	public const string LastServerConnectedToKey = "_lastServerConnectedTo";

	// Token: 0x04003E99 RID: 16025
	private static ServerController _instance;
}
