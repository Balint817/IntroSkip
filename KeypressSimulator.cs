using HarmonyLib;
using MelonLoader;
using System;
using System.Collections;
using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace IntroSkip
{
    static class KeypressSimulator
    {
        internal static Il2CppSystem.Int32 BoxToInt(this int n)
        {
            return new Il2CppSystem.Int32()
            {
                m_value = n
            };
        }
        internal unsafe static Il2CppSystem.Int32 BoxToInt(this float n)
        {
            return (*(int*)&n).BoxToInt();
        }

        internal unsafe static void SimulateSetInputValue(Keyboard keyboard, float inputValue)
        {
            var nativeArray = StateEvent.From(keyboard, out InputEventPtr eventPtr, Allocator.Persistent);

            float currentInputValue = (keyboard.qKey).ReadValue();
            if (currentInputValue != inputValue && eventPtr.valid)
            {
                //Didn't use "InputControlExtensions.WriteValueIntoEvent" here due to generic ValueType limitations (ExecutionEngineException AOT code not generated)
                //Also couldn't use pointer-based alternatives because IL2CPP tries to... construct... a pointer..... what?
                InputControlExtensions.WriteValueFromObjectIntoEvent(keyboard.qKey, eventPtr, inputValue.BoxToInt().BoxIl2CppObject());
                InputSystem.QueueEvent(eventPtr);
            }
        }

        internal static IEnumerator SimulateShortPressInput(Keyboard keyboard)
        {
            SimulateSetInputValue(keyboard, 1);

            yield return null;
            yield return null;

            SimulateSetInputValue(keyboard, 0);

            yield return null;
            yield return null;
        }
    }
}