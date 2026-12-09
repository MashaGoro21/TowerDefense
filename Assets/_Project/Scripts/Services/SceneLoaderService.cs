using UnityEngine.SceneManagement;

namespace Services
{
    public class SceneLoaderService
    {
        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}