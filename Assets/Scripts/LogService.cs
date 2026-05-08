using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VendingMachine
{
    public class LogService : MonoBehaviour
    {
        [SerializeField] private RectTransform content;
        [SerializeField] private GameObject logPrefab;
        [SerializeField] private ScrollRect scrollRect;

        public void Log(string message)
        {
            Log("INFO", message);
        }

        public void Log(string tag, string message)
        {
            if (logPrefab == null || content == null) return;

            string formatted = $"[{DateTime.Now:HH:mm:ss}][{tag}]\n{message}";

            GameObject go = Instantiate(logPrefab, content);
            TMP_Text text = go.GetComponentInChildren<TMP_Text>();
            if (text != null) text.text = formatted;

            go.transform.SetAsLastSibling();
            StartCoroutine(ScrollToBottomNextFrame());
        }

        private IEnumerator ScrollToBottomNextFrame()
        {
            yield return null;
            if (scrollRect != null) scrollRect.verticalNormalizedPosition = 0f;
        }
    }
}
