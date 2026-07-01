using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class CrearGeometria : MonoBehaviour
{
    public enum formas 
    {
        Triangulo,
        Tira,
        Plano,
        Cubo,
        Cilindro,
        Esfera
    };
    public formas forma;
    public int particiones = 20;

    public List<Vector3> vertices;
    public List<Vector3> normals;
    public List<Vector2> textCoords;
    public List<int> triangles;
    
    // Función generica para crear la geometría, se invoca desde el CustomInspector
    public void crear() 
    {
        Debug.Log("Crear geometría: " + forma);
        switch (forma) {
            // Triangulo
            case formas.Triangulo: 
                crearTriangulo(); 
                break;

            case formas.Tira:
                crearTira();
                break;

            case formas.Esfera:
                crearEsfera();
                break;

            case formas.Cilindro:
                crearCilindro();
                break;
            // ToDo: completar el resto de formas posibles
             case formas.Cubo:
                crearCubo();
                break;
            // case formas.Puerta:
            case formas.Plano:
                crearPuerta();
                break;

        }
    }

    void crearTriangulo() 
    {
        // Crear los vertices
        vertices = new List<Vector3>();
        vertices.Add(new Vector3(0, 0, 0));
        vertices.Add(new Vector3(0, 0, 1));
        vertices.Add(new Vector3(1, 0, 0));

        // Crear las normales de cada vertice
        normals = new List<Vector3>();
        normals.Add(new Vector3(0, 1, 0));
        normals.Add(new Vector3(0, 1, 0));
        normals.Add(new Vector3(0, 1, 0));

        // Crear las coordenadas de textura de cada vertice
        textCoords = new List<Vector2>();
        textCoords.Add(new Vector2(0, 0));
        textCoords.Add(new Vector2(0, 1));
        textCoords.Add(new Vector2(1, 0));

        // Crear los triángulos, a partir de los indices de los vertices en el vector de vertices
        // Cuidado! orientación mano izquierda, vertices en sentido horario
        triangles = new List<int>();
        triangles.Add(0);
        triangles.Add(1);
        triangles.Add(2);

        // Crear una nueva malla de triángulos a partir de los datos anteriores
        crearMesh();
    }

     void crearCubo() 
    {
        // Crear los vertices
        vertices = new List<Vector3>();
        normals = new List<Vector3>();
        textCoords = new List<Vector2>();
        triangles = new List<int>();

        //Cara front -Z
        //V0
        vertices.Add(new Vector3(0, 0, 0));
        normals.Add(new Vector3(0, 0, -1));
        textCoords.Add(new Vector2(0.25f, 0.3333f));
        //V1
        vertices.Add(new Vector3(1, 0, 0));
        normals.Add(new Vector3(0, 0, -1));
        textCoords.Add(new Vector2(0.5f, 0.3333f));

        //V2
        vertices.Add(new Vector3(0, 1, 0));
        normals.Add(new Vector3(0, 0, -1));
        textCoords.Add(new Vector2(0.25f, 0.6666f));

        //V3
        vertices.Add(new Vector3(1, 1, 0));
        normals.Add(new Vector3(0, 0, -1));
        textCoords.Add(new Vector2(0.5f, 0.6666f));

        
        triangles.Add(0);
        triangles.Add(2);
        triangles.Add(3);

        triangles.Add(3);
        triangles.Add(1);
        triangles.Add(0);

        //Cara back Z
        //V0
        vertices.Add(new Vector3(1, 0, 1));
        normals.Add(new Vector3(0, 0, 1));
        textCoords.Add(new Vector2(0.75f, 0.3333f));
        //V1
        vertices.Add(new Vector3(0, 0, 1));
        normals.Add(new Vector3(0, 0, 1));
        textCoords.Add(new Vector2(1f, 0.3333f));

        //V2
        vertices.Add(new Vector3(1, 1, 1));
        normals.Add(new Vector3(0, 0, 1));
        textCoords.Add(new Vector2(0.75f, 0.6666f));

        //V3
        vertices.Add(new Vector3(0, 1, 1));
        normals.Add(new Vector3(0, 0, 1));
        textCoords.Add(new Vector2(1f, 0.6666f));
        
        triangles.Add(4);
        triangles.Add(6);
        triangles.Add(7);

        triangles.Add(7);
        triangles.Add(5);
        triangles.Add(4);


        //Cara RIGHT X
        //V0
        vertices.Add(new Vector3(1, 0, 0));
        normals.Add(new Vector3(1, 0, 0));
        textCoords.Add(new Vector2(0.5f, 0.3333f));
        //V1
        vertices.Add(new Vector3(1, 0, 1));
        normals.Add(new Vector3(1, 0, 0));
        textCoords.Add(new Vector2(0.75f, 0.3333f));

        //V2
        vertices.Add(new Vector3(1, 1, 0));
        normals.Add(new Vector3(1, 0, 0));
        textCoords.Add(new Vector2(0.5f, 0.6666f));

        //V3
        vertices.Add(new Vector3(1, 1, 1));
        normals.Add(new Vector3(1, 0, 0));
        textCoords.Add(new Vector2(0.75f, 0.6666f));

        triangles.Add(8);
        triangles.Add(10);
        triangles.Add(11);

        triangles.Add(11);
        triangles.Add(9);
        triangles.Add(8);

        //Cara LEFT -X

        //V0
        vertices.Add(new Vector3(0, 0, 1));
        normals.Add(new Vector3(-1, 0, 0));
        textCoords.Add(new Vector2(0f, 0.3333f));
        //V1
        vertices.Add(new Vector3(0, 0, 0));
        normals.Add(new Vector3(-1, 0, 0));
        textCoords.Add(new Vector2(0.25f, 0.3333f));

        //V2
        vertices.Add(new Vector3(0, 1, 1));
        normals.Add(new Vector3(-1, 0, 0));
        textCoords.Add(new Vector2(0f, 0.6666f));

        //V3
        vertices.Add(new Vector3(0, 1, 0));
        normals.Add(new Vector3(-1, 0, 0));
        textCoords.Add(new Vector2(0.25f, 0.6666f));

        triangles.Add(12);
        triangles.Add(14);
        triangles.Add(15);

        triangles.Add(15);
        triangles.Add(13);
        triangles.Add(12);

        //Cara UP + Y

        //V0
        vertices.Add(new Vector3(0, 1, 0));
        normals.Add(new Vector3(0, 1, 0));
        textCoords.Add(new Vector2(0.25f, 0.6666f));
        //V1
        vertices.Add(new Vector3(1, 1, 0));
        normals.Add(new Vector3(0, 1, 0));
        textCoords.Add(new Vector2(0.5f, 0.6666f));

        //V2
        vertices.Add(new Vector3(0, 1, 1));
        normals.Add(new Vector3(0, 1, 0));
        textCoords.Add(new Vector2(0.25f, 1.0f));

        //V3
        vertices.Add(new Vector3(1, 1, 1));
        normals.Add(new Vector3(0, 1, 0));
        textCoords.Add(new Vector2(0.5f, 1.0f));

        triangles.Add(16);
        triangles.Add(18);
        triangles.Add(19);

        triangles.Add(19);
        triangles.Add(17);
        triangles.Add(16);

        //Cara DOWN -Y

        //V0
        vertices.Add(new Vector3(0, 0, 1));
        normals.Add(new Vector3(0, -1, 0));
        textCoords.Add(new Vector2(0.25f, 0.0f));
        //V1
        vertices.Add(new Vector3(1, 0, 1));
        normals.Add(new Vector3(0, -1, 0));
        textCoords.Add(new Vector2(0.5f, 0.0f));

        //V2
        vertices.Add(new Vector3(0, 0, 0));
        normals.Add(new Vector3(0, -1, 0));
        textCoords.Add(new Vector2(0.25f, 0.3333f));

        //V3
        vertices.Add(new Vector3(1, 0, 0));
        normals.Add(new Vector3(0, -1, 0));
        textCoords.Add(new Vector2(0.5f, 0.3333f));
        
        triangles.Add(20);
        triangles.Add(22);
        triangles.Add(23);

        triangles.Add(23);
        triangles.Add(21);
        triangles.Add(20);


        
        // Crear una nueva malla de triángulos a partir de los datos anteriores
        crearMesh();
    }

    void crearTira() 
    {
        // Crear las listas para añadir vertices, normales, coordenadas de textura e indices de los triángulos
        vertices = new List<Vector3>();
        normals = new List<Vector3>();
        textCoords = new List<Vector2>();
        triangles = new List<int>();

        // Inicializar el contador de vertices
        int tamTira = particiones + 1;
        float tamParticion = 1.0f/particiones;

        /*
        Añadir los dos primeros vertices de la tira, después
        por cada iteración del bucle se añaden 2 vertices y
        se crean dos triangulos (T1 y T2) con los dos vertices 
        anteriores.

        1 - - 3 - - 5 - - 
        |T2 / |   / |
        |  /  |  /  |
        | / T1| /   |
        0 - - 2 - - 4 - - 

        */

        // - Vertice inferior
        vertices.Add(new Vector3(0,0,0));
        normals.Add(new Vector3(0,1,0));
        textCoords.Add(new Vector2(0,0));
        
        // - Vertice superior
        vertices.Add(new Vector3(0,0,tamParticion));
        normals.Add(new Vector3(0,1,0));
        textCoords.Add(new Vector2(0,1));

        for (int i=1; i<=particiones; i++) 
        {
            float X = tamParticion * i;
            
            // - Vertice inferior
            vertices.Add(new Vector3(X,0,0));
            normals.Add(new Vector3(0,1,0));
            textCoords.Add(new Vector2(X,0));

            // - Vertice superior
            vertices.Add(new Vector3(X,0,tamParticion));
            normals.Add(new Vector3(0,1,0));
            textCoords.Add(new Vector2(X,1));
            
            int currIndex = vertices.Count-1;

            // - Triangulo 1
            triangles.Add(currIndex);       //3
            triangles.Add(currIndex-1);     //2
            triangles.Add(currIndex-3);     //0

            // - Triangulo 2
            triangles.Add(currIndex);       //3
            triangles.Add(currIndex-3);     //0
            triangles.Add(currIndex-2);     //1
        }

        // Crear la mesh con los vectores calculados
        crearMesh();
    }
void crearPuerta()  
{
    // Listas para almacenar los datos de la malla
    vertices = new List<Vector3>();
    normals = new List<Vector3>();
    textCoords = new List<Vector2>();
    triangles = new List<int>();

    // Parámetros de la deformación con ruido Perlin
    float escalaPerlin = 0.0f;  // Controla la frecuencia del ruido
    float amplitudPerlin = 0.3f; // Controla la intensidad de la deformación
    float centroImpactoX = 0.5f; // Punto central del impacto en X (mitad de la puerta)
    float centroImpactoZ = 0.2f; // Punto bajo donde se concentra la deformación
    float radioImpacto = 0.3f;   // Controla la zona afectada por el impacto

    // Inicialización de variables para la malla
    int currIndex = 0;
    int tamTira = particiones + 1;
    float tamParticion = 1.0f / particiones; // Tamaño de cada celda en X y Z

    for (int i = 0; i <= particiones; i++) 
    {
        float Z = tamParticion * i; // Coordenada Z

        for (int j = 0; j <= particiones; j++) 
        {
            float X = tamParticion * j; // Coordenada X

            // Distancia desde el centro del impacto
            float distancia = Mathf.Sqrt(Mathf.Pow(X - centroImpactoX, 2) + Mathf.Pow(Z - centroImpactoZ, 2));

            // Factor de influencia basado en la distancia al impacto (más cerca, más deformado)
            float factorImpacto = Mathf.Exp(-Mathf.Pow(distancia / radioImpacto, 2));

            // Generar deformación con ruido Perlin ajustada por el impacto
            //variables para nodos
            float ruidoPerlin = Mathf.PerlinNoise(i * escalaPerlin, j * escalaPerlin);
            ruidoPerlin *= amplitudPerlin * factorImpacto; // Ajustar la intensidad
            
            ruidoPerlin *= -1; 

            // Agregar vértices con la deformación en Y
            vertices.Add(new Vector3(X, ruidoPerlin, Z));
            normals.Add(new Vector3(0, 1, 0)); // Normal en dirección Y
            textCoords.Add(new Vector2(X, Z));

            if (i > 0 && j > 0) 
            {
                // Construcción de los triángulos
                triangles.Add(currIndex);
                triangles.Add(currIndex - tamTira - 1);
                triangles.Add(currIndex - 1);

                triangles.Add(currIndex);
                triangles.Add(currIndex - tamTira);
                triangles.Add(currIndex - tamTira - 1);
            }

            currIndex++;
        }
    }

    // Crear la malla con los datos generados
    crearMesh();
}

void crearCilindro()
{
    float radio = 1.0f;    // Radio del cilindro
    float altura = 2.0f;   // Altura del cilindro

    vertices = new List<Vector3>();
    normals = new List<Vector3>();
    textCoords = new List<Vector2>();
    triangles = new List<int>();

    float paso = 1.0f / particiones;

    // *** CREACIÓN DE LA SUPERFICIE LATERAL ***
    for (int i = 0; i <= particiones; i++)
    {
        float u = i * paso;
        float angulo = u * 2 * Mathf.PI;
        float cos = Mathf.Cos(angulo);
        float sin = Mathf.Sin(angulo);

        // Agregar los vértices
        vertices.Add(new Vector3(radio * cos, 0, radio * sin));  // Base
        vertices.Add(new Vector3(radio * cos, altura, radio * sin)); // Top

        // Normales (apuntando hacia afuera)
        Vector3 normal = new Vector3(cos, 0, sin).normalized;
        normals.Add(normal);
        normals.Add(normal);

        // UVs para superficie lateral (mitad superior del espacio UV)
        textCoords.Add(new Vector2(u, 0.5f)); // Base (Y = 0.75)
        textCoords.Add(new Vector2(u, 1.0f));  // Top (Y = 1.0)
    }

    // Generación de triángulos para la pared
    for (int i = 0; i < particiones; i++)
    {
        int baseIndex = i * 2;
        int nextIndex = ((i + 1) % particiones) * 2;

        // Triángulo 1
        triangles.Add(baseIndex);
        triangles.Add(baseIndex + 1);
        triangles.Add(nextIndex);

        // Triángulo 2
        triangles.Add(nextIndex);
        triangles.Add(baseIndex + 1);
        triangles.Add(nextIndex + 1);
    }

    // *** CREACIÓN DE LAS TAPAS ***
    // Tapa inferior (cuadrante inferior derecho: 0.5-1 X, 0-0.5 Y)
    int baseCenterIndex = vertices.Count;
    vertices.Add(new Vector3(0, 0, 0)); // Centro base
    normals.Add(Vector3.down);
    textCoords.Add(new Vector2(0.75f, 0.25f)); // Centro UV

    // Tapa superior (cuadrante inferior izquierdo: 0-0.5 X, 0-0.5 Y)
    int topCenterIndex = vertices.Count;
    vertices.Add(new Vector3(0, altura, 0)); // Centro top
    normals.Add(Vector3.up);
    textCoords.Add(new Vector2(0.25f, 0.25f)); // Centro UV

    // Vértices adicionales para UVs correctos en las tapas
    for (int i = 0; i <= particiones; i++)
    {
        float u = i * paso;
        float angulo = u * 2 * Mathf.PI;
        float cos = Mathf.Cos(angulo);
        float sin = Mathf.Sin(angulo);

        // Tapa inferior (radio 0.25 desde centro 0.75,0.25)
        vertices.Add(new Vector3(radio * cos, 0, radio * sin));
        normals.Add(Vector3.down);
        textCoords.Add(new Vector2(0.75f + cos * 0.25f, 0.25f + sin * 0.25f));

        // Tapa superior (radio 0.25 desde centro 0.25,0.25)
        vertices.Add(new Vector3(radio * cos, altura, radio * sin));
        normals.Add(Vector3.up);
        textCoords.Add(new Vector2(0.25f + cos * 0.25f, 0.25f + sin * 0.25f));
    }

    // Triangulación de las tapas
    for (int i = 0; i < particiones; i++)
    {
        int baseVert = baseCenterIndex + 2 + i * 2;
        int nextBaseVert = baseCenterIndex + 2 + ((i + 1) % (particiones + 1)) * 2;
        
        int topVert = baseCenterIndex + 3 + i * 2;
        int nextTopVert = baseCenterIndex + 3 + ((i + 1) % (particiones + 1)) * 2;

        // Tapa inferior (triángulos hacia el centro)
        triangles.Add(baseCenterIndex);
        triangles.Add(baseVert);
        triangles.Add(nextBaseVert);

        // Tapa superior (triángulos hacia el centro)
        triangles.Add(topCenterIndex);
        triangles.Add(nextTopVert);
        triangles.Add(topVert);
    }

  // Crear la malla
    crearMesh();
}



    void crearPlano() 
    {
        // Crear las listas para añadir vertices, normales, coordenadas de textura e indices de los triángulos
        vertices = new List<Vector3>();
        normals = new List<Vector3>();
        textCoords = new List<Vector2>();
        triangles = new List<int>();

        // Inicializar el contador de vertices
        int currIndex = 0;
        int tamTira = particiones + 1;

        // Calcular el tamaño de cada celda, 
        // al ser un cuadrado es igual en X y en Z
        float tamParticion = 1.0f/particiones;

        for (int i=0; i<=particiones; i++) {
            
            float Z = tamParticion * i;             // Calculo de la coordenada Z (filas)

            for (int j=0; j<=particiones; j++) {
                
                float X = tamParticion * j;          // Calculo de la coordenada X (columna)
                
                vertices.Add(new Vector3(X,0,Z));
                normals.Add(new Vector3(0,1,0));     // En el plano XZ el vector normal es el vector Y
                textCoords.Add(new Vector2(X,Z));

                if ((i>0) && (j>0)) {

                    // A partir de la primera fila y la primera columna, 
                    // cada vertice da lugar a 2 nuevos triángulos (sentido horario)
                    /*
                            currIndex - 1  -->              O --- X   <-- currIndex
                                                            | 1 / |
                                                            |  /  |
                                                            | / 2 |
                            currIndex - tamTira - 1  -->    O --- O   <-- currIndex - tamTira
                    
                    */

                    // Triángulo 1
                    triangles.Add(currIndex);
                    triangles.Add(currIndex - tamTira - 1);
                    triangles.Add(currIndex - 1);
                    
                    // Triángulo 2
                    triangles.Add(currIndex);
                    triangles.Add(currIndex - tamTira);
                    triangles.Add(currIndex - tamTira - 1);
                }
                
                // Incrementar el contador de vertices
                currIndex ++;
            }
        }

        // Crear una nueva malla de triángulos a partir de los datos anteriores
        crearMesh();
    }

    void crearEsfera() 
    {

        // Ecuación de la esfera por gajos
        // [U,V] en el rango [0,1]
        // x = radio * cos(2*PI*U) * sin(PI*V)
        // y = radio * cos(PI*V)
        // z = radio * sin(2*PI*U) * sin(PI*V)

        float radio = 1;

        // Crear las listas para añadir vertices, normales, coordenadas de textura e indices de los triángulos
        vertices = new List<Vector3>();
        normals = new List<Vector3>();
        textCoords = new List<Vector2>();
        triangles = new List<int>();

        float paso = 1.0f / particiones;

        int currIndex = 0;
        int tamTira = particiones + 1;

        for (int i=0; i<=particiones; i++) {
            float u = paso * i;
            for (int j=0; j<=particiones; j++) {
                float v = paso * j;

                Vector3 aux = new Vector3(
                    Mathf.Cos(2*Mathf.PI*u) * Mathf.Sin(Mathf.PI * v),
                    Mathf.Cos(Mathf.PI*v),
                    Mathf.Sin(2*Mathf.PI*u) * Mathf.Sin(Mathf.PI * v)
                );

                vertices.Add(radio * aux);
                normals.Add(aux.normalized);    // Para una esfera centrada en 0, la normal coincide con las coordenadas del vertice
                textCoords.Add(new Vector2(u,1.0f-v));

                if (i>0 && j>0) {
                    triangles.Add(currIndex);
                    triangles.Add(currIndex - tamTira);
                    triangles.Add(currIndex - tamTira - 1);

                    triangles.Add(currIndex);
                    triangles.Add(currIndex - tamTira - 1);
                    triangles.Add(currIndex - 1);
                }

                // Incrementar el contador de vertices
                currIndex ++;
            }
        }

        // Crear una nueva malla de triángulos a partir de los datos anteriores
        crearMesh();
    }

    // Función para crear la mesh a partir de los vectores calculados en las funciones anteriores
    public void crearMesh() {

        // Crear la mesh con toda la información
        Mesh m = new Mesh();
        m.vertices = vertices.ToArray();
        m.normals = normals.ToArray();
        m.uv = textCoords.ToArray();
        m.triangles = triangles.ToArray();

        // Llamada obligatoria para recalcular la información 
        // de la malla a partir de los vectores asignados
        
        m.RecalculateBounds(); 
        m.RecalculateTangents(); 
        m.RecalculateNormals();


        // Asignar la malla al componente MeshFilter del Gameobject
        GetComponent<MeshFilter>().sharedMesh = m;
    }
}
