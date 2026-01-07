using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;


public class SubscribeMesh : MonoBehaviour
{

    public GameObject mesh3D;
    public GameObject mesh2D;
    private Material _standardMaterial;
    public GameObject spaceOld;
    public GameObject spaceNew;
    public SubscribeUavInfo subscribeUavInfo;


    private void Start()
    {
        _standardMaterial = new Material(Shader.Find("Standard"));
    }
    
    public void Mesh3DChange(string ptrString)
    {
        var ptr = int.Parse(ptrString);
        var messageJson = Marshal.PtrToStringAnsi((IntPtr)ptr);  // 从指针读取字符串
        if (string.IsNullOrEmpty(messageJson)) return;
        var meshMsg = JsonUtility.FromJson<SubscriberObject.MeshMsg>(messageJson);
        Mesh3DChangeCore(meshMsg);
    }
    
    public void PointCloud2Change(string ptrString)
    {
        var ptr = int.Parse(ptrString);
        var json = Marshal.PtrToStringUTF8((IntPtr)ptr);
        var wapper = JsonUtility.FromJson<SubscriberObject.PointCloud2MsgWapper>(json);
        var pointCloud = new SubscriberObject.PointCloud2Msg(wapper);
        PointCloud2ChangeCore(pointCloud);
    }
        
    public void OldSpaceChange(string messageJson)
    {
        Debug.Log("Subscriber: 17 OldSpaceChange");
        var pointCloud = JsonUtility.FromJson<SubscriberObject.PointCloud2Msg>(messageJson);
        OldSpaceChangeCore(pointCloud);
    }

    public void NewSpaceChange(string messageJson)
    {
        Debug.Log("Subscriber: 18 NewSpaceChange");
        var pointCloud = JsonUtility.FromJson<SubscriberObject.PointCloud2Msg>(messageJson);
        NewSpaceChangeCore(pointCloud);
    }
    
    private void Mesh3DChangeCore(SubscriberObject.MeshMsg meshMsg)
    {
        var currentMode = subscribeUavInfo.GetUavMode();
        var currentStatus = subscribeUavInfo.GetUavStatus();
        if (currentStatus != -1 && (currentStatus < 4 || !currentMode.Equals("AUTO.MISSION"))) return;
        var meshBlocks = meshMsg.mesh_blocks;
        var blockEdgeLength = meshMsg.block_edge_length;
        var edgeLength = (float)blockEdgeLength;
        var count = meshBlocks.Count;
        const float pointConvFactor = 2.0f / 65535;
        for (var i = 0; i < count; i++)
        {
            var meshObject = new GameObject("MeshBlock")
            {
                transform =
                {
                    parent = mesh3D.transform
                }
            };
            var meshFilter = meshObject.AddComponent<MeshFilter>();
            var meshRenderer = meshObject.AddComponent<MeshRenderer>();
            var meshCollider = meshObject.AddComponent<MeshCollider>();
            meshRenderer.sharedMaterial = _standardMaterial;
            var mesh = new Mesh();
            mesh.MarkDynamic();
            var block = meshBlocks[i];
            var length = block.x.Count;
            if (length <= 0) continue;
            var x0 = block.index[0];
            var y0 = block.index[1];
            var z0 = block.index[2];
            var vertices = new Vector3[length];
            var triangles = new int[length];
            var normals = new Vector3[length];
            for (var j = 0; j < length; j++)
            {
                vertices[j] = new Vector3(
                    (y0 + pointConvFactor * block.y[j]) * edgeLength,
                    (z0 + pointConvFactor * block.z[j]) * edgeLength,
                    (x0 + pointConvFactor * block.x[j]) * edgeLength
                );
                triangles[j] = j;
            }
            for (var j = 0; j < length; j += 3)
            {
                var normal = Vector3.Normalize(
                    Vector3.Cross(
                        vertices[j] - vertices[j + 1],
                        vertices[j] - vertices[j + 2]
                    )
                );
                normals[j] = normal;
                normals[j + 1] = normal;
                normals[j + 2] = normal;
            }

            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.normals = normals;
            mesh.RecalculateBounds();
            // 设置到组件
            meshFilter.sharedMesh = mesh;
            meshCollider.sharedMesh = mesh;
        }
    }
    

    
    private void PointCloud2ChangeCore(SubscriberObject.PointCloud2Msg pointCloud)
    {
        if (!mesh2D.activeSelf) return;
        // 生成包含小立方体的Mesh
        var meshNeed = PointCloud(pointCloud);
        if (meshNeed == null)
        {
            return;
        }
        // 绑定到GameObject
        var pointObj = new GameObject {
            name = "POINTCLOUD",
            transform =
            {
                parent = mesh2D.transform
            }
        };
        // 添加必要的组件
        pointObj.AddComponent<MeshFilter>();
        pointObj.AddComponent<MeshRenderer>();
        pointObj.AddComponent<MeshCollider>();
        // 设置Mesh
        pointObj.GetComponent<MeshFilter>().mesh = meshNeed;
        // 使用Standard材质以正确渲染3D对象
        pointObj.GetComponent<MeshRenderer>().sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        pointObj.GetComponent<MeshCollider>().sharedMesh = meshNeed;
    }


