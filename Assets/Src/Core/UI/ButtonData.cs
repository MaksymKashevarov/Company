namespace Src.Core.UI
{
    using TMPro;
    using UnityEngine;
    using UnityEngine.Events;
    using UnityEngine.UI;

    public class ButtonData : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _text;
        public void SetText(string text)
        {
            _text.text = text;
        }

        public void BindAction(UnityAction action)
        {
            GetComponent<Button>().onClick.AddListener(action);
        }
    }

}

