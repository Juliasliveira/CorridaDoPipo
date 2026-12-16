using UnityEngine;
using UnityEngine.SceneManagement;

public class Chaser : MonoBehaviour
{
    public Transform player;
    public float speed = 2.5f;
    public float catchDistance = 1.8f;
    public float startDelay = 2f;

    float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < startDelay) return;

        transform.position += Vector3.right * speed * Time.deltaTime;

        if (Vector2.Distance(transform.position, player.position) < catchDistance)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}