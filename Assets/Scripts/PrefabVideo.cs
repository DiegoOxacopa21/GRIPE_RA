using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class PrefabVideo : MonoBehaviour
{
    // Definimos los dos modos posibles
    public enum ModoInteraccion
    {
        ModoVideo,      // Mover + Escalar + Play/Pause + (Billboard opcional)
        ModoDiversion   // Rotar + Escalar
    }

    [Header("Configuración General")]
    public ModoInteraccion modoActual = ModoInteraccion.ModoVideo;

    [Header("Configuración Táctil")]
    public float tiempoDobleToque = 0.3f;

    [Header("Ajustes de Video (Solo Modo Video)")]
    public bool mirarSiempreCamara = true; // Solo afecta si estás en Modo Video
    public bool bloquearEjeY = false;

    [Header("Velocidades")]
    public float velocidadRotacion = 0.2f; // Para Modo Diversión
    public float velocidadEscala = 0.005f; // Para ambos modos

    private VideoPlayer videoPlayer;
    private Camera camaraPrincipal;

    // Variables internas
    private float lastTapTime = 0f;
    private bool isDragging = false;
    private float zDistance;
    private Vector3 positionOffset;

    void Start()
    {
        camaraPrincipal = Camera.main;
        videoPlayer = GetComponentInChildren<VideoPlayer>();
        if (videoPlayer == null) Debug.LogWarning("No se encontró VideoPlayer en los hijos.");
    }

    void Update()
    {
        // 1. ESCALADO (Común a ambos modos)
        // Si hay 2 dedos, escalamos y NO hacemos nada más (ni mover ni rotar)
        if (Input.touchCount == 2)
        {
            HandleScaling();
            isDragging = false;
            return;
        }

        // 2. INPUT DE UN DEDO (Depende del modo)
        if (Input.touchCount == 1)
        {
            if (modoActual == ModoInteraccion.ModoVideo)
            {
                HandleVideoMode(); // Mover y Play/Pause
            }
            else if (modoActual == ModoInteraccion.ModoDiversion)
            {
                HandleDiversionMode(); // Rotación pura
            }
        }
        else
        {
            isDragging = false;
        }
    }

    void LateUpdate()
    {
        // El Billboard (Mirar a cámara) SOLO funciona en Modo Video
        // En modo diversión desactivamos esto para que puedas rotarlo libremente
        if (modoActual == ModoInteraccion.ModoVideo && mirarSiempreCamara && camaraPrincipal != null)
        {
            MirarHaciaCamara();
        }
    }

    // ---------------------------------------------------------
    // LÓGICA DE ESCALADO (SIN LÍMITES)
    // ---------------------------------------------------------
    private void HandleScaling()
    {
        Touch touch0 = Input.GetTouch(0);
        Touch touch1 = Input.GetTouch(1);

        Vector2 touch0PrevPos = touch0.position - touch0.deltaPosition;
        Vector2 touch1PrevPos = touch1.position - touch1.deltaPosition;

        float prevTouchDeltaMag = (touch0PrevPos - touch1PrevPos).magnitude;
        float touchDeltaMag = (touch0.position - touch1.position).magnitude;

        float deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;

        // Invertimos signo para naturalidad y aplicamos velocidad
        float scaleChange = -deltaMagnitudeDiff * velocidadEscala;

        // Aplicamos la escala directamente SIN Mathf.Clamp (Sin límites)
        float newScaleVal = transform.localScale.x + scaleChange;

        // Evitamos que sea negativo o cero absoluto para que no se invierta el modelo
        if (newScaleVal < 0.01f) newScaleVal = 0.01f;

        transform.localScale = new Vector3(newScaleVal, newScaleVal, newScaleVal);
    }

    // ---------------------------------------------------------
    // MODO VIDEO: MOVER + PLAY/PAUSE
    // ---------------------------------------------------------
    private void HandleVideoMode()
    {
        Touch touch = Input.GetTouch(0);

        // --- DOBLE TAP (PLAY/PAUSE) Y ARRASTRE ---
        if (touch.phase == TouchPhase.Began)
        {
            Ray ray = camaraPrincipal.ScreenPointToRay(touch.position);
            RaycastHit hitInfo;

            if (Physics.Raycast(ray, out hitInfo))
            {
                if (hitInfo.transform.IsChildOf(this.transform) || hitInfo.transform == this.transform)
                {
                    // Lógica Doble Toque
                    if (Time.time - lastTapTime < tiempoDobleToque)
                    {
                        ToggleVideo();
                        lastTapTime = 0;
                        isDragging = false;
                    }
                    else
                    {
                        // Toque simple: Iniciar Mover
                        lastTapTime = Time.time;
                        isDragging = true;
                        zDistance = hitInfo.distance;
                        positionOffset = transform.position - hitInfo.point;
                    }
                }
            }
        }
        else if (touch.phase == TouchPhase.Moved && isDragging)
        {
            // Lógica Mover (Arrastrar)
            Vector3 curScreenPoint = new Vector3(touch.position.x, touch.position.y, zDistance);
            Vector3 curPosition = camaraPrincipal.ScreenToWorldPoint(curScreenPoint) + positionOffset;
            transform.position = curPosition;
        }
        else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
        {
            isDragging = false;
        }
    }

    // ---------------------------------------------------------
    // MODO DIVERSION: ROTACIÓN
    // ---------------------------------------------------------
    private void HandleDiversionMode()
    {
        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {
            // Detectamos si tocamos el objeto para empezar a rotar
            Ray ray = camaraPrincipal.ScreenPointToRay(touch.position);
            RaycastHit hitInfo;
            if (Physics.Raycast(ray, out hitInfo))
            {
                if (hitInfo.transform.IsChildOf(this.transform) || hitInfo.transform == this.transform)
                {
                    isDragging = true;
                }
            }
        }
        else if (touch.phase == TouchPhase.Moved && isDragging)
        {
            // Rotación Libre
            float rotX = touch.deltaPosition.x * velocidadRotacion;
            float rotY = touch.deltaPosition.y * velocidadRotacion;

            transform.Rotate(Vector3.up, -rotX, Space.World);
            transform.Rotate(Vector3.right, rotY, Space.World);
        }
        else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
        {
            isDragging = false;
        }
    }

    // ---------------------------------------------------------
    // UTILIDADES
    // ---------------------------------------------------------
    private void MirarHaciaCamara()
    {
        transform.rotation = camaraPrincipal.transform.rotation;
        if (bloquearEjeY)
        {
            Vector3 euler = transform.rotation.eulerAngles;
            transform.rotation = Quaternion.Euler(0, euler.y, 0);
        }
    }

    private void ToggleVideo()
    {
        if (videoPlayer != null)
        {
            if (videoPlayer.isPlaying) videoPlayer.Pause();
            else videoPlayer.Play();
        }
    }
}