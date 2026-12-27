using UnityEngine;

public class Bins : Interactable
{
    [SerializeField] int TaskWeight;
    /// <summary>
    /// The sortingSpot that this bin corresponds to
    /// </summary>
    [SerializeField] Paper.SortingSpot AssignedSpot;

    void OnValidate()
    {
        // Assign parent script values
        remainOnInteraction = true;
        type = Interactable.InteractionType.LookAt;
    }


    /// <summary>
    /// Takes the paper held by the player
    /// </summary>
    public override void Use()
    {
        OfficePlayerMain player = ServiceLocator<OfficePlayerMain>.GetService();
        // don't do anything if there is not paper
        if (player.HeldObject == null) return;
        if (player.HeldObject.tag != "Paper") return;

        player.HeldObject.GetComponent<Paper>().OnPlace(EvaluateTask(), AssignedSpot);

        // The paper has been used, so destroy the game object and remove the value from player cam
        Destroy(player.HeldObject);
        player.HeldObject = null;
    }

    public bool EvaluateTask()
    {
        return ServiceLocator<OfficePlayerMain>.GetService().HeldObject.GetComponent<Paper>().CheckRightSpot(AssignedSpot);
    }

}
