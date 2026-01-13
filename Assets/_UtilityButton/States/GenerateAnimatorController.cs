#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using System.Collections.Generic;

namespace GUI_Extensions
{
    public static class GenerateAnimatorController
    {
        public static AnimatorController CreateAnimatorControllerOSM(StatesAnimationTriggers triggers)
        {
            // Escolher local para salvar
            string path = EditorUtility.SaveFilePanelInProject(
                "Create Animator Controller OSM",
                "NewAnimatorController_OSM",
                "controller",
                "Choose where to save the Animator Controller"
            );

            if (string.IsNullOrEmpty(path))
                return null;

            // Criar controller
            AnimatorController controller =
                AnimatorController.CreateAnimatorControllerAtPath(path);

            var layer = controller.layers[0];
            var sm = layer.stateMachine;

            // LIMPA tudo para evitar lixo de recompilações
            sm.anyStateTransitions = new AnimatorStateTransition[0];
            sm.entryTransitions = new AnimatorTransition[0];

            foreach (var s in sm.states)
                sm.RemoveState(s.state);

            controller.parameters = new AnimatorControllerParameter[0];

            // Estados (nome do state, nome do parâmetro)
            var stateMap = new Dictionary<string, string>
            {
                { triggers.Normal,        "IsNormal" },
                { triggers.Highlighted,   "IsHighlighted" },
                { triggers.Pressed,       "IsPressed" },
                { triggers.RightPressed,  "IsRightPressed" },
                { triggers.MiddlePressed, "IsMiddlePressed" },
                { triggers.Selected,      "IsSelected" },
                { triggers.Disabled,      "IsDisabled" }
            };

            var createdStates = new Dictionary<string, AnimatorState>();

            // Criar parâmetros
            foreach (var pair in stateMap)
            {
                ValidateName(pair.Key);
                controller.AddParameter(pair.Value, AnimatorControllerParameterType.Trigger);
            }

            // Criar states + clips
            foreach (var pair in stateMap)
            {
                var state = sm.AddState(pair.Key);
                CreateAndSetClip(controller, state);
                createdStates.Add(pair.Key, state);
            }

            // Criar transições AnyState
            foreach (var pair in stateMap)
            {
                var state = createdStates[pair.Key];
                var transition = sm.AddAnyStateTransition(state);

                transition.hasExitTime = false;
                transition.duration = 0.25f;

                transition.AddCondition(
                    AnimatorConditionMode.If,
                    0,
                    pair.Value
                );
            }

            // Estado inicial
            sm.defaultState = createdStates[triggers.Normal];

            // Finalização segura
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"Animator Controller OSM criado com sucesso em:\n{path}");

            return controller;
        }

        static void CreateAndSetClip(AnimatorController controller, AnimatorState state)
        {
            AnimationClip clip = new AnimationClip
            {
                name = state.name
            };

            clip.frameRate = 60;

            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            AssetDatabase.AddObjectToAsset(clip, controller);
            state.motion = clip;
        }

        static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new System.Exception("Animator State name is empty or null.");

            if (name.Contains("/"))
                throw new System.Exception($"Invalid character '/' in state name: {name}");
        }
    }
#endif
}
