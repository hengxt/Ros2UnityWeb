using System;

public class RosPublisherObject
{    
    [Serializable]
    public class OdometryMsg
     {
         public Header header; // 复用 Header 类
         public string child_frame_id;
         public PoseWithCovariance pose; // 自定义的 PoseWithCovariance 类
         public TwistWithCovariance twist; // 自定义的 TwistWithCovariance 类
 
         public OdometryMsg()
         {
             header = new Header();
             child_frame_id = "";
             pose = new PoseWithCovariance();
             twist = new TwistWithCovariance();
         }
 
         public OdometryMsg(Header header, string child_frame_id, PoseWithCovariance pose, TwistWithCovariance twist)
         {
             this.header = header;
             this.child_frame_id = child_frame_id;
             this.pose = pose;
             this.twist = twist;
         }
     }
    
    [Serializable]
    public class BoolMsg
    {
        public bool data; // 布尔值字段

        public BoolMsg()
        {
            data = false;
        }

        public BoolMsg(bool data)
        {
            this.data = data;
        }

        public override string ToString()
        {
            return $"BoolMsg: data={data}";
        }
    }
    
    [Serializable]
    public class Int32Msg
    {
        public int data; // 32 位整数字段

        public Int32Msg()
        {
            data = 0;
        }

        public Int32Msg(int data)
        {
            this.data = data;
        }

        public override string ToString()
        {
            return $"Int32Msg: data={data}";
        }
    }

    
    [Serializable]
    public class Header
    {
        public int seq;
        public Stamp stamp;
        public string frame_id;
    }

    [Serializable]
    public class Stamp
    {
        public int secs;
        public int nsecs;
    }

    [Serializable]
    public class Status
    {
        public int status;
        public int service;
    }

    [Serializable]
    public class PoseWithCovariance
    {
        public Pose pose; // 自定义的 Pose 类
        public double[] covariance; // 6x6 协方差矩阵
    
        public PoseWithCovariance()
        {
            pose = new Pose();
            covariance = new double[36]; // 6x6 矩阵
        }
    }
    
    [Serializable]
    public class Pose
    {
        public Point position; // 自定义的 Point 类
        public Quaternion orientation; // 自定义的 Quaternion 类
    
        public Pose()
        {
            position = new Point();
            orientation = new Quaternion();
        }
    }
    
    [Serializable]
    public class Point
    {
        public double x;
        public double y;
        public double z;
    
        public Point()
        {
            x = 0;
            y = 0;
            z = 0;
        }
    }
    
    [Serializable]
    public class Quaternion
    {
        public double x;
        public double y;
        public double z;
        public double w;
    
        public Quaternion()
        {
            x = 0;
            y = 0;
            z = 0;
            w = 1;
        }
    }
    
    [Serializable]
    public class TwistWithCovariance
    {
        public Twist twist; // 自定义的 Twist 类
        public double[] covariance; // 6x6 协方差矩阵
    
        public TwistWithCovariance()
        {
            twist = new Twist();
            covariance = new double[36]; // 6x6 矩阵
        }
    }
    
    [Serializable]
    public class Twist
    {
        public Vector3 linear; // 自定义的 Vector3 类
        public Vector3 angular; // 自定义的 Vector3 类
    
        public Twist()
        {
            linear = new Vector3();
            angular = new Vector3();
        }
    }
    
    [Serializable]
    public class Vector3
    {
        public double x;
        public double y;
        public double z;
    
        public Vector3()
        {
            x = 0;
            y = 0;
            z = 0;
        }
    }
    
    [Serializable]
    public class PointField
    {
        public string name; // 字段名称
        public uint offset; // 字段在点数据中的偏移量
        public byte datatype; // 字段的数据类型
        public uint count; // 字段的数量

        public PointField()
        {
            name = "";
            offset = 0;
            datatype = 0;
            count = 0;
        }

        public override string ToString()
        {
            return $"PointField: name={name}, offset={offset}, datatype={datatype}, count={count}";
        }
    }
    
    [Serializable]
    public class PoseStamped
    {
        public Header header; // 复用 Header 类
        public Pose pose; // 自定义的 Pose 类

        public PoseStamped()
        {
            header = new Header();
            pose = new Pose();
        }

        public override string ToString()
        {
            return $"PoseStamped: header={header}, pose={pose}";
        }
    }
    
    
    [Serializable]
    public class MeshBlock
    {
        public uint[] vertex_indices; // 顶点索引数组
        public Point[] vertices; // 顶点数组
        public Color[] colors; // 颜色数组
        public uint[] triangle_indices; // 三角形索引数组

        public MeshBlock()
        {
            vertex_indices = new uint[0];
            vertices = new Point[0];
            colors = new Color[0];
            triangle_indices = new uint[0];
        }

        public override string ToString()
        {
            return $"MeshBlock: vertex_indices=[{string.Join(", ", vertex_indices)}], vertices=[{string.Join(", ", Array.ConvertAll(vertices, v => v.ToString()))}], colors=[{string.Join(", ", Array.ConvertAll(colors, c => c.ToString()))}], triangle_indices=[{string.Join(", ", triangle_indices)}]";
        }
    }

    [Serializable]
    public class Color
    {
        public float r;
        public float g;
        public float b;

        public Color()
        {
            r = 0.0f;
            g = 0.0f;
            b = 0.0f;
        }

        public override string ToString()
        {
            return $"Color: r={r}, g={g}, b={b}";
        }
    }

}
