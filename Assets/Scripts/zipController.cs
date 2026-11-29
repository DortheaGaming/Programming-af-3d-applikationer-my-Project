using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;
using static TMPro.TMP_Compatibility;

public class zipController : MonoBehaviour
{
    private LineRenderer Web;
    public LayerMask zipAnchor;
    Vector3 offset = new Vector3(0, 1, 0);
    private Vector3 anchorPosition;
    private Swinging swing;

    private bool isZipping = false;
    [SerializeField] private float zipDuration = 1f;

    private Vector3 zipStartPosition;
    private float zipTimer;

    void Start()
    {
        swing = GetComponent<Swinging>();
        Web = GetComponent<LineRenderer>();
        Web.enabled = false;
        Web = null;
    }

    void Update()
    {
        RaycastHit hit;
        if (zipActive.canZIP == true)
        {
            if (Physics.SphereCast(transform.position + offset, 1f, transform.forward, out hit, 35, zipAnchor, QueryTriggerInteraction.UseGlobal))
            {
                Debug.Log("You're looking at a zipAnchor!");
                if (Keyboard.current.fKey.wasPressedThisFrame)
                {
                    swing.EndSwing();

                    anchorPosition = hit.transform.position;

                    zipStartPosition = transform.position;
                    zipTimer = 0f;
                    isZipping = true;

                    zipActive.zipping = true;

                    if (Web == null)
                    {
                        Web = GetComponent<LineRenderer>();
                    }
                    
                }
            }
        }

        ZipMovement();

    }
    void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == "zipAnchor")
        {
            zipActive.zipping = false;
            isZipping = false;
            Web = null;
        }
    }

    private void LateUpdate()
    {
        if (Web == null) {return;}
        if (zipActive.zipping == false)
        {
            Web.enabled = false;
            return;
        }

        Web.enabled = true;

        Web.SetPosition(0, transform.position + Vector3.up * 1.2f);
        Web.SetPosition(1, anchorPosition);
    }

    void ZipMovement()
    {
        if (!isZipping)
            return;

        zipTimer += Time.deltaTime;

        float progress = Mathf.Clamp01(zipTimer / zipDuration);

        Vector3 newPosition = Vector3.Lerp(
            zipStartPosition,
            anchorPosition,
            progress
        );

        CharacterController cc = GetComponent<CharacterController>();

        cc.Move(newPosition - transform.position);

        if (progress >= 1f)
        {
            isZipping = false;
            zipActive.zipping = false;
        }
    }

}
