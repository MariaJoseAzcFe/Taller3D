using UnityEngine;

public class MoveKeys : MonoBehaviour
{
    public Transform brazo;
    public Transform palanca;
    public Transform cochepivot; // Nuevo: pivote que rota el coche
    public Transform coche; // El modelo del coche (hijo del cochepivot)

    public float speed = 1f;
    public float anguloBrazoMax = 30f;
    public float inclinacionCocheMax = 30f;
    public float palancaAmplitud = 30f;

    private float porcentaje = 0f; // 0 (bajo) a 1 (alto)

    void Update()
    {
        // Control con O y L
        if (Input.GetKey(KeyCode.O))
        {
            porcentaje += speed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.L))
        {
            porcentaje -= speed * Time.deltaTime;
        }

        // Limitar entre 0 y 1
        porcentaje = Mathf.Clamp01(porcentaje);

        // Rotar brazo en eje X
        float anguloBrazo = porcentaje * anguloBrazoMax;
        brazo.localRotation = Quaternion.Euler(-anguloBrazo, 0f, 0f);

        // Oscilar palanca en eje X (3 ciclos en el recorrido completo)
        float anguloPalanca = Mathf.Sin(porcentaje * Mathf.PI * 2f * 3f) * palancaAmplitud;
        palanca.localRotation = Quaternion.Euler(anguloPalanca, 0f, 0f);

        // Inclinar coche lateralmente (rotar el padre del coche)
        float inclinacionCoche = porcentaje * inclinacionCocheMax;
        cochepivot.localRotation = Quaternion.Euler(inclinacionCoche, 0f, 0f);
    }
}
