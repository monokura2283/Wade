using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using WADE.Codes.Core;
using WADE.Codes.Gameplay;
using WADE.Codes.Helpers;

namespace WADE.Codes.GameMrgs
{
    public class SceneMrg : MonoBehaviourSingleton<SceneMrg>
    {

        private Scene _rootScene;
        private int loadedCount = 0;
        private  HashSet<string> _validScenes = new HashSet<string>();
        public UnityEvent SceneLoaded = new UnityEvent();
       
        void Awake()
        {
            DontDestroyOnLoad(gameObject);
            _rootScene = SceneManager.GetActiveScene();
        }

        public void LoadStageAsync(BaseGameStage gameStage)
        {
            StartCoroutine(LoadSceneAsync(gameStage.SceneName));
        }
        
        
        // Update is called once per frame
        private IEnumerator LoadSceneAsync(string sceneName,bool unloadExisting =false)
        {
            
            if (unloadExisting)
            {
                var unloadTarget = SceneManager.GetActiveScene();
        
                if (unloadTarget != null) 
                {
                    var unload = SceneManager.UnloadSceneAsync(unloadTarget);
                    while (!unload.isDone) yield return null;            
                }
            }
            // The Application loads the Scene in the background at the same time as the current Scene.
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
       
            // Wait until the last operation fully loads to return anything
            while (!asyncLoad.isDone)
            {
                yield return null;
            }

            var newSceneReference = SceneManager.GetSceneByName(sceneName);
            SceneManager.SetActiveScene(newSceneReference);
            SceneLoaded?.Invoke();

            // // Get a reference to the root game object in the child scene and rename it
            //   InitializeScene(newSceneReference);
            //    var root = GameObject.Find("WadeGameMain");
            //    root.name = sceneName;
            //
            //    // Move it into your main scene
            //    SceneManager.MoveGameObjectToScene(root, _rootScene);
        }
    }
}
