using UnityEngine;
using Map;

public class MonitorToCameraMap : MonoBehaviour
{
    private KPSelector kPSelector;
    [SerializeField]
    private Camera MonitorCamera;
    [SerializeField]
    private Vector2 minCameraBounds;
    [SerializeField]
    private Vector2 maxCameraBounds;
    [SerializeField]
    private float xOffset = 200f;
    [SerializeField]
    private float yOffset = 50f;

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
            Debug.Log(hit.point);
            float newX = MapClass.map(minCameraBounds.x,maxCameraBounds.x,0,Screen.width,hit.point.x);
            float newY = MapClass.map(maxCameraBounds.y, minCameraBounds.y, 0, Screen.height, hit.point.y);
            kPSelector.GetKP(new Vector3(newX-(xOffset* screenWidthMultiplier), newY-(yOffset*screenHeightMultiplier)));
            clickSfx.Play();
        }
    }
}
