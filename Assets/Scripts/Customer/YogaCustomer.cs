using UnityEngine;

/// Shop customer ($ 280), bought so she can be hired later with stars (YogaHire). No customer has a trait of their own since 24 December 2026 (owner: "chef has nothing special, no one has anything special, remove all the sepcial features off all customers").
/// Before: her order stayed open 50 percent longer.
public class YogaCustomer : CustomerController
{
    [Header("Yoga settings")]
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
