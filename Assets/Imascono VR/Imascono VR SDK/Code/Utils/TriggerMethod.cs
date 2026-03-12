using UnityEngine;

namespace ImasconoVR
{
    
    [CreateAssetMenu(fileName = "TriggerMethod", menuName = "TriggerMethod", order = 0)]
    public class TriggerMethod {

        public virtual bool CheckTrigger(Vector3 buttonPos)
        {
              return false;
        }
    }
}
