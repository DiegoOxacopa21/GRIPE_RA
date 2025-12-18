using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.Video;

[System.Serializable]
public struct CombinacionVirusAudio
{
    public int indiceH;
    public int indiceN;
    public AudioClip audioExplicativo;
}

public class Stage_Virus : StageBase
{
    [Header("--- REFERENCIAS VUFORIA ---")]
    public GameObject vuforiaPlaneFinder;
    public GameObject midAirStageAnchor;
    public GameObject panelInstruccionMidAir;

    [Header("--- FASE A: ESTRUCTURA (Slider) ---")]
    public GameObject panelSliderAnatomia;
    public Slider sliderAnatomia;
    public TextMeshProUGUI textoNombreParte;
    public GameObject botonAnalizarTipos;
    public AudioClip audioInicioEstructura;
    public AudioClip audioFinalSlider;
    public AudioClip sfxBotonAparece;

    [Header("--- MODELO UNIFICADO (Importante) ---")]
    [Tooltip("Arrastra aquí el objeto padre 'viruspartes'")]
    public Transform contenedorModeloVirus;
    [Tooltip("Arrastra aquí los hijos en orden: ARN, Capside, Envoltura, etc.")]
    public GameObject[] partesDelVirus;
    public float velocidadRotacion = 0.4f;
    public GameObject[] etiquetasFlotantes;

    [Header("--- FASE B: TIPOS ---")]
    public GameObject panelFaseTipos;
    public TextMeshProUGUI textoCombinacionVirus;
    public GameObject botonConfirmarTipo;
    public List<CombinacionVirusAudio> listaCombinaciones;

    [Header("--- RENDERERS PARA COLOR (Fase B) ---")]
    public Renderer rendererPicosH;
    public Renderer rendererPicosN;
    public Color[] coloresH;
    public Color[] coloresN;

    [Header("--- AUDIOS GENERALES ---")]
    public AudioClip audioLoopEscaneo;
    public AudioClip audioAlPosicionar;
    public AudioClip audioCambioTipo;
    public AudioClip audioIntroFaseB;

    [Header("--- AUDIOS FASE A (Partes) ---")]
    public AudioClip[] audiosExplicativos;
    public AudioClip audioFaseCompletada;

    [Header("--- FASE C: INFECCIÓN ---")]
    public GameObject prefabVirusEnemigo;
    public GameObject panelContenedorErrores;
    public Image[] imagenesErrores;
    public float radioSpawn = 1.5f;
    public int cantidadTotalParaColapso = 20;

    [Header("--- AUDIOS FASE C ---")]
    public AudioClip audioAlertaMultiplicacion;
    public AudioClip audioMusicaFondoTension;
    public AudioClip audioImpactoPantalla;
    public AudioClip audioFalloSistema;

    [Header("--- FASE D: FINAL ---")]
    public AudioClip audioVozFinal;
    public GameObject prefabVideoFinal;
    public GameObject panelUIFinalizar;

    // Variables internas
    private int pasoAnterior = -1;
    private bool posicionamientoConfirmado = false;
    private int indiceH = 1;
    private int indiceN = 1;

    // Variables Control Fase D
    private bool enFaseFinal = false;
    private int contadorSpawnsFaseD = 0;

    // [CORRECCIÓN] Variable para guardar la referencia del video clonado
    private GameObject videoInstanciado;

    public static bool SePuedenExplotarVirus = false;

    // ---------------------------------------------------------
    // INICIO
    // ---------------------------------------------------------
    public override void InitStage()
    {
        base.InitStage();
        SePuedenExplotarVirus = false;

        // Limpiezas UI
        if (panelFaseTipos != null) panelFaseTipos.SetActive(false);
        if (panelContenedorErrores != null) panelContenedorErrores.SetActive(false);
        foreach (var img in imagenesErrores) if (img) img.gameObject.SetActive(false);
        if (panelUIFinalizar != null) panelUIFinalizar.SetActive(false);
        if (panelSliderAnatomia != null) panelSliderAnatomia.SetActive(false);
        if (botonAnalizarTipos != null) botonAnalizarTipos.SetActive(false);

        // Limpieza Vuforia
        if (vuforiaPlaneFinder != null) vuforiaPlaneFinder.SetActive(false);
        if (panelInstruccionMidAir != null) panelInstruccionMidAir.SetActive(false);

        enFaseFinal = false;
        contadorSpawnsFaseD = 0;
        videoInstanciado = null; // Resetear referencia

        // --- LÓGICA DE MODELO RESTAURADA ---
        if (contenedorModeloVirus != null) contenedorModeloVirus.gameObject.SetActive(true);
        ActualizarVisualesFaseA(0);

        // Rutina de inicio
        StartCoroutine(RutinaEsperarAudioIntro());
    }

