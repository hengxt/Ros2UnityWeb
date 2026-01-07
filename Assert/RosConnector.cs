using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


/**
 * author: hxt
 * date: 2025-1-9
 */
public class RosConnector : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void InitROS(string ip, string port);
    [DllImport("__Internal")]
    private static extern void SubscribeROSTopic(string topicName, string messageType, string classname ,string callbackFunc);
    [DllImport("__Internal")]
    private static extern void SubscribeROSTopicPtr(string topicName, string messageType, string classname , string callbackfunc);
    [DllImport("__Internal")]
    private static extern void RegisterRosService(string serviceName, string serviceType);
    [DllImport("__Internal")]
    private static extern void RegisterPublisher(string topicName, string messageType);
    [DllImport("__Internal")]
    private static extern void LoadROSLib();

    
    public Text connectStatus;
    public TMP_InputField iPInputField;
    public TMP_InputField portInputField;
    
    // 修改警告弹窗方法为连接弹窗
    public GameObject dialogPrefab; // 需在Inspector中拖入预制体
    public InputField ipDialogInputField;
    public InputField portDialogInputField;
    public Text dialogStatusText;
    public Button dialogBtn;

    
    // jslib回调函数
    public void ConnectStatus(int status)
    {
        switch (status)
        {
            case 200:
                InitSubscribeUavInfo();
                InitSubscribeUgvInfo();
                InitSubscribePerformanceInfo();
                InitSubscribeMesh();
                InitSubscribePanel();
                InitRegisterRosService();
                InitRegisterPublisher();
                connectStatus.text = "Success";
                dialogStatusText.text = "Success";
                dialogPrefab.SetActive(false);
                break;
            case 500:
                connectStatus.text = "Error";
                dialogStatusText.text = "Error";
                break;
            case 501:
                connectStatus.text = "Invalid input";
                dialogStatusText.text = "Invalid input";
                break;
        }
    }
    
    public void Connect()
    {
        if (string.IsNullOrEmpty(iPInputField.text) || string.IsNullOrEmpty(portInputField.text))
        {
            connectStatus.text = "Invalid input";
            return;
        }
        var ip = iPInputField.text;
        var port = portInputField.text;
        InitROS(ip,port);
    }

    private void Start()
    {
        LoadROSLib();
        OnDialogBtnClick();
        dialogPrefab.SetActive(true);
    }
    
    public void OnDialogBtnClick()
    {
        dialogBtn.onClick.AddListener(() => {
            // 同步输入内容到主界面
            iPInputField.text = ipDialogInputField.text;
            portInputField.text = portDialogInputField.text;
            Connect(); // 自动尝试重新连接
        });
    }
    // 修改getConnectStatus方法
    public bool GetConnectStatus()
    {
        // Debug.Log("connectStatus:" + connectStatus.text);
        return "Success".Equals(connectStatus.text);
    }
    
    public void InitSubscribeUavInfo()
    {
        const string className = "SubscribeUavInfo";
        SubscribeROSTopic("air_bodyinworld/odom", "nav_msgs/Odometry", className,"UAVLocalChange");
        SubscribeROSTopic("mavros/global_position/global", "sensor_msgs/NavSatFix", className,"UAVGlobalChange");
        SubscribeROSTopic("mavros/vfr_hud", "mavros_msgs/VFR_HUD", className,"UAVSpeedChange");
        SubscribeROSTopic("mavros/state", "mavros_msgs/State", className,"UAVStateChange");
        SubscribeROSTopic("odom_enu_from_gps", "nav_msgs/Odometry",className, "UAVLocalChange");
        SubscribeROSTopic("gps_pos", "sensor_msgs/NavSatFix", className,"UAVGlobalChange");
        SubscribeROSTopic("air/air_speed", "std_msgs/Float32", className,"UAVRealSpeedChange");
    }
    
    public void InitSubscribeUgvInfo()
    {
        const string className = "SubscribeUgvInfo";
        SubscribeROSTopic("car_bodyinworld/odom", "nav_msgs/Odometry",className, "UGVLocalChange");
        SubscribeROSTopic("car_geodetic", "sensor_msgs/NavSatFix", className,"UGVGlobalChange");
        SubscribeROSTopic("car_speed", "std_msgs/Float32", className,"UGVSpeedChange");
        SubscribeROSTopic("airsim_node/Ground0/car_state", "mavros_msgs/State", className,"UGVStateChange");
        SubscribeROSTopic("car/world_pose", "nav_msgs/Odometry",className, "UGVLocalChange");
        SubscribeROSTopic("car/global_position", "sensor_msgs/NavSatFix", className,"UGVGlobalChange");
        SubscribeROSTopic("car/car_speed", "std_msgs/Float32", className,"UGVSpeedChange");
    }
    
    public void InitSubscribePerformanceInfo()
    {
        const string className = "SubscribePerformanceInfo";
        SubscribeROSTopic("setpoint_trajectory/desired", "nav_msgs/Path",className, "PathChange");
        SubscribeROSTopic("path_planning/performance", "voxblox_msgs/plannerPerformance",className, "PerformanceChange");

        
    }

    public void InitSubscribeMesh()
    {
        const string className = "SubscribeMesh";
        SubscribeROSTopicPtr("voxblox_node/mesh", "voxblox_msgs/Mesh",
            className, "Mesh3DChange");
        SubscribeROSTopicPtr("traj_planner_occ_node/mesh_grid_map/occupancy_inflate", 
            "sensor_msgs/PointCloud2",className, "PointCloud2Change");
    }

    public void InitSubscribePanel()
    {
        const string className = "SubscribePanel";
        SubscribeROSTopic("updateMapFinish", "std_msgs/Bool", className,"UpdateChange");
        SubscribeROSTopic("robot_1", "nav_msgs/Odometry", className, "Person1LocalChange");
        SubscribeROSTopic("robot_2", "nav_msgs/Odometry", className, "Person2LocalChange");
    }
    
    

    public void InitRegisterRosService()
    {
        RegisterRosService("eventHandle", "example_package/ROSEvent");
    }

    public void InitRegisterPublisher()
    {
        RegisterPublisher("car_pose", "nav_msgs/Odometry");
        RegisterPublisher("goal_point", "nav_msgs/Odometry");
        RegisterPublisher("target_point", "nav_msgs/Odometry");
    }
    
}
