using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Deliver_at_checkpoint : MonoBehaviour
{
    public string street_or_block_name;
        [SerializeField]TextMeshPro namme_sign;
    public string number;
        [SerializeField]TextMeshPro number_sign;

    void OnValidate()
    {
        if(namme_sign != null)
        {
            namme_sign.text = street_or_block_name;
        }
        if(number_sign != null)
        {
            number_sign.text = number.ToString();
        }   
    }
}
