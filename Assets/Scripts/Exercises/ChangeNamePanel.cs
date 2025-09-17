using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeNamePanel : MonoBehaviour
{
    public static ChangeNamePanel panel;

    //输入的名字
    public InputField inputName;
    //确定按钮
    public Button btnSure;

    private void Awake()
    {
        panel = this;
        //一开始隐藏自己
        this.gameObject.SetActive(false);
    }

    // Start is called before the first frame update
    void Start()
    {
        btnSure.onClick.AddListener(() =>
        {
            //把输入框输入的内容 赋值给 游戏面板的 名字控件
            GamePanel.panel.txtName.text = inputName.text;
            //隐藏自己
            this.gameObject.SetActive(false);
        });
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
