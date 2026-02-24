using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LayerLab;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;



/// <summary>
/// UI管理器
/// 1.管理所有显示的面板
/// 2.提供给外部 显示和隐藏等等接口
/// </summary>
public class UIManager : BaseManager<UIManager>
{
    public Dictionary<string, BasePanel> panelDic = new Dictionary<string, BasePanel>();

    //记录我们UI的Canvas父对象 方便以后外部可能会使用它
    public RectTransform canvas;
    public Camera UICamera;

    public RectTransform canvasInfo;
    public UIManager()
    {
        //创建Canvas 让其过场景的时候 不被移除
        //***********************
        //GameObject obj = ResMgr.Instance.Load<GameObject>("UI/Canvas");
        //canvas = obj.transform as RectTransform;
        //UICamera = ResMgr.Instance.Load<GameObject>("UI/UICamera").GetComponent<Camera>();
        //obj.GetComponent<Canvas>().worldCamera = UICamera.GetComponent<Camera>();
        //GameObject.DontDestroyOnLoad(obj);
        //GameObject.DontDestroyOnLoad(UICamera);

        canvas = GameObject.Find("Canvas").transform as RectTransform;
        canvasInfo = GameObject.Find("CanvasInfo").transform as RectTransform;
        UICamera = GameObject.Find("CameraUI").GetComponent<Camera>();
    }


    /// <summary>
    /// 显示面板
    /// </summary>
    /// <typeparam name="T">面板脚本类型</typeparam>
    /// <param name="panelName">面板名</param>
    /// <param name="layer">显示在哪一层</param>
    /// <param name="callBack">当面板预设体创建成功后 你想做的事</param>
    public void ShowPanel<T>(string panelName,  UnityAction<T> callBack = null,bool isPanelInfo=false) where T:BasePanel
    {
        if (panelDic.ContainsKey(panelName))
        {
            panelDic[panelName].ShowMe();
            // 处理面板创建完成后的逻辑
            if (callBack != null)
                callBack(panelDic[panelName] as T);
            //避免面板重复加载 如果存在该面板 即直接显示 调用回调函数后  直接return 不再处理后面的异步加载逻辑
            return ;
        }
        ResMgr.Instance.LoadAsync<GameObject>("UI/Panel/" + panelName, (obj) =>
        {
            
            //设置父对象  设置相对位置和大小
            if (!isPanelInfo) 
                obj.transform.SetParent(canvas);
            else obj.transform.SetParent(canvasInfo);

            obj.transform.localPosition = Vector3.zero;
            obj.transform.localScale = Vector3.one;

            (obj.transform as RectTransform).offsetMax = Vector2.zero;
            (obj.transform as RectTransform).offsetMin = Vector2.zero;

            //得到预设体身上的面板脚本
            T panel = obj.GetComponent<T>();
            // 处理面板创建完成后的逻辑
            if (callBack != null)
                callBack(panel);

            panel.ShowMe();

            //把面板存起来
            panelDic.Add(panelName, panel);
            
        });
    }

    /// <summary>
    /// 隐藏面板
    /// </summary>
    /// <param name="panelName"></param>
    public void HidePanel(string panelName)
    {
        string cleanName = panelName.Replace("(Clone)", "");
        if (panelDic.ContainsKey(cleanName))
        {
            panelDic[cleanName].HideMe();
            GameObject.Destroy(panelDic[cleanName].gameObject);
            panelDic.Remove(cleanName);
        }
    }

    /// <summary>
    /// 得到某一个已经显示的面板 方便外部使用
    /// </summary>
    public T GetPanel<T>(string name) where T:BasePanel
    {
        if (panelDic.ContainsKey(name))
            return panelDic[name] as T;
        return null;
    }

    /// <summary>
    /// 给控件添加自定义事件监听
    /// </summary>
    /// <param name="control">控件对象</param>
    /// <param name="type">事件类型</param>
    /// <param name="callBack">事件的响应函数</param>
    public static void AddCustomEventListener(Component control, EventTriggerType type, UnityAction<BaseEventData> callBack)
    {
        EventTrigger trigger = control.GetComponent<EventTrigger>();
        if (trigger == null)
            trigger = control.gameObject.AddComponent<EventTrigger>();

        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = type;
        entry.callback.AddListener(callBack);

        trigger.triggers.Add(entry);
    }
    public void Clear()
    {
        foreach (var str in panelDic.Keys.ToList())
        {
            HidePanel(str);
        }
        panelDic.Clear();
    }
}
