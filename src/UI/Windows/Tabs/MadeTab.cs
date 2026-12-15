using UnityEngine;

namespace MalumMenu;

public class MadeTab : ITab
{
    public string name => "制作";
    public Texture2D icon => Assets.TabIcons.Made;

    public void Draw()
    {
        GUILayout.BeginVertical(GUILayout.Width(MenuUI.windowWidth * 0.425f));

        DrawGeneral();

        GUILayout.EndVertical();
    }

    private void DrawGeneral()
    {
        GUILayout.Label("注：此界面只有汉化版有", GUIStylePreset.TabSubtitle);
        
        GUILayout.Label(" ", GUIStylePreset.TabSubtitle);

        GUILayout.Label("如果发现有翻译问题，可以联系我", GUIStylePreset.TabSubtitle);

        GUILayout.Label("QQ：3631707068", GUIStylePreset.TabSubtitle);

        GUILayout.Label(" ", GUIStylePreset.TabSubtitle);

        GUILayout.Label("制作：scp222thj", GUIStylePreset.TabSubtitle);

        GUILayout.Label("翻译：小海蜇", GUIStylePreset.TabSubtitle);

    }
}