    public override void UpdateStage()
    {
        base.UpdateStage();
        if (posicionamientoConfirmado && !enFaseFinal) ManejarRotacion();
    }

    // ---------------------------------------------------------
    // FASE A: ESTRUCTURA
    // ---------------------------------------------------------
    private IEnumerator RutinaEsperarAudioIntro()
    {
        if (gameManager.sfxSource != null) gameManager.sfxSource.loop = false;

        if (audioInicioEstructura != null)
        {
            gameManager.ReproducirSFX(audioInicioEstructura);
            yield return new WaitForSeconds(audioInicioEstructura.length);
        }
        else if (audioAlIniciar != null)
        {
            yield return new WaitForSeconds(audioAlIniciar.length - 0.5f);
        }

        if (!posicionamientoConfirmado)
        {
            if (vuforiaPlaneFinder != null) vuforiaPlaneFinder.SetActive(true);
            if (panelInstruccionMidAir != null) MostrarPanelPulsante(panelInstruccionMidAir);

            if (audioLoopEscaneo != null && gameManager.sfxSource != null)
            {
                gameManager.sfxSource.clip = audioLoopEscaneo;
                gameManager.sfxSource.loop = true;
                gameManager.sfxSource.Play();
            }
        }
    }

    public void ConfirmarPosicionamiento()
    {
        if (enFaseFinal) return;

        posicionamientoConfirmado = true;

        if (vuforiaPlaneFinder != null) vuforiaPlaneFinder.SetActive(false);
        if (panelInstruccionMidAir != null) panelInstruccionMidAir.SetActive(false);

        if (gameManager.sfxSource != null) { gameManager.sfxSource.Stop(); gameManager.sfxSource.loop = false; }
        if (audioAlPosicionar != null) gameManager.ReproducirSFX(audioAlPosicionar);

        AlternarPanel(panelSliderAnatomia);

        if (sliderAnatomia != null)
        {
            sliderAnatomia.wholeNumbers = true;
            sliderAnatomia.minValue = 0;
            sliderAnatomia.maxValue = 5;
            sliderAnatomia.value = 0;
            sliderAnatomia.onValueChanged.AddListener(OnSliderCambio);
        }

        if (contenedorModeloVirus != null) contenedorModeloVirus.gameObject.SetActive(true);
        ActualizarVisualesFaseA(0);
    }

    public void OnSliderCambio(float valor)
    {
        int pasoActual = Mathf.RoundToInt(valor);
        if (pasoActual == pasoAnterior) return;

        ActualizarVisualesFaseA(pasoActual);

        if (gameManager.sfxSource != null) gameManager.sfxSource.Stop();

        if (pasoActual > 0 && audiosExplicativos.Length > pasoActual - 1)
            gameManager.ReproducirSFX(audiosExplicativos[pasoActual - 1]);

        if (pasoActual == 5)
        {
            if (botonAnalizarTipos != null && !botonAnalizarTipos.activeSelf)
            {
                botonAnalizarTipos.SetActive(true);
                if (audioFinalSlider != null) gameManager.ReproducirSFX(audioFinalSlider);
                else if (audioFaseCompletada != null) gameManager.ReproducirSFX(audioFaseCompletada);

                if (sfxBotonAparece != null) gameManager.sfxSource.PlayOneShot(sfxBotonAparece);
            }
        }
        else
        {
            if (botonAnalizarTipos != null) botonAnalizarTipos.SetActive(false);
        }
        pasoAnterior = pasoActual;
    }

