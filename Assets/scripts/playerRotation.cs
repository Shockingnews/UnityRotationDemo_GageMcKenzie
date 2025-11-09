using UnityEngine;


public class playerRotation : MonoBehaviour
{
    public GameObject enemy;
    public GameObject upTarget;
    

    public float scale;
    public bool active;

    
    static Vector3 upward;
    static Vector3 looking;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        


    }

    // Update is called once per frame
    void Update()
    {
        looking = enemy.transform.position - transform.position;

        Quaternion enemyPos = Quaternion.LookRotation(looking);
        Quaternion playePos = transform.rotation;

        transform.rotation = Quaternion.Slerp(playePos, enemyPos, Time.deltaTime * scale);

        

        if (active)
        {
            upward = upTarget.transform.position - transform.position;
            transform.rotation = Quaternion.LookRotation(looking, upward);
        }
        

    }
}
