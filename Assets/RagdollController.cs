using UnityEngine;
using UnityEngine.InputSystem;

public class RagdollController : MonoBehaviour
{
    Animator anim;
    CharacterController cc;
    StarterAssets.ThirdPersonController controller;
    SwordInput sword;
    Rigidbody[] bodies;
    Collider[] boneColliders;
    Transform[] allBones;
    Vector3[] startPos;
    Quaternion[] startRot;
    Transform hips;
    bool isRagdoll;

    void Awake()
    {
        anim = GetComponent<Animator>();
        cc = GetComponent<CharacterController>();
        controller = GetComponent<StarterAssets.ThirdPersonController>();
        sword = GetComponent<SwordInput>();
        hips = anim.GetBoneTransform(HumanBodyBones.Hips);

        bodies = GetComponentsInChildren<Rigidbody>();

        var all = GetComponentsInChildren<Collider>();
        var list = new System.Collections.Generic.List<Collider>();
        foreach (var c in all)
            if (c.gameObject != gameObject) list.Add(c);
        boneColliders = list.ToArray();

        allBones = GetComponentsInChildren<Transform>();
        startPos = new Vector3[allBones.Length];
        startRot = new Quaternion[allBones.Length];
        for (int i = 0; i < allBones.Length; i++)
        {
            startPos[i] = allBones[i].localPosition;
            startRot[i] = allBones[i].localRotation;
        }

        SetRagdoll(false, Vector3.zero);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        // R key to enable ragdoll
        if (kb.rKey.wasPressedThisFrame && !isRagdoll) EnableRagdoll();
        // T key to reset character
        if (kb.tKey.wasPressedThisFrame && isRagdoll) ResetCharacter();
    }

    void EnableRagdoll()
    {
        Vector3 v = cc.velocity;
        SetRagdoll(true, v);
    }

    void ResetCharacter()
    {
        Vector3 hipPos = hips.position;
        SetRagdoll(false, Vector3.zero);

        for (int i = 0; i < allBones.Length; i++)
        {
            allBones[i].localPosition = startPos[i];
            allBones[i].localRotation = startRot[i];
        }

        cc.enabled = false;
        transform.position = new Vector3(hipPos.x, transform.position.y, hipPos.z);
        cc.enabled = true;
    }

    void SetRagdoll(bool on, Vector3 velocity)
    {
        isRagdoll = on;
        anim.enabled = !on;
        cc.enabled = !on;
        if (controller != null) controller.enabled = !on;
        if (sword != null) sword.enabled = !on;

        foreach (var rb in bodies)
        {
            rb.isKinematic = !on;
            if (on) rb.linearVelocity = velocity;
        }
        foreach (var c in boneColliders) c.enabled = on;
    }
}
