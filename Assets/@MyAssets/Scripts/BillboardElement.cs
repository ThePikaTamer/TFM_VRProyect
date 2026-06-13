using UnityEngine;

public class BillboardElement : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        //transform.rotation = Camera.main.transform.rotation * Quaternion.Euler(0,180,0);

        // 1. Obtenemos la rotación actual de la cámara
        Vector3 cameraRotation = Camera.main.transform.rotation.eulerAngles;

        // 2. Creamos una nueva rotación usando SOLO el eje Y de la cámara 
        // y le sumamos los 180 grados para que mire de frente al jugador
        Quaternion targetRotation = Quaternion.Euler(0, cameraRotation.y + 180f, 0);

        // 3. Aplicamos la rotación final al objeto
        transform.rotation = targetRotation;
        // Cambia la línea 3 por esto si quieres un movimiento suavizado:
        //transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
    }
}
