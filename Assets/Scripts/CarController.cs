using UnityEngine;
using System.Collections;

public class CarController : MonoBehaviour {

	public float speed = 1500f;
	public float rotationSpeed = 15f;

	public WheelJoint2D backWheel;
	public WheelJoint2D frontWheel;

	public Rigidbody2D rb;

	public float movement = 0f;
	public float rotation = 0f;

	void Update ()
	{
		if (Input.GetKeyDown(KeyCode.W))
		{
			movement = -speed;
		}
		else if (Input.GetKeyUp(KeyCode.W))
		{
			movement = 0;
		}
		if (Input.GetKeyDown(KeyCode.S))
		{
			movement = speed;
		}
		else if (Input.GetKeyUp(KeyCode.S))
		{
			movement = 0;
		}



		if (Input.GetKeyDown(KeyCode.A))
		{
			rotation = 1;
		}
		else if (Input.GetKeyUp(KeyCode.A))
		{
			rotation = 0;
		}
		if (Input.GetKeyDown(KeyCode.D))
		{
			rotation = -1;
		}
		else if (Input.GetKeyUp(KeyCode.D))
		{
			rotation = 0;
		}
		//movement = -Input.GetAxisRaw("Vertical") * speed;
		//rotation = Input.GetAxisRaw("Horizontal");

		Debug.Log("move = " + movement);
        Debug.Log("rotate = " + rotation);
    }

	void FixedUpdate ()
	{
		if (movement == 0f)
		{
			backWheel.useMotor = false;
			frontWheel.useMotor = false;
		} else
		{
			backWheel.useMotor = true;
			frontWheel.useMotor = true;

			JointMotor2D motor = new JointMotor2D { motorSpeed = movement, maxMotorTorque = 10000 };
			backWheel.motor = motor;
			frontWheel.motor = motor;
		}

		rb.AddTorque(-rotation * rotationSpeed * Time.fixedDeltaTime);
    }

}
