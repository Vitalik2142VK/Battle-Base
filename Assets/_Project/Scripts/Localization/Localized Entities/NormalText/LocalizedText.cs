using System;
using TMPro;
using UnityEngine;

namespace BattleBase.Localization
{
    [RequireComponent(typeof(TMP_Text))]
    public class LocalizedText : MonoBehaviour
    {
        [SerializeField] private LanguageTextsSet _texts;

        private TMP_Text _text;

        public bool IsShown => gameObject.activeSelf;

        public ILanguageTextsSet Texts => _texts;

        private void Awake()
        {
            if (TryGetComponent(out _text) == false)
                throw new NullReferenceException($"Object: {name}, NullComponent: {nameof(_text)}");
        }

        private void OnEnable()
        {
            YandexGameLanguageSystemAdapter.Changed += UpdateInfo;
            UpdateInfo();
        }

        private void OnDisable() =>
            YandexGameLanguageSystemAdapter.Changed -= UpdateInfo;

        public void SetTexts(ILanguageTextsSet texts)
        {
            if (texts == null)
                throw new ArgumentNullException(nameof(texts));

            _texts = new(texts);
            UpdateInfo();
        }

        public void Show() =>
            gameObject.SetActive(true);

        public void Hide() =>
            gameObject.SetActive(false);

        public void ClearText()
        {
            if (_text == null)
                Awake();

            _text.text = string.Empty;
        }

        private void UpdateInfo()
        {
            if (_text == null)
                Awake();

            TextLangParams langParams =
                _texts.GetByLanguage(YandexGameLanguageSystemAdapter.CurrentLanguage)
                ?? throw new ArgumentNullException($"{nameof(LocalizedText)} on {name} has no params for current language");

            _text.text = langParams.Text;
        }
    }
}