using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomBillboard : MonoBehaviour
{
    [SerializeField] Billboard billboard;
    [SerializeField] List<Add> possibleBillboards;


    public void RandomizeBillboard()
    {
        if (possibleBillboards.Count == 0) return;
        int index = Random.Range(0, possibleBillboards.Count);
        billboard.SetAdvertisement(possibleBillboards[index]);
    }
}
