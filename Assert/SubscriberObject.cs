using System;
using System.Collections.Generic;
using UnityEngine;

public class SubscriberObject
{
    [Serializable]
    public class NavSatFixMsg
    {
        public Header header;
        public Status status;
        public double latitude;
        public double longitude;
        public double altitude;
        public double[] position_covariance;
        public int position_covariance_type;
        
        public NavSatFixMsg()
        {
            header = new Header();
            status = new Status();
            latitude = 0.0;
            longitude = 0.0;
            altitude = 0.0;
            position_covariance = new double[40];
            position_covariance_type = 0;
        }
        
    }
    
    [Serializable]
    public class VFR_HUDMsg
    {
        public Header header; // 复用之前定义的 Header 类
        public float airspeed;
        public float groundspeed;
        public float heading;
        public float throttle;
        public float altitude;
        public float climb;
    }
    
    [Serializable]
    public class StateMsg
    {
        public Header header; // 复用之前定义的 Header 类
        public bool connected;
        public bool armed;
        public bool guided;
        public bool manual_input;
        public string mode;
        public int system_status;
    }
    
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
    public class Float32Msg
    {
        public float data; // 单精度浮点数字段

        public Float32Msg()
        {
            data = 0.0f;
        }

        public Float32Msg(float data)
        {
            this.data = data;
        }

