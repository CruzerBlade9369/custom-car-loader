using Newtonsoft.Json.Linq;
using UnityEngine;

namespace CCL.Importer.Components
{
    internal class OtherIndicatorReaderInternal : MonoBehaviour
    {
        public Indicator sourceIndicator;

        private Indicator targetIndicator;

        private void OnEnable()
        {
            targetIndicator = GetComponent<Indicator>();

            if (targetIndicator == null)
            {
                Debug.LogError("Can't find Indicator on " + gameObject.name + ". Ignoring init");
                return;
            }

            if (sourceIndicator == null)
            {
                Debug.LogError("Source indicator is missing on " + gameObject.name);
                return;
            }

            sourceIndicator.ValueChanged += CopyIndicatorValue;

            // Synchronize initial value
            CopyIndicatorValue(sourceIndicator.Value);
        }

        private void OnDisable()
        {
            if (sourceIndicator != null)
            {
                sourceIndicator.ValueChanged -= CopyIndicatorValue;
            }
        }

        private void CopyIndicatorValue(float value)
        {
            targetIndicator.Value = value;
        }
    }
}
