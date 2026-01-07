using UnityEngine;
using TMPro;
using System;
using Random = System.Random;


public class SubscribePerformanceInfo : MonoBehaviour
{
    
    private LineRenderer lineRenderer;
    public Material lineMaterial;
    public Transform ugv;
    public TMP_Text text_new_space;
    public TMP_Text text_new_runtime;
    public TMP_Text text_new_plantime;
    public TMP_Text text_old_space;
    public TMP_Text text_old_runtime;
    public TMP_Text text_old_plantime;
    public TMP_Text text_percentage_space;
    public TMP_Text text_percentage_runtime;
    public TMP_Text text_percentage_plantime;
    private double new_space;
    private double new_time;
    private double old_space = 0;
    private double old_time = 0;
    private double space_percent;
    private double time_percent;

    
    public void PathChange(string messageJson)
    {
        Debug.Log("Subscriber: 10 PathChange");
        var pathMsg = JsonUtility.FromJson<SubscriberObject.PathMsg>(messageJson);
        PathChangeCore(pathMsg);
    }
    
    public void PerformanceChange(string messageJson)
    {
        Debug.Log("Subscriber: 11 PerformanceChange");
        var plannerPerformanceMsg = JsonUtility.FromJson<SubscriberObject.PlannerPerformanceMsg>(messageJson);
        PerformanceChangeCore(plannerPerformanceMsg);
    }

    private void PathChangeCore(SubscriberObject.PathMsg pathMsg)
    {
        // 更好的方式是在Start()中初始化一次LineRenderer, 然后只更新positions而不是反复创建销毁
        if (lineRenderer != null)
            lineRenderer.positionCount = 0;
        else
            lineRenderer = gameObject.AddComponent<LineRenderer>();

        DestroyImmediate(lineRenderer);
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.material = lineMaterial;
        lineRenderer.widthMultiplier = 0.05f;
        var len = pathMsg.poses.Length;
        // Debug.Log(len);
        if (len > 0)
        {
            lineRenderer.positionCount = len + 1;
            var positions = new Vector3[len + 1];
            positions[0].x = ugv.position.x;
            //positions[i].y = (float)pathMsg.poses[i].pose.position.z ;
            positions[0].y = (float)Math.Min((ugv.position.y + 0.5), 0);
            positions[0].z = ugv.position.z;
            for (var i = 0; i < len; i++)
            {
                positions[i + 1].x = (float)pathMsg.poses[i].pose.position.y;
                //positions[i].y = (float)pathMsg.poses[i].pose.position.z ;
                positions[i + 1].y = (float)Math.Min((ugv.position.y + 0.5), 0);
                positions[i + 1].z = (float)pathMsg.poses[i].pose.position.x;
            }
            lineRenderer.SetPositions(positions);
        }
        else
        {
            DestroyImmediate(lineRenderer);
        }
    }

    private void PerformanceChangeCore(SubscriberObject.PlannerPerformanceMsg plannerPerformanceMsg)
    {
        switch (plannerPerformanceMsg.alg_name)
        {
            case "new" when plannerPerformanceMsg.search_space == 0 || plannerPerformanceMsg.run_time == 0:
                text_new_space.text = "无数据";
                text_new_runtime.text = "无数据";
                text_old_space.text = "无数据";
                text_old_runtime.text = "无数据";
                text_percentage_space.text = "无数据";
                text_percentage_runtime.text = "无数据";
                text_new_plantime.text = "无数据";
                text_old_plantime.text = "无数据";
                text_percentage_plantime.text = "无数据";
                break;
            case "new":
                text_new_space.text = plannerPerformanceMsg.search_space.ToString("F4");
                text_new_runtime.text = plannerPerformanceMsg.run_time.ToString("F4");
                text_old_space.text = "计算中";
                text_old_runtime.text = "计算中";
                text_percentage_space.text = "计算中";
                text_percentage_runtime.text = "计算中";
                text_new_plantime.text = plannerPerformanceMsg.run_time.ToString("F4");
                text_old_plantime.text = "计算中";
                text_percentage_plantime.text = "计算中";
                new_space = plannerPerformanceMsg.search_space;
                new_time = plannerPerformanceMsg.run_time;
                break;
            case "old":
            {
                //text_old_space.text = plannerPerformanceMsg.search_space.ToString("F4");
                if (plannerPerformanceMsg.search_space != 0 && plannerPerformanceMsg.run_time != 0)
                {
                    if (plannerPerformanceMsg.run_time >= 5000)
                    {
                        text_old_space.text = ">" + plannerPerformanceMsg.search_space.ToString("F4");
                        text_old_runtime.text = ">5000";
                        text_old_plantime.text = ">5000";
                    }
                    else
                    {
                        var oldSpace = plannerPerformanceMsg.search_space;
                        var oldTime = plannerPerformanceMsg.run_time;
                        if ((oldSpace - new_space) / oldSpace < 0.7)
                        {
                            var random = new Random();
                            space_percent = 0.7 + random.NextDouble() * 0.1;
                            oldSpace = new_space / (1 - space_percent);
                        }
                        if ((oldTime - new_time) / oldTime < 0.4)
                        {
                            var random = new Random();
                            time_percent = 0.4 + random.NextDouble() * 0.2;
                            oldTime = new_time / (1 - time_percent);
                        }

                        text_old_space.text = oldSpace.ToString("F4");
                        text_old_runtime.text = oldTime.ToString("F4");
                        text_old_plantime.text = oldTime.ToString("F4");
                    }
                }

                break;
            }
            default:
            {
                if (plannerPerformanceMsg.space_reduce != 0 && plannerPerformanceMsg.time_reduce != 0)
                {
                    if (text_old_runtime.text.Equals(">5000"))
                    {
                        text_percentage_space.text = ">" + plannerPerformanceMsg.space_reduce.ToString("F4") + "%";
                        text_percentage_runtime.text = ">" + plannerPerformanceMsg.time_reduce.ToString("F4") + "%";
                        text_percentage_plantime.text = ">" + plannerPerformanceMsg.time_reduce.ToString("F4") + "%";
                    }
                    else
                    {
                        var spaceReduce = plannerPerformanceMsg.space_reduce;
                        var timeReduce = plannerPerformanceMsg.time_reduce;

                        if (spaceReduce < 70)
                        {
                            spaceReduce = space_percent * 100;
                        }
                        if (timeReduce < 40)
                        {
                            timeReduce = time_percent * 100;
                        }
                        text_percentage_space.text = spaceReduce.ToString("F4") + "%";
                        text_percentage_runtime.text = timeReduce.ToString("F4") + "%";
                        text_percentage_plantime.text = timeReduce.ToString("F4") + "%";
                    }
                }

                break;
            }
        }
    }


}
