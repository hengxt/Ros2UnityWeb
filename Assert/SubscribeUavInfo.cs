using System;
using TMPro;
using UnityEngine;


public class SubscribeUavInfo : MonoBehaviour
{
    public Transform uav;
    public TMP_Text uavX;
    public TMP_Text uavY;
    public TMP_Text uavZ;
    public TMP_Text uavLla;
    public TMP_Text uavSpeed;
    public TMP_Text uavMode;
    public TMP_Text uavState;
    private int _currentStatus = -1;
    
    public void UAVLocalChange(string messageJson)
    {
        // Debug.Log("Subscriber: 1 UAVLocalChange");
        var odometryMsg = JsonUtility.FromJson<SubscriberObject.OdometryMsg>(messageJson);
        UavLocalChangeCore(odometryMsg);
    }

    public void UAVGlobalChange(string messageJson)
    {
        // Debug.Log("Subscriber: 2 UAVGlobalChange");
        var navSatFixMsg = JsonUtility.FromJson<SubscriberObject.NavSatFixMsg>(messageJson);
        UavGlobalChangeCore(navSatFixMsg);
    }

    public void UAVSpeedChange(string messageJson)
    {
        // Debug.Log("Subscriber: 3 UAVSpeedChange");
        var vfrHudMsg = JsonUtility.FromJson<SubscriberObject.VFR_HUDMsg>(messageJson);
        UavSpeedChangeCore(vfrHudMsg);
    }

    public void UAVStateChange(string messageJson)
    {
        // Debug.Log("Subscriber: 4 UAVStateChange");
        var stateMsg = JsonUtility.FromJson<SubscriberObject.StateMsg>(messageJson);
        UavStateChangeCore(stateMsg);
    }
    
    public void UAVRealSpeedChange(string messageJson)
    {
        // Debug.Log("Subscriber: 8 UAVRealSpeedChange");
        var speedMsg = JsonUtility.FromJson<SubscriberObject.Float32Msg>(messageJson);
        UavRealSpeedChangeCore(speedMsg);
    }
    
    public int GetUavStatus()
    {
        return _currentStatus;
    }
    public string GetUavMode()
    {
        return uavMode.text;
    }
    
    private void UavLocalChangeCore(SubscriberObject.OdometryMsg odometryMsg)
    {
        var posX = (float)odometryMsg.pose.pose.position.x;
        var posY = (float)odometryMsg.pose.pose.position.y;
        var posZ = (float)odometryMsg.pose.pose.position.z;
        var oriX = (float)odometryMsg.pose.pose.orientation.x;
        var oriY = (float)odometryMsg.pose.pose.orientation.y;
        var oriZ = (float)odometryMsg.pose.pose.orientation.z;
        var oriW = (float)odometryMsg.pose.pose.orientation.w;
        uav.position = new Vector3(posY, (float)(posZ + 0.5), posX);
        var quaternion = new Quaternion(oriY, oriZ, oriX, oriW);
        uav.rotation = quaternion;
        uavX.text = $"{posX:+0.00;-0.00}";
        uavY.text = $"{posY:+0.00;-0.00}";
        uavZ.text = $"{posZ:+0.00;-0.00}";
    }

    private void UavGlobalChangeCore(SubscriberObject.NavSatFixMsg navSatFixMsg)
    {
        var longitude = navSatFixMsg.longitude;
        var latitude = navSatFixMsg.latitude;
        var altitude = navSatFixMsg.altitude;
        uavLla.text = "(" + longitude.ToString("F6") + "," + latitude.ToString("F6") + "," + altitude.ToString("F2") + ")";
    }

    private void UavSpeedChangeCore(SubscriberObject.VFR_HUDMsg vfrHudMsg)
    {
        uavSpeed.text = vfrHudMsg.groundspeed.ToString("F4");
    }

    private void UavStateChangeCore(SubscriberObject.StateMsg stateMsg)
    {
        uavMode.text = stateMsg.mode;
        _currentStatus = stateMsg.system_status;
    }
    
    private void UavRealSpeedChangeCore(SubscriberObject.Float32Msg speedMsg)
    {
        uavSpeed.text = speedMsg.data.ToString("F4");
        if (Math.Abs(speedMsg.data) < 0.05)
        {
            uavState.text = "´ýÃü";
            uavMode.text = "AUTO.LOITER";
        }
        else
        {
            uavState.text = "»î¶¯ÖÐ";
            uavMode.text = "AUTO.MISSION";
        }
    }
}
