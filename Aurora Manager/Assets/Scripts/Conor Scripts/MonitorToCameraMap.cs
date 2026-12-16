using UnityEngine;
using Map;
using TMPro;

public class MonitorToCameraMap : MonoBehaviour
{
    private KPSelector kPSelector;
    [SerializeField]
    private Camera MonitorCamera;
    [SerializeField]
    private Vector2 minCameraBounds ,webGLMinCameraBounds;
    [SerializeField]
    private Vector2 maxCameraBounds, webGLMaxCameraBounds;
    [SerializeField]
    private float xOffset = 200f;
    [SerializeField]
    private float yOffset = 50f;

    [SerializeField]
    private float webGLXOffset = 200f;
    [SerializeField]
    private float webGLYOffset = 50f;

    [SerializeField]
    private bool _webGL = false;

    private AudioSource clickSfx;
    private float screenWidthMultiplier,screenHeightMultiplier=1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        kPSelector = FindAnyObjectByType<KPSelector>();
        clickSfx = GetComponent<AudioSource>();
        screenWidthMultiplier = Screen.width / 1920;
        screenHeightMultiplier = Screen.height / 1080;
    }

    private void OnMouseDown()
    {
        var ray = MonitorCamera.ScreenPointToRay(Input.mousePosition);

        RaycastHit hit = new RaycastHit();
        if (Physics.Raycast(ray, out hit))
        {
            //Debug.Log(Input.mousePosition);
            float newX = MapClass.map((_webGL ? webGLMinCameraBounds.x:minCameraBounds.x), (_webGL ? webGLMaxCameraBounds.x : maxCameraBounds.x),0,Screen.width,hit.point.x);
            float newY = MapClass.map((_webGL ? webGLMaxCameraBounds.y : maxCameraBounds.y), (_webGL ? webGLMinCameraBounds.y : minCameraBounds.y), 0, Screen.height, hit.point.y);
            Debug.Log(hit.point + " + " + new Vector2(newX,newY));
            kPSelector.GetKPMouse(new Vector3(newX-(_webGL ? webGLXOffset: xOffset), newY- (_webGL ? webGLYOffset : yOffset)));
            clickSfx.Play();
        }
    }
}
