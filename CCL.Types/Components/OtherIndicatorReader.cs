using CCL.Types.Proxies.Indicators;
using UnityEngine;

namespace CCL.Types.Components
{
    [AddComponentMenu("CCL/Components/Other Indicator Reader")]
    public class OtherIndicatorReader : MonoBehaviour
    {
        [Tooltip("The other indicator to copy from")]
        public IndicatorProxy sourceIndicator;
    }
}
