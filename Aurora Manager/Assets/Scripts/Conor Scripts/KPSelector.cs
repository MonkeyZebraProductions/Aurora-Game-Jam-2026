using System;
using TMPro;
using UnityEngine;
using CoordinateSharp;
using CoordinateSharp.Magnetic;

public class KPSelector : MonoBehaviour
{
    public float minNorthLatitude = 40;
    public float maxNorthLatitude = 70;
    public float minSouthLatitude = 40;
    public float maxSouthLatitude = 70;
    private SphereCollider sphereCollider;
    [SerializeField]
    private TextMeshProUGUI KPText;

    [SerializeField]
    private Transform marker;

    private Vector2 magneticNorth = new Vector2(85.7f, 138.6f);
    private DateTime date = new DateTime(2026, 12, 4);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sphereCollider = GetComponent<SphereCollider>();
    }

    public Vector2 LatFromVector3(Vector3 position, float sphereRadius)
    {
        float lat = (float)Math.Acos(position.y / sphereRadius) - (Mathf.Deg2Rad*90); //theta
        float lon = (float)Math.Atan(position.x / position.z) - (Mathf.Deg2Rad * 8); //phi
        return new Vector2(Mathf.Rad2Deg*lat*-1f, (Mathf.Rad2Deg * lon));
    }

    private void OnMouseDown()
    {
        GetKP(Input.mousePosition);
    }

    public void GetKP(Vector3 relativeposition)
    {
        var ray = Camera.main.ScreenPointToRay(relativeposition);

        RaycastHit hit = new RaycastHit();

        if (Physics.Raycast(ray, out hit))
        {
            if(marker != null) marker.position = hit.point;
            float lat = LatFromVector3(hit.point, sphereCollider.radius).x;

            Coordinate c = new Coordinate(LatFromVector3(hit.point, sphereCollider.radius).x, LatFromVector3(hit.point, sphereCollider.radius).y, date);
            Magnetic m = c.GetMagnetic(DataModel.WMM2025);
            float magneticLat = (float)(Math.Atan(Math.Tan(m.MagneticFieldElements.Inclination * Mathf.Deg2Rad) / 2) * Mathf.Rad2Deg) - 1.8f;
            //magneticLat = Mathf.Abs(magneticLat);

            int KPvalue;
            if (magneticLat > 0)
            {
                if (magneticLat > maxNorthLatitude)
                {
                    KPvalue = 0;
                }
                else if (magneticLat > minNorthLatitude + 24)
                {
                    KPvalue = 1;
                }
                else if (magneticLat > minNorthLatitude + 21)
                {
                    KPvalue = 2;
                }
                else if (magneticLat > minNorthLatitude + 18)
                {
                    KPvalue = 3;
                }
                else if (magneticLat > minNorthLatitude + 15)
                {
                    KPvalue = 4;
                }
                else if (magneticLat > minNorthLatitude + 12)
                {
                    KPvalue = 5;
                }
                else if (magneticLat > minNorthLatitude + 19)
                {
                    KPvalue = 6;
                }
                else if (magneticLat > minNorthLatitude + 6)
                {
                    KPvalue = 7;
                }
                else if (magneticLat > minNorthLatitude + 3)
                {
                    KPvalue = 8;
                }
                else if (magneticLat > minNorthLatitude)
                {
                    KPvalue = 9;
                }
                else
                {
                    KPvalue = 0;
                }
            }
            else
            {
                KPvalue = 0;
            }
            Debug.Log(c);
            Debug.Log(magneticLat);

            KPText.text = (KPvalue > 0 ? "KP Required: " + KPvalue : "Aurora unlikely to be seen");
        }
    }

}
