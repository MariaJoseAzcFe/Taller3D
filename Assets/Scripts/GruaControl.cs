using UnityEngine;

public class GruaControl : MonoBehaviour
{
    public Transform ganchoHolder;      
    public Transform ganchoVisual;     
    public Transform cable1;           
    public Transform cable2;           
    public Transform puntoSuperior1;   
    public Transform puntoSuperior2;    

    public float velocidad = 2f;
    public float minY = 0.5f;
    public float maxY = 4.5f;

    public Material materialCable; 

    void Update()
    {
       //Se sube con la I y se baja con la K
        float movimiento = 0;
        if (Input.GetKey(KeyCode.I)) movimiento = velocidad * Time.deltaTime;
        if (Input.GetKey(KeyCode.K)) movimiento = -velocidad * Time.deltaTime;

        Vector3 nuevaPos = ganchoHolder.position + new Vector3(0, movimiento, 0);
        nuevaPos.y = Mathf.Clamp(nuevaPos.y, minY, maxY);
        ganchoHolder.position = nuevaPos;

        // Actualizar visualmente los cables desde el gancho hacia arriba
        ActualizarCableDesdeGancho(cable1, ganchoVisual.position, puntoSuperior1.position);
        ActualizarCableDesdeGancho(cable2, ganchoVisual.position, puntoSuperior2.position);
    }

    void ActualizarCableDesdeGancho(Transform cable, Vector3 origen, Vector3 destino)
    {
        Vector3 dir = destino - origen;
        float distancia = dir.magnitude;

        Debug.DrawLine(origen, destino, Color.green);
        Debug.Log($"[Cable] Distancia: {distancia}, Origen: {origen}, Destino: {destino}");

        // Posicionar el cable en medio entre gancho y punto superior
        //cable.position = origen + dir / 2f;

        // Orientarlo hacia arriba (hacia el punto superior)
        cable.LookAt(origen);
   
     

        // Prevenir escalado nulo
        float escalaZ = Mathf.Max(distancia, 0.1f);
        cable.localScale = new Vector3(1, 1, distancia);

        
        if (materialCable != null)
        {
            materialCable.mainTextureScale = new Vector2(1, distancia);
        }
    }
}
