using UnityEngine;

public class LevelManager : MonoBehaviour
{
    void Start()
    {
        SaveSystem.SaveCurrentScene();
    }
}