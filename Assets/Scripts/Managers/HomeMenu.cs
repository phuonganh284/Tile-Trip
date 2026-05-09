using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeMenu : MonoBehaviour
{
    public void StartLevel(int levelIndex)
    {
        GameData.SelectedLevel = levelIndex;
        SceneManager.LoadScene("GameplayScene");
    }
}