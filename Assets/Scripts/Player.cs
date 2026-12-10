using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private float shoveForce = 10f;
    private GameObject sphereChild;
    private GameObject targetChild;
    private GameObject arrowChild;
    private GameObject sputterChild;
    private Rigidbody sphereChildRB;

    private ParticleSystem.EmissionModule emissionModule;
    private ParticleSystem.MainModule mainModule;


    private float targetOscillationSpeed = Mathf.PI * 0.3f;
    private float targetOscillationWidth = 10f;
    private float offsetZ = 5f;

    private bool awake = false;

    private InputAction nudgeAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nudgeAction = GetComponent<PlayerInput>().actions["Nudge"];

        sphereChild = GameObject.Find("Sphere").gameObject;
        targetChild = GameObject.Find("TargetBase").gameObject;
        arrowChild = GameObject.Find("ArrowBase").gameObject;
        sputterChild = GameObject.Find("Sputter").gameObject;
        sphereChildRB = sphereChild.GetComponent<Rigidbody>();

        var ps = sputterChild.GetComponent<ParticleSystem>();
        emissionModule = ps.emission;
        mainModule = ps.main;


    }


    // Update is called once per frame
    void Update()
    {
        targetChild.transform.position = new Vector3(sphereChild.transform.position.x, targetChild.transform.position.y, sphereChild.transform.position.z);

        // float targetPosition = Mathf.Sin(Time.time * targetOscillationSpeed) * targetOscillationWidth;
        float targetPosition = (Mathf.Abs((Time.time * targetOscillationSpeed % 2f) - 1f) - 0.5f) * targetOscillationWidth;
        targetChild.transform.position = new Vector3(targetPosition, targetChild.transform.position.y, targetChild.transform.position.z + offsetZ);
    
        arrowChild.transform.position = sphereChild.transform.position;
        arrowChild.transform.LookAt(targetChild.transform.position);
        arrowChild.transform.rotation = Quaternion.Euler(0f, arrowChild.transform.rotation.eulerAngles.y, 0f);
    }

    private void FixedUpdate()
    {
        if (nudgeAction.IsPressed())
        {
            awake = true;

            sphereChildRB.linearVelocity = Vector3.zero;

            Vector3 direction = (targetChild.transform.position - sphereChild.transform.position).normalized;
            sphereChildRB.AddForce(direction * shoveForce, ForceMode.VelocityChange);

            emissionModule.rateOverTime = 100f;
            mainModule.startSize = 0.3f;
        }
        else
        {
            if (awake)
            {
                emissionModule.rateOverTime = 0f;
                mainModule.startSize = 0f;
            }
        }
    }
}
