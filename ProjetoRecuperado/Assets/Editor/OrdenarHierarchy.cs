
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class OrdenarHierarchy
{
    [MenuItem("Tools/Ordenar Hierarchy A-Z")]
    public static void Ordenar()
    {
        Transform[] objetos = Selection.transforms;

        if (objetos.Length != 1)
        {
            Debug.LogWarning(
                "Selecione um objeto pai na Hierarchy."
            );
            return;
        }

        Transform pai = objetos[0];


//
        var filhos = new System.Collections.Generic.List<Transform>();

        foreach (Transform filho in pai)
        {
            filhos.Add(filho);
        }

        filhos.Sort((a, b) =>
            string.Compare(
                a.name,
                b.name,
                System.StringComparison.OrdinalIgnoreCase
            )
        );

        Undo.RegisterFullObjectHierarchyUndo(
            pai.gameObject,
            "Ordenar Hierarchy"
        );

        for (int i = 0; i < filhos.Count; i++)
        {
            filhos[i].SetSiblingIndex(i);
        }

        EditorSceneManager.MarkSceneDirty(
            pai.gameObject.scene
        );

        Debug.Log("Objetos organizados em ordem alfabetica!");
    }
}
