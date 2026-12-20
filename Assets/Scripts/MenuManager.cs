using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [SerializeField] float duracionFade = 1f;

    public void Jugar()
    {
        StartCoroutine(EsperarYCargar());
    }

    IEnumerator EsperarYCargar()
    {
        yield return new WaitForSeconds(duracionFade);
        SceneManager.LoadScene("JuegoPatos");
    }
}