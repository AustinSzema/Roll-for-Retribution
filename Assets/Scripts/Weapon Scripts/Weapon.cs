using System;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Rigidbody))]
public abstract class Weapon : MonoBehaviour
{
    [SerializeField] public float shootForce = 6000f;
    [SerializeField] public float slamForce = 5500f;
    [SerializeField] public float pullSpeed = 60f;
    [SerializeField] public Vector3 size;
    [SerializeField] public float damage = 1;
    [SerializeField] public Color color;
    [SerializeField] public int amount;
    [SerializeField] public int maxAmount;
    [SerializeField] public float sizeInHandScale = 0.1f;

    // TODO: what the hell is this why are there two rigidbody references
    public Rigidbody Rb { get; private set; }
    
    [FormerlySerializedAs("_rigidbody")] [SerializeField] protected Rigidbody rb;
    public Sprite weaponUISprite;
    [Multiline]
    public string weaponDescription = "This is a weapon.";


    public string weaponName = "weapon";

    
    /*
    private LineRenderer lineRenderer;
    [SerializeField] private Material lineRendererMaterial;
    */


    /*public void OnUpdate()
    {
        if (!lineRenderer)
        {
            lineRenderer = gameObject.GetComponent<LineRenderer>();
            lineRenderer.startWidth = 0.01f;
            lineRenderer.endWidth = 0.01f;
        }
        else
        {
            var points = new Vector3[2];
            points[0] = transform.position;
            points[1] = GameManager.Instance.handPosition;
            lineRenderer.SetPositions(points);
            lineRenderer.material = lineRendererMaterial;
        }
        
    }*/

    private SetMaterialsTransparentWhenPulling _setMaterialsTransparentWhenPulling;
    
    public bool IsVisible()
    {
        return _setMaterialsTransparentWhenPulling.IsVisible();
    }
    private void OnEnable()
    {
        EyeballController.Instance.ModifyStats(this);
    }

    protected virtual void OnCollisionEnter(Collision other)
    {
        HitEnemy(other.gameObject);
    }

    protected virtual void OnCollisionStay(Collision other)
    {
        HitEnemy(other.gameObject);
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        HitEnemy(other.gameObject);
    }

    protected virtual void OnTriggerStay(Collider other)
    {
        HitEnemy(other.gameObject);
    }


    public virtual void Snap()
    {
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(Vector3.down * slamForce);
    }

    private void Awake()
    {
        Rb = GetComponent<Rigidbody>();
        _setMaterialsTransparentWhenPulling = GetComponent<SetMaterialsTransparentWhenPulling>();
    }


    public virtual void Shoot(Vector3 magnetForwardDirection) // public because magnet needs to access it
    {
        Vector3 offsetDirection;
        float deviationAngleX = 0f;
        float deviationAngleY = 0f;
        float deviationAngleZ = 0f;
        
        deviationAngleX = Random.Range(-20f, 20f);
        deviationAngleY = Random.Range(-20f, 20f);
        deviationAngleZ = Random.Range(-20f, 20f);
        offsetDirection = Quaternion.Euler(deviationAngleX, deviationAngleY, deviationAngleZ) *
                          magnetForwardDirection;
        rb.AddForce(offsetDirection * shootForce);
    }

    public virtual void Attract(Vector3 magnetPosition)
    {
        rb.linearVelocity = Vector3.zero;
        rb.position = Vector3.MoveTowards(rb.position, magnetPosition,
            Time.deltaTime * pullSpeed);
    }

    public void SetRotation(Quaternion targetRotation)
    {
        // Apply the rotation to the spear and its Rigidbody
        transform.rotation = targetRotation;
    }
    
    
    // Unified method to handle hitting an enemy
    protected virtual void HitEnemy(GameObject target)
    {
        // Check if the target has IDamageable and is not the player
        if (target.TryGetComponent<IDamageable>(out IDamageable damageable) && !target.TryGetComponent<PlayerController>(out _))
        {
            //Vector3 direction = (transform.position - target.transform.position).normalized;
            //rb.AddForce(direction * shootForce, ForceMode.Impulse);
            damageable.takeDamage(damage);
        }
    }

    public int GetAmount()
    {
        return amount;
    }
    
    // make a weapon pool, spawn the max amount, then only enable the amount;


}