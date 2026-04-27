using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour
{
    // Enum: define los tipos de objetivo posibles
    public enum TargetType { none, enemy, position }

    // Struct: agrupa el tipo de objetivo y el RaycastHit en un solo dato
    public struct Target
    {
        public Target(TargetType type, RaycastHit hit)
        {
            Type = type;
            Hit = hit;
        }
        public TargetType Type;
        public RaycastHit Hit;
    }

    NavMeshAgent agent;
    PlayerActions input;
    InputAction m_interactAction;
    Vector3 MousePosition = new Vector3();

    [SerializeField] LayerMask mask;       // Layers con las que interactúa el Raycast
    Target target;                         // El objetivo actual del player
    bool canShoot = true;                  // Controla el cooldown de disparo
    [SerializeField] float AttackRange = 5f;   // Rango de ataque
    [SerializeField] float Cooldown = 0.5f;    // Tiempo entre disparos

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        target = new Target(TargetType.none, new RaycastHit());
        input = new PlayerActions();
        input.Main.Enable();
        m_interactAction = input.Main.Interact;
    }

    void Update()
    {
        if (m_interactAction.WasPressedThisFrame())
        {
            Move();
        }

        // Cada frame comprobamos el tipo de objetivo
        switch (target.Type)
        {
            case TargetType.enemy:
                // Actualizamos el destino para seguir al enemigo aunque se mueva
                agent.destination = target.Hit.transform.position;

                float distance = Vector3.Distance(transform.position, agent.destination);

                // Si estamos dentro del rango de ataque y podemos disparar
                if (distance <= AttackRange && canShoot)
                {
                    agent.isStopped = true;                          // Paramos al player
                    transform.LookAt(agent.destination);             // Miramos al enemigo
                    Shoot();
                }
                break;

            case TargetType.position:
            default:
                break;
        }
    }

    void Move()
    {
        MousePosition = Mouse.current.position.value;
        RaycastHit hit;

        // El parámetro "mask" hace que el Raycast solo detecte las layers seleccionadas
        if (Physics.Raycast(Camera.main.ScreenPointToRay(MousePosition), out hit, 100, mask))
        {
            // Obtenemos el nombre de la layer del objeto golpeado
            string LayerName = LayerMask.LayerToName(hit.transform.gameObject.layer);

            switch (LayerName)
            {
                case "Enemy":
                    target = new Target(TargetType.enemy, hit);
                    break;
                case "Walkable":
                    target = new Target(TargetType.position, hit);
                    break;
                default:
                    break;
            }

            agent.destination = target.Hit.point;
            agent.isStopped = false;  // Reanudamos el movimiento
        }
    }

    void Shoot()
    {
        canShoot = false;
        Debug.Log("BANG!!");

        // Dibuja una línea amarilla en la Scene View entre el player y el objetivo
        Debug.DrawLine(transform.position,
                       target.Hit.transform.position,
                       Color.yellow, 0.1f);

        StartCoroutine(ShootCooldown());
    }

    System.Collections.IEnumerator ShootCooldown()
    {
        yield return new WaitForSeconds(Cooldown);
        canShoot = true;
    }

    // Dibuja gizmos en la Scene View para debug visual
    void OnDrawGizmos()
    {
        // Esfera amarilla en el destino actual
        if (target.Type != TargetType.none)
        {
            Gizmos.color = new Color(1f, 1f, 0f, 1f);
            Gizmos.DrawWireSphere(agent.destination, 0.5f);
        }

        // Esfera roja mostrando el rango de ataque
        Gizmos.color = new Color(1f, 0f, 0f, 1f);
        Gizmos.DrawWireSphere(transform.position, AttackRange);
    }
}