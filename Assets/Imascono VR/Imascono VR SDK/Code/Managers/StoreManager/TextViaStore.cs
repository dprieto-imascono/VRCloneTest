
using TMPro;
using UnityEngine;

namespace ImasconoVR
{

    public class TextViaStore : MonoBehaviour
    {

        public string idText;

        private void Start()
        {

            if (Store.Instance.isFullyLoaded)
            {
                AskStore();
            }
            else
            {
                Store.Instance.OnStoreLoad += AskStore;
            }
        }

        // Start is called before the first frame update
        void AskStore()
        {
            Store.Instance.OnStoreLoad -= AskStore;
            string text = Store.Instance.GetText(idText.Trim());

            GetComponent<TextMeshProUGUI>().text = text.Replace("/n", "\n"); ;
        }
    }
}