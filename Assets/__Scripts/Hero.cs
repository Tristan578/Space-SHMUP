using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Hero : MonoBehaviour
{
    static public Hero S { get; private set; } // Singleton

    [Header("Inscribed")]
    // These fields control the movement of the ship
    public float speed = 30;
    public float rollMult = -45;
    public float pitchMult = 30;
    public GameObject projectilePrefab;
    public float projectileSpeed = 40;

    [Header("Shield Control")]
    public GameObject shieldSystemGO; // reference to parent rotator object
    public GameObject[] shieldGOs; // reference to the shield GameObjects
    public float shieldRotationSpeed = 2500f;
    private Material[] shieldMaterials; // reference to the shield's material


    [Header("Dynamic")]
    [Range(0, 4)]
    [SerializeField]
    private float _shieldLevel = 4;

    [Tooltip("This field holds a reference to the last triggering GameObject")]
    private GameObject lastTriggerGo = null;

    private void Awake()
    {
        if (S == null)
        {
            S = this; // Set the Singleton only if it's null
        } else
        {
            Debug.LogError("Hero.Awake() - Attempted to assign second Hero.S!");
        }
        
        // Get materials for both shields
        if (shieldGOs.Length > 0)
        {
            shieldMaterials = new Material[shieldGOs.Length];
            for (int i = 0; i < shieldGOs.Length; i++)
            {
                shieldMaterials[i] = shieldGOs[i].GetComponent<Renderer>().material;
            }
        }
    }

    private void Start()
    {
        UpdateShieldVisuals();
    }
    // Update is called once per frame
    void Update()
    {
        // Pull in information from the Input class
        float hAxis = Input.GetAxis("Horizontal");
        float vAxis = Input.GetAxis("Vertical");

        // change the transform.psoition based on the axes
        Vector3 pos = transform.position;
        pos.x += hAxis * speed * Time.deltaTime;
        pos.y += vAxis * speed * Time.deltaTime;
        transform.position = pos;

        // Rotate the ship to make it feel more dynamic
        transform.rotation = Quaternion.Euler(vAxis* pitchMult, hAxis * rollMult, 0);

        // Player firing
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TempFire();
        }

        // Rotate the shield every frame
        if (shieldSystemGO != null)
        {
            shieldSystemGO.transform.Rotate(Vector3.up, shieldRotationSpeed * Time.deltaTime);
        }
    }

    void TempFire()
    {
        GameObject projGO = Instantiate<GameObject>(projectilePrefab);
        projGO.transform.position = this.transform.position;
        // Note: The movement logic is now on the ProjectileHero script.
        Rigidbody projRB = projGO.GetComponent<Rigidbody>();
        if (projRB != null)
        {
            projRB.angularVelocity = Vector3.zero; // Or remove this section entirely
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Transform rootT = other.gameObject.transform.root;
        GameObject go = rootT.gameObject;

        // Make sure it's not the same triggering go as last time
        if (go == lastTriggerGo)
        {
            return;
        }

        lastTriggerGo = go;

        Enemy enemy = go.GetComponent<Enemy>();
        if (enemy != null) {  // If the shield was triggered by an enemy
            shieldLevel--; // Decrease the shield level
            Destroy(go); // Destroy the enemy
        }
        else
        {
            Debug.LogWarning("Shield trigger hit by non-enemy: " + go.gameObject.name);
        }
    }

    void UpdateShieldVisuals()
    {
        if (shieldMaterials == null || shieldMaterials.Length == 0) return; // don't run if the shield material isn't set

        // Determine the color based on the shield level
        Color shieldColor;
        switch ((int)_shieldLevel)
        {
            case 1: // Gray
                shieldColor = new Color(0.5f, 0.5f, 0.5f, 0.8f);
                break;
            case 2: // Blue
                shieldColor = new Color(0, 0.5f, 1f, 0.85f);
                break;
            case 3: // Brighter Blue
                shieldColor = new Color(0, 1f, 1f, 0.9f);
                break;
            case 4: // Green
                shieldColor = new Color(0, 1f, 0, 0.95f);
                break;
            default: // Cover level 0 and any unexpected values
                shieldColor = Color.clear; // fully transparent
                break;
        }
        
        foreach (Material mat in shieldMaterials)
        {
            mat.color = shieldColor;
        }
    }

    public float shieldLevel
    {
        get { return (_shieldLevel); }
        private set
        {
            _shieldLevel = Mathf.Min(value, 4);

            // Update shield visuals
            UpdateShieldVisuals();

            // If the shield is going to be set to less than zero
            if (value < 0)
            {
                Destroy(this.gameObject); // destroy the hero
                Main.HERO_DIED();
            }
        }
    }
}
