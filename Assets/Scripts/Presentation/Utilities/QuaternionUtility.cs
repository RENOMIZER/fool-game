using UnityEngine;

public static class QuaternionUtility
{
	public static Quaternion RandomEulerOffset(this Quaternion rot, float minX = 0, float maxX = 0, float minY = 0, float maxY = 0, float minZ = 0, float maxZ = 0)
	{
		return Quaternion.Euler(
			rot.eulerAngles.x + Random.Range(minX, maxX),
			rot.eulerAngles.y + Random.Range(minY, maxY),
			rot.eulerAngles.z + Random.Range(minZ, maxZ)
		);
	}
}