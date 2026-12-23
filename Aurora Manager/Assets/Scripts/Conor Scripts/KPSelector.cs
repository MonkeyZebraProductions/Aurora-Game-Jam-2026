using System;
using TMPro;
using UnityEngine;
using CoordinateSharp;
using CoordinateSharp.Magnetic;
using Map;

public class KPSelector : MonoBehaviour
{
    public float minNorthLatitude = 40;
    public float maxNorthLatitude = 70;
    //public float minSouthLatitude = 40;
    //public float maxSouthLatitude = 70;
    private SphereCollider sphereCollider;
    [SerializeField]
    private TextMeshProUGUI KPText;

    [SerializeField]
    private Transform marker;

    private DateTime date = new DateTime(2026, 12, 4);

    [SerializeField]
    private Camera hitCamera;

    [SerializeField]
    private bool _carrignton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sphereCollider = GetComponent<SphereCollider>();
    }

    public Vector2 LatFromVector3(Vector3 position, float sphereRadius)
    {
        float lat = (float)Math.Acos(position.y / sphereRadius) - (Mathf.Deg2Rad*90); //theta
        float lon = (float)Math.Atan(position.x / position.z); //phi
        return new Vector2(Mathf.Rad2Deg*lat*-1f, (Mathf.Rad2Deg * lon));
    }

    private void OnMouseDown()
    {
        GetKPMouse(Input.mousePosition);
    }

    private void Update()
    {
        GetKPMarker();
    }

    public void GetKPMarker()
    {
        Ray ray = new Ray(marker.position, marker.forward);
        Debug.DrawRay(marker.position, marker.forward);
        GetKP(ray);
    }

    public void GetKPMouse(Vector3 relativeposition)
    {
        var ray = hitCamera.ScreenPointToRay(relativeposition);

        GetKP(ray);
    }

    private void GetKP(Ray ray)
    {
        RaycastHit hit = new RaycastHit();

        if (Physics.Raycast(ray, out hit))
        {
            //if (marker != null) marker.position = hit.point;
            float lat = LatFromVector3(hit.point, sphereCollider.radius).x;

            Coordinate c = new Coordinate(LatFromVector3(hit.point, sphereCollider.radius).x, LatFromVector3(hit.point, sphereCollider.radius).y, date);
            Magnetic m = c.GetMagnetic(DataModel.WMM2025);
            //float magneticLat = (float)(Math.Atan(Math.Tan(m.MagneticFieldElements.Inclination * Mathf.Deg2Rad) / 2) * Mathf.Rad2Deg) - 1.8f;
            //magneticLat = Mathf.Abs(magneticLat);
            double magneticInc = m.MagneticFieldElements.Inclination;
            float KPvalue;
            if (magneticInc < maxNorthLatitude && magneticInc > minNorthLatitude)
            {
                KPvalue = MapClass.map(maxNorthLatitude + 2, minNorthLatitude, 0, 9, (float)magneticInc);
            }
            else
            {
                KPvalue = (_carrignton && magneticInc > minNorthLatitude - 15 ? 10 : 0);

            }
            //Debug.Log(c);
            //Debug.Log(magneticInc);

            KPText.text = (KPvalue == 10 ? "Carrignton Reach!":(KPvalue > 0 ? "KP Required: " + String.Format("{0:0.##}", KPvalue) : "Aurora unlikely to be seen"));
        }
    }

}
