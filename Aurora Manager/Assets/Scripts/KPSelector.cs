using System;
using TMPro;
using UnityEngine;

public class KPSelector : MonoBehaviour
{
    public float minLatitude = 40;
    public float maxLatitude = 70;
    private SphereCollider sphereCollider;
    [SerializeField]
    private TextMeshProUGUI KPText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sphereCollider = GetComponent<SphereCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public float LatFromVector3(Vector3 position, float sphereRadius)
    {
        float lat = (float)Math.Acos(position.y / sphereRadius) - (Mathf.Deg2Rad*90); //theta
        //float mappedLat = map(0f, 3.15f, 180f, -180f, lat);
        return Mathf.Rad2Deg*lat*-1f;
    }

    private void OnMouseDown()
    {
        var ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        RaycastHit hit = new RaycastHit();

        if (Physics.Raycast(ray, out hit))
        {
            //Debug.Log(hit.point);

            float lat = LatFromVector3(hit.point, sphereCollider.radius);
            int KPvalue;
            if(lat > minLatitude + 33)
            {
                KPvalue = 1;
            }
            else if (lat > minLatitude + 30)
            {
                KPvalue= 2;
            }
            else if (lat > minLatitude + 27)
            {
                KPvalue = 3;
            }
            else if (lat > minLatitude + 24)
            {
                KPvalue = 4;
            }
            else if (lat > minLatitude + 20)
            {
                KPvalue = 5;
            }
            else if (lat > minLatitude + 15)
            {
                KPvalue = 6;
            }
            else if (lat > minLatitude + 10)
            {
                KPvalue = 7;
            }
            else if (lat > minLatitude + 5)
            {
                KPvalue = 8;
            }
            else if (lat > minLatitude)
            {
                KPvalue = 9;
            }
            else
            {
                KPvalue = 0;
            }
            Debug.Log(lat);

            KPText.text = (KPvalue > 0 ? "KP Required: " + KPvalue: "Aurora can't be seen");        
       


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