    // 修改后的唯一块判据结构体
    private struct PointBlockKey
    {
        public Vector3 Position;
        public Color Color;

        public override bool Equals(object obj)
        {
            return obj is PointBlockKey other &&
                   Position.Equals(other.Position) &&
                   Color.Equals(other.Color);
        }

        public override int GetHashCode()
        {
            unchecked // 防止整型溢出警告
            {
                int hash = 17;
                hash = hash * 23 + Position.GetHashCode();
                hash = hash * 23 + Color.GetHashCode();
                return hash;
            }
        }
    }
    // 修改后的HashSet声明
    private static HashSet<PointBlockKey> uniquePointBlocks = new();
    public Mesh PointCloud(SubscriberObject.PointCloud2Msg pointCloud)
    {
        // 计算点的总数
        var numPoints = (int)(pointCloud.width * pointCloud.height);
        var byteSlice = new byte[pointCloud.point_step];
        const float s = 0.08f;
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        var colors = new List<Color>();
        // 遍历每个点
        for (var i = 0; i < numPoints; i++)
        {
            // 提取点的x, y, z坐标
            Array.Copy(pointCloud.data, i * pointCloud.point_step, byteSlice, 0, pointCloud.point_step);
            var slice = new byte[4];
            Array.Copy(byteSlice, 0, slice, 0, 4);
            var x = GetValue(slice);
            Array.Copy(byteSlice, 4, slice, 0, 4);
            var y = GetValue(slice);
            Array.Copy(byteSlice, 8, slice, 0, 4);
            var z = GetValue(slice);
            Array.Copy(byteSlice, 16, slice, 0, 4);
            var rgb = GetRGB(slice);
            // 设置立方体中心，坐标映射与Mesh3DChangeCore一致
            var center = new Vector3(y, z, x);
            var cubeColor = new Color(rgb[2] / 255.0f, rgb[1] / 255.0f, rgb[0] / 255.0f);
            var key = new PointBlockKey { Position = center, Color = cubeColor };
            if (!uniquePointBlocks.Add(key)) continue;
            // 生成立方体的8个顶点
            var v0 = center + new Vector3(-s/2, -s/2, -s/2);
            var v1 = center + new Vector3(s/2, -s/2, -s/2);
            var v2 = center + new Vector3(-s/2, s/2, -s/2);
            var v3 = center + new Vector3(s/2, s/2, -s/2);
            var v4 = center + new Vector3(-s/2, -s/2, s/2);
            var v5 = center + new Vector3(s/2, -s/2, s/2);
            var v6 = center + new Vector3(-s/2, s/2, s/2);
            var v7 = center + new Vector3(s/2, s/2, s/2);
            // 记录当前顶点起始索引
            var startIndex = vertices.Count;
            // 添加顶点
            vertices.Add(v0);
            vertices.Add(v1);
            vertices.Add(v2);
            vertices.Add(v3);
            vertices.Add(v4);
            vertices.Add(v5);
            vertices.Add(v6);
            vertices.Add(v7);
            // 定义立方体的12个三角形（6个面，每个面2个三角形）
            // 前表面
            triangles.Add(startIndex + 0); triangles.Add(startIndex + 1); triangles.Add(startIndex + 2);
            triangles.Add(startIndex + 1); triangles.Add(startIndex + 3); triangles.Add(startIndex + 2);
            // 后表面
            triangles.Add(startIndex + 4); triangles.Add(startIndex + 5); triangles.Add(startIndex + 6);
            triangles.Add(startIndex + 5); triangles.Add(startIndex + 7); triangles.Add(startIndex + 6);
            // 左侧面
            triangles.Add(startIndex + 0); triangles.Add(startIndex + 4); triangles.Add(startIndex + 2);
            triangles.Add(startIndex + 4); triangles.Add(startIndex + 6); triangles.Add(startIndex + 2);
            // 右侧面
            triangles.Add(startIndex + 1); triangles.Add(startIndex + 5); triangles.Add(startIndex + 3);
            triangles.Add(startIndex + 5); triangles.Add(startIndex + 7); triangles.Add(startIndex + 3);
            // 顶面
            triangles.Add(startIndex + 2); triangles.Add(startIndex + 3); triangles.Add(startIndex + 6);
            triangles.Add(startIndex + 3); triangles.Add(startIndex + 7); triangles.Add(startIndex + 6);
            // 底面
            triangles.Add(startIndex + 0); triangles.Add(startIndex + 1); triangles.Add(startIndex + 4);
            triangles.Add(startIndex + 1); triangles.Add(startIndex + 5); triangles.Add(startIndex + 4);
            // 为每个顶点添加颜色（这里设为白色，可根据需要修改）
            for (var j = 0; j < 8; j++)
            {
                colors.Add(cubeColor); // 白色
            }
        }
        // 创建并配置Mesh
        if (vertices.Count == 0) return null;
        var meshNeed = new Mesh
        {
            indexFormat = UnityEngine.Rendering.IndexFormat.UInt32, // 支持大量顶点
            vertices = vertices.ToArray(),
            triangles = triangles.ToArray(),
            colors = colors.ToArray()
        };
        meshNeed.RecalculateNormals(); // 计算法线以支持光照
        return meshNeed;
    }
    
    
    
    
    public Mesh PointSpace(SubscriberObject.PointCloud2Msg pointCloud, Color cubeColor)
    {
        // 计算点的总数
        var numPoints = (int)(pointCloud.width * pointCloud.height);
        var byteSlice = new byte[pointCloud.point_step];
        const float s = 0.08f;
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        var colors = new List<Color>();
        // 遍历每个点
        for (var i = 0; i < numPoints; i++)
        {
            // 提取点的x, y, z坐标
            Array.Copy(pointCloud.data, i * pointCloud.point_step, byteSlice, 0, pointCloud.point_step);
            var slice = new byte[4];
            Array.Copy(byteSlice, 0, slice, 0, 4);
            var x = GetValue(slice);
            Array.Copy(byteSlice, 4, slice, 0, 4);
            var y = GetValue(slice);
            Array.Copy(byteSlice, 8, slice, 0, 4);
            var z = GetValue(slice);
            Array.Copy(byteSlice, 16, slice, 0, 4);
            var rgb = GetRGB(slice);
            // 设置立方体中心，坐标映射与Mesh3DChangeCore一致
            var center = new Vector3(y, z, x);
            // 生成立方体的8个顶点
            var v0 = center + new Vector3(-s/2, -s/2, -s/2);
            var v1 = center + new Vector3(s/2, -s/2, -s/2);
            var v2 = center + new Vector3(-s/2, s/2, -s/2);
            var v3 = center + new Vector3(s/2, s/2, -s/2);
            var v4 = center + new Vector3(-s/2, -s/2, s/2);
            var v5 = center + new Vector3(s/2, -s/2, s/2);
            var v6 = center + new Vector3(-s/2, s/2, s/2);
            var v7 = center + new Vector3(s/2, s/2, s/2);
            // 记录当前顶点起始索引
            var startIndex = vertices.Count;
            // 添加顶点
            vertices.Add(v0);
            vertices.Add(v1);
            vertices.Add(v2);
            vertices.Add(v3);
            vertices.Add(v4);
            vertices.Add(v5);
            vertices.Add(v6);
            vertices.Add(v7);
            // 前表面
            triangles.Add(startIndex + 0); triangles.Add(startIndex + 1); triangles.Add(startIndex + 2);
            triangles.Add(startIndex + 1); triangles.Add(startIndex + 3); triangles.Add(startIndex + 2);
            // 后表面
            triangles.Add(startIndex + 4); triangles.Add(startIndex + 5); triangles.Add(startIndex + 6);
            triangles.Add(startIndex + 5); triangles.Add(startIndex + 7); triangles.Add(startIndex + 6);
            // 左侧面
            triangles.Add(startIndex + 0); triangles.Add(startIndex + 4); triangles.Add(startIndex + 2);
            triangles.Add(startIndex + 4); triangles.Add(startIndex + 6); triangles.Add(startIndex + 2);
            // 右侧面
            triangles.Add(startIndex + 1); triangles.Add(startIndex + 5); triangles.Add(startIndex + 3);
            triangles.Add(startIndex + 5); triangles.Add(startIndex + 7); triangles.Add(startIndex + 3);
            // 顶面
            triangles.Add(startIndex + 2); triangles.Add(startIndex + 3); triangles.Add(startIndex + 6);
            triangles.Add(startIndex + 3); triangles.Add(startIndex + 7); triangles.Add(startIndex + 6);
            // 底面
            triangles.Add(startIndex + 0); triangles.Add(startIndex + 1); triangles.Add(startIndex + 4);
            triangles.Add(startIndex + 1); triangles.Add(startIndex + 5); triangles.Add(startIndex + 4);
            for (var j = 0; j < 8; j++)
            {
                colors.Add(cubeColor); 
            }
        }
        var meshNeed = new Mesh
        {
            indexFormat = UnityEngine.Rendering.IndexFormat.UInt32,
            vertices = vertices.ToArray(),
            triangles = triangles.ToArray(),
            colors = colors.ToArray()
        };
        meshNeed.RecalculateNormals(); 
        return meshNeed;
    }
    
