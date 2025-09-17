using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerObject : MonoBehaviour
{
    public AudioClip ac;

    public float moveSpeed = 10;
    public float roundSpeed = 40;

    private Vector3 nowMoveDir = Vector3.zero;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    /// <summary>
    /// 开火方法
    /// </summary>
    public void Fire()
    {
        //播放音效
        if(MusicData.SoundIsOpen)
        {
            AudioSource audioSource = this.gameObject.AddComponent<AudioSource>();
            audioSource.clip = ac;
            audioSource.Play();
            //改变音效的大小
            audioSource.volume = MusicData.SoundValue;

            Destroy(audioSource, 0.8f);
        }

        //动态创建子弹对象
        Instantiate(Resources.Load<GameObject>("Bullet"), this.transform.position, this.transform.rotation);
    }

    public void Move(Vector2 dir)
    {
        nowMoveDir.x = dir.x;
        nowMoveDir.y = 0;
        nowMoveDir.z = dir.y;
    }

    private void Update()
    {
        if(nowMoveDir != Vector3.zero)
        {
            //朝面朝向移动
            this.transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
            //不停的朝目标方向 转向
            this.transform.rotation = Quaternion.Slerp(this.transform.rotation, Quaternion.LookRotation(nowMoveDir), roundSpeed * Time.deltaTime);
        }
    }  

}
