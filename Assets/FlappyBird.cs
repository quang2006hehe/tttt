using UnityEngine;
using UnityEngine.SceneManagement;

public class FlappyBird : MonoBehaviour
{
    Rigidbody2D rg;
    public float speed = 250f;
    public GameObject gameOverobj;

    bool isDead = false;

    void Start()
    {
        rg = GetComponent<Rigidbody2D>();
        Time.timeScale = 1f;
        gameOverobj.SetActive(false);
    }

    void Update()
    {
        if (isDead) return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            rg.linearVelocity = Vector2.zero;
            rg.AddForce(Vector2.up * speed);
        }
    }

    void GameOver()
    {
        if (isDead) return;

        isDead = true;
        gameOverobj.SetActive(true);
        Time.timeScale = 0f;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameOver();
    }

    public void ResetGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}
