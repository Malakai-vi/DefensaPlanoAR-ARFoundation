using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;

public class JuegoSueloControler : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textMeshProUGUI;
    [SerializeField] GameObject prefabEnemigo;
    [SerializeField] GameObject prefabAmigo;

    [Header("Pantalla de Inicio y AR Foundation")]
    [SerializeField] GameObject panelInicio;
    [SerializeField] ARPlaneManager arPlaneManager;
    [SerializeField] LanzadorProyectiles lanzadorProyectiles;

    public bool juegoActivo = false;
    private float alturaSueloDetectado = 0f;
    private int puntuacion = 0;

    public static JuegoSueloControler instanciaJuego;

    private void Awake()
    {
        if (instanciaJuego == null)
        {
            instanciaJuego = this;
        }
    }

    void Start()
    {
        if (panelInicio != null) panelInicio.SetActive(true);
        if (arPlaneManager != null) arPlaneManager.enabled = false;
        if (lanzadorProyectiles != null) lanzadorProyectiles.enabled = false;

        depurar("");
    }

    public void PulsarComenzar()
    {
        if (panelInicio != null) panelInicio.SetActive(false);
        if (arPlaneManager != null)
        {
            arPlaneManager.enabled = true;
            arPlaneManager.trackablesChanged.AddListener(OnPlanosCambiados);
        }
        if (lanzadorProyectiles != null) lanzadorProyectiles.enabled = true;

        depurar("Apunta al suelo y mueve el móvil...");
    }

    private void OnPlanosCambiados(ARTrackablesChangedEventArgs<ARPlane> args)
    {
        if (!juegoActivo && args.added.Count > 0)
        {
            ARPlane primerPlano = args.added[0];
            alturaSueloDetectado = primerPlano.transform.position.y;
            IniciarJuego();
        }
    }

    public void ReiniciarEscena()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IniciarJuego()
    {
        if (!juegoActivo)
        {
            juegoActivo = true;
            depurar("¡Suelo detectado! Puntuación: 0");
            StartCoroutine(GenerarObjetos());
            //arPlaneManager.requestedDetectionMode = PlaneDetectionMode.None;
        }
    }

    IEnumerator GenerarObjetos()
    {
        while (juegoActivo)
        {
            yield return new WaitForSeconds(1.8f);

            Vector3 direccionHorizontal = Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized;
            if (direccionHorizontal.sqrMagnitude < 0.01f) direccionHorizontal = Vector3.forward;

            Vector3 derecha = Vector3.Cross(Vector3.up, direccionHorizontal).normalized;

            float distanciaFrente = Random.Range(1.0f, 1.8f);
            float desplazamientoLateral = Random.Range(-0.45f, 0.45f);

            Vector3 posicionSpawn = Camera.main.transform.position
                                  + direccionHorizontal * distanciaFrente
                                  + derecha * desplazamientoLateral;
            posicionSpawn.y = alturaSueloDetectado + 0.55f;

            GameObject prefabInstanciar = (Random.value > 0.4f) ? prefabEnemigo : prefabAmigo;
            GameObject obj = Instantiate(prefabInstanciar, posicionSpawn, Quaternion.identity);
            Destroy(obj, 8f);
        }
    }

    public void choqueSueloEnemigo()
    {
        puntuacion--;
        depurar("Puntuación: " + puntuacion);
    }

    public void choqueSueloAmigo()
    {
        puntuacion++;
        depurar("Puntuación: " + puntuacion);
    }

    public void depurar(string msg)
    {
        if (textMeshProUGUI != null)
            textMeshProUGUI.text = msg;
    }
}