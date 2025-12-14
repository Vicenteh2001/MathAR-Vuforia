using UnityEngine;
using TMPro;

public class MathARController : MonoBehaviour
{
    [Header("Robot")]
    public Animator robotAnimator;

    [Header("UI")]
    public TextMeshProUGUI txtOperacion;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip correctClip;
    public AudioClip wrongClip;

    // true  = T_RESP_OK (12) es correcta
    // false = T_RESP_BAD (10) es correcta
    private struct Pregunta
    {
        public string texto;
        public bool correctaEsOK;

        public Pregunta(string t, bool ok)
        {
            texto = t;
            correctaEsOK = ok;
        }
    }

    private Pregunta[] preguntas;
    private int indice = 0;

    void Start()
    {
        preguntas = new Pregunta[]
        {
            new Pregunta("7 + 5 = ?", true),   // 12
            new Pregunta("9 + 3 = ?", true),   // 12
            new Pregunta("15 - 3 = ?", true),  // 12
            new Pregunta("6 + 4 = ?", false),  // 10
            new Pregunta("13 - 3 = ?", false), // 10
        };

        MostrarPregunta();
    }

    void MostrarPregunta()
    {
        if (txtOperacion != null)
            txtOperacion.text = preguntas[indice].texto;
    }

    // 🔵 Llamado por T_RESP_OK (12)
    public void RespuestaOK()
    {
        if (preguntas[indice].correctaEsOK)
        {
            robotAnimator.SetTrigger("Correct");
            PlayCorrect();
        }
        else
        {
            robotAnimator.SetTrigger("Wrong");
            PlayWrong();
        }
    }

    // 🔴 Llamado por T_RESP_BAD (10)
    public void RespuestaBAD()
    {
        if (!preguntas[indice].correctaEsOK)
        {
            robotAnimator.SetTrigger("Correct");
            PlayCorrect();
        }
        else
        {
            robotAnimator.SetTrigger("Wrong");
            PlayWrong();
        }
    }

    void PlayCorrect()
    {
        if (audioSource != null && correctClip != null)
            audioSource.PlayOneShot(correctClip);
    }

    void PlayWrong()
    {
        if (audioSource != null && wrongClip != null)
            audioSource.PlayOneShot(wrongClip);
    }

    // ➡️ Llamado por T_NEXT
    public void NextQuestion()
    {
        indice++;
        if (indice >= preguntas.Length)
            indice = 0;

        MostrarPregunta();
    }
}
