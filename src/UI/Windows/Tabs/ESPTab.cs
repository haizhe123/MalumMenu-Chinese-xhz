using UnityEngine;

namespace MalumMenu;

public class ESPTab : ITab
{
    public string name => "ESP";
    public Texture2D icon => Assets.TabIcons.ESP;

    public void Draw()
    {
        GUILayout.BeginHorizontal();

        GUILayout.BeginVertical(GUILayout.Width(MenuUI.windowWidth * 0.425f));

        DrawGeneral();

        GUILayout.Space(15);

        DrawCamera();

        GUILayout.EndVertical();

        GUILayout.BeginVertical();

        DrawTracers();

        GUILayout.Space(15);

        DrawMinimap();

        GUILayout.EndVertical();

        GUILayout.EndHorizontal();
    }

    private void DrawGeneral()
    {
        CheatToggles.seePlayerInfo = GUILayout.Toggle(CheatToggles.seePlayerInfo, " 查看玩家信息");

        CheatToggles.seeRoles = GUILayout.Toggle(CheatToggles.seeRoles, " 身份可视");

        CheatToggles.seeGhosts = GUILayout.Toggle(CheatToggles.seeGhosts, " 鬼魂可视");

        CheatToggles.noShadows = GUILayout.Toggle(CheatToggles.noShadows, " 无阴影");

        CheatToggles.taskArrows = GUILayout.Toggle(CheatToggles.taskArrows, " 任务箭头");

        CheatToggles.revealVotes = GUILayout.Toggle(CheatToggles.revealVotes, " 显示投票结果");

        CheatToggles.seeLobbyInfo = GUILayout.Toggle(CheatToggles.seeLobbyInfo, " 查看大厅信息");
    }

    private void DrawCamera()
    {
        GUILayout.Label(" 相机", GUIStylePreset.TabSubtitle);

        CheatToggles.zoomOut = GUILayout.Toggle(CheatToggles.zoomOut, " 视角可自由缩放");

        CheatToggles.spectate = GUILayout.Toggle(CheatToggles.spectate, " 观战");

        CheatToggles.freecam = GUILayout.Toggle(CheatToggles.freecam, " 自由视角");
    }

    private void DrawTracers()
    {
        GUILayout.Label(" 追踪", GUIStylePreset.TabSubtitle);

        CheatToggles.tracersCrew = GUILayout.Toggle(CheatToggles.tracersCrew, " 船员");

        CheatToggles.tracersImps = GUILayout.Toggle(CheatToggles.tracersImps, " 伪装者");

        CheatToggles.tracersGhosts = GUILayout.Toggle(CheatToggles.tracersGhosts, " 灵魂");

        CheatToggles.tracersBodies = GUILayout.Toggle(CheatToggles.tracersBodies, " 尸体");

        CheatToggles.colorBasedTracers = GUILayout.Toggle(CheatToggles.colorBasedTracers, " 按颜色");

        CheatToggles.distanceBasedTracers = GUILayout.Toggle(CheatToggles.distanceBasedTracers, " 按距离");
    }

    private void DrawMinimap()
    {
        GUILayout.Label(" 小地图", GUIStylePreset.TabSubtitle);

        CheatToggles.mapCrew = GUILayout.Toggle(CheatToggles.mapCrew, " 船员");

        CheatToggles.mapImps = GUILayout.Toggle(CheatToggles.mapImps, " 伪装者");

        CheatToggles.mapGhosts = GUILayout.Toggle(CheatToggles.mapGhosts, " 灵魂");

        CheatToggles.colorBasedMap = GUILayout.Toggle(CheatToggles.colorBasedMap, " 按颜色");
    }
}
