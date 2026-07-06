using UnityEngine;
using UnityEngine.SceneManagement;

public static class Bootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void OnRuntimeInitialize()
    {
        SceneManager.LoadScene("_Boot");
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static async void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "_Boot")
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;

            while (GameManager.Singleton == null)
            {
                await Awaitable.NextFrameAsync();
            }

            await GameManager.Singleton.LoadSelectionAsync();
        }
    }
}
