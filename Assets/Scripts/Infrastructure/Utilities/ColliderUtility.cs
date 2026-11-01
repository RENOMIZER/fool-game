using UnityEngine;

public static class ColliderUtility
{
	public static Vector3 GetRandomFlatPoint(Collider collider)
	{
		Bounds bounds = collider.bounds;

		return new Vector3(
			Random.Range(bounds.min.x, bounds.max.x),
			bounds.min.y,
			Random.Range(bounds.min.z, bounds.max.z)
		);
	}
}