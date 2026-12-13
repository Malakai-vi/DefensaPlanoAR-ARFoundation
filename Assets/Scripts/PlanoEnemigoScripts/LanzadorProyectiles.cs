using UnityEngine;
using UnityEngine.InputSystem;

public class LanzadorProyectiles : MonoBehaviour
{
    [SerializeField] private GameObject prefabProyectil;
    [SerializeField] private float velocidadDisparo = 12f;

    [Header("Audio de Disparo")]
    [SerializeField] private AudioSource fuenteSonido;
    [SerializeField] private AudioClip sonidoDisparo;

    private float tiempoUltimoDisparo = 0f;
    private float cadenciaDisparo = 0.25f;

    void Update()
    {
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame &&
            Time.time - tiempoUltimoDisparo > cadenciaDisparo)
        {
            tiempoUltimoDisparo = Time.time;

            // Opción activa: dispara exactamente hacia el punto de la pantalla donde toca el dedo
            Vector2 posicionPantalla = Touchscreen.current.primaryTouch.position.ReadValue();

            // Opción alternativa (descomentar esta línea y comentar la anterior para disparar siempre al centro de la mirilla):
            // Vector2 posicionPantalla = new Vector2(Screen.width / 2f, Screen.height / 2f);

            Ray rayo = Camera.main.ScreenPointToRay(posicionPantalla);

            Vector3 puntoObjetivo;
            if (Physics.Raycast(rayo, out RaycastHit impacto, 20f))
            {
                puntoObjetivo = impacto.point;
            }
            else
            {
                puntoObjetivo = rayo.GetPoint(10f);
            }

            Vector3 posicionSalida = Camera.main.transform.position + (rayo.direction * 0.2f);
            Vector3 direccionExacta = (puntoObjetivo - posicionSalida).normalized;

            GameObject bala = Instantiate(prefabProyectil, posicionSalida, Quaternion.LookRotation(direccionExacta));
            Rigidbody rb = bala.GetComponent<Rigidbody>();
            rb.useGravity = false;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.linearVelocity = direccionExacta * velocidadDisparo;

            // Reproducir el clip usando la fuente de sonido asignada en el Inspector
            if (fuenteSonido != null)
            {
                if (sonidoDisparo != null)
                {
                    fuenteSonido.PlayOneShot(sonidoDisparo);
                }
                else
                {
                    fuenteSonido.Play();
                }
            }

            Destroy(bala, 3f);
        }
    }
}
