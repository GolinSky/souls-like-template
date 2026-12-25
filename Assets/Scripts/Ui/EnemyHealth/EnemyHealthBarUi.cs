using SoulsLike.Ui.Base;
using UnityEngine;
using UnityEngine.UI;

namespace SoulsLike.Ui.EnemyHealth
{
    public sealed class EnemyHealthBarUi : MonoBehaviour
    {
        [SerializeField] private Image fillImage;
        [SerializeField] private Image trailingBufferBar;

        private readonly TrailingFill _fill = new();

        public RectTransform RectTransform => (RectTransform)transform;

        public void SetValue(float currentHealth, float maxHealth)
        {
            _fill.SetTarget(currentHealth, maxHealth);
        }

        public void ResetValue()
        {
            _fill.Reset();
            ApplyFill();
        }

        public void SetVisible(bool isVisible)
        {
            if (gameObject.activeSelf != isVisible)
            {
                gameObject.SetActive(isVisible);
            }
        }

        private void Update()
        {
            _fill.Tick(Time.deltaTime);
            ApplyFill();
        }

        private void ApplyFill()
        {
            fillImage.fillAmount = _fill.Current;
            trailingBufferBar.fillAmount = _fill.Trailing;
        }
    }
}
