using UnityEngine;

public class LetterStopOnLetterContact : MonoBehaviour
{
  [SerializeField] private float stopSpeedThreshold = 0.05f;
  [SerializeField] private float settleTimeRequired = 0.12f;

  private Rigidbody rb;
  private bool stopped;
  private float stillTime;
  private int contactCount;

  private void Awake()
  {
    rb = GetComponent<Rigidbody>();
  }

  private void FixedUpdate()
  {
    if (stopped || rb == null)
    {
      return;
    }

    if (contactCount <= 0)
    {
      stillTime = 0f;
      return;
    }

    if (rb.linearVelocity.sqrMagnitude <= stopSpeedThreshold * stopSpeedThreshold)
    {
      stillTime += Time.fixedDeltaTime;
      if (stillTime >= settleTimeRequired)
      {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.constraints = RigidbodyConstraints.FreezeAll;
        stopped = true;
      }
    }
    else
    {
      stillTime = 0f;
    }
  }

  private void OnCollisionEnter(Collision collision)
  {
    if (!collision.gameObject.name.StartsWith("Letter_"))
    {
      return;
    }

    contactCount++;
  }

  private void OnCollisionExit(Collision collision)
  {
    if (!collision.gameObject.name.StartsWith("Letter_"))
    {
      return;
    }

    contactCount = Mathf.Max(0, contactCount - 1);
  }
}
