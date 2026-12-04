
using UnityEngine;

[System.Serializable]
public class ColliderStage
{
    public Vector3 Center;
    public Vector3 Size;
}

public class SeedColliderGrowth : MonoBehaviour
{
    [SerializeField] private ColliderStage[] stages;

    private BoxCollider boxCollider;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider>();
    }

    public void ApplyStage(int stageIndex)
    {
        if (stageIndex < 0 || stageIndex >= stages.Length)
        {
            Debug.LogWarning("Stade de collider inexistant : " + stageIndex);
            return;
        }

        boxCollider.center = stages[stageIndex].Center;
        boxCollider.size = stages[stageIndex].Size;
    }
}
