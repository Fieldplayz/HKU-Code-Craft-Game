using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class EnemyMover : MonoBehaviour
{
    [SerializeField] private List<Waypoint> path = new List<Waypoint>();
    [SerializeField] [Range(0f, 5f)] private float speed = 1f;

    private Enemy enemy;
    private float alteredSpeed;

    void OnEnable()
    {
        FindPath();
        ReturnToPath();
        StartCoroutine(FollowPath());
    }

    private void Start()
    {
        enemy = GetComponent<Enemy>();
        alteredSpeed = speed;
    }

    private void FindPath()
    {
        path.Clear();

        GameObject parent = GameObject.FindGameObjectWithTag("Path");

        foreach(Transform child in parent.transform)
        {
            Waypoint waypoint = child.GetComponent<Waypoint>();
            
            if(waypoint != null)
            {
                path.Add(waypoint);
            }
            
        }
    }

    private void ReturnToPath()
    {
        transform.position = path[0].transform.position;
    }

    private void FinishPath()
    {
        gameObject.GetComponent<EnemyHealth>().NotifyAndCleanup();
        Destroy(gameObject);
    }

    private IEnumerator FollowPath()
    {
        foreach(Waypoint waypoint in path)
        {
            Vector3 startPosition = transform.position;
            Vector3 endPosition = waypoint.transform.position;
            float travelPercent = 0f;

            transform.LookAt(endPosition);

            while(travelPercent < 1f)
            {
                travelPercent += Time.deltaTime * (speed * alteredSpeed);
                transform.position = Vector3.Lerp(startPosition, endPosition, travelPercent);
                yield return new WaitForEndOfFrame();
            }
            
        }

        FinishPath();
    }

    public void AlterSpeed(float speedDecreaser)
    {
        alteredSpeed = speedDecreaser;
    }
}
