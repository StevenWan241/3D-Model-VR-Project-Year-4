using UnityEngine;

public class SwordHolder : MonoBehaviour
{
    [SerializeField] Transform sword;
    // Leave empty to use the Hips bone
    [SerializeField] Transform waistBone;   

    Transform handParent;
    Vector3 handLocalPos;
    Quaternion handLocalRot;
    Vector3 handLocalScale;

    public bool IsSheathed { get; private set; }

    void Awake()
    {
        handParent = sword.parent;
        handLocalPos = sword.localPosition;
        handLocalRot = sword.localRotation;
        handLocalScale = sword.localScale;

        if (waistBone == null)
            waistBone = GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Hips);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Animation Event on the Sheathe clip
    public void SheatheToWaist()
    {
        if (IsSheathed) return;
        sword.SetParent(waistBone, true);
        IsSheathed = true;
    }

    public void SwordToHand()
    {
        if (!IsSheathed) return;
        sword.SetParent(handParent, false);
        sword.localPosition = handLocalPos;
        sword.localRotation = handLocalRot;
        sword.localScale = handLocalScale;
        IsSheathed = false;
    }
}
