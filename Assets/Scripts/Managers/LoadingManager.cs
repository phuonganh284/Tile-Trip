using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingManager : MonoBehaviour
{
    private async void Start()
    {
        await System.Threading.Tasks.Task.Yield();

        SceneManager.LoadScene("HomeScene");
    }
}