    private void ActualizarVisualesFaseA(int paso)
    {
        for (int i = 0; i < partesDelVirus.Length; i++)
        {
            if (partesDelVirus[i] != null) partesDelVirus[i].SetActive(i < paso);

            bool etiquetaActiva = (i == (paso - 1) && paso > 0);
            if (etiquetasFlotantes != null && i < etiquetasFlotantes.Length && etiquetasFlotantes[i] != null)
                etiquetasFlotantes[i].SetActive(etiquetaActiva);
        }

        if (textoNombreParte != null)
        {
            switch (paso)
            {
                case 0: textoNombreParte.text = "Desliza para analizar"; break;
                case 1: textoNombreParte.text = "ARN"; break;
                case 2: textoNombreParte.text = "Capa Proteica"; break;
                case 3: textoNombreParte.text = "Membrana Lipídica"; break;
                case 4: textoNombreParte.text = "Hemaglutinina (H)"; break;
                case 5: textoNombreParte.text = "Neuraminidasa (N)"; break;
            }
        }
    }

    // ---------------------------------------------------------
    // FASE B: TIPOS
    // ---------------------------------------------------------
    public void IniciarFaseB()
    {
        StartCoroutine(RutinaInicioFaseB());
    }

    private IEnumerator RutinaInicioFaseB()
    {
        if (panelSliderAnatomia != null) panelSliderAnatomia.SetActive(false);
        if (botonAnalizarTipos != null) botonAnalizarTipos.SetActive(false);
        foreach (var etiqueta in etiquetasFlotantes) if (etiqueta) etiqueta.SetActive(false);

        if (contenedorModeloVirus != null) contenedorModeloVirus.gameObject.SetActive(true);
        foreach (var parte in partesDelVirus)
        {
            if (parte != null) parte.SetActive(true);
        }

        if (audioIntroFaseB != null)
        {
            gameManager.sfxSource.loop = false;
            gameManager.ReproducirSFX(audioIntroFaseB);
            yield return new WaitForSeconds(audioIntroFaseB.length);
        }

        if (panelFaseTipos != null) AlternarPanel(panelFaseTipos);

        indiceH = 2; indiceN = 1;
        ActualizarVisualesFaseB();
    }

    public void CambiarH()
    {
        indiceH++; if (indiceH >= coloresH.Length) indiceH = 0;
        ActualizarVisualesFaseB();
        ChequearAudioCombinacion();
    }

    public void CambiarN()
    {
        indiceN++; if (indiceN >= coloresN.Length) indiceN = 0;
        ActualizarVisualesFaseB();
        ChequearAudioCombinacion();
    }

    private void ActualizarVisualesFaseB()
    {
        if (rendererPicosH != null && coloresH.Length > 0) rendererPicosH.material.color = coloresH[indiceH];
        if (rendererPicosN != null && coloresN.Length > 0) rendererPicosN.material.color = coloresN[indiceN];
        if (textoCombinacionVirus != null) textoCombinacionVirus.text = $"H{indiceH + 1}N{indiceN + 1}";

        if (audioCambioTipo != null) gameManager.sfxSource.PlayOneShot(audioCambioTipo);
    }

    private void ChequearAudioCombinacion()
    {
        foreach (var combo in listaCombinaciones)
        {
            if (combo.indiceH == indiceH && combo.indiceN == indiceN)
            {
                if (combo.audioExplicativo != null)
                {
                    gameManager.sfxSource.Stop();
                    gameManager.ReproducirSFX(combo.audioExplicativo);
                }
                return;
            }
        }
    }

    public void ConfirmarSeleccionTipo()
    {
        IniciarFaseC();
    }

    // ---------------------------------------------------------
    // FASE C: INFECCIÓN
    // ---------------------------------------------------------
    public void IniciarFaseC()
    {
        if (panelFaseTipos != null) panelFaseTipos.SetActive(false);
        if (textoCombinacionVirus != null) textoCombinacionVirus.gameObject.SetActive(false);
        if (contenedorModeloVirus != null) contenedorModeloVirus.gameObject.SetActive(false);

        StartCoroutine(RutinaFaseC_Completa());
    }

