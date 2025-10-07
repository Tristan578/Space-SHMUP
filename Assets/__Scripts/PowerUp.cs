using TMPro;
using UnityEngine;

[RequireComponent(typeof(BoundsCheck))]
public class PowerUp : MonoBehaviour
{
    [Header("Inscribed")]
    [Tooltip("x holds a min value and y a max value for a Random.Range")]
    public Vector2 rotMinManx = new Vector2(15, 90);
    [Tooltip("x holds a min value and y a max value for a Random.Range")]
    public Vector2 driftMinMax = new Vector2(.25f, 2);
    public float lifeTime = 10;
    public float fadeTime = 4;

    [Header("Dynamic")]
    // >>> FIX 1: The simple public field has been DELETED. <<<
    // public eWeaponType type; // This line was removed.

    public GameObject cube;
    public TextMesh letter;
    public Vector3 rotPerSecond;
    public float birthTime;

    // >>> FIX 2: A private "backing field" has been ADDED. <<<
    // The public property below will get and set this private variable.
    private eWeaponType _type;

    private Rigidbody rigid;
    private BoundsCheck bndCheck;
    private Material cubeMat;

    void Awake()
    {
        cube = transform.GetChild(0).gameObject;
        letter = GetComponent<TextMesh>();
        rigid = GetComponent<Rigidbody>();
        bndCheck = GetComponent<BoundsCheck>();
        cubeMat = cube.GetComponent<Renderer>().material;

        Vector3 vel = Random.onUnitSphere;
        vel.z = 0;
        vel.Normalize();

        vel *= Random.Range(driftMinMax.x, driftMinMax.y);
        rigid.linearVelocity = vel;

        transform.rotation = Quaternion.identity;

        rotPerSecond = new Vector3(
            Random.Range(rotMinManx.x, rotMinManx.y),
            Random.Range(rotMinManx.x, rotMinManx.y),
            Random.Range(rotMinManx.x, rotMinManx.y));

        birthTime = Time.time;
    }

    void Update()
    {
        cube.transform.rotation = Quaternion.Euler(rotPerSecond * Time.time);

        float u = (Time.time - (birthTime + lifeTime)) / fadeTime;
        if (u >= 1)
        {
            Destroy(this.gameObject);
            return;
        }

        if (u > 0)
        {
            Color c = cubeMat.color;
            c.a = 1f - u;
            cubeMat.color = c;

            c = letter.color;
            c.a = 1f - (u * 0.5f);
            letter.color = c;
        }

        if (!bndCheck.isOnScreen)
        {
            Destroy(this.gameObject);
        }
    }

    // This property now correctly accesses the private _type field.
    public eWeaponType type
    {
        get { return _type; }
        set { SetType(value); }
    }

    public void SetType(eWeaponType wt)
    {
        WeaponDefinition def = Main.GET_WEAPON_DEFINITION(wt);
        cubeMat.color = def.powerUpColor;
        letter.text = def.letter;
        // >>> FIX 3: Assign the value to the private field to prevent a recursive loop. <<<
        _type = wt;
    }

    public void AbsorbedBy(GameObject target)
    {
        // Play power-up collection sound
        if (WeaponAudioManager.S != null)
        {
            WeaponAudioManager.S.PlayPowerUpCollectSound();
        }

        Destroy(this.gameObject);
    }
}
