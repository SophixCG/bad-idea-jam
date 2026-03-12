using UnityEngine;

public class PickupController : MonoBehaviour
{
    [Header("Pickup Settings")]
    [SerializeField] Transform holdArea;
    private GameObject heldObj;
    private Rigidbody heldObjRB;

    [Header("Physics Parameters")]
    [SerializeField] private float pickupRange;
    [SerializeField] private float pickupForce = 150.0f;

    [Header("Carrying")]
    public float speedPenaltyPerUnit = 0.5f;

    private PlayerMovement playerMovement;

void Start()
{
    playerMovement = GameObject.FindGameObjectWithTag("playerMovement").GetComponent<PlayerMovement>();
}

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (heldObj == null)
            {
                RaycastHit hit;
                if (Physics.Raycast(transform.position, transform.forward, out hit, pickupRange))
                    PickupObject(hit.transform.gameObject);
            }
            else
            {
                DropObject();
            }
        }

        if (heldObj != null)
            MoveObject();
    }

    void MoveObject()
    {
        if (Vector3.Distance(heldObj.transform.position, holdArea.position) > 0.1f)
        {
            Vector3 moveDirection = holdArea.position - heldObj.transform.position;
            heldObjRB.AddForce(moveDirection * pickupForce);
        }
    }

    void PickupObject(GameObject pickObj)
    {
        if (!pickObj.TryGetComponent(out heldObjRB)) return;

        heldObjRB.useGravity = false;
        heldObjRB.drag = 10;
        heldObjRB.constraints = RigidbodyConstraints.FreezeRotation;
        heldObjRB.transform.parent = holdArea;
        heldObj = pickObj;

        UpdateSpeedFromMass(heldObjRB.mass);
    }

    void DropObject()
    {
        if (heldObj == null || heldObjRB == null) return;

        heldObjRB.useGravity = true;
        heldObjRB.drag = 1;
        heldObjRB.constraints = RigidbodyConstraints.None;
        heldObj.transform.parent = null;
        heldObj = null;
        heldObjRB = null;

        playerMovement.RestoreSpeed();
    }

    void UpdateSpeedFromMass(float mass)
    {
        float newSpeed = Mathf.Max(1f, playerMovement.ogSpeed - (mass * speedPenaltyPerUnit));
        playerMovement.moveSpeed = newSpeed;
    }

    void OnDrawGizmos()
    {
        if (holdArea == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(holdArea.position, 0.5f);
    }
}