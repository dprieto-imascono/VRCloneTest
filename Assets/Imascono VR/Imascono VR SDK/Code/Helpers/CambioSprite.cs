using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class CambioSprite : MonoBehaviour {
    private Image spriteRenderer;
    public Sprite[] sprites;
    public bool loop = true;
    public float tiempoEntreCambio = 1.0f;

    private int indiceActual = 0;

    void Start () {
        spriteRenderer = GetComponent<Image> ();
        StartCoroutine (CambiarSprite ());
    }

    IEnumerator CambiarSprite () {
        while (loop) {
            spriteRenderer.sprite = sprites[indiceActual];
            indiceActual = (indiceActual + 1) % sprites.Length;
            yield return new WaitForSeconds (tiempoEntreCambio);
        }
    }
}