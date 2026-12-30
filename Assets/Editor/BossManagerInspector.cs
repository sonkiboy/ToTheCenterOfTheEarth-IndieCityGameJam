using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(BossManager))]
public class BossManagerInspector : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        BossManager bossManager = (BossManager)target;

        if (GUILayout.Button("Start Insect Queen"))
        {
            bossManager.StartBossFight(BossManager.Bosses.InsectQueen);
        }

        if (GUILayout.Button("Start King Viburnum"))
        {
            bossManager.StartBossFight(BossManager.Bosses.Viburnum);
        }

    }
}