using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
	static readonly float smoothSpeed = 10f;
	static readonly Vector3 defaultRotation = new(36.512f, 0, 0);
	static readonly Vector3 defaultPosition = new(0, 1.25f, -0.82f);
	static readonly Vector2 screenDimensions = new(Screen.width, Screen.height);
	static InputAction viewAround;
	static InputAction viewTable;
	static Quaternion targetRotation;
	static Vector3 targetPosition;

	void Start()
	{
		viewAround = InputSystem.actions.FindAction("View Around");
		viewTable = InputSystem.actions.FindAction("View Table");
	}

	void Update()
	{
		if (viewTable.IsPressed())
		{
			targetRotation = Quaternion.Euler(90, 0, 0);
			targetPosition = new Vector3(0, defaultPosition.y, 0);
		}
		else if (viewAround.IsPressed())
		{
			Vector2 normalizedMouse = (Mouse.current.position.ReadValue() - screenDimensions / 2) / screenDimensions * 2;
			normalizedMouse.x = Mathf.Clamp(normalizedMouse.x, -1, 1);
			normalizedMouse.y = Mathf.Clamp(normalizedMouse.y, -1, 1) * -1;

			targetRotation = Quaternion.Euler(
				defaultRotation.x + normalizedMouse.y * (normalizedMouse.y > 0 ? 30 : 50),
				defaultRotation.y + normalizedMouse.x * 50, 0);
			targetPosition = defaultPosition;
		}
		else
		{
			targetRotation = Quaternion.Euler(defaultRotation);
			targetPosition = defaultPosition;
		}

		transform.SetPositionAndRotation(
			Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime),
			Quaternion.Slerp(transform.rotation, targetRotation, smoothSpeed * Time.deltaTime)
		);
	}
}