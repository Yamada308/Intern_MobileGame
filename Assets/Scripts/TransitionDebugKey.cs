using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class TransitionDebugKey : MonoBehaviour
{
   [Serializable]
   public class Jump
    {
        public Key key = Key.J;
        public SceneId destination = SceneId.MainResultScene;
    }

    [SerializeField] List<Jump> jumps = new List<Jump> { new Jump() };

    [Header("ミニゲームのダミー結果(差別化する為)")]
    [SerializeField] int debugScore = 100;
    [SerializeField] bool debugIsClear = true;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    void Update()
    {
        var kb = Keyboard.current;
        if(kb == null) return;

        foreach (var Jump in jumps)
        {
            if (!kb[Jump.key].wasPressedThisFrame) continue;

            if(Jump.destination == SceneId.MiniResultScene)
            {
                MiniGameFinisher.Finish(debugScore, debugIsClear);
            }
            else
            {
                SceneFlow.LoadScene(Jump.destination);
            }
            return;
        }
    }
#endif
}