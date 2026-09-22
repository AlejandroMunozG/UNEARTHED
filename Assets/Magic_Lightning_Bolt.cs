using System.Collections;
using UnityEngine;

public class Magic_Lightning_Bolt : MonoBehaviour, ISpell
{
    [Header("Hierarchy")]
    [Tooltip("The child object holding the 4 sprite fins")]
    [SerializeField] private Transform boltModelContainer;
    [SerializeField] private SpriteRenderer[] finRenderers;
    [SerializeField] private Light flashLight;

    [Header("Visual Settings")]
    [Tooltip("The single best lightning frame to display")]
    [SerializeField] private Sprite boltSprite;
    [Tooltip("How long the bolt stays burned on screen (0.08s - 0.12s is ideal)")]
    [SerializeField] private float displayDuration = 0.1f;

    [Header("Hit Light Settings")]
    [SerializeField] private float lightIntensity = 25f;
    [SerializeField] private float lightRange = 10f;

    [Header("Hitscan Settings")]
    [SerializeField] private float magicCastAmount = 10f;
    [SerializeField] private float maxRange = 60f;
    [SerializeField] private LayerMask hitLayers = ~0;

    // Fulfills the ISpell interface requirement
    public float MagicCastAmount => magicCastAmount;

    private void Start()
    {
        ExecuteBolt();
    }

    private void ExecuteBolt()
    {
        Vector3 startPoint = transform.position;
        Vector3 forwardDir = transform.forward;
        Vector3 targetPoint;

        // 1. Raycast along aim direction
        if (Physics.Raycast(startPoint, forwardDir, out RaycastHit hit, maxRange, hitLayers))
        {
            targetPoint = hit.point;

            // Offset the light slightly off the surface so it doesn't clip into the wall
            if (flashLight != null)
            {
                flashLight.transform.position = hit.point + (hit.normal * 0.2f);
            }
        }
        else
        {
            targetPoint = startPoint + (forwardDir * maxRange);

            if (flashLight != null)
            {
                flashLight.transform.position = startPoint + (forwardDir * 2f);
            }
        }

        // 2. Position root halfway between origin and impact
        Vector3 beamVector = targetPoint - startPoint;
        float distance = beamVector.magnitude;
        transform.position = startPoint + (beamVector * 0.5f);

        // 3. Stretch container along Z
        float baseHeight = (boltSprite != null) ? boltSprite.bounds.size.y : 1f;
        float stretchFactor = distance / (baseHeight > 0.001f ? baseHeight : 1f);

        if (boltModelContainer != null)
        {
            boltModelContainer.localScale = new Vector3(1f, 1f, stretchFactor);
        }

        // 4. Set the sprite on all fins
        if (boltSprite != null && finRenderers != null)
        {
            for (int i = 0; i < finRenderers.Length; i++)
            {
                if (finRenderers[i] != null)
                {
                    finRenderers[i].sprite = boltSprite;
                }
            }
        }

        // 5. Fire light and start linger timer
        StartCoroutine(LingerAndDestroy());
    }

    private IEnumerator LingerAndDestroy()
    {
        if (flashLight != null)
        {
            flashLight.intensity = lightIntensity;
            flashLight.range = lightRange;
            flashLight.enabled = true;
        }

        yield return new WaitForSeconds(displayDuration);

        Destroy(gameObject);
    }
}