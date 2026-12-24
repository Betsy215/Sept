using UnityEngine;

/// He comes with a day (SessionManager.CustomerDays), no longer from the shop. No customer has a trait of their own since 24 December 2026 (owner: "chef has nothing special, no one has anything special, remove all the sepcial features off all customers").
/// Before: a triple tip, and his order stayed open only 75 percent as long.
public class BusinessmanCustomer : CustomerController
{
    [Header("Businessman settings")]
    [SerializeField] private float patienceLevel = 5.0f;
    [SerializeField] private float orderDelay = 1.0f;
    [SerializeField] private string[] preferredFoods = { "Coffee", "Bread" };

    public override float PatienceLevel => patienceLevel;
    public override string[] PreferredFoods => preferredFoods;
    public override float OrderDelay => orderDelay;

    protected override void Awake()
    {
        base.Awake();
        fallbackWalkInDuration = 2.0f;
        servicePointDelay = 1.0f;
    }

    public override void PlayWalkInAnimation()
    {
        if (animator != null)
        {
            animator.SetInteger("CustomerState", 0);
            animator.SetBool("IsHappy", false);
        }
    }
}
