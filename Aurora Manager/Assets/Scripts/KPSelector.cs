using System;
using TMPro;
using UnityEngine;
using CoordinateSharp;
using CoordinateSharp.Magnetic;
using UnityEditor.ShaderGraph.Internal;

public class KPSelector : MonoBehaviour
{
    public float minLatitude = 40;
    public float maxLatitude = 70;
    private SphereCollider sphereCollider;
    [SerializeField]
    private TextMeshProUGUI KPText;

    private Vector2 magneticNorth = new Vector2(85.7f, 138.6f);
    private DateTime date = new DateTime(2026, 12, 4);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sphereCollider = GetComponent<SphereCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Vector2 LatFromVector3(Vector3 position, float sphereRadius)
    {
        float lat = (float)Math.Acos(position.y / sphereRadius) - (Mathf.Deg2Rad*90); //theta
        float lon = (float)Math.Atan(position.x / position.z) - (Mathf.Deg2Rad * 8); //phi
        return new Vector2(Mathf.Rad2Deg*lat*-1f, (Mathf.Rad2Deg * lon));
    }

    private void OnMouseDown()
    {
        var ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        RaycastHit hit = new RaycastHit();

        if (Physics.Raycast(ray, out hit))
        {

            float lat = LatFromVector3(hit.point, sphereCollider.radius).x;
            
            Coordinate c = new Coordinate(LatFromVector3(hit.point, sphereCollider.radius).x , LatFromVector3(hit.point, sphereCollider.radius).y,date);
            Magnetic m = c.GetMagnetic(DataModel.WMM2025);
            float magneticLat = (float)(Math.Atan(Math.Tan(m.MagneticFieldElements.Inclination*Mathf.Deg2Rad) / 2)*Mathf.Rad2Deg)-1.8f;
            magneticLat = Mathf.Abs(magneticLat);

            float KPvalue;
            if(magneticLat > maxLatitude)
            {
                KPvalue = 0;
            }
            else if (magneticLat > minLatitude + 24)
            {
                KPvalue = 1;
            }
            else if (magneticLat > minLatitude + 21)
            {
                KPvalue = 2;
            }
            else if (magneticLat > minLatitude + 18)
            {
                KPvalue = 3;
            }
            else if (magneticLat > minLatitude + 15)
            {
                KPvalue = 4;
            }
            else if (magneticLat > minLatitude + 12)    
            {
                KPvalue = 5;
            }
            else if (magneticLat > minLatitude + 19)
            {
                KPvalue = 6;
            }
            else if (magneticLat > minLatitude + 6)
            {
                KPvalue = 7;
            }
            else if (magneticLat > minLatitude + 3)
            {
                KPvalue = 8;
            }
            else if (magneticLat > minLatitude)
            {
                KPvalue = 9;
            }
            else
            {
                KPvalue = 0;
            }
            Debug.Log(c);
            Debug.Log(magneticLat);

            KPText.text = (KPvalue > 0 ? "KP Required: " + KPvalue: "Aurora unlikely to be seen");        
       


        }
    }

    public float map(float OldMin, float OldMax, float NewMin, float NewMax, float OldValue)
    {

        float OldRange = (OldMax - OldMin);
        float NewRange = (NewMax - NewMin);
        float NewValue = (((OldValue - OldMin) * NewRange) / OldRange) + NewMin;

        return (NewValue);
    }


}
