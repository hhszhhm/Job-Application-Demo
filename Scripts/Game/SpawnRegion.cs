using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnRegion : MonoBehaviour
{
    public float radius = 5f;
    public int initialPointCount = 4;
    public float minPointDistance = 2f;
    public float pointGrowSpeed=1.2f;
    public float heightAboveGround = 17f;

    List<Vector3> spawnPoints = new List<Vector3>();
    List<Vector3> groundHitPoints = new List<Vector3>();

    
    //生成怪物出生点
    public void GenerateSpawnPoints(int pointCount)
    {
        spawnPoints.Clear();
        groundHitPoints.Clear();

        //int pointCount = initialPointCount+Mathf.CeilToInt(Mathf.Pow(waveNumber,pointGrowSpeed));
        GeneratePlanePoints(pointCount*2);
        ProjectToGround();
    }
    //生成要投射的平面点
    void GeneratePlanePoints(int pointCount)
    {
        float angleStep=360f/pointCount;
        float currentRadius = radius;

        for (int i = 0; i < pointCount; i++)
        {
            float randomAngle = angleStep * i + Random.Range(-15f, 15f);
            float randomRadius = currentRadius * Random.Range(0.2f, 1f);

            float angle =randomAngle*Mathf.Deg2Rad;
            float x = Mathf.Cos(angle) * randomRadius;
            float z= Mathf.Sin(angle) * randomRadius;
            Vector3 point = transform.position + new Vector3(x, heightAboveGround, z);
            if (IsValidPoint(point))
            {
                spawnPoints.Add(point);
            }
        }
        //AddInternalPoints(pointCount / 2);
    }
    //加入随机点
    void AddInternalPoints(int count)
    {
        for (int i = 0;i < count;i++)
        {
            float randomAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            float randomRadius = Random.Range(0.2f, 0.5f) * radius;

            float x = Mathf.Cos(randomAngle) * randomRadius;
            float z = Mathf.Sin(randomAngle) * randomRadius;
            Vector3 point = transform.position + new Vector3(x, heightAboveGround, z);

            
            if (IsValidPoint(point))
            {
                spawnPoints.Add(point);
            }
        }
    }
    //检查与现有点的最小距离
    bool IsValidPoint(Vector3 newPoint)
    {
        foreach(var existingPoint in spawnPoints)
        {
            if (Vector3.Distance(newPoint, existingPoint) < minPointDistance)
                return false;
        }
        return true;
    }
    //生成地面点
    void ProjectToGround()
    {
        foreach(var point in spawnPoints)
        {
            RaycastHit hit;
            if (Physics.Raycast(point, Vector3.down, out hit,100,1<<LayerMask.NameToLayer("Ground")))
            {
                float slopeAngle=Vector3.Angle(hit.normal,Vector3.up);
                if (slopeAngle <45f) 
                    groundHitPoints.Add(hit.point);
            }
        }
    }
    //得到地面点
    public List<Vector3> GetSpawnPoints()
    {
        return groundHitPoints;
    }
    //可视化调试
    void OnDrawGizmosSelected()
    {
        // 绘制圆形平面
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * heightAboveGround, radius);

        // 绘制生成点
        Gizmos.color = Color.yellow;
        foreach (Vector3 point in spawnPoints)
        {
            Gizmos.DrawSphere(point, 0.3f);
        }

        // 绘制地面命中点
        Gizmos.color = Color.green;
        foreach (Vector3 point in groundHitPoints)
        {
            Gizmos.DrawSphere(point, 0.5f);
            Gizmos.DrawLine(point + Vector3.up * 0.5f, point);
        }
    }
}
