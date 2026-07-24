using UnityEngine;
using System.Collections;

public class ElevatorSwitch : MonoBehaviour
{
    [SerializeField] private ElevatorController elevator;
    [SerializeField] private float pressDepth = 0.08f;
    [SerializeField] private float pressSpeed = 8f;

    private Vector3 startPos;
    private bool pressed = false;

    void Start()
    {
        startPos = transform.localPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || pressed)
            return;

        pressed = true;

        StartCoroutine(PressButton());

        elevator.Activate();
    }

    IEnumerator PressButton()
    {
        Vector3 targetPos = startPos - Vector3.up * pressDepth;

        while (Vector3.Distance(transform.localPosition, targetPos) > 0.001f)
        {
            transform.localPosition = Vector3.Lerp(
                transform.localPosition,
                targetPos,
                pressSpeed * Time.deltaTime);

            yield return null;
        }

        transform.localPosition = targetPos;
    }

    IEnumerator ReleaseButton()
    {
        while (Vector3.Distance(transform.localPosition, startPos) > 0.001f)
        {
            transform.localPosition = Vector3.Lerp(
                transform.localPosition,
                startPos,
                pressSpeed * Time.deltaTime);

            yield return null;
        }

        transform.localPosition = startPos;
        pressed = false;
    }

    public void ResetButton()
    {
        StartCoroutine(ReleaseButton());
    }
}