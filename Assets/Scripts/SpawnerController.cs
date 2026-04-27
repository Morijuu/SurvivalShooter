using UnityEngine;

public class SpawnerController : MonoBehaviour
{
    [SerializeField] GameObject Player;        // Referencia al player
    [SerializeField] GameObject Enemy;         // Prefab del enemigo
    [SerializeField] float SpawnRange = 2f;    // Radio del área de spawn
    [SerializeField] float SpawnCooldown = 3f; // Segundos entre spawns
    bool stopSpawner = false;                  // Para parar el spawner si hace falta

    void Start()
    {
        // Arrancamos la corrutina al iniciar
        StartCoroutine(Cooldown());
    }

    void SpawnEnemy()
    {
        // Generamos una distancia y ángulo aleatorios dentro del rango
        float distance = Random.Range(0, SpawnRange);
        float angle = Random.Range(0, 360);

        // Calculamos la posición final usando el ángulo y la distancia
        Vector3 newPosition = transform.position
                            + Quaternion.Euler(0, angle, 0) * Vector3.forward * distance;

        // Instanciamos el prefab en esa posición
        GameObject spawn = Instantiate(Enemy, newPosition, Quaternion.identity);

        // Le asignamos el player como target inmediatamente al spawnear
        spawn.GetComponent<EnemyController>().SetTarget(Player);
    }

    System.Collections.IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(SpawnCooldown);

        // Bucle infinito mientras stopSpawner sea false
        while (!stopSpawner)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(SpawnCooldown);
        }
    }

    // Dibuja el área de spawn en la Scene View
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0f, 0f, 0.3f); // Rojo semitransparente
        Gizmos.DrawWireSphere(transform.position, SpawnRange);
    }
}