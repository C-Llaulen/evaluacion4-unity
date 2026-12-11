using UnityEngine;

public class CatFootsteps : MonoBehaviour
{
    public AudioClip clipPaso;
    public float intervaloPasos = 0.35f;
    [Range(0f, 1f)] public float volumen = 0.75f;

    private AudioSource stepSource;
    private float stepTimer = 0f;
    private Vector3 lastPosition;

    private void Start()
    {
        stepSource = GetComponent<AudioSource>();
        if (stepSource == null)
            stepSource = gameObject.AddComponent<AudioSource>();

        stepSource.playOnAwake = false;
        stepSource.spatialBlend = 0f; // 2D para que los pasos siempre se escuchen claros
        lastPosition = transform.position;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameEnded)
            return;


        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        bool seMueveTeclado = (Mathf.Abs(h) > 0.1f || Mathf.Abs(v) > 0.1f);
        bool seMueveFisica = Vector3.Distance(transform.position, lastPosition) > 0.005f;
        lastPosition = transform.position;

        if (seMueveTeclado || seMueveFisica)
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                if (stepSource != null && clipPaso != null)
                {
                    stepSource.pitch = Random.Range(0.95f, 1.08f);
                    stepSource.PlayOneShot(clipPaso, volumen);
                }
                stepTimer = intervaloPasos;
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }
}