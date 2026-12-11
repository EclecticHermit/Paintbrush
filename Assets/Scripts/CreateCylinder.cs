using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateCylinder : MonoBehaviour
{
    public float distance=10f, distanceChange=1f, rotationAmount=0f, rotationDelta=1.0f;
    float posX=-1f, posY=-1f, posZ=-1f;
    void Update()
    {
        if(Input.GetMouseButtonDown(0)||Input.GetMouseButtonDown(1))
        {
            distance+=distanceChange;
            posX=-1f;
            posY=-1f;
            posZ=-1f;
            Vector3 clickPosition=new Vector3(posX, posY, posZ);
            clickPosition=Camera.main.ScreenToWorldPoint(Input.mousePosition+new Vector3(0f,0f,distance));
            Debug.Log(clickPosition);
            GameObject cylinder=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cylinder.transform.position=clickPosition;
            rotationAmount+=rotationDelta;
            cylinder.transform.Rotate(new Vector3(0f,0f,rotationAmount));
        }
    }
}
