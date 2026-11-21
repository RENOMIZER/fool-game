using UnityEngine;

public static class VectorUtility
{
	public static Vector3 RandomOffset(this Vector3 vec, float minX = 0, float maxX = 0, float minY = 0, float maxY = 0, float minZ = 0, float maxZ = 0)
	{
		return new Vector3(
			vec.x + Random.Range(minX, maxX),
			vec.y + Random.Range(minY, maxY),
			vec.z + Random.Range(minZ, maxZ)
		);
	}
}