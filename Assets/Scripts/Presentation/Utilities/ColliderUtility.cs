using UnityEngine;

public static class ColliderUtility
{
	public static Vector3 GetRandomClosestFlatPoint(Collider collider, GameObject obj)
	{
		Bounds bounds = collider.bounds;
		Vector3 objPos = obj.transform.position;

		float minXDist = Mathf.Abs(objPos.x - bounds.min.x);
		float maxXDist = Mathf.Abs(objPos.x - bounds.max.x);
		float minZDist = Mathf.Abs(objPos.z - bounds.min.z);
		float maxZDist = Mathf.Abs(objPos.z - bounds.max.z);

		float closestDist = Mathf.Min(minXDist, maxXDist, minZDist, maxZDist);

		Bounds halfBounds = bounds;

		if (closestDist == minXDist)
		{
			halfBounds.max = new Vector3(bounds.center.x, bounds.max.y, bounds.max.z);
		}
		else if (closestDist == maxXDist)
		{
			halfBounds.min = new Vector3(bounds.center.x, bounds.min.y, bounds.min.z);
		}
		else if (closestDist == minZDist)
		{
			halfBounds.max = new Vector3(bounds.max.x, bounds.max.y, bounds.center.z);
		}
		else
		{
			halfBounds.min = new Vector3(bounds.min.x, bounds.min.y, bounds.center.z);
		}

		return _GetRandomFlatPoint(halfBounds);
	}

	private static Vector3 _GetRandomFlatPoint(Bounds bounds)
	{
		return new Vector3(
			Random.Range(bounds.min.x, bounds.max.x),
			bounds.min.y,
			Random.Range(bounds.min.z, bounds.max.z)
		);
	}

	public static Vector3 GetRandomFlatPoint(Collider collider)
	{
		return _GetRandomFlatPoint(collider.bounds);
	}
}