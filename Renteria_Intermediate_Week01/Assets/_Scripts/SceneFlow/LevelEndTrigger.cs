using UnityEngine;

public class LevelEndTrigger : MonoBehaviour
{
    public SceneLoader sceneLoader;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            sceneLoader.LoadNextScene();
        }
    }
}
