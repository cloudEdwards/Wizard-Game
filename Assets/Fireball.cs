using UnityEngine;

public class Fireball : MonoBehaviour
{
    public GameObject fireballPrefab; // Assign the fireball prefab in the Inspector
    public Transform firePoint; // Point where the fireball spawns
    public float fireballSpeed = 10f; // Speed of the fireball

    public void Cast(Vector3 targetPosition)
    {
        GameObject fireball = Instantiate(fireballPrefab, firePoint.position, Quaternion.identity);
        Vector3 direction = (targetPosition - firePoint.position).normalized;
        fireball.GetComponent<Rigidbody2D>().velocity = direction * fireballSpeed;
    }
}
