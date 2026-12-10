using UnityEngine;

public class BowlingPin : MonoBehaviour
{
    public bool fallen = false;


    private GameObject pin;
    private float fallenThreshold = 22.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pin = transform.GetChild(0).gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        float uprightness = Vector3.Dot(pin.transform.up, Vector3.up);

        if (!fallen && (uprightness < 0.5f || pin.transform.position.y < -5f))
        {
            Debug.Log("Pin has fallen!");
            fallen = true;
        }
    }
}
