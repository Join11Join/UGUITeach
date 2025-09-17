using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletObject : MonoBehaviour
{
    //移动速度
    public float moveSpeed = 20;

    private void Start()
    {
        Destroy(this.gameObject, 3);
    }

    // Update is called once per frame
    void Update()
    {
        //让其位移
        this.transform.Translate(moveSpeed * Vector3.forward * Time.deltaTime);
    }
}
