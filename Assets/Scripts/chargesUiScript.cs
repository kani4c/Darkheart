using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;


public class chargesUiScript : MonoBehaviour
{
    public playerMovement playerMovement;

    public int dodgeCharges;

    public Object dodgeChargeBar0;

    public Object dodgeChargeBar1;

    public Object dodgeChargeBar2;


    private void Start()
    {
        dodgeChargeBar0 = GetComponent<RectTransform>();

        dodgeChargeBar1 = GetComponent<RectTransform>();

        dodgeChargeBar2 = GetComponent<RectTransform>();
    }


    void Update()
    {
        dodgeCharges = playerMovement.dodgeCharges;
        switch (dodgeCharges)
        {
            case 0:
                print("0");
                break;
            case 1:
                print("1");
                break;
            case 2:
                print("2");
                break;
        }
    }
}
