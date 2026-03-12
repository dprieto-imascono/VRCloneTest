
using System;
using TMPro;
using UnityEngine;

namespace ImasconoVR
{
    public class TextViaStore : MonoBehaviour
    {
        public string idText;

        private void OnEnable()
        {
            if (String.IsNullOrEmpty(idText)) return;

            if (Store.Instance.isFullyLoaded)
            {
                AskStore();
            }
            else
            {
                Store.Instance.OnChangeLanguage += ()=>{Debug.Log("Change language");};
                Store.Instance.OnStoreLoad += AskStore;
            }
        }

        // Start is called before the first frame update
        void AskStore()
        {
            Store.Instance.OnStoreLoad -= AskStore;
            string text = Store.Instance.GetText(idText.Trim());

            if (String.IsNullOrEmpty(text))
            {
                Debug.LogWarning($"[VR SDK] TextViaStore: The text with id {idText} is empty");
                return;
            }
            
            try
            {
                GetComponent<TextMeshProUGUI>().text = text.Replace("/n", "\n"); ;
            }
            catch (Exception)
            {
                Debug.LogWarning("[VR SDK] TextViaStore: The component TextMeshPro cannot be found");
            }
        }

        private void OnDisable()
        {
            Store.Instance.OnStoreLoad -= AskStore;
            Store.Instance.OnChangeLanguage -= AskStore;

        }
    }
}