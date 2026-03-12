using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace ImasconoVR
{

    public class VRUtils : MonoBehaviour
    {
        private static VRUtils instance;

        void Awake()
        {
            if (instance != null)
            {
                DestroyImmediate(gameObject);
                return;
            }

            instance = this;
        }

        /// <summary>
        /// Check if an object is being grabbed
        /// </summary>
        /// <param name="obj">The grabbable object you want to check</param>
        /// <returns>True if being grabbed, false if not</returns>
        public static bool CheckInHands(Grabbable obj)
        {
            if (HandsManager.instance == null || HandsManager.instance.leftHand == null || HandsManager.instance.rightHand == null)
            {
                return false;
            }

            return HandsManager.instance.leftHand.isObjectGrabbed(obj) || HandsManager.instance.rightHand.isObjectGrabbed(obj);
        }

        public enum Hands { Left, Right, Both }
        /// <summary>
        /// Change the color of the hands
        /// </summary>
        /// <param name="baseColor">The color the hands will be</param>
        /// <param name="hands"> Which hands will be affected</param>
        public static void ChangeColorOfHands(Color baseColor, Hands hands = Hands.Both)
        {
            if (HandsManager.instance == null || HandsManager.instance.leftHand == null || HandsManager.instance.rightHand == null)
            {
                return;
            }


            if (hands == Hands.Left || hands == Hands.Both)
            {
                HandsManager.instance.leftHand.ChangeColorOfHand(baseColor, baseColor);
            }

            if (hands == Hands.Right || hands == Hands.Both)
            {
                HandsManager.instance.rightHand.ChangeColorOfHand(baseColor, baseColor);
            }
        }
        /// <summary>
        /// Change the color of the hands
        /// </summary>
        /// <param name="baseColor">The color the inner part will be</param>
        /// <param name="outerColor">The color the outer part will be</param>
        /// <param name="hands">Which hands will be affected</param>
        public static void ChangeColorOfHands(Color baseColor, Color outerColor, Hands hands = Hands.Both)
        {
            if (HandsManager.instance == null || HandsManager.instance.leftHand == null || HandsManager.instance.rightHand == null)
            {
                return;
            }

            if (hands == Hands.Left || hands == Hands.Both)
            {
                HandsManager.instance.leftHand.ChangeColorOfHand(baseColor, outerColor);
            }

            if (hands == Hands.Right || hands == Hands.Both)
            {
                HandsManager.instance.rightHand.ChangeColorOfHand(baseColor, outerColor);
            }
        }

        public static void ResetColorOfHands(Hands hands = Hands.Both)
        {
            if (HandsManager.instance == null || HandsManager.instance.leftHand == null || HandsManager.instance.rightHand == null)
            {
                return;
            }

            if (hands == Hands.Left || hands == Hands.Both)
            {
                HandsManager.instance.leftHand.ResetChangeColorOfHand();
            }

            if (hands == Hands.Right || hands == Hands.Both)
            {
                HandsManager.instance.rightHand.ResetChangeColorOfHand();
            }
        }

        /// <summary>
        /// Checkkk if an object is being grabbed
        /// </summary>
        /// <param name="obj">The grabbable object you want to check</param>
        /// <param name="hand">The hand which is grabbing the object</param>
        /// <returns>True if being grabbed, false if not</returns>
        public static bool CheckInHands(Grabbable obj, out HandController hand)
        {
            hand = null;

            if (HandsManager.instance == null || HandsManager.instance.leftHand == null || HandsManager.instance.rightHand == null)
            {
                return false;
            }

            bool beingGrabbed = HandsManager.instance.leftHand.isObjectGrabbed(obj) || HandsManager.instance.rightHand.isObjectGrabbed(obj);

            if (beingGrabbed)
                hand = HandsManager.instance.leftHand.isObjectGrabbed(obj) ? HandsManager.instance.leftHand : HandsManager.instance.rightHand;

            return beingGrabbed;
        }

        /// <summary>
        /// Get the minimum distance from the player hands to an object
        /// and the hand that is closest
        /// </summary>
        /// <param name="obj">The object to compare with</param>
        /// <param name="hand">Returns the hand closer to the object</param>
        /// <returns>The distance to the object</returns>
        public static float MinDistanceToObject(Transform obj, out HandController hand)
        {
            hand = null;

            if (HandsManager.instance == null || HandsManager.instance.leftHand == null || HandsManager.instance.rightHand == null)
            {
                return -1;
            }

            float leftDistance = Vector3.Distance(HandsManager.instance.leftHand.attachablePoint.transform.position, obj.position);
            float rightDistance = Vector3.Distance(HandsManager.instance.rightHand.attachablePoint.transform.position, obj.position);

            if (leftDistance < rightDistance)
            {
                hand = HandsManager.instance.leftHand;
                return leftDistance;
            }
            else
            {
                hand = HandsManager.instance.rightHand;
                return rightDistance;
            }
        }

        /// <summary>
        /// Get the minimum distance from the player hands to an object
        /// and the hand that is closest
        /// </summary>
        /// <param name="obj">The object to compare with</param>
        /// <param name="hand">Returns the hand closer to the object</param>
        /// <returns>The distance to the object</returns>
        public static float MinDistanceToObject(Vector3 obj, out HandController hand)
        {
            hand = null;

            if (HandsManager.instance == null || HandsManager.instance.leftHand == null || HandsManager.instance.rightHand == null)
            {
                return -1;
            }

            float leftDistance = Vector3.Distance(HandsManager.instance.leftHand.attachablePoint.transform.position, obj);
            float rightDistance = Vector3.Distance(HandsManager.instance.rightHand.attachablePoint.transform.position, obj);

            if (leftDistance < rightDistance)
            {
                hand = HandsManager.instance.leftHand;
                return leftDistance;
            }
            else
            {
                hand = HandsManager.instance.rightHand;
                return rightDistance;
            }
        }
     
        public static float DistanceToPlayer(Vector3 position)
        {
            return CalculateDistanceToPlayerFlattened(position);
        }

        public static float DistanceToPlayer(Grabbable grabbable)
        {
            return CalculateDistanceToPlayerFlattened(grabbable.transform.position);
        }
        
        public static float DistanceToPlayer(Transform position)
        {
            return CalculateDistanceToPlayerFlattened(position.position);
        }

        public static float DistanceToPlayer(GameObject obj)
        {
            return CalculateDistanceToPlayerFlattened(obj.transform.position);
        }

        /// <summary>
        /// Get the distance between both hands
        /// </summary>
        /// <returns></returns>
        public static float DistanceBetweenHands()
        {
            return Vector3.Distance(HandsManager.instance.leftHand.attachablePoint.transform.position, HandsManager.instance.rightHand.attachablePoint.transform.position);
        }
        static float CalculateDistanceToPlayerFlattened(Vector3 position)
        {
            Vector3 flatPosition = position;
            flatPosition.y = Camera.main.transform.position.y;

            return Vector3.Distance(flatPosition, Camera.main.transform.position);
        }

        /// <summary>
        /// Set the camera to certain position and direction
        /// </summary>
        /// <param name="desiredPosition">The new position for the camera</param>
        /// <param name="adaptHeight">If true, the camera height will be set to the desiredPosition height </param>
        /// <param name="changeOrientation">If true, the camera direction will be changed to look the forward of desiredPositon</param>
        public static void SetCameraToPosition(Transform desiredPosition, bool adaptHeight, bool changeOrientation)
        {
            //TODO: Check if it works for both meta and pico
            Transform xrOrigin = Camera.main.transform.parent.parent;

            if (changeOrientation)
            {
                Vector3 cameraFlatten = Camera.main.transform.forward;
                cameraFlatten.y = 0;
                cameraFlatten.Normalize();

                // Calcula la diferencia entre los vectores .forward
                Quaternion targetRotation = Quaternion.LookRotation(desiredPosition.forward, Vector3.up);

                // Aplica la diferencia al objeto xrOrigin
                xrOrigin.rotation = targetRotation;
            }

            Vector3 change = desiredPosition.position - Camera.main.transform.position;

            if (!adaptHeight)
            {
                change.y = 0;
            }

            xrOrigin.position += change;
        }

        /// Hands can display Ray 
        public static void SetDisplayRay(bool status)
        {
            HandsManager.instance.leftHand.canDisplayRay = status;
            HandsManager.instance.rightHand.canDisplayRay = status;
        }

        /// <summary>
        /// Controls the visibility of the model
        /// </summary>
        /// <param name="status"> Will the hand be visible </param>
        /// <param name="hands"> Which hand will be affected </param>
        public static void HideHands(bool status, Hands hands = Hands.Both)
        {
            if (hands == Hands.Left || hands == Hands.Both)
            {
                HandsManager.instance.leftHand.ControlVisibility(status);
            }
            if (hands == Hands.Right || hands == Hands.Both)
            {
                HandsManager.instance.rightHand.ControlVisibility(status);
            }
        }

        public static Coroutine WaitForSeconds(Action action, float secs)
        {
            return instance.StartCoroutine(WaitForSeconds_Coroutine(action, secs));
        }

        public static IEnumerator WaitForSeconds_Coroutine(Action action, float seconds)
        {
            yield return new WaitForSeconds(seconds);

            action();
        }
    }

    public static class VRUtilsExtensions
    {
        public static void Appear(this GameObject panel, Action onEnd = null, float duration = 1)
        {
            if (panel == null) return;

            panel.transform.Appear(onEnd, duration);
        }

        public static void Disappear(this GameObject panel, Action onEnd = null, float duration = 1)
        {
            if (panel == null) return;

            panel.transform.Disappear(onEnd, duration);
        }

        /// <summary>
        /// Makes a panel appear with a scale animation
        /// </summary>
        /// <param name="panel"></param>
        /// <param name="onEnd"></param>
        /// <param name="duration"></param>
        public static void Appear(this Transform panel, Action onEnd = null, float duration = 1)
        {
            if (panel == null) return;
            Vector3 originalScale = panel.localScale;
            panel.localScale = Vector3.zero;
            panel.gameObject.SetActive(true);
            panel.DOScale(originalScale, duration).SetEase(Ease.OutBack).OnComplete(() =>
            {
                onEnd?.Invoke();
            });
        }

        /// <summary>
        /// Makes a panel disappear with a scale animation
        /// </summary>
        /// <param name="panel"></param>
        /// <param name="onEnd"></param>
        /// <param name="duration"></param>
        public static void Disappear(this Transform panel, Action onEnd = null, float duration = 1)
        {
            Vector3 originalScale = panel.localScale;
            if (panel == null) return;

            panel.DOScale(Vector3.zero, duration).SetEase(Ease.InBack).OnComplete(() =>
            {
                onEnd?.Invoke();
                panel.gameObject.SetActive(false);
                panel.localScale = originalScale;
            });
        }

        public static bool IsLeftHand(this HandController hand)
        {
            return HandsManager.instance.leftHand == hand;
        }

        public static bool IsRightHand(this HandController hand)
        {
            return HandsManager.instance.rightHand == hand;
        }
    }
}
