using UnityEngine;

public static class GameObjectFinder
{
    //This is used to find inactive GameObjects in the scene by name.
    public static GameObject FindInactive(string name)
    {
        var roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();

        foreach (var root in roots)
        {
            GameObject found = FindInChildrenRecursive(root.transform, name);
            if (found != null)
                return found;
        }
        return null;
    }

    private static GameObject FindInChildrenRecursive(Transform parent, string name)
    {
        if (parent.name == name)
            return parent.gameObject;

        foreach (Transform child in parent)
        {
            GameObject found = FindInChildrenRecursive(child, name);
            if (found != null)
                return found;
        }
        return null;
    }
}
