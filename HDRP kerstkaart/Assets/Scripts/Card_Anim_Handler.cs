using UnityEngine;

public class Card_Anim_Handler : MonoBehaviour
{
    public Animator animCard;
    public bool isOpen = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            SetBoolOn();
            animCard.SetBool("isOpen", isOpen);
        }
        if (Input.GetKeyDown(KeyCode.Backspace))
        {
            SetBoolOff();
            animCard.SetBool("isOpen", isOpen);
        }           
    }

    public void SetBoolOn()
    {  
        if (!isOpen)
        {
            isOpen = true;
        }
    }
    public void SetBoolOff()
    {
        if (isOpen)
        {
            isOpen = false;
        }
    }
}
