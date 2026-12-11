using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateSaturn : MonoBehaviour
{
    public GameObject saturn;
    [Range(1f,30f)][SerializeField] float distance=10f;
    [Range(-3f,3f)][SerializeField] float distanceChange=1f;
    public float rotationAmount=0f, rotationDelta=5f;
    float posX=-1f, posY=-1f, posZ=-1f;
    void Update()
    {
        if(Input.GetMouseButtonDown(0)||Input.GetMouseButtonDown(1))
        {
            Vector3 clickPosition=new Vector3(posX, posY, posZ);
            clickPosition=Camera.main.ScreenToWorldPoint(Input.mousePosition+new Vector3(0f,0f,distance));
            Debug.Log(clickPosition);
            saturn.transform.position=clickPosition;
            saturn.transform.Rotate(new Vector3(0f,0f,rotationAmount));
            distance+=distanceChange;
            rotationAmount+=rotationDelta;
            Instantiate(saturn);
        }
    }
}
