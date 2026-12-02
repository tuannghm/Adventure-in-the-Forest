using UnityEngine;
public class Maker_Movement  : MonoBehaviour
{
    [SerializeField] private float moveHeight = 0.15f;
    [SerializeField] private float moveSpeed = 2f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.localPosition;
    }

    private void Update()
    {
        float y = Mathf.Sin(Time.time * moveSpeed) * moveHeight;

        transform.localPosition = startPosition + Vector3.up * y;
    }
}