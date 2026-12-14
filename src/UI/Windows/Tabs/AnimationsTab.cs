using UnityEngine;

namespace MalumMenu;

public class AnimationsTab : ITab
{
    public string name => "动画";
    public Texture2D icon => Assets.TabIcons.Animations;

    public void Draw()
    {
        GUILayout.BeginVertical(GUILayout.Width(MenuUI.windowWidth * 0.425f));

        DrawGeneral();

        GUILayout.Space(15);

        DrawClientSided();

        GUILayout.EndVertical();
    }

    private void DrawGeneral()
    {
        CheatToggles.animShields = GUILayout.Toggle(CheatToggles.animShields, " 护盾");

        CheatToggles.animAsteroids = GUILayout.Toggle(CheatToggles.animAsteroids, " 打陨石的");

        CheatToggles.animEmptyGarbage = GUILayout.Toggle(CheatToggles.animEmptyGarbage, " 垃圾站");

        CheatToggles.animMedScan = GUILayout.Toggle(CheatToggles.animMedScan, " 医疗室的扫描");

        CheatToggles.animCamsInUse = GUILayout.Toggle(CheatToggles.animCamsInUse, " 摄像头使用中");
        
        // CheatToggles.animPet = GUILayout.Toggle(CheatToggles.animPet, " 宠物");
    }

    private void DrawClientSided()
    {
        GUILayout.Label(" 客户端生效", GUIStylePreset.TabSubtitle);

        CheatToggles.moonWalk = GUILayout.Toggle(CheatToggles.moonWalk, " 太空步");
    }
}
