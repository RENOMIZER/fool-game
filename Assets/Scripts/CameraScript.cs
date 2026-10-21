using UnityEngine;
using UnityEngine.InputSystem;

public class CameraScript : MonoBehaviour
{
	static readonly float smoothSpeed = 10f;
	static readonly Vector3 defaultCameraRotation = new(36.512f, 0, 0);
	static readonly Vector2 screenDimensions = new(Screen.width, Screen.height);
	static InputAction viewAround;

	void Start()
	{
		viewAround = InputSystem.actions.FindAction("view");
	}

	void Update()
	{
		Quaternion targetRotation;

		if (viewAround.IsPressed())
		{

			Vector2 normalizedMouse = (Mouse.current.position.ReadValue() - screenDimensions / 2) / screenDimensions * 2;
			normalizedMouse.x = Mathf.Clamp(normalizedMouse.x, -1, 1);
			normalizedMouse.y = Mathf.Clamp(normalizedMouse.y, -1, 1) * -1;

			targetRotation = Quaternion.Euler(
				defaultCameraRotation.x + normalizedMouse.y * (normalizedMouse.y > 0 ? 30 : 50),
				defaultCameraRotation.y + normalizedMouse.x * 50, 0);

			Debug.Log($"X: {Mouse.current.position.ReadValue().x}, Y: {Mouse.current.position.ReadValue().y}");
			Debug.Log($"X: {normalizedMouse.x}, Y: {normalizedMouse.y}");
		}
		else
		{
			targetRotation = Quaternion.Euler(defaultCameraRotation);
		}

		transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, smoothSpeed * Time.deltaTime);
	}
}