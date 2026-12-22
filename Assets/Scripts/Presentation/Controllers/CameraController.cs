using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
	static readonly float smoothSpeed = 10f;
	static readonly Vector3 defaultRotation = new(36.512f, 0, 0);
	static readonly Vector3 defaultPosition = new(0, 1.25f, -0.82f);

	static readonly Quaternion lookDownRotation = Quaternion.Euler(90, 0, 0);
	static readonly Vector3 lookDownPosition = new(0, defaultPosition.y, 0);

	static Vector2 screenDimensions = new(Screen.width, Screen.height);
	static InputAction viewAround;
	static InputAction viewTable;

	void Start()
	{
		screenDimensions = new(Screen.width, Screen.height);
		viewAround = InputSystem.actions.FindAction("View Around");
		viewTable = InputSystem.actions.FindAction("View Table");
	}

	void Update()
	{
		if (viewTable.IsPressed())
		{
			transform.SetPositionAndRotation(
				Vector3.Lerp(transform.position, lookDownPosition, smoothSpeed * Time.deltaTime),
				Quaternion.Slerp(transform.rotation, lookDownRotation, smoothSpeed * Time.deltaTime)
			);
		}

		if (viewAround.IsPressed() && !viewTable.IsPressed())
		{
			Vector2 normalizedMouse = (Mouse.current.position.ReadValue() - screenDimensions / 2) / screenDimensions * 2;
			normalizedMouse.x = Mathf.Clamp(normalizedMouse.x, -1, 1);
			normalizedMouse.y = Mathf.Clamp(normalizedMouse.y, -1, 1) * -1;

			Quaternion targetRotation = Quaternion.Euler(
				defaultRotation.x + normalizedMouse.y * (normalizedMouse.y > 0 ? 30 : 50),
				defaultRotation.y + normalizedMouse.x * 50, 0);

			transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, smoothSpeed * Time.deltaTime);
		}

		if (!viewAround.IsPressed() && !viewTable.IsPressed())
		{
			transform.SetPositionAndRotation(
				Vector3.Lerp(transform.position, defaultPosition, smoothSpeed * Time.deltaTime),
				Quaternion.Slerp(transform.rotation, Quaternion.Euler(defaultRotation), smoothSpeed * Time.deltaTime)
			);
		}
	}
}