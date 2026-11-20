
using System;
using UnityEngine;

public class CardMovement : MonoBehaviour
{
	public enum Space
	{
		Local,
		World
	}

	[SerializeField]
	private readonly AnimationCurve movementCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

	public bool IsMoving { get; private set; }

	public event Action OnMovementCompleted;

	private Space movementSpace;

	private Vector3 startPosition;
	private Vector3 targetPosition;

	private Quaternion startRotation;
	private Quaternion targetRotation;

	private bool movePosition;
	private bool moveRotation;

	private float duration;
	private float elapsed;

	public void MoveLocal(Vector3? position = null, Quaternion? rotation = null, float duration = 0.25f)
	{
		StartMovement(Space.Local, position, rotation, duration);
	}

	public void MoveWorld(Vector3? position = null, Quaternion? rotation = null, float duration = 0.25f)
	{
		StartMovement(Space.World, position, rotation, duration);
	}

	private void StartMovement(Space space, Vector3? position, Quaternion? rotation, float duration)
	{
		if (!position.HasValue && !rotation.HasValue) return;

		movementSpace = space;

		movePosition = position.HasValue;
		moveRotation = rotation.HasValue;

		if (space == Space.Local)
		{
			startPosition = transform.localPosition;
			startRotation = transform.localRotation;
		}
		else
		{
			startPosition = transform.position;
			startRotation = transform.rotation;
		}

		targetPosition = position ?? startPosition;
		targetRotation = rotation ?? startRotation;

		this.duration = Mathf.Max(0, duration);
		elapsed = 0;

		IsMoving = true;

		if (this.duration == 0) FinishMovement();
	}

	private void Update()
	{
		if (!IsMoving) return;

		elapsed += Time.deltaTime;

		float t = Mathf.Clamp01(elapsed / duration);
		float easedT = movementCurve.Evaluate(t);

		Vector3 position = Vector3.Lerp(startPosition, targetPosition, easedT);
		Quaternion rotation = Quaternion.Slerp(startRotation, targetRotation, easedT);

		if (movementSpace == Space.Local)
		{
			if (movePosition) transform.localPosition = position;
			if (moveRotation) transform.localRotation = rotation;
		}
		else
		{
			if (movePosition) transform.position = position;
			if (moveRotation) transform.rotation = rotation;
		}

		if (t >= 1) FinishMovement();
	}

	private void FinishMovement()
	{
		if (movementSpace == Space.Local)
		{
			if (movePosition) transform.localPosition = targetPosition;
			if (moveRotation) transform.localRotation = targetRotation;
		}
		else
		{
			if (movePosition) transform.position = targetPosition;
			if (moveRotation) transform.rotation = targetRotation;
		}

		IsMoving = false;
		OnMovementCompleted?.Invoke();
	}

	public void CancelMovement()
	{
		IsMoving = false;
	}
}
