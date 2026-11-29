using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;


public class zipActive : MonoBehaviour
{
    public GameObject zipAnchor;
    public GameObject zipZone;
    static public bool canZIP = false;
    static public bool zipping = false;

    public Material inactive;
    public Material active;
    
    public void playerEnterZone()
    {
        anchorSetActive();
        canZIP = true;
        Debug.Log("canZIP is true");
    }
    public void playerExitZone()
    {
        anchorSetinActive();
        canZIP = false;
        Debug.Log("canZIP is false");
    }

    void anchorSetActive()
    {
            zipAnchor.GetComponent<Renderer>().material = active;
    }

    void anchorSetinActive()
    {
        zipAnchor.GetComponent<Renderer>().material = inactive;
    }
}
