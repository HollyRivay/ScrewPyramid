using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Utils
{
    public sealed class SceneLoader : MonoBehaviour
    {
        [Title("Settings")]
        [SerializeField] private bool loadOnStart;
        [SerializeField, ShowIf(nameof(loadOnStart))] private string sceneStartLoadName = "Menu";
        
        private void Start()
        {
            if (loadOnStart)
                LoadScene(sceneStartLoadName);
        }

        public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }

        public void Restart()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}