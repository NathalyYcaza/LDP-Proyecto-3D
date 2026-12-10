using System.Collections;
using UnityEngine;

// Crea rocas delante del carro y las elimina despues de unos segundos.
public class LluviaDeRocas : MonoBehaviour
{
    [SerializeField] private Transform carro;
    [SerializeField] private GameObject rocaPrefab;
    [SerializeField] private BoxCollider[] tramos;
    [SerializeField] private float intervalo = 3f;
    [SerializeField] private float altura = 16f;
    [SerializeField] private float duracion = 12f;

    private void OnEnable()
    {
        StartCoroutine(CrearRocas());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    private IEnumerator CrearRocas()
    {
        while (true)
        {
            yield return new WaitForSeconds(Mathf.Max(1f, intervalo));
            if (carro == null || rocaPrefab == null || tramos == null) continue;

            for (int intento = 0; intento < 12; intento++)
            {
                Vector3 punto = carro.position + carro.forward * Random.Range(10f, 24f)
                    + carro.right * Random.Range(-5f, 5f);
                if (!EstaEnCarretera(punto)) continue;

                punto.y = altura;
                GameObject roca = Instantiate(rocaPrefab, punto, Random.rotation);
                Destroy(roca, Mathf.Max(2f, duracion));
                break;
            }
        }
    }

    private bool EstaEnCarretera(Vector3 punto)
    {
        foreach (BoxCollider tramo in tramos)
        {
            if (tramo == null) continue;
            Bounds borde = tramo.bounds;
            if (punto.x > borde.min.x + 3f && punto.x < borde.max.x - 3f
                && punto.z > borde.min.z + 3f && punto.z < borde.max.z - 3f)
                return true;
        }
        return false;
    }
}
