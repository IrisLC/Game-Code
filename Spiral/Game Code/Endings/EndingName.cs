using TMPro;
using UnityEngine;

public class EndingName : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI Text;
    [SerializeField] string GoodEndingName;
#if UNITY_EDITOR || DEMO_BUILD
    [SerializeField] string DemoEndingName;
#endif
    void Awake()
    {
        if (Text == null)
        {
            Text = GetComponent<TextMeshProUGUI>();
        }

        SetEndingName();
    }

    //TODO: Multiple endings
    void SetEndingName()
    {
#if DEMO_BUILD
        Text.SetText(DemoEndingName);
#else
        Text.SetText(GoodEndingName);
#endif

    }
}
