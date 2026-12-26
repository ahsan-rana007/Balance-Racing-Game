using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
//using UnityEngine.Windows.Speech;

public class UIButtonController : MonoBehaviour
{
    public string axisName;// Name of the vertical input axis in the Input Manager
    public bool forward;
    float inputValue = 1f;
    private Button button;
    private CarController _carController;

    private void Awake()
    {
        _carController = FindObjectOfType<CarController>();
    }

    public void onButtonDown()
    {
        if(axisName == "move")
        {
            if(forward)
            {
                _carController.movement = -_carController.speed;
            }
            else
            {
                _carController.movement = _carController.speed;
            }
        }

        if(axisName == "rotate")
        {
            if (forward)
            {
                _carController.rotation = 1;
            }
            else
            {
                _carController.rotation = -1;
            }
        }
    }

    public void onButtonUp()
    {
        if (axisName == "move")
        {
            _carController.movement = 0;
        }

        if (axisName == "rotate")
        {
            _carController.rotation = 0;
        }
    }
}
