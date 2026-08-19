using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class ControlAudio : MonoBehaviour
{
    [SerializeField] private AudioMixer miMixer;
    [SerializeField] private Slider sliderMusica;
    [SerializeField] private Slider sliderSFX;

    void Start()
    {
        // Si tienes valores guardados previamente, los carga aquí. Si no, usa 0 por defecto.
        float volMusica = PlayerPrefs.GetFloat("VolMusica", 0f);
        float volSFX = PlayerPrefs.GetFloat("VolSFX", 0f);

        // Asigna los valores a los elementos visuales
        sliderMusica.value = volMusica;
        sliderSFX.value = volSFX;

        // Aplica los volúmenes al Mixer al arrancar
        CambiarVolumenMusica(volMusica);
        CambiarVolumenSFX(volSFX);
    }

    public void CambiarVolumenMusica(float valor)
    {
        // Si el slider llega al mínimo, silencia por completo aplicando -80 decibelios
        if (valor <= -40f) valor = -80f;

        miMixer.SetFloat("VolumeMusica", valor);
        PlayerPrefs.SetFloat("VolMusica", valor); // Guarda el ajuste
    }

    public void CambiarVolumenSFX(float valor)
    {
        if (valor <= -40f) valor = -80f;

        miMixer.SetFloat("VolumeSFX", valor);
        PlayerPrefs.SetFloat("VolSFX", valor); // Guarda el ajuste
    }
}