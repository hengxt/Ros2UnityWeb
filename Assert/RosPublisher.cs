using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class RosPublisher : MonoBehaviour
{
    public Transform ugv;
    public GameObject flag;
    private int _count = 10;
    private bool _uavRun;
    private bool _ugvRun;

    [DllImport("__Internal")]
    private static extern void Publish(string topicName, string messageJson);
    public Text connectStatus;
    public RosConnector rosConnector;

    private void Update()
    {
        if (rosConnector.GetConnectStatus() == false) return;
        var carPose = new RosPublisherObject.OdometryMsg
        {
            header =
            {
                frame_id = "world_enu"
            },
            child_frame_id = "world_enu"
        };
        carPose.pose.pose.position.x = ugv.position.z;
        carPose.pose.pose.position.y = ugv.position.x;
        carPose.pose.pose.position.z = -0.1;
        var carPoseJson = JsonUtility.ToJson(carPose);
        Publish("car_pose", carPoseJson);
                    
        var targetPoint = new RosPublisherObject.OdometryMsg
        {
            header =
            {
                frame_id = "world_enu"
            },
            child_frame_id = "world_enu"
        };
        targetPoint.pose.pose.position.x = flag.transform.localPosition.z;
        targetPoint.pose.pose.position.y = flag.transform.localPosition.x;
        targetPoint.pose.pose.position.z = flag.transform.localPosition.y;
        var targetPointJson = JsonUtility.ToJson(targetPoint);
        // Debug.Log(targetPointJson);
        Publish("target_point", targetPointJson);
                    
        if (flag.activeSelf && _count < 1)
        {
            Debug.Log(flag.transform.localPosition);
            var goalPoint = new RosPublisherObject.OdometryMsg
            {
                header =
                {
                    frame_id = "world_enu"
                },
                child_frame_id = "world_enu"
            };
            goalPoint.pose.pose.position.x =  flag.transform.localPosition.z;
            goalPoint.pose.pose.position.y =  flag.transform.localPosition.x;
            goalPoint.pose.pose.position.z =  flag.transform.localPosition.y;
            var goalPointJson = JsonUtility.ToJson(goalPoint);
            // Debug.Log(goalPointJson);
            Publish("goal_point", goalPointJson);
            _count++;
        }
            
        if (Input.GetMouseButtonUp(1))
        {
            Debug.Log("Right mouse button released");
            _count = 0;
        }
        var uavRunMsg = new RosPublisherObject.BoolMsg
        {
            data = _uavRun
        };
        var uavRunJson = JsonUtility.ToJson(uavRunMsg);
        Publish("uav_run", uavRunJson);
                    
        var ugvRunMsg = new RosPublisherObject.BoolMsg
        {
            data = _ugvRun
        };
        var ugvRunJson = JsonUtility.ToJson(ugvRunMsg);
        Publish("ugv_run", ugvRunJson);
    }
    
    public void PublishPlaneMap()
    {
        var pubPlaneMapMsg = new RosPublisherObject.BoolMsg
        {
            data = true
        };
        var pubPlaneMapMsgJson = JsonUtility.ToJson(pubPlaneMapMsg);
        Publish("pub_planemap", pubPlaneMapMsgJson);
    }

    public void PublishUpdateMap()
    {
        if (rosConnector.GetConnectStatus() == false) return;
        var updateMap = new RosPublisherObject.BoolMsg
        {
            data = true
        };
        var updateMapJson = JsonUtility.ToJson(updateMap);
        Publish("updateMap", updateMapJson);
    }

    public void PublishListTrigger(int trigger)
    {
        var listTrigger = new RosPublisherObject.Int32Msg
        {
            data = trigger
        };
        var listTriggerJson = JsonUtility.ToJson(listTrigger);
        Publish("list_trigger", listTriggerJson);
    }
}
