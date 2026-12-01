using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class SceneChanger : MonoBehaviour
{
    [SerializeField] private string sceneName;

    [SerializeField] private string triggerTag = "Player";


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(triggerTag)) LoadScene();
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag(triggerTag)) LoadScene();
    }

    private void LoadScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}
