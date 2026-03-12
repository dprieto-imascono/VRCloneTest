
using System.Collections.Generic;
using UnityEngine;

namespace ImasconoVR
{
    public class CleanManagers : MonoBehaviour
    {
        public static CleanManagers instance;
        public List<string> managersToRemove;

        public bool ended = false;
        private void Awake()
        {
            instance = this;

            foreach (var gameObj in FindObjectsOfType(typeof(GameObject)) as GameObject[])
            {
                if (gameObj.transform.parent == transform) continue;
                if (managersToRemove.FindIndex(0, (name) => { return gameObj.name == name; }) > 0)
                {
                    Destroy(gameObj);
                }
            }

            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                print(transform.GetChild(i).name);

                Transform manger = transform.GetChild(i);

                manger.parent = null;
                DontDestroyOnLoad(manger.gameObject);
            }
            print("Ended");

            ended = true;
        }
    }
}