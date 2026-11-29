using UnityEngine;

public class zipZone : MonoBehaviour
{
    private zipActive zip;
    private void Start()
    {
        zip = GetComponentInParent<zipActive>();
    }

    void OnTriggerEnter(Collider collision)
    {
        zip.playerEnterZone();
    }

    void OnTriggerExit(Collider collision)
    {
        zip.playerExitZone();
    }
}
