using TMPro;
using UnityEngine;
using UnityEngine.UI;



public class SubscribePanel : MonoBehaviour
{
    
    public Button updateButton;
    public GameObject person1;
    public GameObject person2;


    private void Start()
    {
        person1.SetActive(false);
        person2.SetActive(false);
    }

    public void Person1LocalChange(string messageJson)
    {
        Debug.Log("Subscriber: 13 Person1LocalChange");
        var odometryMsg = JsonUtility.FromJson<SubscriberObject.OdometryMsg>(messageJson);
        Person1LocalChangeCore(odometryMsg);
    }

    public void Person2LocalChange(string messageJson)
    {
        Debug.Log("Subscriber: 14 Person2LocalChange");
        var odometryMsg = JsonUtility.FromJson<SubscriberObject.OdometryMsg>(messageJson);
        Person2LocalChangeCore(odometryMsg);
    }
    
    public void UpdateChange(string messageJson)
    {
        Debug.Log("Subscriber: 12 UpdateChange");
        var updateMsg = JsonUtility.FromJson<SubscriberObject.BoolMsg>(messageJson);
        UpdateChangeCore(updateMsg);
    }
    
    private void UpdateChangeCore(SubscriberObject.BoolMsg updateMsg)
    {
        Debug.Log("update:" + updateMsg.data);
        if (updateMsg.data == false)
        {
            updateButton.interactable = false;
            updateButton.GetComponentInChildren<TMP_Text>().text = "地图更新中";
        }
        else
        {
            updateButton.interactable = true;
            updateButton.GetComponentInChildren<TMP_Text>().text = "更新地图";
        }
    }
    
    private void Person1LocalChangeCore(SubscriberObject.OdometryMsg odometryMsg)
    {
        var posX = (float)odometryMsg.pose.pose.position.x;
        var posY = (float)odometryMsg.pose.pose.position.y;
        var posZ = (float)odometryMsg.pose.pose.position.z;
        person1.transform.localPosition = new Vector3(posY, posZ, posX);
    }

    private void Person2LocalChangeCore(SubscriberObject.OdometryMsg odometryMsg)
    {
        person2.SetActive(true);
        var posX = (float)odometryMsg.pose.pose.position.x;
        var posY = (float)odometryMsg.pose.pose.position.y;
        var posZ = (float)odometryMsg.pose.pose.position.z;
        person2.transform.localPosition = new Vector3(posY, posZ, posX);
    }
}
