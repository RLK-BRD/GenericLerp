using System.Collections;
using UnityEngine;

namespace RLKTools
{
    /// <summary>
    /// A generic class for performing a lerp overtime. Swap out the original value float to what is needed ( color, vector3, etc) and adjust the coroutine to match
    public class GenericLerp : MonoBehaviour
    {
        private float originalValue;
    
        /// <summary>
        /// The minimum value that the lerp will begin at
        /// </summary>
        public float minFloat = 0.0f;

        /// <summary>
        /// The maximum value that the lerp will reach
        /// </summary>
        private float maxFloat = 1.0f;

        /// <summary>
        /// Speed at which the lerp transition occurs
        /// </summary>
        public float duration = 0.2f;       

    
        private Coroutine cr; // Reference to the coroutine

        private bool isCoroutineRunning = false; // bool to track if the coroutine is running

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            //Set original value to what is needed if necessary
        }

        /// <summary>
        /// Manages the starting of the lerp coroutine
        /// </summary>        
        [ContextMenu("Start Generic Coroutine")]// This allows you to start the coroutine from the Unity editor for testing purposes
        public void StartGenericCoroutine()
        {
            if(!isCoroutineRunning)// Check if the coroutine is already running if not, begin the coroutine
            {
                isCoroutineRunning = true;
                cr = StartCoroutine(BeginCoroutine());
            }

            //If the coroutine is running, consider stopping and restarting if this is a necessary function
            /*else
            {
                StopCoroutine(cr);
                isCoroutineRunning = false;
                StartGenericCoroutine();
            }*/
        }

        /// <summary>
        /// Performs the lerp transition over time to the specified target value.
        /// </summary>
        
        private IEnumerator BeginCoroutine()
        {
            float currentValue = originalValue;
            float time = 0f;

            while (time < duration)
            {
                currentValue = Mathf.Lerp(minFloat, maxFloat, time / duration);// Adjust the value over time
                // Here you can apply the currentValue to whatever property you want to lerp (e.g., color, position, etc.)
                time += Time.deltaTime;
                yield return null;
            }

            currentValue = maxFloat; // ensure exact final value
            isCoroutineRunning = false; // mark coroutine as finished
        }
    }
}
