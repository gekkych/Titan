using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Code.Core
{
    public class SceneLoader : MonoBehaviour
    {
        public void LoadScene<T>(string sceneName, T locator) where T : ILocator
        {
            StartCoroutine(LoadSceneCoroutine(sceneName, locator));
        }

        private IEnumerator LoadSceneCoroutine<T>(string sceneName, T locator) where T : ILocator
        {
            var op = SceneManager.LoadSceneAsync(sceneName);
            yield return op;
            
            var init = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);

            foreach (var s in init)
            {
                if (s is ILocatorInit<T> initializable)
                {
                    initializable.Initialize(locator);
                }
            }
        }
    }
}