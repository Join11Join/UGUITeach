using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GamePanel : MonoBehaviour
{
    public Light light;

    public static GamePanel panel;

    public Button btnAtk;

    //音效开关
    public Toggle togOn;
    public Toggle togOff;
    public ToggleGroup tg;
    //音效大小
    public Slider sliderSound;

    public Text txtName;
    public Button btnChangeName;

    public PlayerObject player;

    //背包按钮
    public Button btnBag;

    //白天黑夜的切换
    public Dropdown ddChange;

    //关联长按功能按钮 
    public LongPress longPress;

    //进度条跟对象 用于控制显隐
    public GameObject imgRoot;
    //进度条对象 用于控制进度
    public RectTransform imgBk;
    //是否按下
    private bool isDown = false;
    //计时
    private float nowTime = 0;
    //增加速度
    public float addSpeed = 10;
    //当前血量
    private int hp = 10;

    //摇杆的位置
    public RectTransform imgJoy;
    //摇杆上的事件相关
    public EventTrigger et;


    private void Awake()
    {
        panel = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        btnAtk.onClick.AddListener(() =>
        {
            //得到玩家对象 进行开火
            player.Fire();
        });

        btnChangeName.onClick.AddListener(()=> {
            //显示改名面板
            ChangeNamePanel.panel.gameObject.SetActive(true);
        });


        togOn.onValueChanged.AddListener(TogChangeValue);
        togOff.onValueChanged.AddListener(TogChangeValue);

        //初始化 我们滑动条的值 通过数据初始化
        sliderSound.value = MusicData.SoundValue;
        //监听滑动条改变的事件
        sliderSound.onValueChanged.AddListener((v) =>
        {
            //处理音效的大小
            MusicData.SoundValue = v;
        });


        btnBag.onClick.AddListener(() => {
            //打开背包面板
            BagPanel.panel.gameObject.SetActive(true);
        });


        ddChange.onValueChanged.AddListener((index) => {
            switch (index)
            {
                case 0:
                    light.intensity = 1;
                    break;
                case 1:
                    light.intensity = 0.3f;
                    break;
            }
        });

        longPress.downEvent += BtnDown;
        longPress.upEvent += BtnUp;

        //一开始隐藏蓄能条
        imgRoot.gameObject.SetActive(false);


        //为摇杆注册事件
        //拖动中
        EventTrigger.Entry en = new EventTrigger.Entry();
        en.eventID = EventTriggerType.Drag;
        en.callback.AddListener(JoyDrag);
        et.triggers.Add(en);

        //结束拖动
        en = new EventTrigger.Entry();
        en.eventID = EventTriggerType.EndDrag;
        en.callback.AddListener(EndJoyDrag);
        et.triggers.Add(en);
    }

    private void JoyDrag(BaseEventData data)
    {
        PointerEventData eventData = data as PointerEventData;
        //以前的知识 是通过加上 鼠标偏移位置 让图标动起来
        //imgJoy.position += new Vector3(eventData.delta.x, eventData.delta.y, 0);

        //用新知识点来制作
        Vector2 nowPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            imgJoy.parent as RectTransform,
            eventData.position,
            eventData.enterEventCamera,
            out nowPos);
        imgJoy.localPosition = nowPos;

        //我们有专门的参数 得到相对于锚点的点
        if(imgJoy.anchoredPosition.magnitude > 170)
        {
            //拉回来
            //单位向量 乘以 长度 = 临界位置
            imgJoy.anchoredPosition = imgJoy.anchoredPosition.normalized * 170;
        }

        //让玩家移动
        player.Move(imgJoy.anchoredPosition);
    }

    private void EndJoyDrag(BaseEventData data)
    {
        //回归中心点
        imgJoy.anchoredPosition = Vector2.zero;

        //停止移动 传0向量进去 即可
        player.Move(Vector2.zero);
    }

    
    private void BtnDown()
    {
        isDown = true;
        nowTime = 0;
        //蓄能条清空
        imgBk.sizeDelta = new Vector2(0, 40);
    }

    private void BtnUp()
    {
        isDown = false;
        imgRoot.gameObject.SetActive(false);
    }

    private void Update()
    {
        if(isDown)
        {
            //计时
            nowTime += Time.deltaTime;
            if( nowTime >= 0.2f )
            {
                imgRoot.gameObject.SetActive(true);
                //蓄能条增加
                imgBk.sizeDelta += new Vector2(addSpeed * Time.deltaTime, 0);
                if( imgBk.sizeDelta.x >= 800 )
                {
                    //HP增加 条清空
                    hp += 10;
                    print("当前hp" + hp);
                    imgBk.sizeDelta = new Vector2(0, 40);
                }
            }
        }
    }

    private void TogChangeValue(bool v)
    {
        //得到当前激活的Toggle
        foreach (Toggle item in tg.ActiveToggles())
        {
            if(item == togOn)
            {
                MusicData.SoundIsOpen = true;
            }
            else if(item == togOff)
            {
                MusicData.SoundIsOpen = false;
            }
        }
    }
}
