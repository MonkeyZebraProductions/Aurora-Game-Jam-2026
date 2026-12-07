using UnityEngine;

public class PumpController : MonoBehaviour
{
    [SerializeField] private SunController sunController;
    [SerializeField] private float energyPerClick = 1f;

    private void OnMouseDown()
    {
        if (sunController != null)
            sunController.AddEnergy(energyPerClick);
    }
}