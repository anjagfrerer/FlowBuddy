using UnityEngine;
using UnityEngine.Events;

public class InfoButton : MonoBehaviour
{
    [SerializeField] UnityEvent onPress;

    public void OnInfoButtonPress()
    {
        onPress?.Invoke();
    }
}
