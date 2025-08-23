using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DynamicCam : MonoBehaviour
{
    public GameObject camTopView;

    private void OnTriggerEnter(Collider other)
    {
        switch (other.gameObject.tag)
        {
            // Colidiu com a tag TopViewCamTrigger
            case "TopViewCamTrigger":
                camTopView.SetActive(true);
                break;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        switch (other.gameObject.tag)
        {
            // Saiu da colisao com a tag TopViewCamTrigger
            case "TopViewCamTrigger":
                camTopView.SetActive(false);
                break;
        }
    }
}
