#if UNITY_EDITOR
using System.Linq;
using GameEvents;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(GameEventBase), true)]
public class GameEventEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        var evt = (GameEventBase)target;
        var owners = evt.Debug_GetOwners() ?? System.Array.Empty<Object>();
        EditorGUILayout.Space(6);
        EditorGUILayout.LabelField("🔭 Listeners", EditorStyles.boldLabel);
        EditorGUILayout.LabelField($"Count: {owners.Count}");

        using (new EditorGUI.DisabledScope(true))
        {
            foreach (var o in owners.Where(x => x))
                EditorGUILayout.ObjectField(o.name, o, o.GetType(), true);
        }

        if (GUILayout.Button("Raise Dummy Once"))
        {
            evt.Editor_RaiseDummyOnce();
        }

        EditorGUILayout.HelpBox("可用“Raise Dummy Once”做快速派发测试。", MessageType.Info);
    }
}
#endif