    private IEnumerator RutinaFaseC_Completa()
    {
        SePuedenExplotarVirus = false;
        if (audioAlertaMultiplicacion != null)
        {
            gameManager.sfxSource.loop = false;
            gameManager.ReproducirSFX(audioAlertaMultiplicacion);
        }

        int virusGenerados = 0;
        float tiempoInicio = Time.time;
        float duracionCharla = audioAlertaMultiplicacion != null ? audioAlertaMultiplicacion.length : 3f;

        while (Time.time < tiempoInicio + duracionCharla)
        {
            SpawnearEnemigo();
            virusGenerados++;
            yield return new WaitForSeconds(0.8f);
        }

        SePuedenExplotarVirus = true;
        UIManager.Instance?.Log("¡Toca los virus!");

        if (audioMusicaFondoTension != null)
        {
            gameManager.sfxSource.clip = audioMusicaFondoTension;
            gameManager.sfxSource.loop = true;
            gameManager.sfxSource.volume = 0.4f;
            gameManager.sfxSource.Play();
        }

        StartCoroutine(RutinaMostrarErroresPantalla());

        while (virusGenerados < cantidadTotalParaColapso)
        {
            SpawnearEnemigo();
            virusGenerados++;
            yield return new WaitForSeconds(Mathf.Max(0.5f, 1.5f - (virusGenerados * 0.05f)));
        }

        yield return new WaitForSeconds(4f);

        if (gameManager.sfxSource != null) gameManager.sfxSource.Stop();

        SePuedenExplotarVirus = false;
        if (audioFalloSistema != null)
        {
            gameManager.sfxSource.loop = false;
            gameManager.ReproducirSFX(audioFalloSistema);
            yield return new WaitForSeconds(audioFalloSistema.length);
        }
        else
        {
            yield return new WaitForSeconds(2f);
        }

        IniciarAtaqueFinalMasivo();
        yield return new WaitForSeconds(2.0f);
        PrepararFaseDFinal();
    }

    private IEnumerator RutinaMostrarErroresPantalla()
    {
        if (panelContenedorErrores != null) panelContenedorErrores.SetActive(true);

        foreach (var img in imagenesErrores)
        {
            if (img != null)
            {
                yield return new WaitForSeconds(1.5f);
                img.gameObject.SetActive(true);
                if (audioImpactoPantalla != null) gameManager.sfxSource.PlayOneShot(audioImpactoPantalla);

                Vector3 escalaBase = img.transform.localScale;
                img.transform.localScale = escalaBase * 1.3f;
                float t = 0;
                while (t < 0.2f) { t += Time.deltaTime; img.transform.localScale = Vector3.Lerp(escalaBase * 1.3f, escalaBase, t / 0.2f); yield return null; }
                img.transform.localScale = escalaBase;
            }
        }
    }

    private void SpawnearEnemigo()
    {
        if (prefabVirusEnemigo == null || Camera.main == null) return;
        Vector3 posicionRandom = Random.onUnitSphere * radioSpawn;
        Vector3 posicionSpawn = Camera.main.transform.position + posicionRandom;

        GameObject nuevoVirus = Instantiate(prefabVirusEnemigo, posicionSpawn, Quaternion.identity);
        Stage_Virus_Enemy scriptEnemy = nuevoVirus.GetComponent<Stage_Virus_Enemy>();
        if (scriptEnemy != null)
        {
            Color colorH = coloresH[Random.Range(0, coloresH.Length)];
            Color colorN = coloresN[Random.Range(0, coloresN.Length)];
            scriptEnemy.ConfigurarColores(colorH, colorN);
        }
    }

    private void IniciarAtaqueFinalMasivo()
    {
        GameObject[] enemigos = GameObject.FindGameObjectsWithTag("Enemigo");
        foreach (GameObject e in enemigos)
        {
            if (e != null)
            {
                var script = e.GetComponent<Stage_Virus_Enemy>();
                if (script) script.IniciarAtaqueKamikaze();
                else Destroy(e, 0.5f);
            }
        }
    }

