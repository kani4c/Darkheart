using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;


public class chargesUi : MonoBehaviour
{
    public playerMovement playerMovement;

    private float dodgeCharges;

    public Object dodgeChargeBar0;
    public Object dodgeChargeBar1;
    public Object dodgeChargeBar2;
    public RectTransform dodgeChargeBar0Transform;
    public RectTransform dodgeChargeBar1Transform;
    public RectTransform dodgeChargeBar2Transform;

    private Vector2 sizeOfBarsWhileInvisible = new Vector2(0, 0);
    private Vector2 sizeOfBars = new Vector2(100, 100);


    private void Start()
    {
        dodgeChargeBar0Transform = dodgeChargeBar0.GetComponent<RectTransform>();
        dodgeChargeBar1Transform = dodgeChargeBar1.GetComponent<RectTransform>();
        dodgeChargeBar2Transform = dodgeChargeBar2.GetComponent<RectTransform>();
    }


    public void Update()
    {
        dodgeCharges = playerMovement.dodgeCharges;
        switch (dodgeCharges)
        {
            case 0:
                dodgeChargeBar0Transform.sizeDelta = sizeOfBarsWhileInvisible;
                break;
            case 1:
                if(dodgeChargeBar0Transform.sizeDelta == sizeOfBarsWhileInvisible)
                {
                    dodgeChargeBar0Transform.sizeDelta = sizeOfBars;
                }
                dodgeChargeBar1Transform.sizeDelta = sizeOfBarsWhileInvisible;
                break;
            case 2:
                if(dodgeChargeBar1Transform.sizeDelta == sizeOfBarsWhileInvisible || dodgeChargeBar1Transform.sizeDelta == sizeOfBarsWhileInvisible)
                {
                    dodgeChargeBar0Transform.sizeDelta = sizeOfBars;
                    dodgeChargeBar1Transform.sizeDelta = sizeOfBars;
                }
                dodgeChargeBar2Transform.sizeDelta = sizeOfBarsWhileInvisible;
                break;
            case 3:
                if(dodgeChargeBar2Transform.sizeDelta == sizeOfBarsWhileInvisible)
                {
                    dodgeChargeBar2Transform.sizeDelta = sizeOfBars;
                }
                break;
        }
    }
}
