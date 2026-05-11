using UnityEngine;

public class RunningIndicator : MonoBehaviour
{   
    // Update is called once per frame
    void Update()
    {
        transform.eulerAngles += new Vector3(0f, 0f, 1f);
    }
}