    // ---------------------------------------------------------
    // FASE D: FINAL
    // ---------------------------------------------------------
    private void PrepararFaseDFinal()
    {
        if (panelContenedorErrores != null) panelContenedorErrores.SetActive(false);
        GameObject[] enemigosRestantes = GameObject.FindGameObjectsWithTag("Enemigo");
        foreach (GameObject e in enemigosRestantes) Destroy(e);

        StartCoroutine(RutinaAudioYMidAirFinal());
    }

    private IEnumerator RutinaAudioYMidAirFinal()
    {
        if (audioVozFinal != null)
        {
            gameManager.sfxSource.loop = false;
            gameManager.ReproducirSFX(audioVozFinal);
            yield return new WaitForSeconds(audioVozFinal.length);
        }

        enFaseFinal = true;
        contadorSpawnsFaseD = 0;

        if (vuforiaPlaneFinder != null)
        {
            vuforiaPlaneFinder.SetActive(true);
            UIManager.Instance?.Log("Toca una superficie para finalizar.");
            if (panelInstruccionMidAir != null) MostrarPanelPulsante(panelInstruccionMidAir);
        }
    }

    // --- CORRECCIÓN AQUÍ: Guardar la referencia al instanciar ---
    public void OnFaseDFinal_SpawnContent()
    {
        if (!enFaseFinal || midAirStageAnchor == null) return;

        if (contadorSpawnsFaseD == 0)
        {
            Vector3 posicionSpawn = midAirStageAnchor.transform.position;
            Quaternion rotacionSpawn = Quaternion.identity;

            if (prefabVideoFinal != null)
            {
                // ¡IMPORTANTE! Guardamos el clon creado en la variable videoInstanciado
                videoInstanciado = Instantiate(prefabVideoFinal, posicionSpawn, rotacionSpawn);
            }

            if (panelUIFinalizar != null) panelUIFinalizar.SetActive(true);

            UIManager.Instance?.Log("Video desplegado.");

            if (vuforiaPlaneFinder != null) vuforiaPlaneFinder.SetActive(false);
            if (panelInstruccionMidAir != null) panelInstruccionMidAir.SetActive(false);

            contadorSpawnsFaseD++;
        }
    }

    // --- CORRECCIÓN FINAL: Limpieza Correcta ---
    public void FinalizarEtapaCompleta()
    {
        Debug.Log("Etapa Virus Finalizada");

        // 1. Destruimos el video que instanciamos
        if (videoInstanciado != null) Destroy(videoInstanciado);

        // 2. Desactivamos el panel final UI (no lo destruimos para no romper referencias si reinicias)
        if (panelUIFinalizar != null) panelUIFinalizar.SetActive(false);

        // 3. Avisamos al GameManager
        FinishStage();
    }

    // Sobreescribimos EndStage por seguridad para limpiar si el juego fuerza el cierre
    public override void EndStage()
    {
        if (videoInstanciado != null) Destroy(videoInstanciado);
        if (panelUIFinalizar != null) panelUIFinalizar.SetActive(false);
        base.EndStage();
    }

    // ---------------------------------------------------------
    // HELPERS & ROTACIÓN
    // ---------------------------------------------------------
    private void ManejarRotacion()
    {
        if (EsToqueEnUI()) return;
        if (contenedorModeloVirus == null) return;

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
            {
                float rotacionX = -touch.deltaPosition.x * velocidadRotacion;
                contenedorModeloVirus.Rotate(Vector3.up, rotacionX, Space.World);
            }
        }
#if UNITY_EDITOR
        if (Input.GetMouseButton(0))
        {
            float rotacionX = -Input.GetAxis("Mouse X") * velocidadRotacion * 20f;
            contenedorModeloVirus.Rotate(Vector3.up, rotacionX, Space.World);
        }
#endif
    }

    private bool EsToqueEnUI()
    {
        if (EventSystem.current == null) return false;
        if (EventSystem.current.IsPointerOverGameObject()) return true;
        if (Input.touchCount > 0 && EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId)) return true;
        return false;
    }
}