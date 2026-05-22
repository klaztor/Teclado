using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyboardManager : MonoBehaviour
{
    private Dictionary<KeyCode, TeclaVirtual> diccionarioTeclas = new Dictionary<KeyCode, TeclaVirtual>();

    void Start()
    {
        GenerarTecladoAutomaticamente();
    }

    void GenerarTecladoAutomaticamente()
    {
        // CAMBIADO: Usamos FindObjectsOfType que es compatible con tu versión de Unity
        TeclaVirtual[] todasLasTeclas = GameObject.FindObjectsOfType<TeclaVirtual>();

        foreach (TeclaVirtual tecla in todasLasTeclas)
        {
            string nombreObjeto = tecla.gameObject.name;

            
            if (System.Enum.TryParse(nombreObjeto, true, out KeyCode codigoDetectado))
            {
                if (!diccionarioTeclas.ContainsKey(codigoDetectado))
                {
                    diccionarioTeclas.Add(codigoDetectado, tecla);
                }
            }
            else
            {
                Debug.LogWarning($"[Teclado] El objeto '{nombreObjeto}' tiene el script TeclaVirtual, pero su nombre no coincide con ninguna tecla de Unity.");
            }
        }

        Debug.Log($"[Teclado] ¡Listo! Se han configurado {diccionarioTeclas.Count} teclas automáticamente.");
    }

    void Update()
    {
        foreach (KeyValuePair<KeyCode, TeclaVirtual> entrada in diccionarioTeclas)
        {
            if (Input.GetKeyDown(entrada.Key))
            {
                entrada.Value.Presionar();
            }
            
            if (Input.GetKeyUp(entrada.Key))
            {
                entrada.Value.Soltar();
            }
        }
    }
}