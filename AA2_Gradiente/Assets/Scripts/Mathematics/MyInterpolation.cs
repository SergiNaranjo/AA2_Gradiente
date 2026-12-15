using System;
using UnityEngine;

public static class MyInterpolation
{
	public static MyQuaternion Slerp( MyQuaternion q0 , MyQuaternion q1, float t)
	{
		t = Mathf.Clamp01(t);

		q0 = q0.Normalize();
		q1 = q1.Normalize();

		float dot = MyQuaternion.ScalarProduct(q0, q1);

		if (dot < 0f)
		{
			q1 = MyQuaternion.ProductByScalar(q1, -1f);
			dot = -dot;
		}

		dot = MyMath.Clamp(dot, -1f, 1f);

		if (dot > 0.9995f)
		{
			MyQuaternion result = MyQuaternion.Sum(
					MyQuaternion.ProductByScalar(q0, 1f - t),
					MyQuaternion.ProductByScalar(q1, t)
				);

			return result.Normalize();
		}

		float omega = (float)Math.Acos(dot);
		float sinOmega = (float)Math.Sin(omega);

		float weight0 = (float)Math.Sin((1f - t) * omega) / sinOmega;
		float weight1 = (float)Math.Sin(t * omega) / sinOmega;

		MyQuaternion interpolated = MyQuaternion.Sum(
				MyQuaternion.ProductByScalar(q0, weight0),
				MyQuaternion.ProductByScalar(q1, weight1)
			);

		return interpolated.Normalize();
	}

	public static MyQuaternion Slerp(MyQuaternion q_0, float angle, MyVector3 axis, float time) { 
	 
		MyQuaternion finalQuaternion = new MyQuaternion(axis, angle);

		return Slerp(q_0, finalQuaternion, time);
	
	}
}
