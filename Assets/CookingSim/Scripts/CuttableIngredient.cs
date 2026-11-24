using UnityEngine;

public class CuttableIngredient : MonoBehaviour
{
    //cutting settings
    [SerializeField]
    private GameObject lettuceLeafPrefab;

    [SerializeField]
    private int numberOfLeaves = 4;

    [SerializeField]
    private float spawnSpacing = 0.08f;

    private bool isOnCuttingBoard = false;
    private bool hasBeenCut = false;

    public void SetOnCuttingBoard(bool onBoard)
    {
        isOnCuttingBoard = onBoard;
    }

    private void OnTriggerEnter(Collider other)
    {
        TryCut(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryCut(other);
    }

    private void TryCut(Collider other)
    {
        if (!isOnCuttingBoard || hasBeenCut)
            return;

        if (!other.CompareTag("KnifeBlade"))
            return;

        Knife knife =
            other.GetComponentInParent<Knife>();

        if (knife == null || !knife.IsHeld)
            return;

        CutIngredient();
    }

    private void CutIngredient()
    {
        if (lettuceLeafPrefab == null)
        {
            Debug.LogWarning(
                "No lettuce leaf prefab assigned!"
            );

            return;
        }

        hasBeenCut = true;

        for (int i = 0; i < numberOfLeaves; i++)
        {
            Vector3 spawnPosition = transform.position + new Vector3((i - (numberOfLeaves - 1) / 2f) * spawnSpacing, 0.03f, 0f);

            Instantiate(
                lettuceLeafPrefab,
                spawnPosition,
                Quaternion.identity
            );
        }

        Debug.Log("Lettuce chopped!");

        Destroy(gameObject);
    }
}