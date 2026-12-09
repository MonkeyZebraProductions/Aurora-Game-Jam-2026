using UnityEngine;
using UnityEngine.Events;

public class ControlDeskButtons : MonoBehaviour
{
    public UnityEvent OnButtonDown,OnButtonUp;
    private Animator animator;

    [SerializeField]
    private AudioSource buttonDownSource, buttonUpSource;

    private void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }
    private void OnMouseDown()
    {
        OnButtonDown.Invoke();
        if(animator != null ) animator.Play("PressedDown");
        if (buttonDownSource != null) buttonDownSource.Play();
    }

    private void OnMouseUp()
    {
        OnButtonUp.Invoke();
        if (animator != null) animator.Play("PressedUp");
        if (buttonUpSource != null) buttonUpSource.Play();
    }
}
