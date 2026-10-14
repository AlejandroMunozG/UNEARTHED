using UnityEngine;

public class NPCFacing : MonoBehaviour
{
    private Animator anim;
    private Transform mainCamera;

    [Header("Setup")]
    [Tooltip("Drag the parent NPC_Prisoner object here. This dictates which way the NPC is 'actually' facing in the world.")]
    public Transform npcRoot;

    void Start()
    {
        anim = GetComponent<Animator>();
        mainCamera = Camera.main.transform;

        // Automatically grab the parent if you forget to assign it in the Inspector
        if (npcRoot == null)
        {
            npcRoot = transform.parent;
        }
    }

    void Update()
    {
        if (mainCamera == null || npcRoot == null) return;

        Vector3 dirToCamera = mainCamera.position - transform.position;
        dirToCamera.y = 0;

        // FIX: Point the opposite direction so the sprite's front (-Z) faces the camera
        transform.rotation = Quaternion.LookRotation(-dirToCamera);

        float angle = Vector3.SignedAngle(npcRoot.forward, dirToCamera, Vector3.up);

        float dirX = Mathf.Sin(angle * Mathf.Deg2Rad);
        float dirY = Mathf.Cos(angle * Mathf.Deg2Rad);

        SetDirection(new Vector2(dirX, dirY));
    }

    public void SetDirection(Vector2 newDirection)
    {
        if (anim == null) return;

        // We no longer need to normalize here, because Sin and Cos naturally output a perfectly normalized circle
        anim.SetFloat("DirX", newDirection.x);
        anim.SetFloat("DirY", newDirection.y);
    }
}