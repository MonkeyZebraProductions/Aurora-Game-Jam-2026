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
    float xOffset = 200f;
    [SerializeField]
    float yOffset = 50f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        kPSelector = FindAnyObjectByType<KPSelector>();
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
            kPSelector.GetKP(new Vector3(newX-xOffset,newY-yOffset));
        }
    }
}
