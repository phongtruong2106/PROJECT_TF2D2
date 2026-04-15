using System.Collections.Generic;
using UnityEngine;

public class PathManager : NewMonoBehaviour
{
    [SerializeField] private List<Path> paths = new();
    public Path GetRandomPath()
    {
        return paths[Random.Range(0, paths.Count)];
    }

    public Path GetPath(int index)
    {
        if (index < 0 || index >= paths.Count) return null;
        return paths[index];//
    }
}