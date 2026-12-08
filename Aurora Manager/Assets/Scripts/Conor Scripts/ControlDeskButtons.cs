using UnityEngine;
using UnityEngine.Events;

public class ControlDeskButtons : MonoBehaviour
{
    public UnityEvent OnButtonDown,OnButtonUp;
    private Animator animator;

    private void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }
    private void OnMouseDown()
    {
        OnButtonDown.Invoke();
        if(animator != null ) animator.Play("PressedDown");
    }

    private void OnMouseUp()
    {
        OnButtonUp.Invoke();
        if (animator != null) animator.Play("PressedUp");
    }
}
