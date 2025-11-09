using UnityEngine;


public class rotateingcubes : MonoBehaviour
{
    public GameObject cube;
    
    
    public float ampltude;
    public float scale;

    static Vector3 cubeLooking;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        


    }

    // Update is called once per frame
    void Update()
    {
         cubeLooking = transform.position - cube.transform.position;

        
        cube.transform.rotation = Quaternion.Slerp(cube.transform.rotation, Quaternion.LookRotation(cubeLooking), Time.deltaTime * scale);
        
        cube.transform.Translate(Vector3.forward * Time.deltaTime);


        float Axis = Mathf.Sin(Time.time) * ampltude;

        transform.eulerAngles = new Vector3 (0f, Axis, 0f);

    }
}
