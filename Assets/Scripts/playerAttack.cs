using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using static TMPro.TMP_Compatibility;

public class playerAttack : MonoBehaviour
{
    public GameObject attackCollider;
    private void Update()
    {
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            StartCoroutine(PlayerAttack());
        }
        
    }

    IEnumerator PlayerAttack()
    {
        attackCollider.SetActive(true);

            yield return new WaitForSeconds(0.2f);

        attackCollider.SetActive(false);
    }
}