        public override string ToString()
        {
            return $"Float32Msg: data={data}";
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
    public class PathMsg
    {
        public Header header; // 复用 Header 类
        public PoseStamped[] poses; // 自定义的 PoseStamped 数组

        public PathMsg()
        {
            header = new Header();
            poses = new PoseStamped[0];
        }

        public PathMsg(Header header, PoseStamped[] poses)
        {
            this.header = header;
            this.poses = poses;
        }

        public override string ToString()
        {
            return "PathMsg: " +
                   "\nheader: " + header.ToString() +
                   "\nposes: " + string.Join(", ", Array.ConvertAll(poses, pose => pose.ToString()));
        }
    }
    
    [Serializable]
    public class PlannerPerformanceMsg
    {
        public Header header; // 复用 Header 类
        public string alg_name; // 算法名称
        public double search_space; // 搜索空间的大小
        public double global_space; // 全局空间的大小
        public double run_time; // 运行时间
        public double path_length; // 路径长度
        public double space_reduce; // 空间减小百分比
        public double time_reduce; // 时间减小百分比
        public PathMsg path; // 路径点

        public PlannerPerformanceMsg()
        {
            header = new Header();
            alg_name = "";
            search_space = 0.0;
            global_space = 0.0;
            run_time = 0.0;
            path_length = 0.0;
            space_reduce = 0.0;
            time_reduce = 0.0;
            path = new PathMsg();
        }

        public PlannerPerformanceMsg(Header header, string alg_name, double search_space, double global_space, double run_time, double path_length, double space_reduce, double time_reduce, PathMsg path)
        {
            this.header = header;
            this.alg_name = alg_name;
            this.search_space = search_space;
            this.global_space = global_space;
            this.run_time = run_time;
            this.path_length = path_length;
            this.space_reduce = space_reduce;
            this.time_reduce = time_reduce;
            this.path = path;
        }

        public override string ToString()
        {
            return "PlannerPerformanceMsg: " +
                   "\nheader: " + header.ToString() +
                   "\nalg_name: " + alg_name +
                   "\nsearch_space: " + search_space +
                   "\nglobal_space: " + global_space +
                   "\nrun_time: " + run_time +
                   "\npath_length: " + path_length +
                   "\nspace_reduce: " + space_reduce +
                   "\ntime_reduce: " + time_reduce +
                   "\npath: " + path.ToString();
        }
    }

    [Serializable]
    public class PointCloud2Msg
    {
        public Header header; // 复用 Header 类
        public uint height; // 点云的高度
        public uint width; // 点云的宽度
        public PointField[] fields; // 描述点云数据的字段
        public bool is_bigendian; // 数据是否为大端序
        public uint point_step; // 每个点的字节长度
        public uint row_step; // 每行的字节长度
        public byte[] data; // 点云数据
        public bool is_dense; // 是否没有无效点

        public PointCloud2Msg()
        {
            header = new Header();
            height = 0;
            width = 0;
            fields = new PointField[0];
            is_bigendian = false;
            point_step = 0;
            row_step = 0;
            data = new byte[0];
            is_dense = false;
        }

        public PointCloud2Msg(Header header, uint height, uint width, PointField[] fields, bool is_bigendian, uint point_step, uint row_step, byte[] data, bool is_dense)
        {
            this.header = header;
            this.height = height;
            this.width = width;
            this.fields = fields;
            this.is_bigendian = is_bigendian;
            this.point_step = point_step;
            this.row_step = row_step;
            this.data = data;
            this.is_dense = is_dense;
        }

        public PointCloud2Msg(PointCloud2MsgWapper wapper) {
            header = wapper.header;
            height = wapper.height;
            width = wapper.width;
            fields = wapper.fields;
            is_bigendian = wapper.is_bigendian;
            point_step = wapper.point_step;
            row_step = wapper.row_step;
            //这个data是一个点云数据wapper.data 是一个长字符串，我要把他转成一个uint8[]
            data = Convert.FromBase64String(wapper.data);
            is_dense = wapper.is_dense;
        }

        public override string ToString()
        {
            return "PointCloud2Msg: " +
                "\nheader: " + header.ToString() +
                "\nheight: " + height +
                "\nwidth: " + width +
                "\nfields: " + string.Join(", ", Array.ConvertAll(fields, field => field.ToString())) +
                "\nis_bigendian: " + is_bigendian +
                "\npoint_step: " + point_step +
                "\nrow_step: " + row_step +
                "\ndata: " + data.Length +
                "\nis_dense: " + is_dense;
        }
    }
    
        [Serializable]
    public class PointCloud2MsgWapper
    {
        public Header header; // 复用 Header 类
        public uint height; // 点云的高度
        public uint width; // 点云的宽度
        public PointField[] fields; // 描述点云数据的字段
        public bool is_bigendian; // 数据是否为大端序
        public uint point_step; // 每个点的字节长度
        public uint row_step; // 每行的字节长度
        public string data; // 点云数据
        public bool is_dense; // 是否没有无效点

        public PointCloud2MsgWapper()
        {
            header = new Header();
            height = 0;
            width = 0;
            fields = new PointField[0];
            is_bigendian = false;
            point_step = 0;
            row_step = 0;
            data = "";
            is_dense = false;
        }

        public PointCloud2MsgWapper(Header header, uint height, uint width, PointField[] fields, bool is_bigendian, uint point_step, uint row_step, string data, bool is_dense)
        {
            this.header = header;
            this.height = height;
            this.width = width;
            this.fields = fields;
            this.is_bigendian = is_bigendian;
            this.point_step = point_step;
            this.row_step = row_step;
            this.data = data;
            this.is_dense = is_dense;
        }

        public override string ToString()
        {
            return "PointCloud2MsgWapper: " +
                "\nheader: " + header.ToString() +
                "\nheight: " + height +
                "\nwidth: " + width +
                "\nfields: " + string.Join(", ", Array.ConvertAll(fields, field => field.ToString())) +
                "\nis_bigendian: " + is_bigendian +
                "\npoint_step: " + point_step +
                "\nrow_step: " + row_step +
                "\ndata: " + data +
                "\nis_dense: " + is_dense;
        }
    }
    


    [Serializable]
    public class MeshMsg
    {
        public Header header; // 复用 Header 类
        public double block_edge_length; // 块边长
        public List<MeshBlockMsg> mesh_blocks; // 网格块数组

        public MeshMsg()
        {
            header = new Header();
            block_edge_length = 0.0f;
            mesh_blocks = new List<MeshBlockMsg>();
        }

        public MeshMsg(Header header, double block_edge_length, List<MeshBlockMsg> mesh_blocks)
        {
            this.header = header;
            this.block_edge_length = block_edge_length;
            this.mesh_blocks = mesh_blocks;
        }
        
        public override string ToString() {
            return "MeshMsg: " +
                   "\nheader: " + header +
                   "\nblock_edge_length: " + block_edge_length +
                   "\nmesh_blocks: " + mesh_blocks;
        }
 
    }
    
    [Serializable]
    public class MeshBlockMsg
    {
        // 顶点索引信息
        public List<long> index; // 块索引
        // 顶点坐标信息
        public List<long> x; // x 坐标
        public List<long> y; // y 坐标
        public List<long> z; // z 坐标
        // 颜色信息
        public List<byte> r; // 红色通道
        public List<byte> g; // 绿色通道
        public List<byte> b; // 蓝色通道

        public MeshBlockMsg()
        {
            index = new List<long>(); // 默认空列表
            x = new List<long>();
            y = new List<long>();
            z = new List<long>();
            r = new List<byte>();
            g = new List<byte>();
            b = new List<byte>();
        }

        public MeshBlockMsg(List<long> index, List<long> x, List<long> y, List<long> z, List<byte> r, List<byte> g, List<byte> b)
        {
            this.index = index;
            this.x = x;
            this.y = y;
            this.z = z;
            this.r = r;
            this.g = g;
            this.b = b;
        }

        public override string ToString()
        {
            return "MeshBlockMsg: " +
                   "\nindex: " + string.Join(", ", index) +
                   "\nx: " + string.Join(", ", x) +
                   "\ny: " + string.Join(", ", y) +
                   "\nz: " + string.Join(", ", z) +
                   "\nr: " + string.Join(", ", r) +
                   "\ng: " + string.Join(", ", g) +
                   "\nb: " + string.Join(", ", b);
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
            covariance = new double[40]; // 6x6 矩阵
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
        
        public override string ToString()
        {
            return $"Point: x={x}, y={y}, z={z}";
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
            covariance = new double[40]; // 6x6 矩阵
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
    

}