    private void OldSpaceChangeCore(SubscriberObject.PointCloud2Msg pointCloud)
    {
        for (var i = 0; i < spaceOld.transform.childCount; i++)
        {
            var child = spaceOld.transform.GetChild(i);
            Destroy(child.gameObject);
        }
        var pointObj = new GameObject
        {
            name = "POINTCLOUD",
            transform =
            {
                parent = spaceOld.transform
            }
        };
        // 生成包含小立方体的 Mesh，使用黄色
        var meshNeed = PointSpace(pointCloud, new Color(1, 1, 0));
        // 添加必要的组件
        pointObj.AddComponent<MeshFilter>();
        pointObj.AddComponent<MeshRenderer>();
        pointObj.AddComponent<MeshCollider>();
        // 设置 Mesh
        pointObj.GetComponent<MeshFilter>().mesh = meshNeed;
        // 使用 Standard 材质以正确渲染 3D 对象
        pointObj.GetComponent<MeshRenderer>().sharedMaterial = new Material(Shader.Find("Standard"));
        pointObj.GetComponent<MeshCollider>().sharedMesh = meshNeed;
    }

    private void NewSpaceChangeCore(SubscriberObject.PointCloud2Msg pointCloud)
    {
        for (var i = 0; i < spaceNew.transform.childCount; i++)
        {
            var child = spaceNew.transform.GetChild(i);
            Destroy(child.gameObject);
        }
        var pointObj = new GameObject
        {
            name = "POINTCLOUD",
            transform =
            {
                parent = spaceNew.transform
            }
        };
        // 生成包含小立方体的 Mesh，使用蓝色
        var meshNeed = PointSpace(pointCloud, new Color(0, 0, 1));
        // 添加必要的组件
        pointObj.AddComponent<MeshFilter>();
        pointObj.AddComponent<MeshRenderer>();
        pointObj.AddComponent<MeshCollider>();
        // 设置 Mesh
        pointObj.GetComponent<MeshFilter>().mesh = meshNeed;
        // 使用 Standard 材质以正确渲染 3D 对象
        pointObj.GetComponent<MeshRenderer>().sharedMaterial = new Material(Shader.Find("Standard"));
        pointObj.GetComponent<MeshCollider>().sharedMesh = meshNeed;
    }

    private static float GetValue(byte[] bytes)
    {
        if (!BitConverter.IsLittleEndian)
            Array.Reverse(bytes);
        var result = BitConverter.ToSingle(bytes, 0);
        return result;
    }
    private static int[] GetRGB(byte[] bytes)
    {
        var rgb = new int[3];
        rgb[0] = Convert.ToInt16(bytes[0]);
        rgb[1] = Convert.ToInt16(bytes[1]);
        rgb[2] = Convert.ToInt16(bytes[2]);
        return rgb;
    }
    
}
