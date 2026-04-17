using UnityEngine;

public class Enemy_EventAnimation : MonoBehaviour
{
    public void OnDeathAnimationEnd()
    {
        Destroy(transform.parent.gameObject);
    }
}