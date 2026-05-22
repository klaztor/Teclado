using UnityEngine;

public class TeclaVirtual : MonoBehaviour
{
    [SerializeField] private int distanciaPresion = 1;
    private bool estaPresionada = false;

    void OnMouseDown() { Presionar(); }
    void OnMouseUp() { Soltar(); }

    public void Presionar()
    {
        if (estaPresionada) return; 
        estaPresionada = true;
        
        Debug.Log("Tecla presionada: " + gameObject.name);
        transform.Translate(0, -distanciaPresion, 0, Space.Self);
    }

    public void Soltar()
    {
        if (!estaPresionada) return;
        estaPresionada = false;

        transform.Translate(0, distanciaPresion, 0, Space.Self);
    }
}