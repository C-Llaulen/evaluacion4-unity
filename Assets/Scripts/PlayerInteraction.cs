using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public float interactionRadius = 2.5f;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Collider[] hits = Physics.OverlapSphere(
                transform.position,
                interactionRadius,
                Physics.AllLayers,
                QueryTriggerInteraction.Collide
            );

            foreach (Collider hit in hits)
            {
                FragmentCollectible fragment =
                    hit.GetComponentInParent<FragmentCollectible>();

                if (fragment != null)
                {
                    Debug.Log("Cristal recogido: " + fragment.name);
                    fragment.Collect();
                    return;
                }

                SanctuaryAltar altar =
                    hit.GetComponentInParent<SanctuaryAltar>();

                if (altar != null)
                {
                    Debug.Log("Altar activado: " + altar.name);
                    altar.Activate();
                    return;
                }
            }

            Debug.Log("Presionaste E, pero no hay cristales ni altar cerca.");
        }
    }
}
