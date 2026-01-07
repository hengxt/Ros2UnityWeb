using System;
using TMPro;
using UnityEngine;


public class SubscribeUgvInfo : MonoBehaviour
{
    
    public Transform ugv;
    public TMP_Text ugvX;
    public TMP_Text ugvY;
    public TMP_Text ugvZ;
    public TMP_Text ugvLla;
    public TMP_Text ugvSpeed;
    public TMP_Text ugvState;
    public TMP_Text ugvAction;

    public void UGVLocalChange(string messageJson)
    {
        // Debug.Log("Subscriber: 5 UGVLocalChange");
        var odometryMsg = JsonUtility.FromJson<SubscriberObject.OdometryMsg>(messageJson);
        UGVLocalChangeCore(odometryMsg);
    }

    public void UGVGlobalChange(string messageJson)
    {
        // Debug.Log("Subscriber: 6 UGVGlobalChange");
        var navSatFixMsg = JsonUtility.FromJson<SubscriberObject.NavSatFixMsg>(messageJson);
        UGVGlobalChangeCore(navSatFixMsg);
    }


    public void UGVSpeedChange(string messageJson)
    {
        // Debug.Log("Subscriber: 7 UGVSpeedChange");
        var speedMsg = JsonUtility.FromJson<SubscriberObject.Float32Msg>(messageJson);
        UGVSpeedChangeCore(speedMsg);
    }


    public void UGVStateChange(string messageJson)
    {
        var stateMsg = JsonUtility.FromJson<SubscriberObject.StateMsg>(messageJson);
        UGVStateChangeCore(stateMsg);
    }
    
    
    public void TriggerChange(string messageJson)
    {
        Debug.Log("Subscriber: 16 TriggerChange");
        var triggerMsg = JsonUtility.FromJson<SubscriberObject.Int32Msg>(messageJson);
        TriggerChangeCore(triggerMsg);
    }
    


    
    private void UGVLocalChangeCore(SubscriberObject.OdometryMsg odometryMsg)
    {
        var posX = (float)odometryMsg.pose.pose.position.x;
        var posY = (float)odometryMsg.pose.pose.position.y;
        var posZ = (float)(odometryMsg.pose.pose.position.z);
        var oriX = (float)odometryMsg.pose.pose.orientation.x;
        var oriY = (float)odometryMsg.pose.pose.orientation.y;
        var oriZ = (float)odometryMsg.pose.pose.orientation.z;
        var oriW = (float)odometryMsg.pose.pose.orientation.w;
        ugv.position = new Vector3(posY, (float)(GetHeightAt(posY, posX) + 0.5), posX);
        var quaternion = new Quaternion(oriY, oriZ, oriX, oriW);
        ugv.rotation = quaternion;
        ugvX.text = $"{posX:+0.00;-0.00}";
        ugvY.text = $"{posY:+0.00;-0.00}";
        ugvZ.text = $"{posZ:+0.00;-0.00}";
    }
    private void UGVGlobalChangeCore(SubscriberObject.NavSatFixMsg navSatFixMsg)
    {
        var longitude = navSatFixMsg.longitude;
        var latitude = navSatFixMsg.latitude;
        var altitude = navSatFixMsg.altitude;
        ugvLla.text = "(" + longitude.ToString("F6") + "," + latitude.ToString("F6") + "," + altitude.ToString("F2") + ")";
    }

    private void UGVSpeedChangeCore(SubscriberObject.Float32Msg speedMsg)
    {
        ugvSpeed.text = speedMsg.data.ToString("F4");
        ugvState.text = Math.Abs(speedMsg.data) < 0.05 ? "待命" : "活动中";
    }

    public static string GetStatus(int status)
    {
        return status switch
        {
            0 => "未初始化" // UNINIT
            ,
            1 => "启动中" // BOOT
            ,
            2 => "校准中" //CALIBRATING 
            ,
            3 => "待命" // STANDBY
            ,
            4 => "活动中" // ACTIVE
            ,
            5 => "关键状态" // CRITICAL
            ,
            6 => "紧急状态" // EMERGENCY
            ,
            _ => "未知状态"
        };
    }
    private void UGVStateChangeCore(SubscriberObject.StateMsg stateMsg)
    {
        ugvState.text = GetStatus(stateMsg.system_status);
    }
    
    public float GetHeightAt(float x, float z)
    {
        // 创建射线，从高处向下射
        var ray = new Ray(new Vector3(x, 1000, z), Vector3.down); // 1000 是一个足够高的起始点，需要根据你的地形高度调整
        // 执行射线检测
        if (Physics.Raycast(ray, out var hit))
        {
            return hit.point.y; // 返回碰撞点的y坐标，也就是高度
        }
        else
        {
            Debug.LogWarning("No terrain found at (" + x + ", " + z + ")");
            return 0; // 或返回一个默认高度值
        }
    }
    
    
    private void TriggerChangeCore(SubscriberObject.Int32Msg triggerMsg)
    {
        ugvAction.text = triggerMsg.data switch
        {
            0 => "维持",
            1 => "巡逻",
            2 => "跟踪",
            3 => "警告",
            4 => "攻击",
            _ => ugvAction.text
        };
    }
}
