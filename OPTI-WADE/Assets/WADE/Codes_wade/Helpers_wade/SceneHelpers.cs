using System.Collections.Generic;
using System.IO;
using UnityEngine.SceneManagement;

namespace WADE.Codes_wade.Helpers_wade
{
    public static class SceneHelpers
    {
        public static string[] GetValidSceneNames()
        {
            int sceneCount = SceneManager.sceneCountInBuildSettings;
            var scenes = new string[sceneCount];
            for (int i = 0; i < sceneCount; i++)
                scenes[i] = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));
            return scenes;
        }

        public static Dictionary<string, int> GetSceneNameToBuildIndexMap()
        {
            int sceneCount = SceneManager.sceneCountInBuildSettings;
            Dictionary<string, int> result = new Dictionary<string, int>();
            for (int i = 0; i < sceneCount; i++)
                result.Add(Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i)), i);             
            return result;
        }
    }
}