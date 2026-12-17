using UnityEngine;
using UnityEngine.SceneManagement;
[RequireComponent(typeof(Rigidbody2D), typeof(PlayerMotor))]
public class PlayerSlowdown : MonoBehaviour
{
private Rigidbody2D body;
private PlayerMotor motor;
// Normalne wartości gracza, zapamiętane na starcie
private float normalGravityScale;
private float normalMaxSpeed;
private float normalJumpForce;
private int slowContacts;   // ilu spowalniających platform gracz teraz dotyka
// Na starcie pobiera komponenty gracza i zapamiętuje jego normalne wartości
private void Awake()
{
body = GetComponent<Rigidbody2D>();
motor = GetComponent<PlayerMotor>();
normalGravityScale = body.gravityScale;
normalMaxSpeed = motor.maxSpeedX;
normalJumpForce = motor.jumpForce;
}
// Zapisuje się na zmianę sceny: gracz zaczyna każdy poziom z normalnymi wartościami
private void OnEnable()
{
SceneManager.sceneLoaded += OnSceneLoaded;
}
// Wypisuje się z eventu, żeby nie zostawić martwej subskrypcji
private void OnDisable()
{
SceneManager.sceneLoaded -= OnSceneLoaded;
}
// Wywoływana po wczytaniu nowego poziomu: zeruje licznik platform i przywraca normalne 
//wartości
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        slowContacts = 0;
        RestoreNormal();
    }
    // Gdy gracz dotknie czegoś: jeśli to platforma spowalniająca, ustawia graczowi jej wartości
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.TryGetComponent(out SlowPlatform platform)) return;
        slowContacts++;
        body.gravityScale = platform.gravityScale;
        motor.maxSpeedX = platform.maxSpeed;
        motor.jumpForce = platform.jumpForce;
    }
    // Gdy gracz przestanie czegoś dotykać: jeśli zszedł z ostatniej platformy spowalniającej, 
//wraca do normy
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!collision.gameObject.TryGetComponent(out SlowPlatform _)) return;
        slowContacts--;
        if (slowContacts <= 0)
        {
            slowContacts = 0;
            RestoreNormal();
        }
    }
    // Przywraca graczowi normalne wartości zapamiętane na starcie
    private void RestoreNormal()
    {
        body.gravityScale = normalGravityScale;
        motor.maxSpeedX = normalMaxSpeed;
        motor.jumpForce = normalJumpForce;
    }
}